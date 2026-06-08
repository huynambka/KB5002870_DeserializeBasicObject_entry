using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class GetUserOofSettingsRequest1
{
	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public GetUserOofSettingsRequest GetUserOofSettingsRequest;

	public GetUserOofSettingsRequest1()
	{
	}

	public GetUserOofSettingsRequest1(GetUserOofSettingsRequest GetUserOofSettingsRequest)
	{
		this.GetUserOofSettingsRequest = GetUserOofSettingsRequest;
	}
}
