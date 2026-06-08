using System;
using System.Collections;
using System.Security.Permissions;
using System.Text;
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
public class CheckBoxChoiceField : BaseChoiceField
{
	private CheckBox[] m_checkboxCollection;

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
			SPFieldMultiChoice sPFieldMultiChoice = (SPFieldMultiChoice)Field;
			if (sPFieldMultiChoice == null)
			{
				return null;
			}
			SPFieldMultiChoiceValue sPFieldMultiChoiceValue = new SPFieldMultiChoiceValue();
			for (int i = 0; i < base.NumberOfChoices; i++)
			{
				if (m_checkboxCollection[i].Checked)
				{
					sPFieldMultiChoiceValue.Add(SPHttpUtility.HtmlDecode(m_checkboxCollection[i].Text));
				}
			}
			if (sPFieldMultiChoice.FillInChoice && m_checkboxCollection[base.NumberOfChoices].Checked)
			{
				sPFieldMultiChoiceValue.Add(base.FillInTextBoxControl.Text.Trim());
			}
			return sPFieldMultiChoiceValue;
		}
		set
		{
			EnsureChildControls();
			SetFieldControlValue(value);
		}
	}

	protected override void RenderFieldForInput(HtmlTextWriter output)
	{
		SPFieldMultiChoice sPFieldMultiChoice = (SPFieldMultiChoice)Field;
		if (sPFieldMultiChoice != null)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "1");
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			for (int i = 0; i < base.NumberOfChoices; i++)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				m_checkboxCollection[i].RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
			}
			if (sPFieldMultiChoice.FillInChoice)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.AddAttribute("onclick", "ChangeFillinTextTabindex('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.FillInTextBoxControl.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_checkboxCollection[base.NumberOfChoices].ClientID) + "')", fEndode: false);
				m_checkboxCollection[base.NumberOfChoices].RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.Write("&#160;&#160;&#160;");
				string value = "SetChoiceOption('" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_checkboxCollection[base.NumberOfChoices].ClientID) + "')";
				output.AddAttribute("onclick", value, fEndode: false);
				output.AddAttribute("onfocus", value, fEndode: false);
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
			if (m_checkboxCollection[0] != null)
			{
				m_checkboxCollection[0].Focus();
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
		SPFieldMultiChoice sPFieldMultiChoice = (SPFieldMultiChoice)Field;
		if (sPFieldMultiChoice == null)
		{
			return;
		}
		if (base.ControlMode == SPControlMode.Display)
		{
			base.CreateChildControls();
			return;
		}
		Controls.Clear();
		m_checkboxCollection = new CheckBox[base.NumberOfChoices + 1];
		for (int i = 0; i < base.NumberOfChoices; i++)
		{
			string text = sPFieldMultiChoice.Choices[i];
			CheckBox checkBox = new CheckBox();
			checkBox.Text = SPHttpUtility.HtmlEncode(text);
			checkBox.ToolTip = text;
			checkBox.TabIndex = TabIndex;
			checkBox.CssClass = "ms-RadioText";
			Controls.Add(checkBox);
			m_checkboxCollection[i] = checkBox;
		}
		if (sPFieldMultiChoice.FillInChoice)
		{
			string text = FillInOptionText;
			CheckBox checkBox2 = new CheckBox();
			checkBox2.Text = SPHttpUtility.HtmlEncode(text);
			checkBox2.ToolTip = text;
			checkBox2.TabIndex = TabIndex;
			checkBox2.CssClass = "ms-RadioText";
			Controls.Add(checkBox2);
			m_checkboxCollection[base.NumberOfChoices] = checkBox2;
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
		if (!(Field is SPFieldMultiChoice sPFieldMultiChoice))
		{
			return;
		}
		SPFieldMultiChoiceValue sPFieldMultiChoiceValue;
		if (ItemFieldValue == null)
		{
			sPFieldMultiChoiceValue = new SPFieldMultiChoiceValue();
		}
		else if (ItemFieldValue is string)
		{
			sPFieldMultiChoiceValue = new SPFieldMultiChoiceValue((string)ItemFieldValue);
		}
		else
		{
			if (!(ItemFieldValue is SPFieldMultiChoiceValue))
			{
				throw new ArgumentException();
			}
			sPFieldMultiChoiceValue = (SPFieldMultiChoiceValue)ItemFieldValue;
		}
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < sPFieldMultiChoiceValue.Count; i++)
		{
			arrayList.Add(sPFieldMultiChoiceValue[i]);
		}
		string text;
		for (int i = 0; i < base.NumberOfChoices; i++)
		{
			text = sPFieldMultiChoice.Choices[i];
			for (int j = 0; j < arrayList.Count; j++)
			{
				if ((string)arrayList[j] == text)
				{
					m_checkboxCollection[i].Checked = true;
					arrayList.Remove(text);
				}
			}
		}
		if (!sPFieldMultiChoice.FillInChoice)
		{
			return;
		}
		text = FillInOptionText;
		if (arrayList.Count <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(255);
		for (int i = 0; i < arrayList.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(SPFieldMultiChoiceValue.Delimiter);
			}
			stringBuilder.Append(arrayList[i]);
		}
		m_checkboxCollection[base.NumberOfChoices].Checked = true;
		base.FillInTextBoxControl.TabIndex = 0;
		base.FillInTextBoxControl.Text = stringBuilder.ToString();
	}
}
