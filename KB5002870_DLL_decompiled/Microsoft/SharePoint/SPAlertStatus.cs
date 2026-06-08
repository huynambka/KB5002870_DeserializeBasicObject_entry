using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AlertStatus", ServerTypeId = "{fa775b69-4580-40cf-b674-6cc3a82fd88b}")]
[SubsetCallableType]
public enum SPAlertStatus
{
	On,
	Off,
	Error
}
