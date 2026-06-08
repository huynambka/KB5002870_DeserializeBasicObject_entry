using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.Office.Project.Server.Interfaces;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
public class SendNotificationResponse
{
	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public SendNotificationResultType SendNotificationResult;

	public SendNotificationResponse()
	{
	}

	public SendNotificationResponse(SendNotificationResultType SendNotificationResult)
	{
		this.SendNotificationResult = SendNotificationResult;
	}
}
