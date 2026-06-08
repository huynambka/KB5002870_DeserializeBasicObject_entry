using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "CustomerKeyVaultKeyType", IsBeta = true)]
[SubsetCallableType]
public enum SPCustomerKeyVaultKeyType
{
	Primary,
	Secondary
}
