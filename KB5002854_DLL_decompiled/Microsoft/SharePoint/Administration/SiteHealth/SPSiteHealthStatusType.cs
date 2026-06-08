using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[ClientCallableType(Name = "SiteHealthStatusType", ServerTypeId = "9a7aa548-96ab-4616-9f62-929d8007dac6")]
[SubsetCallableType]
public enum SPSiteHealthStatusType
{
	Passed,
	FailedWarning,
	FailedError
}
