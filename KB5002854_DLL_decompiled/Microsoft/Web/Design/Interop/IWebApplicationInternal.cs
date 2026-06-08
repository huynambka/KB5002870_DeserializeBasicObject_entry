using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("E04D6685-DB4E-4A22-B43E-54D860A92209")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWebApplicationInternal
{
	void AddFolderToProject([In][MarshalAs(UnmanagedType.BStr)] string parentFolderUrl, [In][MarshalAs(UnmanagedType.BStr)] string newFolderName);

	void AddPageToProject([In][MarshalAs(UnmanagedType.BStr)] string fileName, [In][MarshalAs(UnmanagedType.BStr)] string url, [In][MarshalAs(UnmanagedType.Bool)] bool forceOverwrite);

	void EditWebPage([In][MarshalAs(UnmanagedType.BStr)] string url);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetFoldersList([In][MarshalAs(UnmanagedType.BStr)] string parentFolderUrl);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetPagesList([In][MarshalAs(UnmanagedType.BStr)] string parentFolderUrl);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool IsProjectItem([In][MarshalAs(UnmanagedType.BStr)] string appRelativeUrl, [MarshalAs(UnmanagedType.Bool)] out bool isFolder);
}
