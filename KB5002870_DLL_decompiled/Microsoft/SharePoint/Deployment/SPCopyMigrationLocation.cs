using System;

namespace Microsoft.SharePoint.Deployment;

[Serializable]
public class SPCopyMigrationLocation
{
	internal Guid WebID { get; set; }

	internal Guid SiteID { get; set; }

	internal Guid ContentDatabaseID { get; set; }

	internal Guid SubscriptionID { get; set; }

	internal Uri SiteUri { get; set; }

	internal Uri WebUri { get; set; }

	internal Uri DestinationUri { get; set; }
}
