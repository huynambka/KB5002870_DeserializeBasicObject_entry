using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(IsBeta = true, Name = "ListExperience")]
[SubsetCallableType]
public enum SPListExperience
{
	Auto,
	NewExperience,
	ClassicExperience
}
