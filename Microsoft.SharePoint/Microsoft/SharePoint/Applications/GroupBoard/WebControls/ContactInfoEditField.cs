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

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003572 RID: 13682
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ContactInfoEditField : WhereaboutsChoiceFieldBase
	{
		// Token: 0x1700A37A RID: 41850
		// (get) Token: 0x0601FD4E RID: 130382 RVA: 0x00B08B5C File Offset: 0x00B06D5C
		protected new int NumberOfChoices
		{
			get
			{
				return this.m_choices.Count;
			}
		}

		// Token: 0x1700A37B RID: 41851
		// (get) Token: 0x0601FD4F RID: 130383 RVA: 0x00B08B6C File Offset: 0x00B06D6C
		// (set) Token: 0x0601FD50 RID: 130384 RVA: 0x00B08BD8 File Offset: 0x00B06DD8
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				for (int i = 0; i < this.NumberOfChoices; i++)
				{
					if (this.m_radioButtonCollection[i].Checked)
					{
						return SPHttpUtility.HtmlDecode(this.m_radioButtonCollection[i].Text);
					}
				}
				if (this.m_radioButtonCollection[this.NumberOfChoices].Checked)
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

		// Token: 0x0601FD51 RID: 130385 RVA: 0x00B08BE8 File Offset: 0x00B06DE8
		protected override void RenderFieldForInput(HtmlTextWriter output)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "1");
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			for (int i = 0; i < this.NumberOfChoices; i++)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				this.m_radioButtonCollection[i].RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.AddAttribute("onclick", "SetFocusOnControl('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.FillInTextBoxControl.ClientID) + "')", false);
			this.m_radioButtonCollection[this.NumberOfChoices].RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.Write("&nbsp;&nbsp;&nbsp;");
			string text = "SetChoiceOption('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_radioButtonCollection[this.NumberOfChoices].ClientID) + "')";
			output.AddAttribute("onclick", text, false);
			output.AddAttribute("onkeypress", text, false);
			output.AddAttribute("onpaste", text, false);
			base.FillInTextBoxControl.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			base.RenderValidationMessage(output);
			if (base.List.BaseTemplate == SPListTemplateType.Whereabouts)
			{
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
				hyperLink.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("WAAddNewContactsOption", new object[0]));
				hyperLink.NavigateUrl = text2;
				if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(this.Context.Request, "IsDlg")))
				{
					hyperLink.Attributes.Add("rel", "sp_DialogLinkInternal");
				}
				hyperLink.RenderControl(output);
			}
		}

		// Token: 0x0601FD52 RID: 130386 RVA: 0x00B08E18 File Offset: 0x00B07018
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			this.Controls.Clear();
			if (base.List.BaseTemplate == SPListTemplateType.Whereabouts && this.ListItem != null && this.ListItem["Name"] != null && this.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo) && base.ControlMode != SPControlMode.New)
			{
				string text = this.ListItem["Name"].ToString();
				int num = Convert.ToInt32(text.Substring(0, text.IndexOf(";#", StringComparison.OrdinalIgnoreCase)), CultureInfo.InvariantCulture);
				SPUser byID = this.Web.SiteUsers.GetByID(num);
				if ((byID != null) & !string.IsNullOrEmpty(byID.Email))
				{
					this.m_choices.Add(byID.Email);
				}
				if (this.ListItem["MyContactInfo1"] != null)
				{
					this.m_choices.Add(Convert.ToString(this.ListItem["MyContactInfo1"], CultureInfo.InvariantCulture));
				}
				if (this.ListItem["MyContactInfo2"] != null)
				{
					this.m_choices.Add(Convert.ToString(this.ListItem["MyContactInfo2"], CultureInfo.InvariantCulture));
				}
				if (this.ListItem["MyContactInfo3"] != null)
				{
					this.m_choices.Add(Convert.ToString(this.ListItem["MyContactInfo3"], CultureInfo.InvariantCulture));
				}
				if (this.ListItem["MyContactInfo4"] != null)
				{
					this.m_choices.Add(Convert.ToString(this.ListItem["MyContactInfo4"], CultureInfo.InvariantCulture));
				}
				if (this.ListItem["MyContactInfo5"] != null)
				{
					this.m_choices.Add(Convert.ToString(this.ListItem["MyContactInfo5"], CultureInfo.InvariantCulture));
				}
			}
			this.m_radioButtonCollection = new RadioButton[this.NumberOfChoices + 1];
			string text2;
			RadioButton radioButton;
			for (int i = 0; i < this.NumberOfChoices; i++)
			{
				text2 = (string)this.m_choices[i];
				radioButton = new RadioButton();
				radioButton.Text = SPHttpUtility.HtmlEncode(text2);
				radioButton.ToolTip = text2;
				radioButton.CssClass = "ms-RadioText";
				radioButton.GroupName = "RadioButtons";
				this.Controls.Add(radioButton);
				this.m_radioButtonCollection[i] = radioButton;
			}
			text2 = this.FillInOptionText;
			radioButton = new RadioButton();
			radioButton.Text = SPHttpUtility.HtmlEncode(text2);
			radioButton.ToolTip = text2;
			radioButton.CssClass = "ms-RadioText";
			radioButton.GroupName = "RadioButtons";
			this.Controls.Add(radioButton);
			this.m_radioButtonCollection[this.NumberOfChoices] = radioButton;
			this.Controls.Add(base.FillInTextBoxControl);
			this.SetFieldControlValue(this.ItemFieldValue);
			if (base.List.BaseTemplate != SPListTemplateType.Whereabouts)
			{
				radioButton.Enabled = false;
				base.FillInTextBoxControl.Enabled = false;
			}
		}

		// Token: 0x0601FD53 RID: 130387 RVA: 0x00B09138 File Offset: 0x00B07338
		private void SetFieldControlValue(object value)
		{
			if (this.m_value == value && this.m_hasValueSet)
			{
				return;
			}
			this.m_value = value;
			this.m_hasValueSet = true;
			bool flag = true;
			for (int i = 0; i < this.NumberOfChoices; i++)
			{
				string text = (string)this.m_choices[i];
				if (text == (string)this.ItemFieldValue)
				{
					this.m_radioButtonCollection[i].Checked = true;
					flag = false;
				}
			}
			if (flag)
			{
				this.m_radioButtonCollection[this.NumberOfChoices].Checked = true;
				base.FillInTextBoxControl.Text = (string)this.ItemFieldValue;
			}
		}

		// Token: 0x04019FBC RID: 106428
		private ArrayList m_choices = new ArrayList();

		// Token: 0x04019FBD RID: 106429
		private new object m_value;

		// Token: 0x04019FBE RID: 106430
		private new bool m_hasValueSet;
	}
}
