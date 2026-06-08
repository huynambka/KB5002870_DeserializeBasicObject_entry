using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class DeleteFolderResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "DeleteFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public DeleteFolderResponseType DeleteFolderResponse1;

	public DeleteFolderResponse()
	{
	}

	public DeleteFolderResponse(ServerVersionInfo ServerVersionInfo, DeleteFolderResponseType DeleteFolderResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.DeleteFolderResponse1 = DeleteFolderResponse1;
	}
}
