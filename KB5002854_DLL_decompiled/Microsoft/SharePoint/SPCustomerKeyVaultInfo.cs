using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{19D15BC5-C167-4D4F-A469-A9D7DE4BDCC1}", ValueObject = true, Name = "CustomerKeyVaultInfo", IsBeta = true)]
[SubsetCallableType]
public class SPCustomerKeyVaultInfo
{
	[ClientCallable]
	public string VaultName { get; set; }

	[ClientCallable]
	public string KeyName { get; set; }

	[ClientCallable]
	public Guid KeyVersion { get; set; }
}
