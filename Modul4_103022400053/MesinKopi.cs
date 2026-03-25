using System;
using System.Collections.Generic;
using System.Text;

namespace Modul4_103022400053
{
    internal class MesinKopi
    {
        public enum State { STANDBY, OFF, BREWING, MAINTENANCE }
        public enum  Action { POWER_ON, POWER_OFF, START_BREW, FINISH_BREW, START_MAINTENANCE, FINISH_MAINTENANCE }
        public State currentState = State.OFF;
        public void changeState(Action action)
        {
            switch (action)
            {
                case Action.POWER_ON:
                    if(currentState == State.OFF)
                    {
                        currentState = State.STANDBY;
                        Console.WriteLine("Mesin Off berubah menjadi Standby");
                    } else
                    {
                        Console.WriteLine("Perubahan state tidak valid");
                    }
                    break;

                case Action.START_BREW:
                    if(currentState == State.STANDBY)
                    {
                        currentState = State.BREWING;
                        Console.WriteLine("Mesin Standby berubah menjadi Brewing");
                    } else
                    {
                        Console.WriteLine("Perubahan state tidak valid");
                    }
                    break;

                case Action.FINISH_BREW:
                    if(currentState == State.BREWING)
                    {
                        currentState = State.STANDBY;
                        Console.WriteLine("Mesin Brewing berubah menjadi Standby");
                    } else
                    {
                        Console.WriteLine("Perubahan state tidak valid");
                    }
                    break;

                case Action.START_MAINTENANCE:
                    if(currentState == State.STANDBY)
                    {
                        currentState = State.MAINTENANCE;
                        Console.WriteLine("Mesin Standby berubah menjadi Maintenance");
                    } else
                    {
                        Console.WriteLine("Perubahan state tidak valid");
                    }
                    break;

                case Action.FINISH_MAINTENANCE:
                    if(currentState == State.MAINTENANCE)
                    {
                        currentState = State.STANDBY;
                        Console.WriteLine("Mesin Maintenance berubah menjadi Standby");
                    } else
                    {
                        Console.WriteLine("Perubahan state tidak valid");
                    }
                    break;

                case Action.POWER_OFF:
                    if(currentState == State.STANDBY)
                    {
                        currentState = State.OFF;
                        Console.WriteLine("Mesin Standby berubah menjadi Off");
                    } else
                    {
                        Console.WriteLine("Perubahan state tidak valid");
                    }
                    break;

                default:
                    Console.WriteLine("Perubahan state tidak valid");
                    break;
            }
        }
    }
}
