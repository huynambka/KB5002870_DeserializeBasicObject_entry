using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ContactInfoEditField : WhereaboutsChoiceFieldBase
{
	private ArrayList m_choices = new ArrayList();

	private new object m_value;

	private new bool m_hasValueSet;

	protected new int NumberOfChoices => m_choices.Count;

	public override object Value
	{
		get
		{
			EnsureChildControls();
			for (int i = 0; i < NumberOfChoices; i++)
			{
				if (m_radioButtonCollection[i].Checked)
				{
					return SPHttpUtility.HtmlDecode(m_radioButtonCollection[i].Text);
				}
			}
			if (m_radioButtonCollection[NumberOfChoices].Checked)
			{
				return base.FillInTextBoxControl.Text.Trim();
			}
			return null;
		}
		set
		{
			EnsureChildControls();
			SetFieldControlValue(value);
		}
	}

	protected override void RenderFieldForInput(HtmlTextWriter output)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "1");
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		for (int i = 0; i < NumberOfChoices; i++)
		{
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			m_radioButtonCollection[i].RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
		}
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		output.AddAttribute("onclick", "SetFocusOnControl('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.FillInTextBoxControl.ClientID) + "')", fEndode: false);
		m_radioButtonCollection[NumberOfChoices].RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		output.Write("&nbsp;&nbsp;&nbsp;");
		string value = "SetChoiceOption('" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_radioButtonCollection[NumberOfChoices].ClientID) + "')";
		output.AddAttribute("onclick", value, fEndode: false);
		output.AddAttribute("onkeypress", value, fEndode: false);
		output.AddAttribute("onpaste", value, fEndode: false);
		base.FillInTextBoxControl.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
		base.RenderValidationMessage(output);
		if (base.List.BaseTemplate == SPListTemplateType.Whereabouts)
		{
			string navigateUrl = Web.Url + "/" + base.List.Forms[PAGETYPE.PAGE_EDITFORM].Url + "?ID=" + Convert.ToString(base.ItemId, CultureInfo.InvariantCulture) + "&PersonalSetting=1";
			HyperLink hyperLink = new HyperLink();
			hyperLink.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("WAAddNewContactsOption"));
			hyperLink.NavigateUrl = navigateUrl;
			if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(Context.Request, "IsDlg")))
			{
				hyperLink.Attributes.Add("rel", "sp_DialogLinkInternal");
			}
			hyperLink.RenderControl(output);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsFieldValueCached)
		{
			base.CreateChildControls();
			return;
		}
		Controls.Clear();
		if (base.List.BaseTemplate == SPListTemplateType.Whereabouts && ListItem != null && ListItem["Name"] != null && Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo) && base.ControlMode != SPControlMode.New)
		{
			string text = ListItem["Name"].ToString();
			int id = Convert.ToInt32(text.Substring(0, text.IndexOf(";#", StringComparison.OrdinalIgnoreCase)), CultureInfo.InvariantCulture);
			SPUser byID = Web.SiteUsers.GetByID(id);
			if ((byID != null) & !string.IsNullOrEmpty(byID.Email))
			{
				m_choices.Add(byID.Email);
			}
			if (ListItem["MyContactInfo1"] != null)
			{
				m_choices.Add(Convert.ToString(ListItem["MyContactInfo1"], CultureInfo.InvariantCulture));
			}
			if (ListItem["MyContactInfo2"] != null)
			{
				m_choices.Add(Convert.ToString(ListItem["MyContactInfo2"], CultureInfo.InvariantCulture));
			}
			if (ListItem["MyContactInfo3"] != null)
			{
				m_choices.Add(Convert.ToString(ListItem["MyContactInfo3"], CultureInfo.InvariantCulture));
			}
			if (ListItem["MyContactInfo4"] != null)
			{
				m_choices.Add(Convert.ToString(ListItem["MyContactInfo4"], CultureInfo.InvariantCulture));
			}
			if (ListItem["MyContactInfo5"] != null)
			{
				m_choices.Add(Convert.ToString(ListItem["MyContactInfo5"], CultureInfo.InvariantCulture));
			}
		}
		m_radioButtonCollection = new RadioButton[NumberOfChoices + 1];
		string text2;
		RadioButton radioButton;
		for (int i = 0; i < NumberOfChoices; i++)
		{
			text2 = (string)m_choices[i];
			radioButton = new RadioButton();
			radioButton.Text = SPHttpUtility.HtmlEncode(text2);
			radioButton.ToolTip = text2;
			radioButton.CssClass = "ms-RadioText";
			radioButton.GroupName = "RadioButtons";
			Controls.Add(radioButton);
			m_radioButtonCollection[i] = radioButton;
		}
		text2 = FillInOptionText;
		radioButton = new RadioButton();
		radioButton.Text = SPHttpUtility.HtmlEncode(text2);
		radioButton.ToolTip = text2;
		radioButton.CssClass = "ms-RadioText";
		radioButton.GroupName = "RadioButtons";
		Controls.Add(radioButton);
		m_radioButtonCollection[NumberOfChoices] = radioButton;
		Controls.Add(base.FillInTextBoxControl);
		SetFieldControlValue(ItemFieldValue);
		if (base.List.BaseTemplate != SPListTemplateType.Whereabouts)
		{
			radioButton.Enabled = false;
			base.FillInTextBoxControl.Enabled = false;
		}
	}

	private void SetFieldControlValue(object value)
	{
		if (m_value == value && m_hasValueSet)
		{
			return;
		}
		m_value = value;
		m_hasValueSet = true;
		bool flag = true;
		for (int i = 0; i < NumberOfChoices; i++)
		{
			string text = (string)m_choices[i];
			if (text == (string)ItemFieldValue)
			{
				m_radioButtonCollection[i].Checked = true;
				flag = false;
			}
		}
		if (flag)
		{
			m_radioButtonCollection[NumberOfChoices].Checked = true;
			base.FillInTextBoxControl.Text = (string)ItemFieldValue;
		}
	}
}
