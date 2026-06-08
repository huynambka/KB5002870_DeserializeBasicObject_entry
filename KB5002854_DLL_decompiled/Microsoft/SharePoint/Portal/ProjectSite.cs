using System;
using System.Collections;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class ProjectSite
{
	internal static readonly Guid TaskListFeatureUid = new Guid("F9CE21F8-F437-4f7e-8BC6-946378C850F0");

	internal static readonly Guid EventListFeatureUid = new Guid("00BFEA71-EC85-4903-972D-EBE475780106");

	internal static readonly Guid DocumentLibraryFeatureUid = new Guid("00BFEA71-E717-4E80-AA17-D0C71B360101");

	internal static DateTime SharePointToday => SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).Date;

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static SPList FindDefaultTaskList(SPWeb web)
	{
		return FindDefaultList(web, TaskListFeatureUid);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static SPList FindDefaultList(SPWeb web, Guid featureUid)
	{
		if (web != null)
		{
			return (from list in ((IEnumerable)web.Lists).OfType<SPList>()
				where list.TemplateFeatureId == featureUid
				orderby list.Created
				select list).FirstOrDefault();
		}
		return null;
	}
}
