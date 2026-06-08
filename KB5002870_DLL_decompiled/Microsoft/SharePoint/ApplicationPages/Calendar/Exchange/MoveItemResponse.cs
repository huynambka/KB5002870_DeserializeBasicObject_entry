using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class MoveItemResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "MoveItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public MoveItemResponseType MoveItemResponse1;

	public MoveItemResponse()
	{
	}

	public MoveItemResponse(ServerVersionInfo ServerVersionInfo, MoveItemResponseType MoveItemResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.MoveItemResponse1 = MoveItemResponse1;
	}
}
