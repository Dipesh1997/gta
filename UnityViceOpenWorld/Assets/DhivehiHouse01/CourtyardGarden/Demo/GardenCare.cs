using System;
using UnityEngine;
namespace Certainity.IslandGarden
{
    public sealed class GardenCare : MonoBehaviour
    {
        public enum ScreenMode { Courtyard, WaterTank, Bench, Pouring, Planting, Completed, Catalogue }
        public static readonly string[] Names={"Nursery bench","Watering can","Hand trowel","Propagation tray","Potted chilli","Potted basil"};
        static readonly string[] Tasks={"Chilli","Basil","Seed tray"};
        static readonly int[,] Order={{0,1,2},{2,0,1},{1,2,0},{0,2,1},{1,0,2},{2,1,0}};
        public Camera view;
        public Transform[] pieces, exhibits, transplants;
        public int Planted {get;private set;}
        Vector3 toolHome;Quaternion toolRest;float plantingTime;bool settingPlugs;
        public Transform tank;
        public Vector3 tap,canMouth,canRose;
        public Vector3[] soilPoints;
        public Material waterMaterial,stone;
        public Renderer paving,ground;
        public ScreenMode Page {get;private set;}
        public int Round {get;private set;}
        public int Done {get;private set;}
        public int Units {get;private set;}
        public int Corrections {get;private set;}
        public int Selected {get;private set;}
        public int Item {get;private set;}
        public int Angle {get;private set;}
        public int Goal => Order[Round,Mathf.Min(2,Done)];
        public int Required => 1+(new[]{2,1,0}[Goal]+Round/2)%3;
        public string Feedback {get;private set;}
        public bool IsFlowing=>stream && stream.enabled;
        Vector3 park,fillSpot,overSoil,pourAt;Quaternion rest,tilt;
        ScreenMode returnTo;
        LineRenderer stream;Material yardStone;float elapsed,fillPulse;
        bool[] watered=new bool[3];
        GUIStyle heading,body,eyebrow,bttn;Texture2D dark,accent,focus;
        public static Bounds BoundsOf(Transform tr){
            var rs=tr.GetComponentsInChildren<MeshRenderer>(true);var b=rs[0].bounds;
            for(int i=1;i<rs.Length;i++)b.Encapsulate(rs[i].bounds);return b;
        }
        void Start(){
            toolHome=pieces[2].position;toolRest=pieces[2].rotation;park=pieces[1].position;rest=pieces[1].rotation;
            yardStone=new Material(stone);foreach(var key in new[]{"_MainTex","_BaseColorMap"})if(yardStone.HasProperty(key))yardStone.SetTextureScale(key,new Vector2(6.5f,6.75f));paving.sharedMaterial=yardStone;
            var tint=new MaterialPropertyBlock();tint.SetColor("_Color",new Color(.32f,.43f,.41f));tint.SetColor("_BaseColor",new Color(.32f,.43f,.41f));ground.SetPropertyBlock(tint);
            var go=new GameObject("Water stream");go.transform.SetParent(transform,false);stream=go.AddComponent<LineRenderer>();stream.sharedMaterial=waterMaterial;stream.positionCount=8;stream.useWorldSpace=true;stream.startWidth=.010f;stream.endWidth=.007f;stream.numCapVertices=3;stream.enabled=false;
            fillSpot=new Vector3(tap.x,.004f,tap.z)-rest*new Vector3(canMouth.x,0,canMouth.z);
            Restart(false);
        }
        public void Restart(bool next){
            if(next)Round=(Round+1)%6;
            Done=Units=Corrections=Planted=0;settingPlugs=false;pieces[2].SetPositionAndRotation(toolHome,toolRest);foreach(var plug in transplants)plug.gameObject.SetActive(false);Selected=-1;Feedback="";fillPulse=0;elapsed=0;
            for(int i=0;i<3;i++){watered[i]=false;Darken(i,false);}
            Set(ScreenMode.Courtyard);
        }
        void Set(ScreenMode mode){
            Page=mode;Feedback="";stream.enabled=false;fillPulse=0;
            for(int i=0;i<exhibits.Length;i++)exhibits[i].gameObject.SetActive(mode==ScreenMode.Catalogue && i==Item);
            if(mode!=ScreenMode.Pouring)pieces[1].SetPositionAndRotation(mode==ScreenMode.WaterTank?fillSpot:park,rest);
            Aim();
        }
        public void Begin(){if(Page==ScreenMode.Courtyard)Set(ScreenMode.WaterTank);}
        public void Measure(int difference){
            if(Page!=ScreenMode.WaterTank)return;
            var add=Mathf.Clamp(Units+difference,0,3);
            if(add>Units)fillPulse=.62f;else{fillPulse=0;stream.enabled=false;}
            Units=add;Feedback=Units==0?"The can is empty.":$"Measured {Units*250} mL.";
        }
        public void Carry(){
            if(Page!=ScreenMode.WaterTank)return;if(Units==0){Feedback="Fill the can before taking it to the bench.";return;}
            Selected=-1;Set(ScreenMode.Bench);
        }
        public void BackToTank(){if(Page==ScreenMode.Bench)Set(ScreenMode.WaterTank);}
        public void SelectPlant(int i){if(Page!=ScreenMode.Bench || i<0 || i>2)return;Selected=i;Feedback=Tasks[i]+" selected. Carrying "+(Units*250)+" mL.";}
        public void Pour(){
            if(Page!=ScreenMode.Bench)return;
            if(Selected!=Goal || Units!=Required){
                Corrections++;Feedback=Selected!=Goal?"Check the plant on the care card.":"Return to the tank and adjust the amount.";return;
            }
            pourAt=soilPoints[Goal];var v=rest*canRose;var sign=v.x>=0?1f:-1f;
            tilt=Quaternion.AngleAxis(-sign*49f,Vector3.forward)*rest;
            overSoil=pourAt+Vector3.up*.205f-tilt*canRose;
            elapsed=0;Set(ScreenMode.Pouring);
        }
        void Water(Vector3 from,Vector3 to){
            stream.enabled=true;
            for(int i=0;i<8;i++){float t=i/7f;var p=Vector3.Lerp(from,to,t);p.y+=.009f*Mathf.Sin(t*Mathf.PI);stream.SetPosition(i,p);}
        }
        void Darken(int plant,bool wet){
            var thing=pieces[new[]{4,5,3}[plant]];
            foreach(var r in thing.GetComponentsInChildren<MeshRenderer>(true)){
                var mats=r.sharedMaterials;
                for(int i=0;i<mats.Length;i++)if(mats[i] && (mats[i].name.IndexOf("soil",StringComparison.OrdinalIgnoreCase)>=0 || mats[i].name.IndexOf("earth",StringComparison.OrdinalIgnoreCase)>=0)){
                    var block=new MaterialPropertyBlock();if(wet){string prop=mats[i].HasProperty("_BaseColor")?"_BaseColor":"_Color";var c=mats[i].GetColor(prop)*.61f;c.a=1;block.SetColor(prop,c);}r.SetPropertyBlock(block,i);
                }
            }
        }
        void Update(){
            if(Page==ScreenMode.WaterTank && fillPulse>0){
                fillPulse-=Time.deltaTime;if(fillPulse>0)Water(tap,pieces[1].TransformPoint(canMouth));else stream.enabled=false;return;
            }
            if(Page==ScreenMode.Planting && settingPlugs){
                plantingTime+=Time.deltaTime;
                float p=Mathf.Clamp01(plantingTime/1.05f);
                float reach=p<.5f?Mathf.SmoothStep(0,1,p*2):1-Mathf.SmoothStep(0,1,(p-.5f)*2);
                int first=(Planted/2)*2;
                var dest=Vector3.Lerp(transplants[first].position,transplants[first+1].position,Mathf.SmoothStep(0,1,p)) + Vector3.up*.038f;
                pieces[2].position=Vector3.Lerp(toolHome,dest,reach)+Vector3.up*(Mathf.Sin(Mathf.PI*reach)*.065f);pieces[2].rotation=Quaternion.Slerp(toolRest,Quaternion.Euler(12,0,10)*toolRest,reach);
                if(p>.37f)transplants[first].gameObject.SetActive(true);
                if(p>.55f)transplants[first+1].gameObject.SetActive(true);
                if(p>=1){settingPlugs=false;Planted+=2;pieces[2].SetPositionAndRotation(toolHome,toolRest);if(Planted==6)CompleteCard();else Feedback=$"{Planted} of 6 starts planted.";}
                return;
            }
            if(Page!=ScreenMode.Pouring)return;elapsed+=Time.deltaTime;
            float t=elapsed<.68f?Mathf.SmoothStep(0,1,elapsed/.68f):elapsed>1.65f?1-Mathf.SmoothStep(0,1,(elapsed-1.65f)/.7f):1;
            pieces[1].position=Vector3.Lerp(park,overSoil,t)+Vector3.up*(Mathf.Sin(t*Mathf.PI)*.18f);pieces[1].rotation=Quaternion.Slerp(rest,tilt,t);
            if(elapsed>=.68f && elapsed<1.65f)Water(pieces[1].TransformPoint(canRose),pourAt);else stream.enabled=false;
            if(elapsed<2.35f)return;
            if(Goal==2){Units=0;Set(ScreenMode.Planting);return;}
            CompleteCard();
        }
        void CompleteCard(){int finished=Goal;watered[finished]=true;Darken(finished,true);Done++;Units=0;Selected=-1;
            Set(Done==3?ScreenMode.Completed:ScreenMode.WaterTank);if(Done<3)Feedback=Tasks[finished]+" watered.";
        }
        public void PlantPair(){if(Page!=ScreenMode.Planting || settingPlugs || Planted>=6)return;plantingTime=0;settingPlugs=true;Feedback="Setting the next two basil starts."; }
        public void Inspect(){
            if(Page==ScreenMode.Pouring || Page==ScreenMode.Planting || Page==ScreenMode.Catalogue)return;
            returnTo=Page;Item=0;Angle=0;Set(ScreenMode.Catalogue);
        }
        public void Browse(int step){if(Page!=ScreenMode.Catalogue)return;Item=(Item+step+6)%6;Angle=0;Set(ScreenMode.Catalogue);}
        public void Rotate(){if(Page==ScreenMode.Catalogue){Angle=(Angle+45)%360;Aim();}}
        public void Return(){if(Page==ScreenMode.Catalogue)Set(returnTo);}
        void Frame(Vector3 target,Vector3 direction,float size){
            direction.Normalize();view.orthographic=true;view.orthographicSize=size;view.nearClipPlane=.01f;view.farClipPlane=160;
            view.transform.SetPositionAndRotation(target+direction*Mathf.Max(4,size*2.8f),Quaternion.LookRotation(-direction));
        }
        void Aim(){
            if(!view)return;view.rect=new Rect(0,0,1,1);
            if(Page==ScreenMode.Catalogue){var b=BoundsOf(exhibits[Item]);var direction=Quaternion.Euler(0,Angle,0)*new Vector3(.76f,Item==2||Item==3?.94f:.6f,1);Frame(b.center-Vector3.up*(b.size.y*.055f),direction,Mathf.Max(.067f,b.extents.magnitude*1.15f));return;}
            if(Page==ScreenMode.Courtyard || Page==ScreenMode.Completed){Frame(new Vector3(.15f,2.30f,-2.40f),new Vector3(.50f,.49f,1),Mathf.Max(6.48f,8.10f/view.aspect));return;}
            if(Page==ScreenMode.WaterTank){var b=BoundsOf(tank);Frame(Vector3.Lerp(b.center,fillSpot+Vector3.up*.20f,.46f),new Vector3(-.14f,.33f,1),Mathf.Max(.89f,b.size.y*.60f));return;}
            var bench=BoundsOf(pieces[0]);Vector3 target=new Vector3(bench.center.x,bench.max.y+.055f,bench.center.z);
            if(Page==ScreenMode.Planting){Frame(BoundsOf(pieces[3]).center+Vector3.up*.035f,new Vector3(.16f,1.13f,.90f),.28f);return;}
            if(Page==ScreenMode.Pouring){Frame(Vector3.Lerp(target,pourAt,.63f)+Vector3.up*.09f,new Vector3(.22f,.62f,1),.62f);return;}
            Frame(target,new Vector3(.30f,.68f,1),.97f);
        }
        static Texture2D Tex(Color c){var t=new Texture2D(1,1){hideFlags=HideFlags.HideAndDontSave};t.SetPixel(0,0,c);t.Apply();return t;}
        void Styles(){if(heading!=null)return;
            dark=Tex(new Color(.055f,.13f,.135f,.96f));accent=Tex(new Color(.13f,.34f,.31f));focus=Tex(new Color(.24f,.47f,.41f));
            heading=new GUIStyle(GUI.skin.label){fontSize=23,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleLeft,wordWrap=false,normal={textColor=new Color(.98f,.96f,.86f)}};
            eyebrow=new GUIStyle(heading){fontSize=12,normal={textColor=new Color(.91f,.80f,.53f)}};
            body=new GUIStyle(heading){fontSize=15,fontStyle=FontStyle.Normal,wordWrap=false};
            bttn=new GUIStyle(GUI.skin.button){fontSize=14,fontStyle=FontStyle.Bold,normal={textColor=Color.white,background=accent},hover={textColor=Color.white,background=focus},active={textColor=Color.white,background=dark}};
        }
        void OnGUI(){
            if(!stream)return;Styles();float s=Mathf.Min(Screen.width/1000f,Screen.height/600f);float w=Screen.width/s,h=Screen.height/s;
            GUI.matrix=Matrix4x4.Scale(new Vector3(s,s,1));GUI.DrawTexture(new Rect(14,14,307,74),dark);
            bool cat=Page==ScreenMode.Catalogue,home=Page==ScreenMode.Courtyard,done=Page==ScreenMode.Completed;
            GUI.Label(new Rect(26,17,221,21),cat?"GARDEN CATALOGUE":home||done?"DHIVEHI HOUSE 01":$"ROUND {Round+1}    /    {Done} OF 3 DONE",eyebrow);
            GUI.Label(new Rect(25,41,283,36),cat?Names[Item]:home?"Courtyard garden":done?"Garden watered":Tasks[Goal]+"  /  "+(Required*250)+" mL",heading);
            if(!cat && Page!=ScreenMode.Pouring && Page!=ScreenMode.Planting && GUI.Button(new Rect(w-145,14,131,34),"Inspect the kit",bttn))Inspect();
            GUI.DrawTexture(new Rect(14,h-99,w-28,85),dark);
            string tip=Feedback;
            if(string.IsNullOrEmpty(tip)){
                if(home)tip="Water three plants using the courtyard rain tank and nursery bench.";
                else if(done)tip=$"Three care cards complete. {Corrections} corrections. Start a fresh round to get a different order.";
                else if(cat)tip="Turn the piece to inspect its shape and finish.";
                else if(Page==ScreenMode.WaterTank)tip=$"In the can: {Units*250} mL. Use the rain tap to measure the amount on the card.";
                else if(Page==ScreenMode.Bench)tip=$"Carrying {Units*250} mL. Select the plant from the card, then water it.";
                else if(Page==ScreenMode.Planting)tip=$"Damp soil is ready. Set out six basil starts, two at a time. {Planted}/6 planted.";
                else tip="Watering "+Tasks[Goal].ToLowerInvariant()+"...";
            }
            GUI.Label(new Rect(27,h-96,w-55,26),tip,body);float x=27;
            bool Btn(string caption,float width){bool hit=GUI.Button(new Rect(x,h-59,width,32),caption,bttn);x+=width+7;return hit;}
            switch(Page){
            case ScreenMode.Courtyard:if(Btn("Start garden round",160))Begin();break;
            case ScreenMode.WaterTank:if(Btn("+250 mL",92))Measure(1);if(Btn("-250 mL",92))Measure(-1);if(Btn("Take can to bench",157))Carry();break;
            case ScreenMode.Bench:for(int i=0;i<3;i++)if(Btn(Tasks[i],85))SelectPlant(i);if(Btn("Water plant",103))Pour();if(Btn("Back to tank",117))BackToTank();break;
            case ScreenMode.Planting:if(!settingPlugs && Btn("Plant next pair",145))PlantPair();break;
            case ScreenMode.Completed:if(Btn("New care cards",151)){Restart(true);Begin();}break;
            case ScreenMode.Catalogue:if(Btn("Previous",99))Browse(-1);if(Btn("Next",78))Browse(1);if(Btn("Turn 45 deg",100))Rotate();if(Btn("Back to garden",134))Return();break;
            }
            GUI.matrix=Matrix4x4.identity;
        }
        void OnDestroy(){if(yardStone)Destroy(yardStone);if(dark)Destroy(dark);if(accent)Destroy(accent);if(focus)Destroy(focus);}
    }
}