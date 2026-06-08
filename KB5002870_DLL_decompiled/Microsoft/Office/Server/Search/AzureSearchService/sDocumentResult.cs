using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.AzureSearchService;

[Guid("0FF1CE16-1020-0000-0000-000000000000")]
public struct sDocumentResult
{
	[MarshalAs(UnmanagedType.BStr)]
	public string OperationID;

	public uint DocErrorID;

	[MarshalAs(UnmanagedType.BStr)]
	public string SCSClientID;
}
