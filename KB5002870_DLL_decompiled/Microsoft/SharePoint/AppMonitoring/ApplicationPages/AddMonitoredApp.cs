using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.AppMonitoring.ApplicationPages;

public class AddMonitoredApp : AppMonitoringPageBase
{
	protected TextBox searchTextBox;

	protected Label labelResult;

	protected SPGridView gridView;

	private bool addedApps;

	private bool moreSearchResultsPresent;

	private MonitoredAppsListHelper monitoredAppsListHelper;

	protected int itemCount;

	internal bool MonitoredAppsReachedLimit => monitoredAppsListHelper.AppCount >= 100;

	protected bool InSPOTenantAdminContext { get; private set; }

	protected bool InCentralAdminContext { get; private set; }

	protected override void OnPreInit(EventArgs e)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		((LayoutsPageBase)this).OnPreInit(e);
		if (AppMonUtil.IsCentralAdminContext)
		{
			ValidateCurrentCentralAdmin();
			InCentralAdminContext = true;
		}
		else if (AppMonUtil.IsSPOTenantAdminContext)
		{
			AppMonitoringPageBase.ValidateCurrentTenantAdmin();
			InSPOTenantAdminContext = true;
		}
		else
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AddMonitoredApp:OnPreInit Unexpected Context");
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		monitoredAppsListHelper = new MonitoredAppsListHelper();
		if (InSPOTenantAdminContext && ((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			((Page)(object)this).MasterPageFile = "/" + SPUtility.ContextLayoutsFolder + "/online/spodialog.master";
		}
		SetTitle();
	}

	private void SetTitle()
	{
		Literal literal = new Literal();
		literal.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("AddMonitoredApp_Title", new object[0]));
		if (InSPOTenantAdminContext && ((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			ContentPlaceHolder contentPlaceHolder = (ContentPlaceHolder)((Page)(object)this).Master.FindControl("PlaceHolderDialogHeaderPageTitle");
			contentPlaceHolder.Controls.Add(literal);
			return;
		}
		ContentPlaceHolder contentPlaceHolder2 = (ContentPlaceHolder)((Page)(object)this).Master.FindControl("PlaceHolderPageTitle");
		contentPlaceHolder2.Controls.Clear();
		contentPlaceHolder2.Controls.Add(literal);
		Literal literal2 = new Literal();
		literal2.Text = literal.Text;
		contentPlaceHolder2 = (ContentPlaceHolder)((Page)(object)this).Master.FindControl("PlaceHolderPageTitleInTitleArea");
		contentPlaceHolder2.Controls.Clear();
		contentPlaceHolder2.Controls.Add(literal2);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (addedApps && ((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			((Page)(object)this).Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
			((Page)(object)this).Response.End();
		}
		else
		{
			SetStatus();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!InCentralAdminContext && !InSPOTenantAdminContext)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		((Control)(object)gridView).DataBind();
	}

	protected void SearchButton_Click(object sender, EventArgs e)
	{
	}

	protected void BtnAdd_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(((Page)(object)this).Request.Form["selectedItems"]) || string.IsNullOrEmpty(((Page)(object)this).Request.Form["selectedItemsSource"]) || string.IsNullOrEmpty(((Page)(object)this).Request.Form["selectedItemsName"]))
		{
			return;
		}
		string[] array = ((Page)(object)this).Request.Form["selectedItems"].Split(',');
		string[] array2 = ((Page)(object)this).Request.Form["selectedItemsSource"].Split(',');
		string[] array3 = ((Page)(object)this).Request.Form["selectedItemsName"].Split(',');
		string[] array4 = ((Page)(object)this).Request.Form["selectedItemsAssetId"].Split(',');
		string[] array5 = ((Page)(object)this).Request.Form["selectedItemsMarket"].Split(',');
		if (array.Length != array2.Length || array.Length != array3.Length || array.Length != array4.Length || array.Length != array5.Length)
		{
			return;
		}
		if (monitoredAppsListHelper.AppCount + array.Length > 100)
		{
			int num = monitoredAppsListHelper.AppCount + array.Length - 100;
			labelResult.Text = string.Format(CultureInfo.CurrentUICulture, ((UnsecuredLayoutsPageBase)this).GetResourceString("AddMonitoredApp_LimitReached2", new object[0]), new object[2] { 100, num });
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			Guid result = Guid.Empty;
			bool result2 = false;
			if (Guid.TryParse(array[i], out result) && bool.TryParse(array2[i], out result2))
			{
				AddApp(result, array3[i], result2, array4[i], array5[i]);
			}
		}
		addedApps = true;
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

	private void AddApp(Guid productId, string name, bool isCCG, string assetId, string market)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		monitoredAppsListHelper.AddItem(name, productId, (AppSource)(isCCG ? 1 : 0), assetId, market, AppMonUtil.CurrentAdminType);
	}

	private void SetStatus()
	{
		if (addedApps)
		{
			labelResult.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("AddMonitoredApp_AddResult", new object[0]);
		}
		else if (itemCount == 0)
		{
			labelResult.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("AddMonitoredApp_NoApps", new object[0]);
		}
		else if (MonitoredAppsReachedLimit)
		{
			labelResult.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("AddMonitoredApp_LimitReached", new object[0]);
		}
		else if (moreSearchResultsPresent)
		{
			labelResult.Text = string.Format(CultureInfo.CurrentUICulture, ((UnsecuredLayoutsPageBase)this).GetResourceString("AddMonitoredApp_SearchResult2", new object[0]), new object[1] { 50 });
		}
		else if (!string.IsNullOrEmpty(searchTextBox.Text.Trim()))
		{
			labelResult.Text = string.Format(CultureInfo.CurrentUICulture, ((UnsecuredLayoutsPageBase)this).GetResourceString("AddMonitoredApp_SearchResult", new object[0]), new object[1] { itemCount });
		}
		else
		{
			labelResult.Text = string.Format(CultureInfo.CurrentUICulture, ((UnsecuredLayoutsPageBase)this).GetResourceString("AddMonitoredApp_DefaultMsg", new object[0]), new object[1] { itemCount });
		}
	}

	internal List<MonitoredAppInfo> GetCombinedAppList(string searchString)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("AddDialogHelper.GetCombinedAppList");
		try
		{
			List<MonitoredAppData> monitoredAppsData = monitoredAppsListHelper.GetMonitoredAppsData();
			int num = 50 + monitoredAppsData.Count;
			List<MonitoredAppInfo> list = new List<MonitoredAppInfo>();
			list = AppMonUtil.SearchForAppsInTenant(searchString, num, ref moreSearchResultsPresent);
			foreach (MonitoredAppData item in monitoredAppsData)
			{
				foreach (MonitoredAppInfo item2 in list)
				{
					if (item2.ProductId == item.AppId)
					{
						list.Remove(item2);
						break;
					}
				}
			}
			if (list.Count > 50)
			{
				list.RemoveRange(50, list.Count - 50);
				moreSearchResultsPresent = true;
			}
			itemCount = list.Count;
			return list;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
