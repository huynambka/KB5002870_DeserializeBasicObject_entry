using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AppPrincipalsPage : LayoutsPageBase
{
	private const string QueryStringName_Scope = "Scope";

	private const string QueryStringValue_Web = "Web";

	protected SPGridView GridApps;

	protected EncodedLiteral LiteralPageTitle;

	protected EncodedLiteral LiteralPageDescription;

	protected bool IsWebScope => SPRequestParameterUtility.QueryStringEquals(((Page)this).Request, "Scope", "Web", StringComparison.OrdinalIgnoreCase);

	protected string EcmaScriptStringLiteralEncodedConfirmMessage
	{
		get
		{
			if (IsWebScope)
			{
				return SPHttpUtility.EcmaScriptStringLiteralEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("appprincipals_deleteconfirm_web", new object[0]));
			}
			return SPHttpUtility.EcmaScriptStringLiteralEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("appprincipals_deleteconfirm", new object[0]));
		}
	}

	protected override bool RequireSiteAdministrator => !IsWebScope;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(((LayoutsPageBase)this).RightsRequired | 0x2000000);

	protected void DsApps_ObjectCreating(object sender, ObjectDataSourceEventArgs e)
	{
		e.ObjectInstance = new AppPrincipalListDataSource(((UnsecuredLayoutsPageBase)this).Web, (!IsWebScope) ? AppPrincipalListDataSourceScope.Site : AppPrincipalListDataSourceScope.Web);
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (IsWebScope)
		{
			((GridView)(object)GridApps).EmptyDataText = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("appprincipals_web_noapp", new object[0]));
			((Literal)(object)LiteralPageTitle).Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("appprincipals_pagetitle_web", new object[0]);
			((Literal)(object)LiteralPageDescription).Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("appprincipals_pagedescription_web", new object[0]);
		}
		else
		{
			((GridView)(object)GridApps).EmptyDataText = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("appprincipals_noapp", new object[0]));
		}
		if (!((Page)this).IsPostBack)
		{
			((GridView)(object)GridApps).Sort("Title", SortDirection.Ascending);
		}
	}

	protected void GridApps_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		if (e.CommandName == "Delete")
		{
			string text = (string)e.CommandArgument;
			SPAppPrincipalPermissionsManager val = new SPAppPrincipalPermissionsManager(((UnsecuredLayoutsPageBase)this).Web);
			SPAppPrincipalInfo val2 = new SPAppPrincipalInfo(text);
			if (IsWebScope)
			{
				val.RemoveAppPrincipalPermissionFromWeb(val2, true);
			}
			else
			{
				val.RemoveAppPrincipalPermissionFromSite(val2, true);
			}
			SPUtility.Redirect("settings.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
	}
}
