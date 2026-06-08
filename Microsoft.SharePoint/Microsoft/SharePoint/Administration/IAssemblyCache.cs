using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008B8 RID: 2232
	[Guid("e707dcde-d1cd-11d2-bab9-00c04f8eceae")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface IAssemblyCache
	{
		// Token: 0x06005C47 RID: 23623
		[PreserveSig]
		int UninstallAssembly(uint dwFlags, [MarshalAs(UnmanagedType.LPWStr)] string pszAssemblyName, IntPtr pvReserved, out uint pulDisposition);

		// Token: 0x06005C48 RID: 23624
		[PreserveSig]
		int QueryAssemblyInfo(uint dwFlags, [MarshalAs(UnmanagedType.LPWStr)] string pszAssemblyName, IntPtr pAsmInfo);

		// Token: 0x06005C49 RID: 23625
		[PreserveSig]
		int CreateAssemblyCacheItem(uint dwFlags, IntPtr pvReserved, out IntPtr ppAsmItem, [MarshalAs(UnmanagedType.LPWStr)] string pszAssemblyName);

		// Token: 0x06005C4A RID: 23626
		[PreserveSig]
		int CreateAssemblyScavenger(out object ppAsmScavenger);

		// Token: 0x06005C4B RID: 23627
		[PreserveSig]
		int InstallAssembly(uint dwFlags, [MarshalAs(UnmanagedType.LPWStr)] string pszManifestFilePath, IntPtr pvReserved);
	}
}
