using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class CreateManagedFolderResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "CreateManagedFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public CreateManagedFolderResponseType CreateManagedFolderResponse1;

	public CreateManagedFolderResponse()
	{
	}

	public CreateManagedFolderResponse(ServerVersionInfo ServerVersionInfo, CreateManagedFolderResponseType CreateManagedFolderResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.CreateManagedFolderResponse1 = CreateManagedFolderResponse1;
	}
}
