using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class UpdateItemResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "UpdateItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public UpdateItemResponseType UpdateItemResponse1;

	public UpdateItemResponse()
	{
	}

	public UpdateItemResponse(ServerVersionInfo ServerVersionInfo, UpdateItemResponseType UpdateItemResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.UpdateItemResponse1 = UpdateItemResponse1;
	}
}
