using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RadioButtonChoiceField : BaseChoiceField
{
	private RadioButton[] m_radioButtonCollection;

	private object m_value;

	private bool m_hasValueSet;

	public override object Value
	{
		get
		{
			EnsureChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				return ItemFieldValue;
			}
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
				output.Write("&#160;&#160;&#160;");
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
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		if (!base.InDesign)
		{
			EnsureChildControls();
			if (m_radioButtonCollection[0] != null)
			{
				m_radioButtonCollection[0].Focus();
			}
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

	internal void SetFirstFieldForNextPage()
	{
		EnsureChildControls();
		SPFieldChoice sPFieldChoice = (SPFieldChoice)Field;
		if (sPFieldChoice == null)
		{
			return;
		}
		if (sPFieldChoice.FillInChoice && m_radioButtonCollection[base.NumberOfChoices].Checked)
		{
			if (sPFieldChoice.FillinChoiceJumpTo != null)
			{
				base.ItemContext.FormContext.NextFieldName = sPFieldChoice.FillinChoiceJumpTo;
			}
			return;
		}
		for (int i = 0; i < base.NumberOfChoices; i++)
		{
			if (m_radioButtonCollection[i].Checked)
			{
				if (sPFieldChoice.ChoicesJumpTo[i] != null)
				{
					base.ItemContext.FormContext.NextFieldName = sPFieldChoice.ChoicesJumpTo[i];
				}
				break;
			}
		}
	}
}
