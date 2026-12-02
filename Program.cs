using NAudio.Midi;
using Nefarius.ViGEm.Client;

class Program
{
    static void Main()
    {   
        using var vigem = new ViGEmClient();
        var controller = vigem.CreateXbox360Controller();
        controller.Connect();
        Console.WriteLine("Virtual Controller CONNECTED");

        // Unhandled exception. NAudio.MmException: MemoryAllocationError calling midiInOpen
        // This error sometimes occurs when the MIDI input device is not available,
        // probably because of an previous instance of the application that did not close properly.
        // To fix this, you can try disconnecting and connecting your MIDI device.
        // I'm not sure if something like this fix bellow works so it's commented out for now. 
        //
        //bool midiInOpen = midiIn != null;
        //
        //if (midiInOpen)
        //{
        //    midiIn.Stop();
        //    midiIn?.Dispose();
        //    midiIn = null;
        //    return;
        //}

        while (MidiIn.NumberOfDevices == 0)
        {
            Console.WriteLine("MIDI device not found");
            Console.ReadLine();
        }

        Console.WriteLine("MIDI device found");

        var mapper = new HitboxMapper(controller);
        var midi = new MidiListener(mapper);
        
        midi.Start();

        while (true)
        {
            if (MidiIn.NumberOfDevices == 0)
            {
                Console.WriteLine("MIDI DISCONNECTED");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine(";˚~ MIDI Hitbox ON ~˚;");
                Console.WriteLine(" ");
                Console.ReadLine();
            }
        }
    }
}