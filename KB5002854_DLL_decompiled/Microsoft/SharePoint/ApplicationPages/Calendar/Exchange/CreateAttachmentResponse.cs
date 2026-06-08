using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class CreateAttachmentResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "CreateAttachmentResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public CreateAttachmentResponseType CreateAttachmentResponse1;

	public CreateAttachmentResponse()
	{
	}

	public CreateAttachmentResponse(ServerVersionInfo ServerVersionInfo, CreateAttachmentResponseType CreateAttachmentResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.CreateAttachmentResponse1 = CreateAttachmentResponse1;
	}
}
