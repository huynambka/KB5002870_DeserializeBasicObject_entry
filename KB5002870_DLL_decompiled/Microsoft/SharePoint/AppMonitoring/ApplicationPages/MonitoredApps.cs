using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.AppMonitoring.ApplicationPages;

public class MonitoredApps : AppMonitoringPageBase
{
	protected string webUrl;

	protected string pageTitle;

	protected string detailsUrl;

	protected string errorsUrl;

	protected string runtimeErrorsTitle;

	protected string runtimeErrorsDuration;

	protected uint currentUILanguage;

	protected HtmlGenericControl MARibbonDiv;

	internal AppMonPagesUtil.SearchServiceStatus servicesStatus;

	protected bool IsAnalyticsEnabled => servicesStatus == AppMonPagesUtil.SearchServiceStatus.SearchAndAnalytics;

	protected bool IsCentralAdmin
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)this).Site != null)
			{
				return ((UnsecuredLayoutsPageBase)this).Site.WebApplication is SPAdministrationWebApplication;
			}
			return false;
		}
	}

	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		((Control)(object)this).Page.MasterPageFile = ((UnsecuredLayoutsPageBase)this).Web.MasterUrl;
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		ScriptLink.RegisterOnDemand((Control)(object)this, ((Control)(object)this).Page, "inplview", "inplview.js", false);
		ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "init.js", SPUtility.ContextCompatibilityLevel < 15, false);
		ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "core.js", SPUtility.ContextCompatibilityLevel < 15, false);
		ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "CUI.js", false, true);
		ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "SP.js", false, true);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		if (AppMonUtil.IsCentralAdminContext)
		{
			ValidateCurrentCentralAdmin();
		}
		else if (AppMonUtil.IsSPOTenantAdminContext)
		{
			AppMonitoringPageBase.ValidateCurrentTenantAdmin();
		}
		else
		{
			ULS.SendTraceTag(19980303u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "MonitoredApps.OnLoad: unexpected context");
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		SPRibbon current = SPRibbon.GetCurrent(((Control)(object)this).Page);
		if (current == null && MARibbonDiv != null)
		{
			MARibbonDiv.Controls.Add((Control)new SPRibbon());
			current = SPRibbon.GetCurrent(((Control)(object)this).Page);
		}
		if (current != null)
		{
			((Ribbon)(object)current).CommandUIVisible = true;
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.MonApps", "WSSPermission");
			((Ribbon)(object)current).InitialTabId = "Ribbon.MonApps";
			((Ribbon)(object)current).Minimized = false;
			((Ribbon)(object)current).EnableVisibilityContext("WSSPermission");
		}
		webUrl = ((UnsecuredLayoutsPageBase)this).Web.Url.TrimEnd('/');
		currentUILanguage = (uint)CultureInfo.CurrentUICulture.LCID;
		if (IsCentralAdmin)
		{
			detailsUrl = webUrl + "/_admin/ca_appmonitoringdetails.aspx?AppProductId={0}{1}";
			errorsUrl = webUrl + "/_admin/ca_appmonitoringerrordetails.aspx?entryCode=1&lcid=" + currentUILanguage + "&AppProductId=";
		}
		else
		{
			detailsUrl = webUrl + "/_layouts/ta_appmonitoringdetails.aspx?AppProductId={0}{1}";
			errorsUrl = webUrl + "/_layouts/ta_appmonitoringerrordetails.aspx?entryCode=1&lcid=" + currentUILanguage + "&AppProductId=";
			((Ribbon)(object)current)?.TrimById("Ribbon.Read");
		}
		pageTitle = SPUtility.GetLocalizedString("$Resources:core,MonitoredApps_ListTitle", "core", currentUILanguage);
		runtimeErrorsTitle = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_appruntimeerrors");
		runtimeErrorsDuration = string.Format(CultureInfo.CurrentUICulture, AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_errors_sectionduration"), new object[1] { 4 });
		MonitoredAppsListHelper val = new MonitoredAppsListHelper();
		if (val.MonitoredAppsList != null)
		{
			if (((Page)(object)this).IsPostBack)
			{
				string text = "";
				if (!string.IsNullOrEmpty(text = ((Page)(object)this).Request.Form["cmd"]) && text == "del" && !string.IsNullOrEmpty(((Page)(object)this).Request.Form["selectedItems"]))
				{
					ULS.SendTraceTag(19980304u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)50, "MonitoredApps.OnLoad: Deleting and item from monitored apps");
					string[] array = ((Page)(object)this).Request.Form["selectedItems"].Split(',');
					string[] array2 = array;
					foreach (string s in array2)
					{
						int result = 0;
						if (int.TryParse(s, out result))
						{
							val.DeleteItem(result);
						}
					}
					SPUtility.Redirect(((Page)(object)this).Request.RawUrl, (SPRedirectFlags)0, HttpContext.Current);
				}
			}
			string format = "var listContext = {{ 'ID': '{0}', 'Name':'{1}', 'ItemCount':'{2}' }}; var itemCount = {2};";
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "listContext", string.Format(CultureInfo.InvariantCulture, format, new object[3]
			{
				val.MonitoredAppsList.ID,
				SPHttpUtility.EcmaScriptStringLiteralEncode(val.MonitoredAppsList.Title),
				val.MonitoredAppsList.ItemCount
			}));
		}
		AppMonUtil.LogSQMData((SQMDP)10616);
		servicesStatus = AppMonPagesUtil.GetServicesStatus(((UnsecuredLayoutsPageBase)this).Site.ID);
		if (servicesStatus == AppMonPagesUtil.SearchServiceStatus.None)
		{
			AppMonPagesUtil.RegisterStatusBarScript((Page)(object)this, isErrorStatus: true, AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "monitoredapps_search_error"));
		}
		else if (servicesStatus == AppMonPagesUtil.SearchServiceStatus.Search)
		{
			AppMonPagesUtil.RegisterStatusBarScript((Page)(object)this, isErrorStatus: true, AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "monitoredapps_analytics_error"));
		}
	}

	protected void Row_Created(object sender, GridViewRowEventArgs e)
	{
		if (e.Row.RowType == DataControlRowType.Header)
		{
			e.Row.CssClass = "ms-viewheadertr ms-vhltr";
		}
		else if (e.Row.RowType != DataControlRowType.EmptyDataRow)
		{
			e.Row.CssClass = "ms-itmhover";
			e.Row.Attributes.Add("onclick", "AppRowClick(this);");
		}
	}
}
