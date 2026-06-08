using System;

namespace Microsoft.SharePoint.AppManagement;

[Flags]
internal enum SPAppPrincipalInfoSource
{
	None = 0,
	AppManagementDatabase = 1,
	ContentDatabase = 2,
	AzureConrolService = 4
}
