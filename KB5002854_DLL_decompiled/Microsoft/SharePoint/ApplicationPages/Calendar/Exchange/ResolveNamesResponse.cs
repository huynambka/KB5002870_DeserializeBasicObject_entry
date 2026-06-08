using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class ResolveNamesResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "ResolveNamesResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public ResolveNamesResponseType ResolveNamesResponse1;

	public ResolveNamesResponse()
	{
	}

	public ResolveNamesResponse(ServerVersionInfo ServerVersionInfo, ResolveNamesResponseType ResolveNamesResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.ResolveNamesResponse1 = ResolveNamesResponse1;
	}
}
