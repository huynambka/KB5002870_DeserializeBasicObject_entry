using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.AzureSearchService;

public struct sAzureRequestInfo
{
	[MarshalAs(UnmanagedType.BStr)]
	public string ErrorDescription;
}
