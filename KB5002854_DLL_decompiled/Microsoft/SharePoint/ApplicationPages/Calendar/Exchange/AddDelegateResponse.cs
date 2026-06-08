using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class AddDelegateResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "AddDelegateResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public AddDelegateResponseMessageType AddDelegateResponse1;

	public AddDelegateResponse()
	{
	}

	public AddDelegateResponse(ServerVersionInfo ServerVersionInfo, AddDelegateResponseMessageType AddDelegateResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.AddDelegateResponse1 = AddDelegateResponse1;
	}
}
