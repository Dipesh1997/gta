using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Certainity.IslandTea
{
    public sealed class TeaCourtyard : MonoBehaviour
    {
        public Camera view;
        public GameObject[] pieces;
        public GameObject[] cups;
        public Transform courtyard;
        public enum Mode { Welcome, SetTable, Served, Collection, Tour }
        public Mode Page { get; private set; }
        public int Stop { get; private set; }
        static readonly string[] Stops={"Front entrance","Shaded veranda","Tea table","Wash corner"};
        static readonly string[] Landmarks={"Follow the coir mat and limestone steps to the timber front door.","A shaded timber bench and a planted pot sit beside the house.","The low table, kettle, basket and cups make a single placeable setting.","A rain tank and freestanding basin furnish the far side of the courtyard."};
        public int Visit { get; private set; }
        public int Cups { get; private set; }
        public bool HasBasket { get; private set; }
        public bool HasTray { get; private set; }
        public int Selected { get; private set; }
        public int Turn { get; private set; }
        int[] visitList={0,1,2};
        int Guest => visitList[Visit];
        static readonly int[] CupCounts={2,1,3,1,2,3,1,2,3};
        public int Needed => CupCounts[Guest];
        public bool WantBasket => Guest==0||Guest==2||Guest==3||Guest==5||Guest==7;
        public bool WantTray => Guest==0||Guest==1||Guest==4||Guest==5||Guest==8;
        static readonly string[] Guests={"Two neighbours","A quiet afternoon","Family at the gate","After the ferry","A veranda break","Visitors for tea","An early caller","The garden pair","Back from the beach"};
        static readonly string[] Orders={
            "Two cups, the snack basket and the serving tray, please.","Just one cup on the serving tray today.","Three cups and the snack basket. Leave the tray on the shelf.",
            "One cup with snacks. Leave the serving tray on the shelf.","Two cups on the serving tray, please. We have already eaten.","Three cups, the serving tray and a basket of snacks, please.",
            "Just one cup. We can leave the snacks and tray put away.","Two cups and something to nibble. We can do without the tray.","Two cups on the tray and a third alongside. We'll skip the snacks today."};
        public static int[] DrawGuests(System.Random rng){
            int[] guests={new[]{1,3,6}[rng.Next(3)],new[]{0,4,7}[rng.Next(3)],new[]{2,5,8}[rng.Next(3)]};
            for(int i=2;i>0;i--){int j=rng.Next(i+1);int x=guests[i];guests[i]=guests[j];guests[j]=x;}
            return guests;
        }
        readonly System.Random host=new System.Random();
        public static readonly string[] Names={"Low teak table","Enamel tea kettle","Tea cup and saucer","Lidded snack basket","Timber serving tray"};
        static readonly string[] Notes={"The slatted shelf leaves the tabletop clear for serving.","A curved timber grip sits above the enamel body.","A fine rim, tea surface and saucer read clearly up close.","A fitted lid keeps the woven basket closed.","A raised timber lip and grips make this a separate serving piece."};
        static readonly Color Teal=new Color32(16,69,70,255), Ink=new Color32(31,50,47,255), Paper=new Color32(250,246,231,255), Muted=new Color32(83,97,85,255), Pale=new Color32(230,231,210,255);
        VisualElement root, panel;
        Label feedback;
        string message="";
        Vector3 platePark, basketPark;
        Vector3 cupOriginal, secondCupOriginal, trayOriginal, basketOriginal;
        GameObject exhibit;
        int lastW,lastH;
        Mode collectionReturn;
        void Start()
        {
            root=GetComponent<UIDocument>().rootVisualElement;
            studioMaterial=ground.sharedMaterial;
            paving=new Material(courtyardStone);
            var neutral=new MaterialPropertyBlock();ground.GetPropertyBlock(neutral);
            var groundTone=new Color(.32f,.43f,.41f);neutral.SetColor("_Color",groundTone);neutral.SetColor("_BaseColor",groundTone);ground.SetPropertyBlock(neutral);
            var tiling=new Vector2(6.5f,6.75f);
            foreach(string texture in new[]{"_MainTex","_BaseColorMap","_BumpMap","_NormalMap"})
                if(paving.HasProperty(texture))paving.SetTextureScale(texture,tiling);
            platePark=pieces[4].transform.position; basketPark=pieces[3].transform.position;
            cupOriginal=cups[0].transform.position;secondCupOriginal=cups[1].transform.position; trayOriginal=platePark; basketOriginal=basketPark;
            Page=Mode.Welcome; Show();
        }
        public static Bounds BoundsOf(GameObject g)
        {
            var rs=g.GetComponentsInChildren<Renderer>(true);
            if(rs.Length==0)return new Bounds(g.transform.position,Vector3.zero);
            Bounds b=rs[0].bounds; foreach(var r in rs)b.Encapsulate(r.bounds); return b;
        }
        void OnDestroy(){if(exhibit)Destroy(exhibit);if(paving)Destroy(paving);}
        void Update(){if(root!=null&&(lastW!=Screen.width||lastH!=Screen.height))FrameCamera();}
        void LabelText(string text,int size,Color tint,bool bold=false)
        {
            var l=new Label(text); l.style.fontSize=size;l.style.color=tint;l.style.whiteSpace=WhiteSpace.Normal;
            l.style.unityFontStyleAndWeight=bold?FontStyle.Bold:FontStyle.Normal;
            l.style.marginBottom=7;panel.Add(l);
        }
        Button Action(string key,string caption,System.Action invoke,bool primary=false)
        {
            var b=new Button(invoke){name=key,text=caption};panel.Add(b);
            b.style.height=38;b.style.flexShrink=0;b.style.marginLeft=0;b.style.marginRight=0;b.style.marginTop=2;b.style.marginBottom=3;
            b.style.backgroundColor=primary?Teal:Pale;b.style.color=primary?Paper:Ink;b.style.fontSize=15;
            b.style.unityTextAlign=TextAnchor.MiddleLeft;b.style.paddingLeft=13;
            b.style.borderTopWidth=b.style.borderBottomWidth=b.style.borderRightWidth=b.style.borderLeftWidth=0;return b;
        }
        void Space(){var space=new VisualElement();space.style.flexGrow=1;panel.Add(space);}
        void Show()
        {
            root.Clear(); root.pickingMode=PickingMode.Ignore;
            root.style.unityFont=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            panel=new VisualElement{name="controls"};root.Add(panel);panel.style.position=Position.Absolute;
            panel.style.left=0;panel.style.top=0;panel.style.bottom=0;panel.style.width=265;panel.style.backgroundColor=Paper;
            panel.style.paddingTop=23;panel.style.paddingLeft=18;panel.style.paddingRight=18;panel.style.paddingBottom=17;
            LabelText("DHIVEHI HOUSE 01",13,Teal,true);
            if(Page==Mode.Welcome){
                LabelText("Island tea",35,Ink,true);
                LabelText("Set a courtyard table for three different visits. Each guest likes their tea a little differently.",17,Muted);
                Space();Action("tour","Tour the courtyard",()=>{Page=Mode.Tour;Stop=0;Show();});Action("start","Set the table",Begin,true);Action("collection","Explore the five pieces",Collection);
            }else if(Page==Mode.Tour){
                LabelText("Courtyard tour",27,Ink,true);
                for(int i=0;i<Stops.Length;i++){int n=i;Action("stop"+i,Stops[i],()=>{Stop=n;Show();},i==Stop);}
                Space();LabelText(Landmarks[Stop],17,Muted);
                Action("start","Set the table",Begin,true);Action("home","Back to the house",()=>{Page=Mode.Welcome;Show();});
            }else if(Page==Mode.SetTable){
                LabelText("Visit "+(Visit+1)+" of 3",15,Teal);LabelText(Guests[Guest],26,Ink,true);LabelText(Orders[Guest],17,Muted);
                Action("cup","Add a cup   "+Cups+" / 3",()=>SetCups(Cups+1));
                Action("remove","Remove a cup",()=>SetCups(Cups-1));
                Action("basket",HasBasket?"Put basket away":"Set out basket",()=>{HasBasket=!HasBasket;Changed();});
                Action("tray",HasTray?"Put tray away":"Set out tray",()=>{HasTray=!HasTray;Changed();});
                Space();feedback=new Label(message);feedback.style.fontSize=15;feedback.style.color=Teal;feedback.style.whiteSpace=WhiteSpace.Normal;feedback.style.marginBottom=8;panel.Add(feedback);
                Action("serve","Serve tea",Serve,true);Action("collection","Inspect the set",Collection);
            }else if(Page==Mode.Served){
                LabelText(Visit==2?"Tea is served":"Table is set",30,Ink,true);
                LabelText(Visit==2?"All three visits are complete.":"The guests have everything they asked for.",17,Muted);LabelText(Guests[Guest]+"  /  "+Cups+(Cups==1?" cup":" cups"),16,Teal,true);
                Space();if(Visit==2)Action("fresh","Invite new visitors",Fresh,true);Action("next",Visit==2?"Play again":"Welcome next guest",Next,true);Action("collection","Inspect the set",Collection);
            }else{
                LabelText("The tea set",28,Ink,true);
                for(int i=0;i<Names.Length;i++){int index=i;Action("piece"+i,Names[i],()=>{Selected=index;Turn=0;Show();},i==Selected);}
                Space();LabelText(Notes[Selected],16,Muted);Action("turn","Turn the piece",()=>{Turn=(Turn+1)%4;FrameCamera();});
                Action("back","Back to courtyard",()=>{Page=collectionReturn;Show();},true);
            }
            Arrange(); FrameCamera();
        }
        void Begin(){visitList=new[]{0,1,2};Visit=0;StartVisit();}
        void Fresh(){
            var next=DrawGuests(host);
            if(next[0]==visitList[0]){int swap=next[0];next[0]=next[1];next[1]=swap;}
            visitList=next;Visit=0;StartVisit();
        }
        void StartVisit(){Page=Mode.SetTable;Cups=0;HasBasket=false;HasTray=false;message="";Show();}
        void SetCups(int amount){Cups=Mathf.Clamp(amount,0,3);Changed();}
        void Changed(){message="";Show();}
        void Serve(){
            string correction=Cups!=Needed?(Cups<Needed?"Add another cup.":"Take a cup back."):
                HasBasket!=WantBasket?(WantBasket?"The guests asked for snacks.":"Put the snack basket away."):
                HasTray!=WantTray?(WantTray?"Set out the serving tray.":"They asked to leave the tray on the shelf."):"";
            if(correction.Length>0){message=correction;feedback.text=message;return;}
            Page=Mode.Served;Show();
        }
        void Next(){if(Visit==2){Visit=0;Page=Mode.Welcome;Show();}else{Visit++;StartVisit();}}
        void Collection(){collectionReturn=Page;Page=Mode.Collection;Selected=0;Turn=0;Show();}
        void Arrange(){
            if(exhibit){exhibit.SetActive(false);Destroy(exhibit);exhibit=null;}
            bool full=Page==Mode.Welcome||Page==Mode.Tour;
            courtyardPaving.sharedMaterial=paving;
            courtyard.gameObject.SetActive(Page!=Mode.Collection);
            if(Page==Mode.Collection){
                exhibit=Instantiate(pieces[Selected]);exhibit.SetActive(true);
                var b=BoundsOf(exhibit);exhibit.transform.position+=new Vector3(40,ground.bounds.max.y,0)-new Vector3(b.center.x,b.min.y,b.center.z);return;
            }
            pieces[3].SetActive(full||HasBasket);pieces[4].SetActive(true);
            var shelf=pieces[0].transform.position+Vector3.up*ShaftHeight;
            pieces[4].transform.position=full||HasTray?trayOriginal:shelf;
            var first=cupOriginal;
            if(!full&&!HasTray)first.y=pieces[0].transform.position.y+TableHeight;
            bool onTray=full||HasTray;
            if(onTray){first.x=trayOriginal.x+.069f;first.z=trayOriginal.z;}
            cups[0].transform.position=first;
            cups[1].transform.position=onTray?new Vector3(trayOriginal.x-.069f,cupOriginal.y,trayOriginal.z):secondCupOriginal;
            for(int i=0;i<3;i++)cups[i].SetActive(i<(full?2:Cups));
        }
        public float ShaftHeight=.14f;
        public float TableHeight=.46f;
        public Renderer ground, courtyardPaving;
        public Material courtyardStone;
        Material studioMaterial,paving;
        void FrameCamera(){
            lastW=Screen.width;lastH=Screen.height;
            float side=Mathf.Clamp(265f*Screen.height/(720f*Mathf.Max(1,Screen.width)),.12f,.48f);
            if(float.IsNaN(side))side=.23f;
            view.rect=new Rect(side,0,1-side,1);view.nearClipPlane=.015f;view.farClipPlane=160;
            Vector3 target,offset;float span;
            if(Page==Mode.Collection&&exhibit){
                var b=BoundsOf(exhibit);target=b.center;offset=Quaternion.Euler(0,Turn*90,0)*new Vector3(.66f,.68f,1.1f);
                span=Mathf.Max(b.size.y*.71f,Mathf.Max(b.size.x,b.size.z)*.76f);
            }else if(Page==Mode.Tour){
                var targets=new[]{new Vector3(0,1.40f,-2.20f),new Vector3(-2.62f,.98f,-.46f),pieces[0].transform.position+Vector3.up*.33f,new Vector3(3.48f,.89f,-1.14f)};
                var directions=new[]{new Vector3(.34f,.33f,1),new Vector3(-.28f,.35f,1),new Vector3(-.44f,.73f,1),new Vector3(-.30f,.48f,1)};
                target=targets[Stop];offset=directions[Stop];span=new[]{2.15f,1.52f,.60f,1.55f}[Stop];
            }else if(Page==Mode.Welcome){
                var b=BoundsOf(pieces[0]);
                foreach(Transform child in courtyard)if(child!=courtyardPaving.transform)b.Encapsulate(BoundsOf(child.gameObject));
                target=b.center;offset=new Vector3(-.65f,.50f,1);var rotation=Quaternion.LookRotation(-offset);
                float aspect=Mathf.Max(.25f,(1-side)*Screen.width/Screen.height);
                span=0;
                for(int i=0;i<8;i++){
                    var corner=Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1));
                    span=Mathf.Max(span,Mathf.Abs(Vector3.Dot(corner,rotation*Vector3.up)),Mathf.Abs(Vector3.Dot(corner,rotation*Vector3.right))/aspect);
                }
                span*=1.08f;
            }else{
                target=pieces[0].transform.position+new Vector3(0,.34f,0);
                offset=new Vector3(.24f,.98f,1.05f);span=.60f;
            }
            view.orthographic=true;view.orthographicSize=Page==Mode.Welcome?span:span*Mathf.Max(1f,1.16f/Mathf.Max(.5f,(1-side)*Screen.width/Screen.height));
            Vector3 dir=offset.normalized;view.transform.SetPositionAndRotation(target+dir*((Page==Mode.Welcome||Page==Mode.Tour)?22:Mathf.Max(2.1f,span*4)),Quaternion.LookRotation(-dir));
        }
    }
}