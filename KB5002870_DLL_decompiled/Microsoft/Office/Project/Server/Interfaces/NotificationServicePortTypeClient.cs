using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.Office.Project.Server.Interfaces;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
public class NotificationServicePortTypeClient : ClientBase<NotificationServicePortType>, NotificationServicePortType
{
	public NotificationServicePortTypeClient()
	{
	}

	public NotificationServicePortTypeClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public NotificationServicePortTypeClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public NotificationServicePortTypeClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public NotificationServicePortTypeClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	SendNotificationResponse NotificationServicePortType.SendNotification(SendNotificationRequest request)
	{
		return base.Channel.SendNotification(request);
	}

	public SendNotificationResultType SendNotification(SendNotificationResponseType SendNotification1)
	{
		SendNotificationRequest sendNotificationRequest = new SendNotificationRequest();
		sendNotificationRequest.SendNotification = SendNotification1;
		SendNotificationResponse sendNotificationResponse = ((NotificationServicePortType)this).SendNotification(sendNotificationRequest);
		return sendNotificationResponse.SendNotificationResult;
	}
}
