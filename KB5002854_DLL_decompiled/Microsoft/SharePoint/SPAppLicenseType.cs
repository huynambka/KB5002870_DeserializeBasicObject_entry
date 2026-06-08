using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AppLicenseType", ServerTypeId = "{A6459162-864D-42CB-942B-C832EC683C0D}", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.All)]
internal enum SPAppLicenseType
{
	[ClientCallable(Name = "PerpetualMultiUser")]
	FullMultiUser,
	[ClientCallable(Name = "PerpetualAllUsers")]
	FullAllUsers,
	TrialMultiUser,
	TrialAllUsers
}
