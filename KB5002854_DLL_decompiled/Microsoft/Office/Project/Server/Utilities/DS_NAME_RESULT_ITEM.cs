using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Utilities;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct DS_NAME_RESULT_ITEM
{
	public DS_NAME_ERROR Status;

	[MarshalAs(UnmanagedType.LPWStr)]
	public string Domain;

	[MarshalAs(UnmanagedType.LPWStr)]
	public string Name;
}
