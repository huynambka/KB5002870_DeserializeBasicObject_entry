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

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003595 RID: 13717
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WhereaboutEditField : WhereaboutsChoiceFieldBase
	{
		// Token: 0x1700A3CA RID: 41930
		// (get) Token: 0x0601FE4F RID: 130639 RVA: 0x00B0D888 File Offset: 0x00B0BA88
		// (set) Token: 0x0601FE50 RID: 130640 RVA: 0x00B0D90D File Offset: 0x00B0BB0D
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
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

		// Token: 0x0601FE51 RID: 130641 RVA: 0x00B0D91C File Offset: 0x00B0BB1C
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
				output.Write("&nbsp;&nbsp;&nbsp;");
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
			string text2 = string.Concat(new string[]
			{
				this.Web.Url,
				"/",
				base.List.Forms[PAGETYPE.PAGE_EDITFORM].Url,
				"?ID=",
				Convert.ToString(base.ItemId, CultureInfo.InvariantCulture),
				"&PersonalSetting=1"
			});
			HyperLink hyperLink = new HyperLink();
			hyperLink.Text = SPHttpUtility.NoEncode(SPResource.GetString("WAAddNewWhereaboutsOption", new object[0]));
			hyperLink.NavigateUrl = text2;
			if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(this.Context.Request, "IsDlg")))
			{
				hyperLink.Attributes.Add("rel", "sp_DialogLinkInternal");
			}
			hyperLink.RenderControl(output);
		}

		// Token: 0x0601FE52 RID: 130642 RVA: 0x00B0DB54 File Offset: 0x00B0BD54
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
			GroupBoardUtility.AddDefaultChoices(spfieldChoice.Choices);
			if (base.List.BaseTemplate == SPListTemplateType.Whereabouts && base.ControlMode != SPControlMode.New)
			{
				GroupBoardUtility.AddMyWhereaboutsChoices(this.ListItem, spfieldChoice.Choices);
			}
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

		// Token: 0x0601FE53 RID: 130643 RVA: 0x00B0DCC4 File Offset: 0x00B0BEC4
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
	}
}
