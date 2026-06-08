namespace Microsoft.SharePoint;

public enum SPResourceKind
{
	SqlReads,
	SqlDuration,
	ClientServiceRequestDuration,
	FrontEndCPU,
	CobaltHostBlobBytesRead,
	CobaltFileNotFoundError,
	FileStreamBytesRead,
	FileStreamBytesWritten,
	AnonymousPageViews,
	NetworkIngressKB,
	NetworkEgressKB,
	SlowSqlConnections,
	DelegationTokenRequests,
	DomainGroupCacheInvalidations,
	DomainGroupCacheMigrationInvalidations,
	AnonymousRequests,
	ExternalSharingInvitationEmails,
	ThrottlingTest,
	Last
}
