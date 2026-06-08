using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class GetDelegateResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "GetDelegateResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public GetDelegateResponseMessageType GetDelegateResponse1;

	public GetDelegateResponse()
	{
	}

	public GetDelegateResponse(ServerVersionInfo ServerVersionInfo, GetDelegateResponseMessageType GetDelegateResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.GetDelegateResponse1 = GetDelegateResponse1;
	}
}
