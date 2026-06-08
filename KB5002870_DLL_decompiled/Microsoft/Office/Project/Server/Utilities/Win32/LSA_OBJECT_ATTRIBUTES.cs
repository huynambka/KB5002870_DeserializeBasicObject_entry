using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Utilities.Win32;

[StructLayout(LayoutKind.Sequential)]
internal class LSA_OBJECT_ATTRIBUTES
{
	public ulong Length;

	public IntPtr RootDirectory = IntPtr.Zero;

	public IntPtr ObjectName = IntPtr.Zero;

	public ulong Attributes;

	public IntPtr SecurityDescriptor = IntPtr.Zero;

	public IntPtr SecurityQualityOfService = IntPtr.Zero;
}
