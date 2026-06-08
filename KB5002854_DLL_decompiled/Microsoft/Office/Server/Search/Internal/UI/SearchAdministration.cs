using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchAdministration : WebPartPage
{
	protected Literal pageDescriptiveText;

	protected WebPartZone LinksZone;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	protected SPPageStatusSetter pageStatus;

	public Guid SearchApplicationId
	{
		get
		{
			if (((Control)(object)this).ViewState["SearchApplicationId"] != null)
			{
				return (Guid)((Control)(object)this).ViewState["SearchApplicationId"];
			}
			return Guid.Empty;
		}
		set
		{
			((Control)(object)this).ViewState["SearchApplicationId"] = value;
		}
	}

	protected bool IsReadOnlyMode
	{
		get
		{
			if (((Control)(object)this).ViewState["ReadOnlyMode"] == null)
			{
				return false;
			}
			return (bool)((Control)(object)this).ViewState["ReadOnlyMode"];
		}
		set
		{
			((Control)(object)this).ViewState["ReadOnlyMode"] = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		((Control)this).OnLoad(e);
		SearchServiceApplication searchServiceApplication = null;
		if (HttpContext.Current != null)
		{
			searchServiceApplication = SearchApplicationAdminPageBase.GetCurrentSearchApplication(HttpContext.Current.Request, cached: true);
			if (!((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null))
			{
				SearchApplicationNotSelectedException ex = new SearchApplicationNotSelectedException();
				throw new SPException(ex.Message, (Exception)ex);
			}
			SearchApplicationId = ((SPPersistedObject)searchServiceApplication).Id;
			IsReadOnlyMode = UserVerification.IsAdminWithReadOnlyAccess(searchServiceApplication);
		}
		pageDescriptiveText.Visible = false;
		UserVerification.ThrowIfNotSearchAdminWithLeastPrivilege(searchServiceApplication);
		((Control)(object)LinksZone).Visible = !IsReadOnlyMode;
		S2LeftNav_CentralAdmin.HRef = SearchAdminPageBase.CentralAdministrationUrl;
		S2LeftNav_Searchfarmdashboard.HRef = SearchAdminPageBase.CentralAdministrationUrl + "searchfarmdashboard.aspx";
		S2LeftNav_Dashboard.HRef = $"/searchadministration.aspx?appid={SearchApplicationId.ToString()}";
		Diagnostics.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Diagnostics", SearchApplicationId, IsReadOnlyMode);
		CrawlContent.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("CrawlContent", SearchApplicationId, IsReadOnlyMode);
		QueriesAndResults.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Queries", SearchApplicationId, IsReadOnlyMode);
		Diagnostics.DataBind();
		CrawlContent.DataBind();
		QueriesAndResults.DataBind();
		if (IsReadOnlyMode)
		{
			CrawlContent.HeaderTemplate = null;
			CrawlContent.FooterTemplate = null;
			QueriesAndResults.HeaderTemplate = null;
			QueriesAndResults.FooterTemplate = null;
		}
		S2LeftNav_Searchfarmdashboard_Item.Visible = !IsReadOnlyMode;
		ScriptLink.Register(((Control)(object)this).Page, "spgridview.js", false);
		if (!((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered(SearchApplicationAdminPageBase.NtscScriptKey))
		{
			((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), SearchApplicationAdminPageBase.NtscScriptKey, SearchApplicationAdminPageBase.GetNtscJavaScript());
		}
		Control siteMapPathControl = (Control)(object)GetSiteMapPathControl((Control)(object)this);
		if (siteMapPathControl != null)
		{
			while (siteMapPathControl.Controls.Count > 1)
			{
				siteMapPathControl.Controls.RemoveAt(1);
			}
		}
	}

	private static ListSiteMapPath GetSiteMapPathControl(Control c)
	{
		ListSiteMapPath val = (ListSiteMapPath)(object)((c is ListSiteMapPath) ? c : null);
		if (val != null)
		{
			return val;
		}
		foreach (Control control in c.Controls)
		{
			val = GetSiteMapPathControl(control);
			if (val != null)
			{
				return val;
			}
		}
		return null;
	}
}
