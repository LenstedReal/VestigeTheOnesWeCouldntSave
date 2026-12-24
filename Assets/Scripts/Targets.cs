namespace Vestige
{
    public readonly struct Spot
    {
        public readonly float x,y,z;
        public Spot(float x,float y,float z){this.x=x;this.y=y;this.z=z;}
        public static Spot For(Step step)
        {
            switch(step){
                case Step.Wardrobe:return new Spot(-1.69f,1.56f,4.41f);
                case Step.LineTwo:return new Spot(-4.4f,1.36f,1.82f);
                case Step.Breaker:return new Spot(-3.96f,1.49f,-1.5f);
                case Step.Register:return new Spot(2.85f,1.01f,3.64f);
                case Step.Transmit:return new Spot(-2.02f,1.24f,3.61f);
                case Step.Runout:return new Spot(-5.44f,1.3f,7.32f);
                case Step.Credit:return new Spot(-4,1.2f,1);
                case Step.Leave:case Step.Escape:return new Spot(-3.35f,1.25f,4.48f);
                case Step.Inspect:return new Spot(-3.24f,1.2f,1.54f);
                case Step.Hitch:return new Spot(-3.25f,1.1f,-2);
                case Step.Shut:case Step.Seal:return new Spot(-4.75f,1.54f,-14.56f);
                case Step.Transfer:return new Spot(-3.5f,1.29f,1);
                case Step.Watch:return new Spot(-.51f,1,1.74f);
                case Step.Tape:return new Spot(.36f,1.14f,1.78f);
                case Step.Phone:case Step.Cups:case Step.Rest:case Step.Receipt:return new Spot(0,1.1f,1.74f);
                default:return new Spot(0,1.27f,1.85f);
            }
        }
    }
}
