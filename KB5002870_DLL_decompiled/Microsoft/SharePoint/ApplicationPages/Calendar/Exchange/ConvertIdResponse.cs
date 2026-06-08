using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class ConvertIdResponse
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Name = "ConvertIdResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public ConvertIdResponseType ConvertIdResponse1;

	public ConvertIdResponse()
	{
	}

	public ConvertIdResponse(ServerVersionInfo ServerVersionInfo, ConvertIdResponseType ConvertIdResponse1)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.ConvertIdResponse1 = ConvertIdResponse1;
	}
}
