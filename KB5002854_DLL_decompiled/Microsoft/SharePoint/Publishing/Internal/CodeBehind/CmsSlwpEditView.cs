using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class CmsSlwpEditView : UnsecuredLayoutsPageBase
{
	protected CheckBox changeExistingLinksCheckBox;

	protected PlaceHolder placeHolderHeaderPageTitle;

	protected override void OnInit(EventArgs e)
	{
		ULS.Initialize();
		ULS.SendTraceTag(913273720u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CmsSlwpEditView.OnInit");
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		registerForEvents();
	}

	protected override void OnLoad(EventArgs e)
	{
		ULS.SendTraceTag(913273721u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CmsSlwpEditView.OnLoad");
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		placeHolderHeaderPageTitle.Controls.Add(new LiteralControl(Resources.GetString("SlwpEditViewTitleText")));
	}

	protected override void OnPreRender(EventArgs e)
	{
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(CmsSlwpAddEditLink), "enableExistingLinksDropDown", "enableExistingLinksDropDown();");
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	private void registerForEvents()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(913273722u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CmsSlwpEditView.registerForEvents");
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Click += BtnCmsSlwpEditViewOKClick;
	}

	protected void BtnCmsSlwpEditViewOKClick(object sender, EventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			ULS.SendTraceTag(913273904u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CmsSlwpEditView: Page.IsValid is false");
			return;
		}
		string text = "setModalDialogReturnValue(window,\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(getReturnValue()) + "\"); window.close(); ";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(CmsSlwpEditView), "CmsSlwpEditView", text);
	}

	private string getReturnValue()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SLWP_PARAM");
		stringBuilder.Append(";Action=EditView");
		string text = ((Page)this).Request.Form["columnsDropDown"];
		stringBuilder.Append(";Columns=" + SPHttpUtility.UrlKeyValueEncode(text));
		string text2 = ((Page)this).Request.Form["itemStylesDropDown"];
		stringBuilder.Append(";LinkStyle=" + SPHttpUtility.UrlKeyValueEncode(text2));
		string text3 = ((Page)this).Request.Form["headerStylesDropDown"];
		stringBuilder.Append(";HeaderStyle=" + SPHttpUtility.UrlKeyValueEncode(text3));
		stringBuilder.Append(";UpdateAllLinks=");
		if (changeExistingLinksCheckBox.Checked)
		{
			string text4 = ((Page)this).Request.Form["changeExistingItemStylesDropDown"];
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text4));
		}
		return stringBuilder.ToString();
	}
}
