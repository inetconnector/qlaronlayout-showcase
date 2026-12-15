using System;
using System.IO;
using System.Runtime.InteropServices;

// CleanLayout v1.0.0 — .NET 8 P/Invoke Integration Example
// Download native library from: https://renderlabels.com/cleanlayout/cleanlayout-sdk-1.0.0.zip
class Program
{
    [DllImport("cleanlayout_ffi", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr cl_layout_svg([MarshalAs(UnmanagedType.LPUTF8Str)] string input);

    static void Main()
    {
        string samplePath = Path.Combine("samples", "inputs", "multiport_workflow.json");
        Console.WriteLine("CleanLayout v1.0.0 (.NET 8 Demo)");
        Console.WriteLine($"Synthetic fixture: {samplePath} (exists={File.Exists(samplePath)})");
        Console.WriteLine("Docs: https://renderlabels.com/cleanlayout/manual.html");
    }
}
