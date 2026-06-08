using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class SubscribeResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "SubscribeResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public SubscribeResponseType SubscribeResponse1;

	public SubscribeResponse()
	{
	}

	public SubscribeResponse(ServerVersionInfo ServerVersionInfo, SubscribeResponseType SubscribeResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.SubscribeResponse1 = SubscribeResponse1;
	}
}
