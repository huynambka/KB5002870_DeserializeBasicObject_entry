using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class FacetedNavigationControl : UserControl
{
	protected DisplayTemplateDropDown ddlDisplayTemplateSelector;

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			ScriptLink.RegisterOnDemand(Page, "SP.js", false);
			ScriptLink.RegisterOnDemand(Page, "SP.Taxonomy.js", false);
			ScriptLink.RegisterOnDemand(Page, "TermStoreManager.js", false);
			ScriptLink.RegisterOnDemand(Page, "Search.Refinementconfiguration.js", false);
			ScriptLink.RegisterOnDemand(Page, "Search.ClientControls.js", false);
			ScriptLink.RegisterOnDemand(Page, "Search.Refinementconfigurationdialog.js", false);
			ScriptLink.RegisterOnDemand(Page, "Search.Facetednavigationtab.js", false);
			ddlDisplayTemplateSelector.FillTemplateDropDown(null);
		}
	}

	protected static string GetResourceString(string key)
	{
		return StringResourceManager.GetStringByStringId(key);
	}

	protected static string GetEncodedResourceString(string key)
	{
		string stringByStringId = StringResourceManager.GetStringByStringId(key);
		return SPHttpUtility.HtmlEncode(stringByStringId);
	}
}
