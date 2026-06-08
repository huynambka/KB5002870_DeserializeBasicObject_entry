using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AlertFrequency", ServerTypeId = "{659c8ec2-c3ef-4cc3-9226-48c9037dd7d8}")]
[SubsetCallableType]
public enum SPAlertFrequency
{
	Immediate,
	Daily,
	Weekly
}
