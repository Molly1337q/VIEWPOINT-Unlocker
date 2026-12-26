using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GTA;

public class ViewpointUnlocker : Script
{
    private bool _done;

    [DllImport("kernel32.dll")]
    private static extern bool VirtualProtect(IntPtr lpAddress, UIntPtr dwSize, uint flNewProtect, out uint lpflOldProtect);

    [DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
    private static extern IntPtr GetModuleHandle(string lpModuleName);

    [DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
    private static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

    public ViewpointUnlocker()
    {
        Tick += OnTick;
    }

    private static void PatchTrue(IntPtr ptr)
    {
        if (ptr == IntPtr.Zero) return;
        uint old;
        if (VirtualProtect(ptr, (UIntPtr)3, 0x40, out old))
        {
            Marshal.Copy(new byte[] { 0xB0, 0x01, 0xC3 }, 0, ptr, 3);
            VirtualProtect(ptr, (UIntPtr)3, old, out old);
        }
    }

    private void OnTick(object sender, EventArgs e)
    {
        if (_done) return;
        _done = true;

        IntPtr hEsl = GetModuleHandle("EntropicLibrary.asi");
        if (hEsl != IntPtr.Zero)
        {
            PatchTrue(GetProcAddress(hEsl, "ESL_IsLicensed"));
            PatchTrue(new IntPtr(hEsl.ToInt64() + 0x25660));
        }

        var vp = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == "VIEWPOINT");
        if (vp == null) return;

        var m = vp.GetType("A.k").GetMethod("A", BindingFlags.Public | BindingFlags.Static, null, Type.EmptyTypes, null);
        RuntimeHelpers.PrepareMethod(m.MethodHandle);
        PatchTrue(m.MethodHandle.GetFunctionPointer());
    }
}
