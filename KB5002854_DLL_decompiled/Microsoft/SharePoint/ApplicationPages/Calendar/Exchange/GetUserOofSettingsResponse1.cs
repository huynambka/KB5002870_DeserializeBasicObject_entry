using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class GetUserOofSettingsResponse1
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ServerVersionInfo ServerVersionInfo;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public GetUserOofSettingsResponse GetUserOofSettingsResponse;

	public GetUserOofSettingsResponse1()
	{
	}

	public GetUserOofSettingsResponse1(ServerVersionInfo ServerVersionInfo, GetUserOofSettingsResponse GetUserOofSettingsResponse)
	{
		this.ServerVersionInfo = ServerVersionInfo;
		this.GetUserOofSettingsResponse = GetUserOofSettingsResponse;
	}
}
