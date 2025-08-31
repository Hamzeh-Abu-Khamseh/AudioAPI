using System;
using NAudio.CoreAudioApi;

class Program
{
    static void Main()
    {
        MMDeviceEnumerator devEnum = new MMDeviceEnumerator();

        MMDevice device = devEnum.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);

        float currentVolume = device.AudioEndpointVolume.MasterVolumeLevelScalar;

        Console.WriteLine("\nWelcome to the Volume Control App");
        Console.WriteLine("Choose an option:");
        Console.WriteLine("1: Volume Step Up");
        Console.WriteLine("2: Volume Step Down");
        Console.WriteLine("3: Set Volume (0-100)");

        while (true)
        {
            Console.WriteLine("Enter your choice: ");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    device.AudioEndpointVolume.VolumeStepUp();
                    // or you do this: volumeControl.AdjustVolume(0.1f); to increase by 10%
                    break;
                case "2":
                    device.AudioEndpointVolume.VolumeStepDown();
                    break;
                case "3":
                    Console.WriteLine("Enter volume (0-100): ");
                    float volume = float.Parse(Console.ReadLine()) / 100.0f;
                    device.AudioEndpointVolume.MasterVolumeLevelScalar = volume;
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
        Console.ReadKey();
    }
}