using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public abstract class RenamePageDialog : LayoutsPageBase
{
	protected Button SaveNowButton;

	protected TextBox NewNameTextbox;

	protected Label NewNameLabel;

	protected Label RenameDescText;

	protected Label ErrorLabel;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		SaveNowButton.Attributes.Add("onclick", "SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { wikiTopWindow = window.self._dlgWndTop(); wikiTopWindow.WikiLoadingDialogRef =  wikiTopWindow.SP.UI.ModalDialog.showWaitScreenWithNoClose(wikiTopWindow.SP.Res.dialogLoading, wikiTopWindow.SP.Res.dialogLoadingText, null, 300);" + SaveNowButton.Attributes["onclick"] + "});");
	}

	protected void saveNowButton_Click(object sender, EventArgs e)
	{
		if (StartRename())
		{
			FinishRename();
		}
	}

	private bool StartRename()
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
		if (string.IsNullOrEmpty(value))
		{
			return true;
		}
		string text = NewNameTextbox.Text;
		string text2 = "";
		bool flag = false;
		try
		{
			Uri uri = new Uri(value);
			value = uri.GetComponents(UriComponents.Path, UriFormat.Unescaped);
		}
		catch (UriFormatException ex)
		{
			ErrorLabel.Text = SPHttpUtility.HtmlEncode(ex.Message);
			return false;
		}
		int num = value.LastIndexOf('.');
		string text3 = "";
		if (num != -1)
		{
			text3 = value.Substring(num);
		}
		value = SPUtility.GetUrlDirectory(value);
		object obj = value;
		value = string.Concat(obj, '/', text, text3);
		int num2 = value.IndexOf("://", StringComparison.Ordinal);
		if (num2 != -1)
		{
			value = value.Substring(num2 + 3);
		}
		if (value[0] != '/')
		{
			value = '/' + value;
		}
		value = value.Substring(value.IndexOf(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase));
		if (value[0] != '/')
		{
			value = '/' + value;
		}
		flag = SPUtility.ValidateWikiPageName(value, text, ((UnsecuredLayoutsPageBase)this).Web, ref text2);
		if (!string.IsNullOrEmpty(text2))
		{
			ErrorLabel.Text = SPHttpUtility.HtmlEncode(text2);
		}
		return flag;
	}

	private void FinishRename()
	{
		string text = "var frameElem = window.frameElement;\r\n                    if (frameElem != null && typeof frameElem.commitPopup == 'function')\r\n                        frameElem.commitPopup('" + SPHttpUtility.EcmaScriptStringLiteralEncode(NewNameTextbox.Text) + "'); ";
		((Control)(object)this).Context.Response.Write("<script type='text/javascript'>" + text + "</script>");
		((Control)(object)this).Context.Response.Flush();
		((Control)(object)this).Context.Response.End();
	}
}
