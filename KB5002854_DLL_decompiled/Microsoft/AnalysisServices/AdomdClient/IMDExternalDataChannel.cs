using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdClient;

[ComImport]
[Guid("91878576-7BF9-4395-A966-60292E3F233E")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IMDExternalDataChannel
{
	void Initialize([In] int in_dwTimeout, [In][MarshalAs(UnmanagedType.BStr)] string in_bstrConfigurationProperties);

	void OpenConnection([In][MarshalAs(UnmanagedType.BStr)] string in_bstrConnectionString, [In][MarshalAs(UnmanagedType.BStr)] string in_bstrAuthInfo, [MarshalAs(UnmanagedType.Interface)] out object out_ppConnection);
}
