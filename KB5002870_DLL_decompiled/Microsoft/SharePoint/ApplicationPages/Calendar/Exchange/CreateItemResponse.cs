using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class CreateItemResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "CreateItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public CreateItemResponseType CreateItemResponse1;

	public CreateItemResponse()
	{
	}

	public CreateItemResponse(ServerVersionInfo ServerVersionInfo, CreateItemResponseType CreateItemResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.CreateItemResponse1 = CreateItemResponse1;
	}
}
