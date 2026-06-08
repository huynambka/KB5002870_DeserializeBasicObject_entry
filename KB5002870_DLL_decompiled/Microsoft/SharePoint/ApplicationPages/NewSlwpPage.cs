using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class NewSlwpPage : LayoutsPageBase
{
	protected RadioButton RadUrl;

	protected RadioButton RadAppXml;

	protected TextBox TxtUrl;

	protected TextBox TxtUrl2;

	protected TextBox TxtAppXml;

	protected RequiredFieldValidator ReqValUrl;

	protected RequiredFieldValidator ReqValUrl2;

	protected RequiredFieldValidator ReqValAppXml;

	protected CustomValidator CusValUrl;

	protected CustomValidator CusValUrl2;

	protected CustomValidator CusValAppXml;

	protected HiddenField HidPostBack;

	protected Control SectionExternalAppDisabled;

	protected Control SectionExternalAppEnabled;

	private static bool ExternalAppEnabled => SPWebService.ContentService.ExternalApplicationSettings.Enabled;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		HidPostBack.Value = (((Page)this).IsPostBack ? "1" : "0");
		SectionExternalAppEnabled.Visible = ExternalAppEnabled;
		SectionExternalAppDisabled.Visible = !ExternalAppEnabled;
		if (TxtAppXml != null)
		{
			TxtAppXml.MaxLength = SPWebService.ContentService.ExternalApplicationSettings.ApplicationXMLMaximum;
		}
		if (ExternalAppEnabled)
		{
			if (RadAppXml.Checked)
			{
				TxtAppXml.Focus();
			}
			else
			{
				TxtUrl.Focus();
			}
		}
		else
		{
			TxtUrl2.Focus();
		}
	}

	public override void Validate()
	{
		ReqValUrl.Enabled = ExternalAppEnabled && RadUrl.Checked;
		CusValUrl.Enabled = ExternalAppEnabled && RadUrl.Checked;
		ReqValAppXml.Enabled = ExternalAppEnabled && RadAppXml.Checked;
		CusValAppXml.Enabled = ExternalAppEnabled && RadAppXml.Checked;
		ReqValUrl2.Enabled = !ExternalAppEnabled;
		CusValUrl2.Enabled = !ExternalAppEnabled;
		((Page)this).Validate();
	}

	protected void CusValUrl_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = false;
		string value = args.Value;
		value = value.Trim();
		if (!value.StartsWith("<", StringComparison.Ordinal))
		{
			args.IsValid = true;
		}
	}

	protected void CusValAppXml_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		//IL_0051: Expected O, but got Unknown
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		bool isValid = false;
		string text = TxtAppXml.Text.Trim();
		if (text.Length <= TxtAppXml.MaxLength)
		{
			SPExternalApplication val = null;
			try
			{
				val = SPExternalApplication.ParseFromXml(text);
				if (!string.IsNullOrEmpty(val.Url))
				{
					isValid = true;
				}
			}
			catch (SPExternalApplicationRegistrationException ex)
			{
				SPExternalApplicationRegistrationException ex2 = ex;
				CusValAppXml.ErrorMessage = string.Format(CultureInfo.InvariantCulture, ((UnsecuredLayoutsPageBase)this).GetResourceString("newslwp_invalidappxmladditionaldetails", new object[0]), new object[1] { ((Exception)(object)ex2).Message });
			}
			catch
			{
				CusValAppXml.ErrorMessage = ((UnsecuredLayoutsPageBase)this).GetResourceString("newslwp_invalidappxml", new object[0]);
			}
		}
		args.IsValid = isValid;
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid && SPContext.Current.IsPopUI)
		{
			string text = null;
			text = ((!ExternalAppEnabled) ? ("ret.url = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(TxtUrl2.Text.Trim()) + "';") : ((!RadUrl.Checked) ? ("ret.applicationXml = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(TxtAppXml.Text.Trim()) + "';") : ("ret.url = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(TxtUrl.Text.Trim()) + "';")));
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script type='text/javascript'>");
			stringBuilder.Append("var ret = new Object();");
			stringBuilder.Append(text);
			stringBuilder.Append("window.frameElement.commonModalDialogClose(1, ret);");
			stringBuilder.Append("</script>");
			((Control)(object)this).Context.Response.Write(stringBuilder);
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
	}
}
