using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "{736ADEA2-20B1-4C60-A10A-17A66521018C}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
internal enum PromotedState
{
	NotPromoted = 0,
	PromoteOnPublish = 1,
	Promoted = 2,
	Repost = 4
}
