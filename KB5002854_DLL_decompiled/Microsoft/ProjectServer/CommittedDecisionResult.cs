using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "CC360094-2063-4A96-ADFC-2CD5E796410D")]
public enum CommittedDecisionResult
{
	NotSpecified,
	ForcedIn,
	ForcedOut,
	CommittedOut,
	CommittedIn
}
