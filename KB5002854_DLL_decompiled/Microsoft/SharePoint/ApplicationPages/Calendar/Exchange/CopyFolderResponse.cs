using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class CopyFolderResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "CopyFolderResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public CopyFolderResponseType CopyFolderResponse1;

	public CopyFolderResponse()
	{
	}

	public CopyFolderResponse(ServerVersionInfo ServerVersionInfo, CopyFolderResponseType CopyFolderResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.CopyFolderResponse1 = CopyFolderResponse1;
	}
}
