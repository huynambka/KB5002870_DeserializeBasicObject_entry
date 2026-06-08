using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class GetUserAvailabilityResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "GetUserAvailabilityResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public GetUserAvailabilityResponseType GetUserAvailabilityResponse1;

	public GetUserAvailabilityResponse()
	{
	}

	public GetUserAvailabilityResponse(ServerVersionInfo ServerVersionInfo, GetUserAvailabilityResponseType GetUserAvailabilityResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.GetUserAvailabilityResponse1 = GetUserAvailabilityResponse1;
	}
}
