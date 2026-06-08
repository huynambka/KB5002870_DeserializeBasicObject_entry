using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class AddNavigationLinkDialog : BasePublishingPage
{
	private const string InitialAudiencesFieldId = "initialAudiences";

	private const string InitialLinkUrlValue = "http://";

	protected PlaceHolder dialogTitle;

	protected TextBox title;

	protected AssetUrlSelector linkUrlSelector;

	protected CheckBox openInNewWindow;

	protected TextBox description;

	protected AudienceEditor audienceEditor;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		string text = ((Control)(object)this).Page.Request.QueryString["dialogTitle"];
		if (text != null)
		{
			dialogTitle.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(text)));
		}
		if (!((Page)(object)this).IsPostBack)
		{
			text = ((Control)(object)this).Page.Request.QueryString["title"];
			if (text != null)
			{
				title.Text = text;
			}
			bool result = true;
			text = ((Control)(object)this).Page.Request.QueryString["urlRequired"];
			if (!string.IsNullOrEmpty(text) && !bool.TryParse(text, out result))
			{
				result = true;
			}
			linkUrlSelector.IsUrlRequired = result;
			linkUrlSelector.ValidateUrl = true;
			text = ((Control)(object)this).Page.Request.QueryString["url"];
			if (!string.IsNullOrEmpty(text))
			{
				linkUrlSelector.AssetUrl = text;
			}
			else
			{
				linkUrlSelector.AssetUrl = (result ? "http://" : string.Empty);
			}
			text = ((Control)(object)this).Page.Request.QueryString["target"];
			if (text != null && string.Compare(text, "_blank", StringComparison.OrdinalIgnoreCase) == 0)
			{
				openInNewWindow.Checked = true;
			}
			else
			{
				openInNewWindow.Checked = false;
			}
			text = ((Control)(object)this).Page.Request.QueryString["description"];
			if (text != null)
			{
				description.Text = text;
			}
			audienceEditor.Types = AudienceEditor.AudienceType.GlobalAudience | AudienceEditor.AudienceType.DL | AudienceEditor.AudienceType.SharePointGroup;
			text = ((Control)(object)this).Page.Request.QueryString["audience"];
			if (!string.IsNullOrEmpty(text))
			{
				audienceEditor.Text = text;
			}
			else
			{
				PostBackAudienceValueFromClientIfAvailable();
			}
		}
		else
		{
			string text2 = ((Page)(object)this).Request.Form["initialAudiences"];
			if (!string.IsNullOrEmpty(text2))
			{
				text2 = text2.Replace("\r\n", "\n");
				audienceEditor.Text = text2;
			}
		}
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Click += ButtonAddNavigationLinkDialogOK_Click;
	}

	private void PostBackAudienceValueFromClientIfAvailable()
	{
		SPPageContentManager.RegisterHiddenField((Page)(object)this, "initialAudiences", string.Empty);
		PostBackOptions options = new PostBackOptions((Control)(object)this);
		string text = "\r\n  if (dialogArguments && dialogArguments.audiences) \r\n  { \r\n    var initialAudiencesInput = document.getElementById('initialAudiences');\r\n    initialAudiencesInput.value = dialogArguments.audiences;\r\n    " + ((Page)(object)this).ClientScript.GetPostBackEventReference(options) + ";\r\n  }\r\n";
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			text = "\r\nSP.SOD.executeFunc('SP.UI.Dialog.js', 'SP.UI.ModalDialog.get_childDialog',\r\nfunction()\r\n{\r\n  var dialogArguments = {};\r\n  var modalDialog = SP.UI.ModalDialog.get_childDialog();\r\n  if(modalDialog !== 'undefined' && modalDialog != null)\r\n  {\r\n    dialogArguments = modalDialog.get_args();\r\n  }" + text + "\r\n});\r\n";
		}
		SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(AddNavigationLinkDialog), "audienceScript", text);
	}

	private string GetResultClientScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("var title = '{0}';\n", SPHttpUtility.EcmaScriptStringLiteralEncode(title.Text));
		stringBuilder.AppendFormat("var url = '{0}';\n", SPHttpUtility.EcmaScriptStringLiteralEncode(linkUrlSelector.AssetUrl));
		stringBuilder.AppendFormat("var description = '{0}';\n", SPHttpUtility.EcmaScriptStringLiteralEncode(description.Text));
		stringBuilder.AppendFormat("var target = '{0}';\n", openInNewWindow.Checked ? "_blank" : "");
		stringBuilder.AppendFormat("var audience = '{0}';\n", SPHttpUtility.EcmaScriptStringLiteralEncode(audienceEditor.Text));
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			stringBuilder.Append("setModalDialogReturnValue(window,new Array(title, url, description, target, audience));\n").Append("window.close();\n");
		}
		else
		{
			stringBuilder.AppendLine("SP.SOD.executeFunc(\"SP.UI.Dialog.js\", \"SP.UI.ModalDialog.get_childDialog\",");
			stringBuilder.AppendLine("function()");
			stringBuilder.AppendLine("{");
			stringBuilder.AppendLine("var modalDialog = SP.UI.ModalDialog.get_childDialog();");
			stringBuilder.AppendLine("if(modalDialog !== \"undefined\" && modalDialog != null) {");
			stringBuilder.AppendLine("modalDialog.set_returnValue(new Array(title, url, description, target, audience));");
			stringBuilder.AppendLine("modalDialog.close(SP.UI.DialogResult.OK); }");
			stringBuilder.AppendLine("});");
		}
		return stringBuilder.ToString();
	}

	protected void ButtonAddNavigationLinkDialogOK_Click(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid)
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(AddNavigationLinkDialog), "AddNavigationLinkDialogClose", GetResultClientScript());
		}
	}
}
