using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class GetUserAvailabilityRequest
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public SerializedSecurityContextType SerializedSecurityContext;

	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public AvailabilityProxyRequestType ProxyRequestTypeHeader;

	[MessageBodyMember(Name = "GetUserAvailabilityRequest", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public GetUserAvailabilityRequestType GetUserAvailabilityRequest1;

	public GetUserAvailabilityRequest()
	{
	}

	public GetUserAvailabilityRequest(SerializedSecurityContextType SerializedSecurityContext, AvailabilityProxyRequestType ProxyRequestTypeHeader, GetUserAvailabilityRequestType GetUserAvailabilityRequest1)
	{
		this.SerializedSecurityContext = SerializedSecurityContext;
		this.ProxyRequestTypeHeader = ProxyRequestTypeHeader;
		this.GetUserAvailabilityRequest1 = GetUserAvailabilityRequest1;
	}
}
