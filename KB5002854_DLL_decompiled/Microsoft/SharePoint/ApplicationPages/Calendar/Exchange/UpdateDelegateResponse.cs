using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class UpdateDelegateResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "UpdateDelegateResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public UpdateDelegateResponseMessageType UpdateDelegateResponse1;

	public UpdateDelegateResponse()
	{
	}

	public UpdateDelegateResponse(ServerVersionInfo ServerVersionInfo, UpdateDelegateResponseMessageType UpdateDelegateResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.UpdateDelegateResponse1 = UpdateDelegateResponse1;
	}
}
