using System.Reflection;
using System.Runtime.InteropServices;

namespace Recon.Native;

internal static class NativeLibraryResolver
{
    private static int _isInitialized;

    public static void EnsureRegistered()
    {
        if (Interlocked.Exchange(ref _isInitialized, 1) == 1)
        {
            return;
        }

        NativeLibrary.SetDllImportResolver(typeof(NativeMethods).Assembly, Resolve);
    }

    public static EngineStatus TryLocateLibrary()
    {
        EnsureRegistered();

        foreach (var candidate in EnumerateCandidates())
        {
            if (!File.Exists(candidate))
            {
                continue;
            }

            if (NativeLibrary.TryLoad(candidate, out var handle))
            {
                NativeLibrary.Free(handle);

                return new EngineStatus(
                    true,
                    "Native engine library resolved successfully.",
                    "Smoke-test calls can now validate the exported API surface.",
                    candidate);
            }
        }

        return new EngineStatus(
            false,
            "Native engine DLL not found yet.",
            "Run scripts/build-native.ps1 after CMake is installed to produce recon_engine.dll.",
            null);
    }

    private static IntPtr Resolve(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
    {
        if (!string.Equals(libraryName, NativeMethods.LibraryName, StringComparison.Ordinal))
        {
            return IntPtr.Zero;
        }

        foreach (var candidate in EnumerateCandidates())
        {
            if (!File.Exists(candidate))
            {
                continue;
            }

            if (NativeLibrary.TryLoad(candidate, out var handle))
            {
                return handle;
            }
        }

        return IntPtr.Zero;
    }

    private static IEnumerable<string> EnumerateCandidates()
    {
        var baseDirectory = AppContext.BaseDirectory;
        var repoRoot = FindRepositoryRoot(baseDirectory);

        yield return Path.Combine(baseDirectory, "recon_engine.dll");
        yield return Path.Combine(baseDirectory, "native", "recon_engine.dll");

        if (repoRoot is null)
        {
            yield break;
        }

        yield return Path.Combine(repoRoot, "artifacts", "native", "build", "src", "native", "recon_engine", "Debug", "recon_engine.dll");
        yield return Path.Combine(repoRoot, "artifacts", "native", "build", "src", "native", "recon_engine", "Release", "recon_engine.dll");
        yield return Path.Combine(repoRoot, "artifacts", "native", "Debug", "recon_engine.dll");
        yield return Path.Combine(repoRoot, "artifacts", "native", "Release", "recon_engine.dll");
    }

    private static string? FindRepositoryRoot(string startDirectory)
    {
        var directory = new DirectoryInfo(startDirectory);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Recon.sln")) ||
                Directory.Exists(Path.Combine(directory.FullName, ".git")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        return null;
    }
}
