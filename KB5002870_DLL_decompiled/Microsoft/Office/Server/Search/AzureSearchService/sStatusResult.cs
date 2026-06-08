using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.AzureSearchService;

[Guid("0FF1CE16-1021-0000-0000-000000000000")]
public struct sStatusResult
{
	public uint Status;

	[MarshalAs(UnmanagedType.BStr)]
	public string ErrorMessage;
}
