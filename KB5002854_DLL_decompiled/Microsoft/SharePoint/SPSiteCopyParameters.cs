using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.SharePoint;

internal sealed class SPSiteCopyParameters
{
	public string NewSiteUrl { get; set; }

	public bool HostHeaderAsSiteName { get; set; }

	public SPContentDatabase TargetDb { get; set; }

	public SPDatabaseSnapshot Snapshot { get; set; }

	public Guid? NewSiteId { get; set; }

	public bool IgnoreSnapshot { get; set; }

	public bool CopyingFromSiteMaster { get; set; }

	public string DenyPermMaskGroupId { get; set; }

	public bool BatchTableCopy { get; set; }

	public HashSet<string> TablesToExcludeForCopy { get; set; }

	public bool DisableDelayActivateCTypesFeature { get; set; }

	internal bool PreserveValidationKey { get; set; }
}
