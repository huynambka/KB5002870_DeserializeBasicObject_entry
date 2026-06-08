using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "PolicyTipUserAction")]
[SubsetCallableType]
internal enum SPPolicyTipUserAction
{
	Override,
	ReportFalsePositive
}
