using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchApplicationScopesPageBase : SearchApplicationAdminPageBase
{
	protected enum SSAScopesPageType
	{
		ViewScopes,
		AddScope,
		EditScope,
		ViewScopeSettings,
		AddRule,
		EditRule,
		UpdateSchedule
	}

	private ScopesManager scopesManager;

	protected ScopesManager ScopesManager
	{
		get
		{
			if (scopesManager == null)
			{
				InitScopesManager();
			}
			return scopesManager;
		}
	}

	internal void InitScopesManager()
	{
		scopesManager = new Scopes(base.CurrentSearchApplication);
	}

	protected void AddBreadcrumbs(BreadcrumbSection breadcrumbs, SSAScopesPageType page, int scope)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected O, but got Unknown
		if (breadcrumbs == null || ((Control)(object)breadcrumbs).Controls == null)
		{
			return;
		}
		Breadcrumb val = new Breadcrumb();
		val.Label = SPHttpUtility.HtmlEncode(SPContext.Current.Web.Title);
		val.NavigateUrl = SPContext.Current.Web.Url;
		((Control)(object)breadcrumbs).Controls.Add((Control)(object)val);
		val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchSettings_SearchAdminDashboardBreadcrumb));
		val.NavigateUrl = FormatPageUrlWithSSAId(SPContext.Current.Site.RootWeb.Url + "/searchadministration.aspx");
		((Control)(object)breadcrumbs).Controls.Add((Control)(object)val);
		val = new Breadcrumb();
		if (page == SSAScopesPageType.UpdateSchedule)
		{
			val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.UpdateSchedule_SearchAdminBreadcrumb));
		}
		else
		{
			val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_SearchAdminBreadcrumb));
			if (page != SSAScopesPageType.ViewScopes)
			{
				val.NavigateUrl = FormatPageUrlWithSSAId("viewscopes.aspx");
				((Control)(object)breadcrumbs).Controls.Add((Control)(object)val);
				val = new Breadcrumb();
				if (page == SSAScopesPageType.AddScope)
				{
					val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddScope_SearchAdminBreadcrumb));
				}
				else
				{
					val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ScopeProperties_SearchAdminBreadcrumb));
					if (page != SSAScopesPageType.ViewScopeSettings)
					{
						val.NavigateUrl = FormatPageUrlWithSSAId("viewscopesettings.aspx") + "&scope=" + scope;
						((Control)(object)breadcrumbs).Controls.Add((Control)(object)val);
						val = new Breadcrumb();
						switch (page)
						{
						case SSAScopesPageType.EditScope:
							val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditScope_SearchAdminBreadcrumb));
							break;
						case SSAScopesPageType.AddRule:
							val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddScopeRule_SearchAdminBreadcrumb));
							break;
						default:
							val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditScopeRule_SearchAdminBreadcrumb));
							break;
						}
					}
				}
			}
		}
		((Control)(object)breadcrumbs).Controls.Add((Control)(object)val);
	}
}
