using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "PolicyTipUserActionResult")]
[SubsetCallableType]
internal enum SPPolicyTipUserActionResult
{
	None,
	FalsePositiveReported,
	Overridden,
	FalsePositiveReportedAndOverridden
}
