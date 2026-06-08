using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("5603C273-E92D-4456-A58D-4204A0DF8F6C")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IRemoteProxyAssemblyBuilder
{
	[return: MarshalAs(UnmanagedType.BStr)]
	string Build([In][MarshalAs(UnmanagedType.LPWStr)] string targetPath, [In][MarshalAs(UnmanagedType.LPWStr)] string assemblyMetadata, [In][MarshalAs(UnmanagedType.LPWStr)] string interestingBaseTypes, [In][MarshalAs(UnmanagedType.LPWStr)] string interestingDesignerTypes);

	void Cancel();

	[return: MarshalAs(UnmanagedType.BStr)]
	string BuildWithVersion([In][MarshalAs(UnmanagedType.LPWStr)] string targetPath, [In][MarshalAs(UnmanagedType.LPWStr)] string assemblyMetadata, [In][MarshalAs(UnmanagedType.LPWStr)] string interestingBaseTypes, [In][MarshalAs(UnmanagedType.LPWStr)] string interestingDesignerTypes, [In][MarshalAs(UnmanagedType.LPWStr)] string sourceFile);
}
