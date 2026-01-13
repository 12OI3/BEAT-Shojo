using UnityEngine;
using System.Collections.Generic;

public static class VoiceMeeterDeviceManager
{
    public static List<string> GetVoiceMeeterDevices()
    {
        List<string> voiceMeeterDevices = new List<string>();
        string[] allDevices = Microphone.devices;

        foreach (string device in allDevices)
        {
            if (device.ToLower().Contains("voicemeeter") ||
                device.Contains("VB-Audio") ||
                device.Contains("Stereo Input"))
            {
                voiceMeeterDevices.Add(device);
            }
        }

        return voiceMeeterDevices;
    }

    //public static void PrintAvailableDevices()
    //{
    //    Debug.Log("=== Available Audio Input Devices ===");
    //    string[] devices = Microphone.devices;

    //    for (int i = 0; i < devices.Length; i++)
    //    {
    //        bool isVoiceMeeter = devices[i].ToLower().Contains("voicemeeter") ||
    //                           devices[i].Contains("VB-Audio") ||
    //                           devices[i].Contains("Stereo Input");

    //        string marker = isVoiceMeeter ? " [VOICEMEETER]" : "";
    //        Debug.Log($"{i}: {devices[i]}{marker}");
    //    }
    //}

    public static string FindDeviceByName(string partialName)
    {
        string[] devices = Microphone.devices;
        foreach (string device in devices)
        {
            if (device.ToLower().Contains(partialName.ToLower()))
            {
                return device;
            }
        }
        return null;
    }
}