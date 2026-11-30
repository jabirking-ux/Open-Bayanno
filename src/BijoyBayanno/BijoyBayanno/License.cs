using System;
using Microsoft.Win32;

namespace BijoyBayanno;

/// <summary>
/// Persistent activation. Any code activates, but once it is stored the
/// activation form is skipped on later starts until Remove() is called.
/// </summary>
internal static class License
{
    private const string OptionsKey = @"HKEY_CURRENT_USER\SOFTWARE\BijoyBayanno\Options";

    public static bool IsActivated()
    {
        try
        {
            object value = Registry.GetValue(OptionsKey, "Password", null);
            return value != null && value.ToString().Length > 0;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static string Code()
    {
        try
        {
            object value = Registry.GetValue(OptionsKey, "Password", null);
            return value == null ? "" : value.ToString();
        }
        catch (Exception)
        {
            return "";
        }
    }

    public static string MachineName()
    {
        try
        {
            object value = Registry.GetValue(OptionsKey, "MachineName", null);
            return value == null ? "" : value.ToString();
        }
        catch (Exception)
        {
            return "";
        }
    }

    public static void Activate(string code, string machineName)
    {
        Registry.SetValue(OptionsKey, "Password", code ?? "", RegistryValueKind.String);
        Registry.SetValue(OptionsKey, "MachineName", machineName ?? "", RegistryValueKind.String);
        myFunctions.Password = code ?? "";
    }

    public static void Remove()
    {
        try
        {
            Registry.SetValue(OptionsKey, "Password", "", RegistryValueKind.String);
            Registry.SetValue(OptionsKey, "MachineName", "", RegistryValueKind.String);
        }
        catch (Exception)
        {
            // Best effort; the activation form will simply show again.
        }
        myFunctions.Password = "";
    }
}
