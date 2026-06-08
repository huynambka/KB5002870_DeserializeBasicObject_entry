using System;
using System.Collections;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022A9 RID: 8873
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CheckBoxChoiceField : BaseChoiceField
	{
		// Token: 0x1700679E RID: 26526
		// (get) Token: 0x06015C96 RID: 89238 RVA: 0x008588AC File Offset: 0x00856AAC
		// (set) Token: 0x06015C97 RID: 89239 RVA: 0x00858951 File Offset: 0x00856B51
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				if (base.ControlMode == SPControlMode.Display)
				{
					return this.ItemFieldValue;
				}
				SPFieldMultiChoice spfieldMultiChoice = (SPFieldMultiChoice)this.Field;
				if (spfieldMultiChoice == null)
				{
					return null;
				}
				SPFieldMultiChoiceValue spfieldMultiChoiceValue = new SPFieldMultiChoiceValue();
				for (int i = 0; i < base.NumberOfChoices; i++)
				{
					if (this.m_checkboxCollection[i].Checked)
					{
						spfieldMultiChoiceValue.Add(SPHttpUtility.HtmlDecode(this.m_checkboxCollection[i].Text));
					}
				}
				if (spfieldMultiChoice.FillInChoice && this.m_checkboxCollection[base.NumberOfChoices].Checked)
				{
					spfieldMultiChoiceValue.Add(base.FillInTextBoxControl.Text.Trim());
				}
				return spfieldMultiChoiceValue;
			}
			set
			{
				this.EnsureChildControls();
				this.SetFieldControlValue(value);
			}
		}

		// Token: 0x06015C98 RID: 89240 RVA: 0x00858960 File Offset: 0x00856B60
		protected override void RenderFieldForInput(HtmlTextWriter output)
		{
			SPFieldMultiChoice spfieldMultiChoice = (SPFieldMultiChoice)this.Field;
			if (spfieldMultiChoice == null)
			{
				return;
			}
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "1");
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			for (int i = 0; i < base.NumberOfChoices; i++)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				this.m_checkboxCollection[i].RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
			}
			if (spfieldMultiChoice.FillInChoice)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.AddAttribute("onclick", string.Concat(new string[]
				{
					"ChangeFillinTextTabindex('",
					SPHttpUtility.EcmaScriptStringLiteralEncode(base.FillInTextBoxControl.ClientID),
					"','",
					SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_checkboxCollection[base.NumberOfChoices].ClientID),
					"')"
				}), false);
				this.m_checkboxCollection[base.NumberOfChoices].RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.Write("&#160;&#160;&#160;");
				string text = "SetChoiceOption('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_checkboxCollection[base.NumberOfChoices].ClientID) + "')";
				output.AddAttribute("onclick", text, false);
				output.AddAttribute("onfocus", text, false);
				base.FillInTextBoxControl.RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.RenderEndTag();
			base.RenderValidationMessage(output);
		}

		// Token: 0x06015C99 RID: 89241 RVA: 0x00858AF1 File Offset: 0x00856CF1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.EnsureChildControls();
			if (this.m_checkboxCollection[0] != null)
			{
				this.m_checkboxCollection[0].Focus();
			}
		}

		// Token: 0x06015C9A RID: 89242 RVA: 0x00858B1C File Offset: 0x00856D1C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			SPFieldMultiChoice spfieldMultiChoice = (SPFieldMultiChoice)this.Field;
			if (spfieldMultiChoice == null)
			{
				return;
			}
			if (base.ControlMode == SPControlMode.Display)
			{
				base.CreateChildControls();
				return;
			}
			this.Controls.Clear();
			this.m_checkboxCollection = new CheckBox[base.NumberOfChoices + 1];
			for (int i = 0; i < base.NumberOfChoices; i++)
			{
				string text = spfieldMultiChoice.Choices[i];
				CheckBox checkBox = new CheckBox();
				checkBox.Text = SPHttpUtility.HtmlEncode(text);
				checkBox.ToolTip = text;
				checkBox.TabIndex = this.TabIndex;
				checkBox.CssClass = "ms-RadioText";
				this.Controls.Add(checkBox);
				this.m_checkboxCollection[i] = checkBox;
			}
			if (spfieldMultiChoice.FillInChoice)
			{
				string text = this.FillInOptionText;
				CheckBox checkBox2 = new CheckBox();
				checkBox2.Text = SPHttpUtility.HtmlEncode(text);
				checkBox2.ToolTip = text;
				checkBox2.TabIndex = this.TabIndex;
				checkBox2.CssClass = "ms-RadioText";
				this.Controls.Add(checkBox2);
				this.m_checkboxCollection[base.NumberOfChoices] = checkBox2;
				this.Controls.Add(base.FillInTextBoxControl);
			}
			this.SetFieldControlValue(this.ItemFieldValue);
		}

		// Token: 0x06015C9B RID: 89243 RVA: 0x00858C58 File Offset: 0x00856E58
		private void SetFieldControlValue(object value)
		{
			if (this.m_value == value && this.m_hasValueSet)
			{
				return;
			}
			this.m_value = value;
			this.m_hasValueSet = true;
			SPFieldMultiChoice spfieldMultiChoice = this.Field as SPFieldMultiChoice;
			if (spfieldMultiChoice == null)
			{
				return;
			}
			SPFieldMultiChoiceValue spfieldMultiChoiceValue;
			if (this.ItemFieldValue == null)
			{
				spfieldMultiChoiceValue = new SPFieldMultiChoiceValue();
			}
			else if (this.ItemFieldValue is string)
			{
				spfieldMultiChoiceValue = new SPFieldMultiChoiceValue((string)this.ItemFieldValue);
			}
			else
			{
				if (!(this.ItemFieldValue is SPFieldMultiChoiceValue))
				{
					throw new ArgumentException();
				}
				spfieldMultiChoiceValue = (SPFieldMultiChoiceValue)this.ItemFieldValue;
			}
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < spfieldMultiChoiceValue.Count; i++)
			{
				arrayList.Add(spfieldMultiChoiceValue[i]);
			}
			for (int i = 0; i < base.NumberOfChoices; i++)
			{
				string text = spfieldMultiChoice.Choices[i];
				for (int j = 0; j < arrayList.Count; j++)
				{
					if ((string)arrayList[j] == text)
					{
						this.m_checkboxCollection[i].Checked = true;
						arrayList.Remove(text);
					}
				}
			}
			if (spfieldMultiChoice.FillInChoice)
			{
				string text = this.FillInOptionText;
				if (arrayList.Count > 0)
				{
					StringBuilder stringBuilder = new StringBuilder(255);
					for (int i = 0; i < arrayList.Count; i++)
					{
						if (i > 0)
						{
							stringBuilder.Append(SPFieldMultiChoiceValue.Delimiter);
						}
						stringBuilder.Append(arrayList[i]);
					}
					this.m_checkboxCollection[base.NumberOfChoices].Checked = true;
					base.FillInTextBoxControl.TabIndex = 0;
					base.FillInTextBoxControl.Text = stringBuilder.ToString();
				}
			}
		}

		// Token: 0x0400E03B RID: 57403
		private CheckBox[] m_checkboxCollection;

		// Token: 0x0400E03C RID: 57404
		private object m_value;

		// Token: 0x0400E03D RID: 57405
		private bool m_hasValueSet;
	}
}
