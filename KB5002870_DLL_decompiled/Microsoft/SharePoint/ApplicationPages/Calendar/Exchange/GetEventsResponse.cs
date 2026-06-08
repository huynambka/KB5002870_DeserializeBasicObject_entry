using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class GetEventsResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "GetEventsResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public GetEventsResponseType GetEventsResponse1;

	public GetEventsResponse()
	{
	}

	public GetEventsResponse(ServerVersionInfo ServerVersionInfo, GetEventsResponseType GetEventsResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.GetEventsResponse1 = GetEventsResponse1;
	}
}
