using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AlertDeliveryChannel", ServerTypeId = "{99ec7b5f-69cb-4637-8609-fa700f516505}")]
[SubsetCallableType]
public enum SPAlertDeliveryChannels
{
	Email = 1,
	Sms
}
