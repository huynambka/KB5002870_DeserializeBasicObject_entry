using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class GetAttachmentResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "GetAttachmentResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public GetAttachmentResponseType GetAttachmentResponse1;

	public GetAttachmentResponse()
	{
	}

	public GetAttachmentResponse(ServerVersionInfo ServerVersionInfo, GetAttachmentResponseType GetAttachmentResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.GetAttachmentResponse1 = GetAttachmentResponse1;
	}
}
