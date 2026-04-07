using System.Runtime.InteropServices;

namespace Recon.Native;

internal static class NativeMethods
{
    internal const string LibraryName = "recon_engine";

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    internal static extern int recon_get_version(out ReconVersion version);
}

[StructLayout(LayoutKind.Sequential)]
internal struct ReconVersion
{
    public int Major;
    public int Minor;
    public int Patch;
}
