using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WhereaboutEditField : WhereaboutsChoiceFieldBase
{
	public override object Value
	{
		get
		{
			EnsureChildControls();
			for (int i = 0; i < base.NumberOfChoices; i++)
			{
				if (m_radioButtonCollection[i].Checked)
				{
					return SPHttpUtility.HtmlDecode(m_radioButtonCollection[i].Text);
				}
			}
			SPFieldChoice sPFieldChoice = (SPFieldChoice)Field;
			if (sPFieldChoice == null)
			{
				return null;
			}
			if (sPFieldChoice.FillInChoice && m_radioButtonCollection[base.NumberOfChoices].Checked)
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
		SPFieldChoice sPFieldChoice = (SPFieldChoice)Field;
		if (sPFieldChoice != null)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "1");
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			for (int i = 0; i < base.NumberOfChoices; i++)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				m_radioButtonCollection[i].RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
			}
			if (sPFieldChoice.FillInChoice)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.AddAttribute("onclick", "SetFocusOnControl('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.FillInTextBoxControl.ClientID) + "')", fEndode: false);
				m_radioButtonCollection[base.NumberOfChoices].RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.Write("&nbsp;&nbsp;&nbsp;");
				string value = "SetChoiceOption('" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_radioButtonCollection[base.NumberOfChoices].ClientID) + "')";
				output.AddAttribute("onclick", value, fEndode: false);
				output.AddAttribute("onkeypress", value, fEndode: false);
				output.AddAttribute("onpaste", value, fEndode: false);
				base.FillInTextBoxControl.RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.RenderEndTag();
			base.RenderValidationMessage(output);
			string navigateUrl = Web.Url + "/" + base.List.Forms[PAGETYPE.PAGE_EDITFORM].Url + "?ID=" + Convert.ToString(base.ItemId, CultureInfo.InvariantCulture) + "&PersonalSetting=1";
			HyperLink hyperLink = new HyperLink();
			hyperLink.Text = SPHttpUtility.NoEncode(SPResource.GetString("WAAddNewWhereaboutsOption"));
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
		SPFieldChoice sPFieldChoice = (SPFieldChoice)Field;
		if (sPFieldChoice == null)
		{
			return;
		}
		if (base.ControlMode == SPControlMode.Display)
		{
			base.CreateChildControls();
			return;
		}
		Controls.Clear();
		GroupBoardUtility.AddDefaultChoices(sPFieldChoice.Choices);
		if (base.List.BaseTemplate == SPListTemplateType.Whereabouts && base.ControlMode != SPControlMode.New)
		{
			GroupBoardUtility.AddMyWhereaboutsChoices(ListItem, sPFieldChoice.Choices);
		}
		m_radioButtonCollection = new RadioButton[base.NumberOfChoices + 1];
		for (int i = 0; i < base.NumberOfChoices; i++)
		{
			string text = sPFieldChoice.Choices[i];
			RadioButton radioButton = new RadioButton();
			radioButton.Text = SPHttpUtility.HtmlEncode(text);
			radioButton.ToolTip = text;
			radioButton.CssClass = "ms-RadioText";
			radioButton.GroupName = "RadioButtons";
			Controls.Add(radioButton);
			m_radioButtonCollection[i] = radioButton;
		}
		if (sPFieldChoice.FillInChoice)
		{
			string text = FillInOptionText;
			RadioButton radioButton2 = new RadioButton();
			radioButton2.Text = SPHttpUtility.HtmlEncode(text);
			radioButton2.ToolTip = text;
			radioButton2.CssClass = "ms-RadioText";
			radioButton2.GroupName = "RadioButtons";
			Controls.Add(radioButton2);
			m_radioButtonCollection[base.NumberOfChoices] = radioButton2;
			Controls.Add(base.FillInTextBoxControl);
		}
		SetFieldControlValue(ItemFieldValue);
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
		SPFieldChoice sPFieldChoice = (SPFieldChoice)Field;
		if (sPFieldChoice == null)
		{
			return;
		}
		for (int i = 0; i < base.NumberOfChoices; i++)
		{
			string text = sPFieldChoice.Choices[i];
			if (text == (string)ItemFieldValue)
			{
				m_radioButtonCollection[i].Checked = true;
				flag = false;
			}
		}
		if (sPFieldChoice.FillInChoice && flag)
		{
			m_radioButtonCollection[base.NumberOfChoices].Checked = true;
			base.FillInTextBoxControl.Text = (string)ItemFieldValue;
		}
	}
}
