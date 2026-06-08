using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class GetFolderResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "GetFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public GetFolderResponseType GetFolderResponse1;

	public GetFolderResponse()
	{
	}

	public GetFolderResponse(ServerVersionInfo ServerVersionInfo, GetFolderResponseType GetFolderResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.GetFolderResponse1 = GetFolderResponse1;
	}
}
