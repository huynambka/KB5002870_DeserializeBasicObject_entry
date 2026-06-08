using System;
using Microsoft.SharePoint.Deployment;

namespace Microsoft.SharePoint;

[Serializable]
public class SPExportMigrationParameters : SPMigrationParameters
{
	public Uri[] ExportObjectUris { get; set; }

	public bool IncludeAlerts { get; set; }

	public SPIncludeSecurity IncludeSecurity { get; set; }

	public SPIncludeVersions IncludeVersions { get; set; }
}
