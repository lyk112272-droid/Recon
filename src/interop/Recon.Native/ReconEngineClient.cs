namespace Recon.Native;

public sealed class ReconEngineClient
{
    public EngineStatus GetStatus()
    {
        NativeLibraryResolver.EnsureRegistered();
        var probe = NativeLibraryResolver.TryLocateLibrary();

        if (!probe.IsLoaded)
        {
            return probe;
        }

        try
        {
            var result = NativeMethods.recon_get_version(out var version);

            return result == 0
                ? new EngineStatus(
                    true,
                    $"Native engine loaded (v{version.Major}.{version.Minor}.{version.Patch}).",
                    "P/Invoke boundary is active and ready for future reconstruction APIs.",
                    probe.LibraryPath)
                : new EngineStatus(
                    false,
                    $"Native engine responded with error code {result}.",
                    "The DLL was located, but the smoke-test API did not complete successfully.",
                    probe.LibraryPath);
        }
        catch (Exception ex) when (
            ex is DllNotFoundException or
            FileNotFoundException or
            EntryPointNotFoundException or
            BadImageFormatException)
        {
            return new EngineStatus(
                false,
                "Native engine could not be activated from the current app output.",
                ex.Message,
                probe.LibraryPath);
        }
    }
}

public sealed record EngineStatus(
    bool IsLoaded,
    string Summary,
    string Details,
    string? LibraryPath);
