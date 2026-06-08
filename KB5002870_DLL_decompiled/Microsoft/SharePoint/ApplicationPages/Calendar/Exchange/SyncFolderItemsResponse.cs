using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class SyncFolderItemsResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "SyncFolderItemsResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public SyncFolderItemsResponseType SyncFolderItemsResponse1;

	public SyncFolderItemsResponse()
	{
	}

	public SyncFolderItemsResponse(ServerVersionInfo ServerVersionInfo, SyncFolderItemsResponseType SyncFolderItemsResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.SyncFolderItemsResponse1 = SyncFolderItemsResponse1;
	}
}
