using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy.OM.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class Disambiguation : LayoutsPageBase
{
	protected Literal dialogDescription;

	protected TextBox isKeyword;

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.js", false, true);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "TaggingDialog.js", false, true);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (((Page)this).IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("TSMTDataCorruption"));
		}
		CssRegistration.Register(SPUtility.GetServerRelativeUrlFromPrefixedUrl("~sitecollection/" + SPUtility.ContextLayoutsFolder + "/" + CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "/styles/WebTaggingUI.css"));
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "ScriptResources.resx", false, true);
		dialogDescription.Text = SPHttpUtility.HtmlEncode(Resources.GetString("AmbiguousTerm"));
		if (((Control)(object)this).Page.IsPostBack)
		{
			((Control)(object)this).Context.Response.Write("<script>var dlg = window.top.g_childDialog; if (dlg) { dlg.close(1); }</script>");
		}
		((LayoutsPageBase)this).OnLoad(e);
	}
}
