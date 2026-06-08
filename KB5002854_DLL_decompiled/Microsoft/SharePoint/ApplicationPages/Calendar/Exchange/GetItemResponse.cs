using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class GetItemResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "GetItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public GetItemResponseType GetItemResponse1;

	public GetItemResponse()
	{
	}

	public GetItemResponse(ServerVersionInfo ServerVersionInfo, GetItemResponseType GetItemResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.GetItemResponse1 = GetItemResponse1;
	}
}
