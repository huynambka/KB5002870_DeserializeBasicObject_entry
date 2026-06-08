using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class MoveFolderResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "MoveFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public MoveFolderResponseType MoveFolderResponse1;

	public MoveFolderResponse()
	{
	}

	public MoveFolderResponse(ServerVersionInfo ServerVersionInfo, MoveFolderResponseType MoveFolderResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.MoveFolderResponse1 = MoveFolderResponse1;
	}
}
