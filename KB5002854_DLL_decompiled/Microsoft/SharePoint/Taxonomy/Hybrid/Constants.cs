using System;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal static class Constants
{
	internal const int CsomRetryWaitTimeInSecond = 5;

	internal const int CsomRetryTimes = 3;

	internal const string TaxonomyReplicationUserAgentType = "TaxonomyReplication";

	internal const string TaxonomyMigrationUserAgentType = "TaxonomyMigration";

	internal const string ContentTypeReplicationUserAgentType = "ContentTypeReplication";

	internal const string ContentTypeMigrationUserAgentType = "ContentTypeMigration";

	internal const string ContentTypeHubRelativeUri = "sites/contentTypeHub";

	internal static readonly TimeSpan ContentTypeFullReplicationInterval = TimeSpan.FromDays(7.0);

	internal static readonly TimeSpan ContentTypeFullReplicationFailureMaxTimeSpan = TimeSpan.FromDays(3.0);

	internal static string UserAgent => "SharePointHybrid{0}/{1} (SharePointVersion = {2}; ProcessStartUTC = {3:yyyy-MM-ddTHH:mm:ssZ})";
}
