using UnityEngine;



namespace Certainity.IslandCourtyards

{

    public sealed class AssemblyMotion : MonoBehaviour

    {

        public Transform movingPart;

        public Vector3 startPosition,travel;

        public string forwardLabel,returnLabel;

        public float rotateDegrees;

        public Vector3 localAxis=Vector3.up;

        public Quaternion startRotation=Quaternion.identity;

        public Transform secondPart;

        public Vector3 secondStart,secondTravel;

        public bool AtOtherEnd { get; private set; }

        public float Progress { get; private set; }

        public void Toggle(){AtOtherEnd=!AtOtherEnd;}

        public void ResetPose(){AtOtherEnd=false;Progress=0;Apply();}

        public void Advance(float seconds)

        {

            Progress=Mathf.MoveTowards(Progress,AtOtherEnd?1:0,seconds/1.35f);

            Apply();

        }

        void Update(){Advance(Time.deltaTime);}

        void Apply(){Pose(Mathf.SmoothStep(0,1,Progress));}

        public void Pose(float fraction){

            if(!movingPart)return;

            movingPart.localPosition=startPosition+travel*fraction;

            if(rotateDegrees!=0)movingPart.localRotation=startRotation*Quaternion.AngleAxis(rotateDegrees*fraction,localAxis);

            if(secondPart)secondPart.localPosition=secondStart+secondTravel*fraction;

        }

    }

}