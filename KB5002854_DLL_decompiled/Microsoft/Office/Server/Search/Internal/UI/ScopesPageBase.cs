using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ScopesPageBase : SearchAdminPageBase
{
	protected enum ScopesPageType
	{
		ViewScopes,
		AddScope,
		EditScope,
		ViewScopeSettings,
		AddRule,
		EditRule,
		AddScopeDisplayGroup,
		EditScopeDisplayGroup,
		ListDisplayGroups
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
		SearchObjectOwner owner = new SearchObjectOwner(SearchObjectLevel.SPSite, SPContext.Current.Site.RootWeb);
		scopesManager = new RemoteScopes(SPServiceContext.Current, owner);
	}

	protected void AddBreadcrumbs(BreadcrumbSection breadcrumbs, ScopesPageType page, int scope)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected O, but got Unknown
		if (breadcrumbs == null || ((Control)(object)breadcrumbs).Controls == null)
		{
			return;
		}
		Breadcrumb val = new Breadcrumb();
		val.Label = SPHttpUtility.HtmlEncode(SPContext.Current.Web.Title);
		val.NavigateUrl = SPContext.Current.Web.Url;
		((Control)(object)breadcrumbs).Controls.Add((Control)(object)val);
		val = new Breadcrumb();
		val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SiteSettings_SearchAdminBreadcrumb));
		val.NavigateUrl = "settings.aspx";
		((Control)(object)breadcrumbs).Controls.Add((Control)(object)val);
		val = new Breadcrumb();
		val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_SearchAdminBreadcrumb));
		if (page != ScopesPageType.ViewScopes)
		{
			val.NavigateUrl = "viewscopes.aspx";
			((Control)(object)breadcrumbs).Controls.Add((Control)(object)val);
			val = new Breadcrumb();
			switch (page)
			{
			case ScopesPageType.AddScope:
				val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddScope_SearchAdminBreadcrumb));
				break;
			case ScopesPageType.AddScopeDisplayGroup:
				val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddScopeDisplayGroup_SearchAdminBreadcrumb));
				break;
			case ScopesPageType.EditScopeDisplayGroup:
				val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditScopeDisplayGroup_SearchAdminBreadcrumb));
				break;
			default:
				val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ScopeProperties_SearchAdminBreadcrumb));
				if (page != ScopesPageType.ViewScopeSettings)
				{
					val.NavigateUrl = "viewscopesettings.aspx?scope=" + scope;
					((Control)(object)breadcrumbs).Controls.Add((Control)(object)val);
					val = new Breadcrumb();
					switch (page)
					{
					case ScopesPageType.EditScope:
						val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditScope_SearchAdminBreadcrumb));
						break;
					case ScopesPageType.AddRule:
						val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddScopeRule_SearchAdminBreadcrumb));
						break;
					default:
						val.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditScopeRule_SearchAdminBreadcrumb));
						break;
					}
				}
				break;
			}
		}
		((Control)(object)breadcrumbs).Controls.Add((Control)(object)val);
	}
}
