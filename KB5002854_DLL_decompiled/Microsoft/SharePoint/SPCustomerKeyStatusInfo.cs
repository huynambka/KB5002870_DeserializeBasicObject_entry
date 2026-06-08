using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{EE8F1D43-6049-424C-BCED-6145B6415C2B}", ValueObject = true, Name = "CustomerKeyStatusInfo", IsBeta = true)]
[SubsetCallableType]
public class SPCustomerKeyStatusInfo
{
	[ClientCallable]
	public Uri PrimaryKeyVaultUri { get; set; }

	[ClientCallable]
	public Uri SecondaryKeyVaultUri { get; set; }

	[ClientCallable]
	public SPCustomerKeyStatus Status { get; set; }

	[ClientCallable]
	public bool RecoveryEnabled { get; set; }
}
