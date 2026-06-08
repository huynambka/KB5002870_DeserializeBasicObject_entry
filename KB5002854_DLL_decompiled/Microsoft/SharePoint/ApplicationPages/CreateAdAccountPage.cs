using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class CreateAdAccountPage : LayoutsPageBase
{
	protected TextBox TxtEmail;

	protected TextBox TxtDisplayName;

	protected CheckBox ChkSendADEmail;

	protected Label LabelErrorMessage;

	protected PlaceHolder PanelError;

	private char m_entitySeparator = ';';

	private bool m_multiSelect;

	private int m_maximumHeight = 1;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(((LayoutsPageBase)this).RightsRequired | 0x2000000 | 0x1000);

	protected override void OnLoad(EventArgs e)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnsecuredLayoutsPageBase)this).Web.IsADAccountCreationMode)
		{
			throw new SPException(SPResource.GetString("OnlySupportedInAdAccountCreationMode", new object[0]));
		}
		((LayoutsPageBase)this).OnLoad(e);
		string text = ((Page)this).Request["EntitySeparator"];
		if (!string.IsNullOrEmpty(text))
		{
			m_entitySeparator = text[0];
		}
		string text2 = ((Page)this).Request["MultiSelect"];
		if (text2 != null)
		{
			m_multiSelect = bool.Parse(text2);
		}
		string text3 = ((Page)this).Request["MaximumHeight"];
		if (text3 != null)
		{
			m_maximumHeight = int.Parse(text3);
		}
		if (!((Page)this).IsPostBack)
		{
			if (SPUtility.IsEmailServerSet(((UnsecuredLayoutsPageBase)this).Web) && ((UnsecuredLayoutsPageBase)this).Web.IsADEmailEnabled)
			{
				ChkSendADEmail.Visible = true;
			}
			((Page)this).SetFocus((Control)TxtEmail);
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		((PickerDialogMaster)((Control)(object)this).Page.Master).BtnOk.Click += BtnOk_Click;
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		PanelError.Visible = false;
		((Control)(object)this).Context.Items["ADSendEmail"] = "n";
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		string text = null;
		string text2 = TxtEmail.Text.Trim();
		string text3 = TxtDisplayName.Text.Trim();
		try
		{
			SPUser val = null;
			if (ChkSendADEmail.Visible && ChkSendADEmail.Checked)
			{
				((Control)(object)this).Context.Items["ADSendEmail"] = "y";
			}
			SPUserCollection siteUsers = ((UnsecuredLayoutsPageBase)this).Web.SiteUsers;
			siteUsers.Add("@\\@", text2, text3, string.Empty);
			val = siteUsers.GetByEmail(text2);
			text = ((SPPrincipal)val).LoginName;
		}
		catch (Exception ex)
		{
			PanelError.Visible = true;
			string message = ex.Message;
			LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(message);
			return;
		}
		if (text != null)
		{
			ArrayList arrayList = new ArrayList();
			PickerEntity val2 = new PickerEntity();
			val2.Key = text;
			val2.DisplayText = text3;
			val2.IsResolved = true;
			val2.Description = text;
			arrayList.Add(val2);
			string text4 = EntityEditor.GenerateCallbackData(arrayList, string.Empty, true, m_entitySeparator, m_maximumHeight, m_multiSelect);
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__SAVE__", "var ret ='" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "';\r\n                        setModalDialogReturnValue(window, ret);\r\n                        window.close();");
		}
	}
}
