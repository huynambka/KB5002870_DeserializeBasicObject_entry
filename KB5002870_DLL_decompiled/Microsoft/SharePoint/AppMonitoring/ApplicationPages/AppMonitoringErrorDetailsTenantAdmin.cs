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

public class AppMonitoringErrorDetailsTenantAdmin : TenantAdminPageBase
{
	protected AppUsageEventId eventId;

	protected EncodedLiteral errorDetailsTable;

	protected EncodedLiteral installErrorTitle;

	protected EncodedLiteral runtimeErrorTitle;

	protected EncodedLiteral upgradeErrorTitle;

	protected bool IsAppDetailsPage => !string.IsNullOrEmpty(((Page)this).Request.QueryString["AppProductId"]);

	protected override void OnLoad(EventArgs e)
	{
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		((TenantAdminPageBase)this).OnLoad(e);
		try
		{
			string threadCulture = ((Page)this).Request.QueryString["lcid"];
			AppMonPagesUtil.SetThreadCulture(threadCulture);
			DateTime utcNow = DateTime.UtcNow;
			DateTime toTime = utcNow;
			DateTime usageStartTime = AppMonPagesUtil.GetUsageStartTime(utcNow);
			int entryType = AppMonPagesUtil.ProcessQueryStringIntegerParameter(((Page)this).Request, "entryCode");
			eventId = AppMonPagesUtil.GetAppUsageEventId(entryType);
			string text = string.Empty;
			if (IsAppDetailsPage)
			{
				Guid appProductId = AppMonPagesUtil.ProcessQueryStringGuidParameter(((Page)this).Request, "AppProductId");
				ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonitoringErrorDetailsTenantAdmin:OnLoad get error details table for product id");
				text = AppMonPagesUtil.GetAppErrorTable(SPContext.Current.SiteSubscription.Id.Id, appProductId, toTime, usageStartTime, eventId, 100u, (PersonaType)0);
				((Literal)(object)installErrorTitle).Text = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_failedinstalls");
				((Literal)(object)upgradeErrorTitle).Text = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_failedupgrades");
			}
			else
			{
				Guid appInstanceId = AppMonPagesUtil.ProcessQueryStringGuidParameter(((Page)this).Request, "AppInstanceId");
				Guid guid = AppMonPagesUtil.ProcessQueryStringGuidParameter(((Page)this).Request, "SiteId");
				Guid guid2 = AppMonPagesUtil.ProcessQueryStringGuidParameter(((Page)this).Request, "WebId");
				AppMonPagesUtil.GetAppInstance(guid, guid2, appInstanceId);
				SPSite val = new SPSite(guid);
				try
				{
					if (val.SiteSubscription.Id.Id != SPContext.Current.SiteSubscription.Id.Id)
					{
						ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringErrorDetailsTenantAdmin:OnLoad appsite does not belong to current tenant");
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppMonDetailsSiteNotInTenant", new object[0]));
					}
					ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)100, "AppMonitoringErrorDetailsTenantAdmin:OnLoad get error details table for instance");
					text = AppMonPagesUtil.GetAppInstanceErrorTable(appInstanceId, toTime, usageStartTime, eventId, 100u, guid, guid2, (PersonaType)0);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				((Literal)(object)installErrorTitle).Text = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_appinstallerrors");
				((Literal)(object)upgradeErrorTitle).Text = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_appupgradeerrors");
			}
			((Literal)(object)errorDetailsTable).Text = text;
			((Literal)(object)runtimeErrorTitle).Text = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_appruntimeerrors");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringErrorDetailsTenantAdmin:OnLoad Error occured while retrieving error table");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppMonDetailsErrorDetailsExp", new object[0]), ex);
		}
	}
}
