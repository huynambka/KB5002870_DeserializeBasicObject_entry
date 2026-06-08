using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SPSecurityModeTimerJob : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	public string Name => "SPPermissionMode";

	public string DisplayName => PSResourceManager.PSI.GetString("SPPERMISSIONMODE_TIMERJOB_TITLE");

	public string Description => PSResourceManager.PSI.GetString("SPPERMISSIONMODE_TIMERJOB_DESCRIPTION");

	public bool IsReadOnlySafe => false;

	public SPSchedule Schedule => SPSchedule.FromString("every 1 minutes between 0 and 59");

	public void Execute(IPlatformContext context)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		Security security = new Security(context);
		if (security.SecurityMode != Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
		{
			ULS.SendTraceTag(5810392u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "SPSite {0} is not in SP Permission mode; skipping.", context.Site.ID);
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Sync of SPSite {0}", new object[1] { context.Site.ID }));
		try
		{
			security.ExecutePermissionsSyncTimerJob();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
