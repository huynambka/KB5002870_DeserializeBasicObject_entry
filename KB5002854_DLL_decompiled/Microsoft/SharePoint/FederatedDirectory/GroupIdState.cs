namespace Microsoft.SharePoint.FederatedDirectory;

public enum GroupIdState
{
	SidTokenGroups,
	WantToForwardMigrate,
	ForwardMigrating,
	WaitingForOidRecrawl,
	OidTokenGroups,
	WantToReverseMigrate,
	ReverseMigrating,
	WaitingForSidRecrawl
}
