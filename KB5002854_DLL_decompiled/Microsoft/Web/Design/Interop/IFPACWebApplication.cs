using System;
using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("D57405A0-94E3-49FE-9316-19E018B2F57E")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IFPACWebApplication
{
	[return: MarshalAs(UnmanagedType.Interface)]
	IFPACWebProjectItem RootProjectItem();

	[return: MarshalAs(UnmanagedType.Interface)]
	IFPACWebProjectItem AddDocument([In][MarshalAs(UnmanagedType.Interface)] IFPACWebFolderProjectItem pFolderProjectItem, [In][MarshalAs(UnmanagedType.LPWStr)] string pszName, [In][MarshalAs(UnmanagedType.LPArray)] byte[] pbContent, [In][MarshalAs(UnmanagedType.U4)] int lContent);

	[return: MarshalAs(UnmanagedType.Interface)]
	IFPACWebFolderProjectItem AddFolder([In][MarshalAs(UnmanagedType.Interface)] IFPACWebFolderProjectItem pFolderProjectItem, [In][MarshalAs(UnmanagedType.LPWStr)] string pszName);

	[return: MarshalAs(UnmanagedType.Interface)]
	IFPACWebProjectItem GetProjectItemFromUrl([In][MarshalAs(UnmanagedType.LPWStr)] string pszUrl);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetCacheDirectory();

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetUniqueFileInCacheDirectory();

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetConfigFile([In][MarshalAs(UnmanagedType.LPWStr)] string pszPath, [In][MarshalAs(UnmanagedType.Bool)] bool bIsWrite);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetConfigContent([In][MarshalAs(UnmanagedType.LPWStr)] string pszFile, [In][MarshalAs(UnmanagedType.Bool)] bool bIsWrite);

	[return: MarshalAs(UnmanagedType.I4)]
	int GetWebConfigurationChangeStamp();

	void OnAfterConfigFileWrite([In][MarshalAs(UnmanagedType.LPWStr)] string pszFile, [In][MarshalAs(UnmanagedType.LPWStr)] string pszConfigBuffer);

	void CheckTypeForSafeControls(Type controlType);

	void Dispose();
}
