using System;

using UnityEngine;

using UnityEngine.UIElements;



namespace Certainity.IslandCourtyards

{

    public sealed class AssemblyViewer : MonoBehaviour

    {

        [Serializable] public class Set {public GameObject model;public string title,detail;}

        public Camera view;

        public Material floor;

        public string kitTitle;

        public Set[] sets;

        public int Selection {get;private set;}

        public int Angle {get;private set;}

        public bool CloseView {get;private set;}

        public AssemblyMotion Motion {get;private set;}

        Button action,zoom,turn,reset;

        Button[] choices;

        Label description,heading;

        int width,height;

        static Color Ink = new Color32(24,39,49,255),Accent=new Color32(247,196,115,255),Paper=new Color32(240,238,224,255),Slate=new Color32(47,68,79,255);

        public void Start(){if(choices!=null)return;Layout();SelectSet(0);}

        static void Tone(Button b,bool on){b.style.backgroundColor=on?Accent:Slate;b.style.color=on?Ink:Paper;}

        static void Text(VisualElement e,int size,Color color){e.style.fontSize=size;e.style.color=color;}

        static void Box(VisualElement v,int pad){v.style.paddingLeft=pad;v.style.paddingRight=pad;v.style.paddingTop=pad;v.style.paddingBottom=pad;}

        Button Control(VisualElement parent,string id,string text,Action fn)

        {

            var b=new Button(fn){name=id,text=text};parent.Add(b);b.style.height=40;b.style.minHeight=40;b.style.marginBottom=5;b.style.marginLeft=0;b.style.marginRight=0;b.style.borderTopWidth=b.style.borderLeftWidth=b.style.borderRightWidth=b.style.borderBottomWidth=0;

            b.style.unityTextAlign=TextAnchor.MiddleLeft;b.style.paddingLeft=12;b.style.fontSize=16;Tone(b,false);return b;

        }

        void Layout()

        {

            var root=GetComponent<UIDocument>().rootVisualElement;

            root.style.unityFont=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            var panel=new VisualElement{name="controls"};root.Add(panel);

            panel.style.position=Position.Absolute;panel.style.left=0;panel.style.top=0;panel.style.bottom=0;panel.style.width=260;panel.style.backgroundColor=Ink;Box(panel,15);

            var title=new Label(kitTitle);panel.Add(title);Text(title,25,Paper);title.style.unityFontStyleAndWeight=FontStyle.Bold;title.style.whiteSpace=WhiteSpace.Normal;title.style.marginBottom=12;

            choices=new Button[sets.Length];

            for(int i=0;i<sets.Length;i++){int n=i;choices[i]=Control(panel,"set"+i,sets[i].title,()=>SelectSet(n));}

            var spacer=new VisualElement();spacer.style.flexGrow=1;panel.Add(spacer);

            heading=new Label();heading.style.whiteSpace=WhiteSpace.Normal;heading.style.unityFontStyleAndWeight=FontStyle.Bold;Text(heading,19,Paper);panel.Add(heading);

            description=new Label();description.style.whiteSpace=WhiteSpace.Normal;Text(description,15,Paper);description.style.marginBottom=14;panel.Add(description);

            action=Control(panel,"action","",()=>{Motion?.Toggle();RefreshLabels();});

            turn=Control(panel,"turn","Turn view",()=>{Angle=(Angle+1)%4;Frame();});

            zoom=Control(panel,"zoom","Closer view",()=>{CloseView=!CloseView;RefreshLabels();Frame();});

            reset=Control(panel,"reset","Reset view",()=>SelectSet(Selection));

        }

        public void SelectSet(int n)

        {

            if(n<0||n>=sets.Length)return;

            if(Motion)Motion.ResetPose();Selection=n;Angle=0;CloseView=false;

            for(int i=0;i<sets.Length;i++){sets[i].model.SetActive(i==n);Tone(choices[i],i==n);}

            Motion=sets[n].model.GetComponentInChildren<AssemblyMotion>();

            heading.text=sets[n].title;description.text=sets[n].detail;

            action.style.display=Motion?DisplayStyle.Flex:DisplayStyle.None;RefreshLabels();Frame();

        }

        void RefreshLabels(){if(Motion)action.text=Motion.AtOtherEnd?Motion.returnLabel:Motion.forwardLabel;zoom.text=CloseView?"Full view":"Closer view";}

        public static Bounds BoundsOf(GameObject g)

        {

            var renderers=g.GetComponentsInChildren<MeshRenderer>(true);

            var b=renderers[0].bounds;foreach(var r in renderers)b.Encapsulate(r.bounds);return b;

        }

        public void Frame()

        {

            width=Screen.width;height=Screen.height;

            if(view==null||sets==null||sets.Length==0)return;

            float sidebar=260f*height/720f/Mathf.Max(1,width);

            view.rect=new Rect(sidebar,0,1-sidebar,1);

            var b=BoundsOf(sets[Selection].model);

            if(Motion){

                for(int sample=0;sample<=8;sample++){

                    Motion.Pose(sample/8f);

                    b.Encapsulate(BoundsOf(Motion.movingPart.gameObject));

                    if(Motion.secondPart)b.Encapsulate(BoundsOf(Motion.secondPart.gameObject));

                }

                Motion.Pose(Mathf.SmoothStep(0,1,Motion.Progress));

            }

            var dir=Quaternion.Euler(0,Angle*90f,0)*new Vector3(.60f,.54f,1f).normalized;

            var rot=Quaternion.LookRotation(-dir);float extent=.03f;

            float aspect=Mathf.Max(.15f,(float)width*(1-sidebar)/Mathf.Max(1,height));

            for(int i=0;i<8;i++){

                var d=Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1));

                extent=Mathf.Max(extent,Mathf.Abs(Vector3.Dot(d,rot*Vector3.up)),Mathf.Abs(Vector3.Dot(d,rot*Vector3.right))/aspect);

            }

            view.orthographicSize=extent*(CloseView?1.025f:1.22f);

            view.transform.SetPositionAndRotation(b.center+dir*(4+b.size.magnitude),rot);

        }

        void LateUpdate(){if(choices!=null&&(width!=Screen.width||height!=Screen.height))Frame();}

    }

}