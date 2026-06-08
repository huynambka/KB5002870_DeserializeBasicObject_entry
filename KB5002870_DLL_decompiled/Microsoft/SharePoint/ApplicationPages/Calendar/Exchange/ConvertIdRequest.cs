using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class ConvertIdRequest
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public RequestServerVersion RequestServerVersion;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public ConvertIdType ConvertId;

	public ConvertIdRequest()
	{
	}

	public ConvertIdRequest(RequestServerVersion RequestServerVersion, ConvertIdType ConvertId)
	{
		this.RequestServerVersion = RequestServerVersion;
		this.ConvertId = ConvertId;
	}
}
