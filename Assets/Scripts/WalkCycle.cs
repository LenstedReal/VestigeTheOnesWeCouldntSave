using UnityEngine;

namespace Vestige
{
    sealed class WalkCycle
    {
        sealed class Leg
        {
            readonly Transform hip,knee,foot,arm;
            readonly int side;
            public Leg(Transform root,int sign){
                side=sign;hip=root.Find("thigh"+sign);knee=root.Find("shin"+sign);
                foot=root.Find("boot"+sign);arm=root.Find("arm"+sign);
            }
            float offset;
            public float Ground(Transform actor,Vector3 at,float distance,float dt){
                var neutral=Stride.Sample(hip.localPosition.y/.475,distance,side);
                Vector3 sole=at+actor.right*foot.localPosition.x+actor.forward*(float)neutral.bootZ;
                float target=0;
                // Layer 8 is reserved for support surfaces. A truck, prop or NPC cannot lift a foot.
                if(Physics.Raycast(sole+Vector3.up*.38f,Vector3.down,out var hit,.8f,1<<8,QueryTriggerInteraction.Ignore))
                    target=Mathf.Clamp(hit.point.y-at.y,-.12f,.12f);
                offset=dt==0?target:Mathf.MoveTowards(offset,target,dt*1.1f);
                return offset;
            }
            public float Move(float distance,float l,float r){
                var p=Stride.Sample(hip.localPosition.y/.475,distance,side,l,r);
                hip.localRotation=Quaternion.Euler((float)p.thigh,0,0);
                knee.localPosition=new Vector3(knee.localPosition.x,(float)p.kneeY,(float)p.kneeZ);
                knee.localRotation=Quaternion.Euler((float)p.shin,0,0);
                foot.localPosition=new Vector3(foot.localPosition.x,(float)p.bootY,(float)p.bootZ);
                arm.localRotation=Quaternion.Euler((float)p.arm,0,0);
                return (float)p.sink;
            }
        }
        readonly Transform actor;
        readonly Leg left,right;
        readonly Vector3 start;
        readonly float duration;
        float elapsed;
        public WalkCycle(Transform t,float seconds){
            duration=seconds;actor=t;
            start=t.position-t.forward*(float)Stride.Length;
            left=new Leg(t,-1);right=new Leg(t,1);
            Tick(0,Vector3.positiveInfinity);
        }
        public void Tick(float dt,Vector3 viewer){
            if(elapsed>=duration)return;
            float next=Mathf.Min(duration,elapsed+dt);
            float d=Mathf.SmoothStep(0,(float)Stride.Length,next/duration);
            var at=start+actor.forward*d;
            if((at-viewer).sqrMagnitude<.69f*.69f)return;
            elapsed=next;
            float l=left.Ground(actor,at,d,dt),r=right.Ground(actor,at,d,dt);
            float sink=left.Move(d,l,r);right.Move(d,l,r);
            actor.position=at-Vector3.up*sink;
        }
    }
}
