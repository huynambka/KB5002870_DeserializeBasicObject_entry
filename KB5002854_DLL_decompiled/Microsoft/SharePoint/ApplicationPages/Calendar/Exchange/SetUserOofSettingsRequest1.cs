using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class SetUserOofSettingsRequest1
{
	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public SetUserOofSettingsRequest SetUserOofSettingsRequest;

	public SetUserOofSettingsRequest1()
	{
	}

	public SetUserOofSettingsRequest1(SetUserOofSettingsRequest SetUserOofSettingsRequest)
	{
		this.SetUserOofSettingsRequest = SetUserOofSettingsRequest;
	}
}
