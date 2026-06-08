using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class FindItemResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "FindItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public FindItemResponseType FindItemResponse1;

	public FindItemResponse()
	{
	}

	public FindItemResponse(ServerVersionInfo ServerVersionInfo, FindItemResponseType FindItemResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.FindItemResponse1 = FindItemResponse1;
	}
}
