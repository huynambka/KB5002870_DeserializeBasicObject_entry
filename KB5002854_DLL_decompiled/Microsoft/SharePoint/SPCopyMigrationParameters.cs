using System;
using Microsoft.SharePoint.Deployment;

namespace Microsoft.SharePoint;

[Serializable]
public class SPCopyMigrationParameters : SPMigrationParameters
{
	public Uri[] ExportObjectUris { get; set; }

	public SPIncludeVersions IncludeVersions { get; set; }

	public Uri DestinationUri { get; set; }

	public int SourceSiteUserId { get; set; }

	public int TargetSiteUserId { get; set; }

	public bool IsMoveCleanupRequest { get; set; }

	public SPMigrationNameConflictBehavior NameConflictBehavior { get; set; }
}
