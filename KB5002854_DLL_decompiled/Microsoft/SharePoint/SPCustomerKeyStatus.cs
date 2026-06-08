using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "CustomerKeyStatus", IsBeta = true)]
[SubsetCallableType]
public enum SPCustomerKeyStatus
{
	Unregistered,
	Registering,
	Registered,
	Rolling,
	Recovering
}
