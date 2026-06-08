using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Portal;

public class SharePointHomeUpdateCacheListPermissionsJobDefinition : SPFilteredSitesJobDefinition
{
	private const string DefaultName = "SharePointHomeUpdateCacheListPermissions";

	private static readonly Guid SpsMySitePersonalSiteFeatureId = Guid.Parse("F661430E-C155-438e-A7C6-C68648F1B119");

	protected override Guid FeatureId => SpsMySitePersonalSiteFeatureId;

	public override string DisplayName => "SharePointHomeUpdateCacheListPermissions";

	public SharePointHomeUpdateCacheListPermissionsJobDefinition()
	{
	}

	public SharePointHomeUpdateCacheListPermissionsJobDefinition(SPWebApplication webApplication)
		: base("SharePointHomeUpdateCacheListPermissions", webApplication)
	{
	}

	public override void ProcessSite(SPSite site, SPJobState jobState)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (SPKillSwitch.IsActivated(new Guid("16519A62-4967-4892-894E-A8C4282CB89D"), "8/12/2016", "WEX_SharePointHome_UpdateCacheListPermissions"))
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomeUpdateCacheListPermissionsMonitor", TaggingUtilities.ReserveTag(19785297u), TaggingUtilities.ReserveTag(19785298u), TaggingUtilities.ReserveTag(19785299u), (SPLogType)0);
		try
		{
			if (SharePointHomeCacheFeatureReceiver.UpdateCacheListPermissions(site))
			{
				sPReliabilityMonitor.Success();
				return;
			}
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19785300u), string.Format(CultureInfo.InvariantCulture, "Cache list permissions not updated for site {0}", new object[1] { site.ID }));
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(string.Format(CultureInfo.InvariantCulture, "SharePointHomeUpdateCacheListPermissions exception on site {0}: {1}", new object[2]
			{
				site.ID,
				ex.ToString()
			}));
		}
	}
}
