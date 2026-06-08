namespace System.Runtime.InteropServices;

public static class SecureLibrary
{
	private static class NativeMethods
	{
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern IntPtr LoadLibraryEx(string dllFilePath, IntPtr file, uint flags);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern IntPtr GetProcAddress(IntPtr module, string procedureName);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern IntPtr GetModuleHandle(string moduleName);
	}

	public static IntPtr Load(string fileName)
	{
		if (string.IsNullOrEmpty(fileName))
		{
			throw new ArgumentException();
		}
		IntPtr intPtr = NativeMethods.LoadLibraryEx(fileName, IntPtr.Zero, 4096u);
		if (intPtr == IntPtr.Zero && Marshal.GetLastWin32Error() == 87 && NativeMethods.GetProcAddress(NativeMethods.GetModuleHandle("kernel32.dll"), "AddDllDirectory") == IntPtr.Zero)
		{
			intPtr = NativeMethods.LoadLibraryEx(fileName, IntPtr.Zero, 0u);
		}
		return intPtr;
	}
}
