using UnityEngine;
namespace Vestige
{
    public sealed partial class NightShift
    {
        AudioSource motor,wind,road,fan,fx,boots;
        AudioClip brake,step,click,brush;
        float stride,wipe;
        bool previousBrake;
        static AudioClip Sample(string name)=>Resources.Load<AudioClip>("Haul/"+name);
        AudioSource Layer(string name)
        {
            var a=gameObject.AddComponent<AudioSource>();
            a.loop=true;a.clip=Sample(name);a.volume=0;a.Play();return a;
        }
        void InitSound()
        {
            motor=Layer("diesel");wind=Layer("gale");fan=Layer("heater");road=Layer("tyres");
            fx=gameObject.AddComponent<AudioSource>();boots=gameObject.AddComponent<AudioSource>();
            brake=Sample("airbrake");step=Sample("boots");brush=Sample("wipe");click=Sample("relay");
        }
        void Mix(float dt)
        {
            bool running=panel=="" && s.driving;
            float velocity=speed/21;
            motor.volume=Mathf.MoveTowards(motor.volume,running?.39f+velocity*.09f:panel=="menu"?.11f:0,dt);
            motor.pitch=Mathf.MoveTowards(motor.pitch,(s.Small?1.12f:.86f)+Mathf.Repeat(speed,6)*.077f,dt*1.7f);
            wind.volume=(indoor?.042f:running?.14f:.34f)*(1+.12f*Mathf.Sin(Time.time*.88f));
            road.volume=running?velocity*(Route.Ice(s.z)?.38f:.25f):0;
            fan.volume=Mathf.MoveTowards(fan.volume,running && (s.loopIndex==1 || s.z<310)?.17f:0,dt*.42f);
            if(panel!="")return;
            if(Key(KeyCode.E)||Key(KeyCode.F)||Key(KeyCode.L))fx.PlayOneShot(click,.25f);
            if(running && s.parked && !previousBrake)fx.PlayOneShot(brake,.58f);
            previousBrake=s.parked;
            if(running && s.wipers && Time.time>wipe){fx.PlayOneShot(brush,.28f);wipe=Time.time+1.6f;}
            if(!running && bob-stride>3.14f){
                stride=bob;boots.pitch=Random.Range(.91f,1.08f);boots.PlayOneShot(step,indoor?.48f:.34f);
            }
        }
    }
}
