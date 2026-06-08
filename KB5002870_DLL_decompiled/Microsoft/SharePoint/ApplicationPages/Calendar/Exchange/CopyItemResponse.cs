using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class CopyItemResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "CopyItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public CopyItemResponseType CopyItemResponse1;

	public CopyItemResponse()
	{
	}

	public CopyItemResponse(ServerVersionInfo ServerVersionInfo, CopyItemResponseType CopyItemResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.CopyItemResponse1 = CopyItemResponse1;
	}
}
