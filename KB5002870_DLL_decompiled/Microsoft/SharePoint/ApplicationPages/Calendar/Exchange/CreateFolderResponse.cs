using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class CreateFolderResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "CreateFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public CreateFolderResponseType CreateFolderResponse1;

	public CreateFolderResponse()
	{
	}

	public CreateFolderResponse(ServerVersionInfo ServerVersionInfo, CreateFolderResponseType CreateFolderResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.CreateFolderResponse1 = CreateFolderResponse1;
	}
}
