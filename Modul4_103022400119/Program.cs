using System;
using System.Collections.Generic;

public class KodePaket
{
    public string getKodePaket(string namaPaket)
    {
        Dictionary<string, string> tabelKodePaket = new Dictionary<string, string>()
        {
            { "Basic", "P201" },
            { "Standard", "P202" },
            { "Premium", "P203" },
            { "Unlimited", "P204" },
            { "Gaming", "P205" },
            { "Streaming", "P206" },
            { "Family", "P207" },
            { "Business", "P208" },
            { "Student", "P209" },
            { "Traveler", "P210" },
        };
        return tabelKodePaket[namaPaket];
    }

    public static void Main(string[] args)
    {
        KodePaket kodePaket = new KodePaket();
        Console.WriteLine("Masukkan nama paket: ");
        string namaPaket = Console.ReadLine();

        string kode = kodePaket.getKodePaket(namaPaket);
        Console.WriteLine($"Kode paket untuk {namaPaket} adalah: {kode}");
    }
}

public class MesinKopi
{
    public enum MachineState { On, Off, Brewing, Standby, Maintenance, exit };

    public static void Main(string[] args)
    {
        MachineState state = MachineState.Off;
        string[] screenName = { "on", "off", "brewing", "standby", "maintenance", "exit" };
        while (state != MachineState.exit)
        {
            Console.WriteLine("mesin kopi " + screenName[(int)state]);
            Console.Write("Enter Command : ");

            string command = Console.ReadLine();
         
            switch (state)
            {
                case MachineState.Off:
                    if (command == "standby")
                        state = MachineState.Standby;
                 break;
                case MachineState.Standby:
                    if (command == "brewing")
                        state = MachineState.Brewing;
                    if (command == "off")
                        state = MachineState.Off;
                    if (command == "maintenace")
                        state = MachineState.Maintenance;
                    break;
                case MachineState.Brewing:
                    if (command == "standby")
                        state = MachineState.Standby;
                    if (command == "maintenance")
                        state = MachineState.Maintenance;
                 break;
                case MachineState.Maintenance:
                    if (command == "standby")
                        state = MachineState.Standby;
                 break;
            }
                if (command == "exit")
                    {
                        state = MachineState.exit;
            }
        }
    }
}

