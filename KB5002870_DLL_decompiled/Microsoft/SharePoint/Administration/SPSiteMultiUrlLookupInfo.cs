using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteMultiUrlLookupInfo
{
	[DataMember]
	public Guid SiteId { get; set; }

	[DataMember]
	public SPUrlZone Zone { get; set; }

	[DataMember]
	internal string AppSiteDomainId { get; set; }

	[DataMember]
	internal string SiteUrl { get; set; }

	internal static SPSiteMultiUrlLookupInfo Empty
	{
		get
		{
			SPSiteMultiUrlLookupInfo sPSiteMultiUrlLookupInfo = new SPSiteMultiUrlLookupInfo();
			sPSiteMultiUrlLookupInfo.SiteId = Guid.Empty;
			sPSiteMultiUrlLookupInfo.Zone = SPUrlZone.Default;
			sPSiteMultiUrlLookupInfo.SiteUrl = string.Empty;
			return sPSiteMultiUrlLookupInfo;
		}
	}

	public SPSiteMultiUrlLookupInfo()
	{
		Zone = SPUrlZone.Default;
		AppSiteDomainId = null;
		SiteUrl = null;
	}

	internal bool EqualsTo(object obj)
	{
		if (!(obj is SPSiteMultiUrlLookupInfo sPSiteMultiUrlLookupInfo))
		{
			return false;
		}
		if (SiteId == sPSiteMultiUrlLookupInfo.SiteId && Zone == sPSiteMultiUrlLookupInfo.Zone && string.Compare(AppSiteDomainId, sPSiteMultiUrlLookupInfo.AppSiteDomainId, StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			return 0 == string.Compare(SiteUrl, sPSiteMultiUrlLookupInfo.SiteUrl, StringComparison.InvariantCultureIgnoreCase);
		}
		return false;
	}
}
