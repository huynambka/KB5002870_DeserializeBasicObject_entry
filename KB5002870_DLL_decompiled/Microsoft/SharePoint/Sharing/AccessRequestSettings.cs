using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "CBA89C6C-1469-4AC8-A582-6E199FBCF925", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class AccessRequestSettings
{
	[ClientCallableProperty(Name = "requiresAccessApproval")]
	public bool RequiresAccessApproval { get; set; }

	[ClientCallableProperty(Name = "hasPendingAccessRequests")]
	public bool HasPendingAccessRequests { get; set; }

	[ClientCallableProperty(Name = "pendingAccessRequestsLink")]
	public string PendingAccessRequestsLink { get; set; }
}
