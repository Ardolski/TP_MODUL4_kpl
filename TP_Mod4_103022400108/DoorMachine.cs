using System;

namespace TP_Mod4_103022400108
{
    public class DoorMachine
    {
        public enum State { Terkunci, Terbuka }
        private State currentState;

        public DoorMachine()
        {
            
            currentState = State.Terkunci;
            Console.WriteLine("Pintu terkunci");
        }

        public void PerubahanState(string trigger)
        {
            if (currentState == State.Terkunci && trigger == "BukaPintu")
            {
                currentState = State.Terbuka;
                Console.WriteLine("Pintu tidak terkunci");
            }
            else if (currentState == State.Terbuka && trigger == "KunciPintu")
            {
                currentState = State.Terkunci;
                Console.WriteLine("Pintu terkunci");
            }
        }
    }
}