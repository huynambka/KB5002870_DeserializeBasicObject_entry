using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Infrastructure;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISiteInfo
{
	string SiteDefaultFullUrl { get; }

	string SiteUrlRelativeToServer { get; }

	string LayoutsUrlRelativeToServer { get; }

	string DocumentLibraryFullUrl { get; }

	string SiteTitle { get; }

	string SiteDescription { get; }

	int WebTemplateID { get; }

	CultureInfo SiteUICulture { get; }

	CultureInfo SiteCulture { get; }

	short CalendarType { get; }

	bool Use24HourTime { get; }

	SharePointTimeZone SharePointTimeZone { get; }

	string Collation { get; }

	string PortalLogoImageUrl { get; }

	string TeamSitesCreationNavigateUrl { get; }

	string PortalRecoveryBackupInformation { get; }

	string PortalRecoveryRestoreInformation { get; }

	DateTime ToSiteTime(DateTime dtInUTC);

	[Obsolete("This method is obsolete.")]
	ISiteInfo GetNewSiteInfoInstance(PortalContext ctx, bool fAllowPortalApplicationRefresh);

	ISiteInfo GetSiteInfoForCurrentHttpContext();

	[Obsolete("This method is obsolete.")]
	ISiteInfo GetSiteInfoForPortalContext(PortalContext ctx);
}
