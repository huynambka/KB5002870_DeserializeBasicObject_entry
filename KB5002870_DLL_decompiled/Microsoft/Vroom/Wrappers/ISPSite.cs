using System;
using System.Collections.Generic;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Vroom.Wrappers;

internal interface ISPSite
{
	Guid GroupId { get; }

	string HostName { get; }

	Guid Id { get; }

	string Name { get; }

	ISPUser Owner { get; }

	ISPResourcePath Path { get; }

	SPQuota Quota { get; }

	ISPWeb RootWeb { get; }

	ISPSiteSubscription SiteSubscription { get; }

	string SiteSubscriptionName { get; }

	[Obsolete("Use Path instead")]
	string Url { get; }

	UsageInfo Usage { get; }

	ISPWebApplication WebApplication { get; }

	IList<SPCopyMigrationInfo> CreateCopyJobs(Uri[] exportObjectUris, Uri destinationUri, SPCopyMigrationOptions options);

	bool DeleteMigrationJob(Guid id);

	SPCopyJobProgress GetCopyJobProgress(SPCopyMigrationInfo copyJobInfo);

	void GetRecycleBinStatistics(out int itemCount, out long size);

	ISPWeb OpenWeb(string name = null);

	ISPWeb OpenWeb(Guid webId, string name = null);

	void SetListForElevationCheck(ISPList list);
}
