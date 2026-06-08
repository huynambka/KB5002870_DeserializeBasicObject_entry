using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class UnsubscribeResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "UnsubscribeResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public UnsubscribeResponseType UnsubscribeResponse1;

	public UnsubscribeResponse()
	{
	}

	public UnsubscribeResponse(ServerVersionInfo ServerVersionInfo, UnsubscribeResponseType UnsubscribeResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.UnsubscribeResponse1 = UnsubscribeResponse1;
	}
}
