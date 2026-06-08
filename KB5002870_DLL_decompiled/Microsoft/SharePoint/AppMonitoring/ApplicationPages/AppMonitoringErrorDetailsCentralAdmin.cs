using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.ApplicationPages;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.AppMonitoring.ApplicationPages;

public class AppMonitoringErrorDetailsCentralAdmin : GlobalAdminPageBase
{
	protected AppUsageEventId eventId;

	protected EncodedLiteral errorDetailsTable;

	protected EncodedLiteral installErrorTitle;

	protected EncodedLiteral runtimeErrorTitle;

	protected EncodedLiteral upgradeErrorTitle;

	protected bool IsAppDetailsPage => !string.IsNullOrEmpty(((Page)this).Request.QueryString["AppProductId"]);

	protected override void OnLoad(EventArgs e)
	{
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		((GlobalAdminPageBase)this).OnLoad(e);
		try
		{
			string threadCulture = ((Page)this).Request.QueryString["lcid"];
			AppMonPagesUtil.SetThreadCulture(threadCulture);
			DateTime utcNow = DateTime.UtcNow;
			DateTime toTime = utcNow;
			DateTime usageStartTime = AppMonPagesUtil.GetUsageStartTime(utcNow);
			int entryType = AppMonPagesUtil.ProcessQueryStringIntegerParameter(((Page)this).Request, "entryCode");
			eventId = AppMonPagesUtil.GetAppUsageEventId(entryType);
			string empty = string.Empty;
			if (IsAppDetailsPage)
			{
				Guid appProductId = AppMonPagesUtil.ProcessQueryStringGuidParameter(((Page)this).Request, "AppProductId");
				ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonitoringErrorDetailsCentralAdmin:OnLoad get error details table for product id");
				empty = AppMonPagesUtil.GetAppErrorTable(Guid.Empty, appProductId, toTime, usageStartTime, eventId, 100u, (PersonaType)1);
				((Literal)(object)installErrorTitle).Text = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_failedinstalls");
				((Literal)(object)upgradeErrorTitle).Text = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_failedupgrades");
			}
			else
			{
				Guid appInstanceId = AppMonPagesUtil.ProcessQueryStringGuidParameter(((Page)this).Request, "AppInstanceId");
				Guid siteId = AppMonPagesUtil.ProcessQueryStringGuidParameter(((Page)this).Request, "SiteId");
				Guid webId = AppMonPagesUtil.ProcessQueryStringGuidParameter(((Page)this).Request, "WebId");
				ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonitoringErrorDetailsCentralAdmin:OnLoad get error details table for instance");
				empty = AppMonPagesUtil.GetAppInstanceErrorTable(appInstanceId, toTime, usageStartTime, eventId, 100u, siteId, webId, (PersonaType)1);
				((Literal)(object)installErrorTitle).Text = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_appinstallerrors");
				((Literal)(object)upgradeErrorTitle).Text = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_appupgradeerrors");
			}
			((Literal)(object)errorDetailsTable).Text = empty;
			((Literal)(object)runtimeErrorTitle).Text = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_appruntimeerrors");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringErrorDetailsCentralAdmin:OnLoad Error occured while retrieving error table");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppMonDetailsErrorDetailsExp", new object[0]), ex);
		}
	}
}
