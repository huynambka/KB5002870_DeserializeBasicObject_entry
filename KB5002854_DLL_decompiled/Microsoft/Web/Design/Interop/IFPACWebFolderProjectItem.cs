using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("06B25E72-CD39-4013-8039-19DACF2F223D")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IFPACWebFolderProjectItem
{
	[return: MarshalAs(UnmanagedType.Interface)]
	IFPACWebProjectItemEnum Children();

	[return: MarshalAs(UnmanagedType.Interface)]
	IFPACWebProjectItem AddDocument([In][MarshalAs(UnmanagedType.LPWStr)] string pszName, [In][MarshalAs(UnmanagedType.LPArray)] byte[] pbContent, [In][MarshalAs(UnmanagedType.U4)] int lContent);

	[return: MarshalAs(UnmanagedType.Interface)]
	IFPACWebFolderProjectItem AddFolder([In][MarshalAs(UnmanagedType.LPWStr)] string pszName);
}
