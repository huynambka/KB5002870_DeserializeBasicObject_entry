using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableType]
public enum SPOfficialFileSubmissionMode
{
	Manual,
	ExpirationPolicy,
	Workflow,
	None
}
