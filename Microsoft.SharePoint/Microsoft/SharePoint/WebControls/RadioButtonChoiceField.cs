using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022A7 RID: 8871
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class RadioButtonChoiceField : BaseChoiceField
	{
		// Token: 0x1700679A RID: 26522
		// (get) Token: 0x06015C84 RID: 89220 RVA: 0x00857BF4 File Offset: 0x00855DF4
		// (set) Token: 0x06015C85 RID: 89221 RVA: 0x00857C89 File Offset: 0x00855E89
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				if (base.ControlMode == SPControlMode.Display)
				{
					return this.ItemFieldValue;
				}
				for (int i = 0; i < base.NumberOfChoices; i++)
				{
					if (this.m_radioButtonCollection[i].Checked)
					{
						return SPHttpUtility.HtmlDecode(this.m_radioButtonCollection[i].Text);
					}
				}
				SPFieldChoice spfieldChoice = (SPFieldChoice)this.Field;
				if (spfieldChoice == null)
				{
					return null;
				}
				if (spfieldChoice.FillInChoice && this.m_radioButtonCollection[base.NumberOfChoices].Checked)
				{
					return base.FillInTextBoxControl.Text.Trim();
				}
				return null;
			}
			set
			{
				this.EnsureChildControls();
				this.SetFieldControlValue(value);
			}
		}

		// Token: 0x06015C86 RID: 89222 RVA: 0x00857C98 File Offset: 0x00855E98
		protected override void RenderFieldForInput(HtmlTextWriter output)
		{
			SPFieldChoice spfieldChoice = (SPFieldChoice)this.Field;
			if (spfieldChoice == null)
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
				this.m_radioButtonCollection[i].RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
			}
			if (spfieldChoice.FillInChoice)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.AddAttribute("onclick", "SetFocusOnControl('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.FillInTextBoxControl.ClientID) + "')", false);
				this.m_radioButtonCollection[base.NumberOfChoices].RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.Write("&#160;&#160;&#160;");
				string text = "SetChoiceOption('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_radioButtonCollection[base.NumberOfChoices].ClientID) + "')";
				output.AddAttribute("onclick", text, false);
				output.AddAttribute("onkeypress", text, false);
				output.AddAttribute("onpaste", text, false);
				base.FillInTextBoxControl.RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.RenderEndTag();
			base.RenderValidationMessage(output);
		}

		// Token: 0x06015C87 RID: 89223 RVA: 0x00857E03 File Offset: 0x00856003
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.EnsureChildControls();
			if (this.m_radioButtonCollection[0] != null)
			{
				this.m_radioButtonCollection[0].Focus();
			}
		}

		// Token: 0x06015C88 RID: 89224 RVA: 0x00857E2C File Offset: 0x0085602C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			SPFieldChoice spfieldChoice = (SPFieldChoice)this.Field;
			if (spfieldChoice == null)
			{
				return;
			}
			if (base.ControlMode == SPControlMode.Display)
			{
				base.CreateChildControls();
				return;
			}
			this.Controls.Clear();
			this.m_radioButtonCollection = new RadioButton[base.NumberOfChoices + 1];
			for (int i = 0; i < base.NumberOfChoices; i++)
			{
				string text = spfieldChoice.Choices[i];
				RadioButton radioButton = new RadioButton();
				radioButton.Text = SPHttpUtility.HtmlEncode(text);
				radioButton.ToolTip = text;
				radioButton.CssClass = "ms-RadioText";
				radioButton.GroupName = "RadioButtons";
				this.Controls.Add(radioButton);
				this.m_radioButtonCollection[i] = radioButton;
			}
			if (spfieldChoice.FillInChoice)
			{
				string text = this.FillInOptionText;
				RadioButton radioButton2 = new RadioButton();
				radioButton2.Text = SPHttpUtility.HtmlEncode(text);
				radioButton2.ToolTip = text;
				radioButton2.CssClass = "ms-RadioText";
				radioButton2.GroupName = "RadioButtons";
				this.Controls.Add(radioButton2);
				this.m_radioButtonCollection[base.NumberOfChoices] = radioButton2;
				this.Controls.Add(base.FillInTextBoxControl);
			}
			this.SetFieldControlValue(this.ItemFieldValue);
		}

		// Token: 0x06015C89 RID: 89225 RVA: 0x00857F64 File Offset: 0x00856164
		private void SetFieldControlValue(object value)
		{
			if (this.m_value == value && this.m_hasValueSet)
			{
				return;
			}
			this.m_value = value;
			this.m_hasValueSet = true;
			bool flag = true;
			SPFieldChoice spfieldChoice = (SPFieldChoice)this.Field;
			if (spfieldChoice == null)
			{
				return;
			}
			for (int i = 0; i < base.NumberOfChoices; i++)
			{
				string text = spfieldChoice.Choices[i];
				if (text == (string)this.ItemFieldValue)
				{
					this.m_radioButtonCollection[i].Checked = true;
					flag = false;
				}
			}
			if (spfieldChoice.FillInChoice && flag)
			{
				this.m_radioButtonCollection[base.NumberOfChoices].Checked = true;
				base.FillInTextBoxControl.Text = (string)this.ItemFieldValue;
			}
		}

		// Token: 0x06015C8A RID: 89226 RVA: 0x00858018 File Offset: 0x00856218
		internal void SetFirstFieldForNextPage()
		{
			this.EnsureChildControls();
			SPFieldChoice spfieldChoice = (SPFieldChoice)this.Field;
			if (spfieldChoice == null)
			{
				return;
			}
			if (spfieldChoice.FillInChoice && this.m_radioButtonCollection[base.NumberOfChoices].Checked)
			{
				if (spfieldChoice.FillinChoiceJumpTo != null)
				{
					base.ItemContext.FormContext.NextFieldName = spfieldChoice.FillinChoiceJumpTo;
					return;
				}
			}
			else
			{
				int i = 0;
				while (i < base.NumberOfChoices)
				{
					if (this.m_radioButtonCollection[i].Checked)
					{
						if (spfieldChoice.ChoicesJumpTo[i] != null)
						{
							base.ItemContext.FormContext.NextFieldName = spfieldChoice.ChoicesJumpTo[i];
							return;
						}
						break;
					}
					else
					{
						i++;
					}
				}
			}
		}

		// Token: 0x0400E032 RID: 57394
		private RadioButton[] m_radioButtonCollection;

		// Token: 0x0400E033 RID: 57395
		private object m_value;

		// Token: 0x0400E034 RID: 57396
		private bool m_hasValueSet;
	}
}
