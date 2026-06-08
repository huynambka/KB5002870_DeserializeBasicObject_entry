using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class ExpandDLResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "ExpandDLResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public ExpandDLResponseType ExpandDLResponse1;

	public ExpandDLResponse()
	{
	}

	public ExpandDLResponse(ServerVersionInfo ServerVersionInfo, ExpandDLResponseType ExpandDLResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.ExpandDLResponse1 = ExpandDLResponse1;
	}
}
