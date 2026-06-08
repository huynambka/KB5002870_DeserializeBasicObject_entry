using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "{35C9549F-499F-4E88-8C1F-B46F33B93672}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
public enum SiteStatus
{
	NotFound,
	Provisioning,
	Ready,
	Error
}
