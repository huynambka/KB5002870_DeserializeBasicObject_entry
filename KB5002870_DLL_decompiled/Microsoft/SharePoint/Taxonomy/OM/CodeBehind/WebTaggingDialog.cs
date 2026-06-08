using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy.OM.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class WebTaggingDialog : LayoutsPageBase
{
	protected Literal dialogTitle;

	private ScriptManager scriptManager;

	protected override bool RequireDefaultLayoutsRights => false;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)65536;

	private ScriptManager ScriptManager
	{
		get
		{
			if (scriptManager == null)
			{
				scriptManager = ScriptManager.GetCurrent(((Control)(object)this).Page);
				if (scriptManager == null)
				{
					throw new InvalidOperationException("ScriptManager not found.");
				}
			}
			return scriptManager;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "ScriptResources.resx", false, true);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.js", false, true);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.Core.js", false, true);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "CUI.js", false, true);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.Runtime.js", false, true);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.UI.Rte.js", false, true);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "TreeControl.js", false, true);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "WebTaggingDialog.js", false, true);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "ScriptForWebTaggingUI.js", false, true);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		SPUserEngagement.WriteLog("Taxonomy_WebTaggingDialogLoad", (Dictionary<string, object>)null);
		string text = CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture);
		CssRegistration.Register(SPUtility.GetServerRelativeUrlFromPrefixedUrl("~sitecollection/" + SPUtility.ContextLayoutsFolder + "/" + text + "/styles/WebTaggingUI.css"));
		CssRegistration.Register(SPUtility.GetServerRelativeUrlFromPrefixedUrl("~sitecollection/" + SPUtility.ContextLayoutsFolder + "/" + text + "/styles/termstoremanager.css"));
		Button okButton = ((DialogMaster)((Page)this).Master).OkButton;
		okButton.Attributes.Add("onclick", "return Microsoft.SharePoint.Taxonomy.WebTaggingDialog.onOKButtonClicked();");
		if (!okButton.CssClass.Contains("ms-ButtonHeightWidth"))
		{
			okButton.CssClass = "ms-ButtonHeightWidth";
		}
		if (!((Page)this).IsPostBack)
		{
			dialogTitle.Text = Resources.GetString("WT_Dialog_Title");
			if (SPRequestParameterUtility.HasParameter(((Page)this).Request, "Field"))
			{
				dialogTitle.Text += SPHttpUtility.HtmlEncode(SPHttpUtility.UrlKeyValueDecode(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Field")));
			}
			((DialogMaster)((Page)this).Master).OkButton.Enabled = false;
		}
		else if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException("something");
		}
		((LayoutsPageBase)this).OnLoad(e);
	}
}
