using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class SyncFolderHierarchyResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "SyncFolderHierarchyResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public SyncFolderHierarchyResponseType SyncFolderHierarchyResponse1;

	public SyncFolderHierarchyResponse()
	{
	}

	public SyncFolderHierarchyResponse(ServerVersionInfo ServerVersionInfo, SyncFolderHierarchyResponseType SyncFolderHierarchyResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.SyncFolderHierarchyResponse1 = SyncFolderHierarchyResponse1;
	}
}
