using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{CDC51C4D-1C56-41E9-8E38-D75217A70B85}", ValueObject = true, Name = "CustomerKeyInfo", IsBeta = true)]
[SubsetCallableType]
public class SPCustomerKeyInfo
{
	[ClientCallable]
	public SPCustomerKeyVaultInfo PrimaryKeyVault { get; set; }

	[ClientCallable]
	public SPCustomerKeyVaultInfo SecondaryKeyVault { get; set; }
}
