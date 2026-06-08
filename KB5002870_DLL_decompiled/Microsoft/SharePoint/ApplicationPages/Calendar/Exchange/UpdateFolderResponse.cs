using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class UpdateFolderResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "UpdateFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public UpdateFolderResponseType UpdateFolderResponse1;

	public UpdateFolderResponse()
	{
	}

	public UpdateFolderResponse(ServerVersionInfo ServerVersionInfo, UpdateFolderResponseType UpdateFolderResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.UpdateFolderResponse1 = UpdateFolderResponse1;
	}
}
