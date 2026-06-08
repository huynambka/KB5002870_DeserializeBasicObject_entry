using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022A8 RID: 8872
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DropDownChoiceField : BaseChoiceField
	{
		// Token: 0x1700679B RID: 26523
		// (get) Token: 0x06015C8C RID: 89228 RVA: 0x008580CC File Offset: 0x008562CC
		// (set) Token: 0x06015C8D RID: 89229 RVA: 0x0085814C File Offset: 0x0085634C
		public override object Value
		{
			get
			{
				if (base.ControlMode == SPControlMode.Display)
				{
					return this.ItemFieldValue;
				}
				SPFieldChoice spfieldChoice = (SPFieldChoice)this.Field;
				if (spfieldChoice == null)
				{
					return null;
				}
				this.EnsureChildControls();
				if (!spfieldChoice.FillInChoice)
				{
					return this.m_dropList.SelectedValue;
				}
				if (this.m_radioButton1.Checked)
				{
					return this.m_dropList.SelectedValue;
				}
				if (this.m_radioButton2.Checked)
				{
					return base.FillInTextBoxControl.Text.Trim();
				}
				return null;
			}
			set
			{
				SPFieldChoice spfieldChoice = (SPFieldChoice)this.Field;
				if (spfieldChoice != null)
				{
					this.EnsureChildControls();
					if (this.m_dropList == null)
					{
						return;
					}
					if (value == null)
					{
						this.m_dropList.SelectedIndex = 0;
						if (spfieldChoice.FillInChoice)
						{
							this.m_radioButton1.Checked = true;
							return;
						}
					}
					else
					{
						string text = value.ToString();
						for (int i = 0; i < base.NumberOfChoices; i++)
						{
							if (text == spfieldChoice.Choices[i])
							{
								this.m_dropList.SelectedValue = value.ToString();
								if (spfieldChoice.FillInChoice)
								{
									this.m_radioButton1.Checked = true;
								}
								return;
							}
						}
						if (spfieldChoice.FillInChoice)
						{
							base.FillInTextBoxControl.Text = text;
							this.m_radioButton2.Checked = true;
							return;
						}
						this.m_dropList.SelectedIndex = 0;
					}
				}
			}
		}

		// Token: 0x1700679C RID: 26524
		// (get) Token: 0x06015C8E RID: 89230 RVA: 0x00858220 File Offset: 0x00856420
		internal DropDownList DropDownList
		{
			get
			{
				this.EnsureChildControls();
				return this.m_dropList;
			}
		}

		// Token: 0x06015C8F RID: 89231 RVA: 0x00858230 File Offset: 0x00856430
		protected override void RenderFieldForInput(HtmlTextWriter output)
		{
			SPFieldChoice spfieldChoice = (SPFieldChoice)this.Field;
			if (spfieldChoice == null)
			{
				return;
			}
			if (!spfieldChoice.FillInChoice)
			{
				this.m_dropList.RenderControl(output);
				output.Write("<br/>");
			}
			else
			{
				output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
				output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "1");
				output.RenderBeginTag(HtmlTextWriterTag.Table);
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				this.m_radioButton1.RenderControl(output);
				this.m_radioButtonLabel1.RenderControl(output);
				output.AddAttribute("onclick", "SetChoiceOption('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_radioButton1.ClientID) + "')", false);
				this.m_dropList.RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.AddAttribute("onclick", "SetFocusOnControl('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.FillInTextBoxControl.ClientID) + "')", false);
				this.m_radioButton2.RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.Write("&#160;&#160;&#160;");
				string text = "SetChoiceOption('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_radioButton2.ClientID) + "')";
				output.AddAttribute("onclick", text, false);
				output.AddAttribute("onfocus", text, false);
				base.FillInTextBoxControl.RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
			}
			base.RenderValidationMessage(output);
		}

		// Token: 0x1700679D RID: 26525
		// (get) Token: 0x06015C90 RID: 89232 RVA: 0x008583CC File Offset: 0x008565CC
		private ICollection DataSource
		{
			get
			{
				if (this.m_dataSource == null)
				{
					DataTable dataTable = new DataTable();
					dataTable.Locale = CultureInfo.InvariantCulture;
					dataTable.Columns.Add(new DataColumn("ValueField", typeof(string)));
					dataTable.Columns.Add(new DataColumn("TextField", typeof(string)));
					if (string.IsNullOrEmpty((string)this.ItemFieldValue))
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow[0] = string.Empty;
						dataRow[1] = string.Empty;
						dataTable.Rows.Add(dataRow);
						this.m_bHasBlankChoice = true;
					}
					for (int i = 0; i < base.NumberOfChoices; i++)
					{
						DataRow dataRow2 = dataTable.NewRow();
						dataRow2[0] = ((SPFieldChoice)this.Field).Choices[i];
						dataRow2[1] = dataRow2[0];
						dataTable.Rows.Add(dataRow2);
					}
					this.m_dataSource = new DataView(dataTable);
				}
				return this.m_dataSource;
			}
		}

		// Token: 0x06015C91 RID: 89233 RVA: 0x008584D8 File Offset: 0x008566D8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.EnsureChildControls();
			if (this.m_dropList != null)
			{
				this.m_dropList.Focus();
			}
		}

		// Token: 0x06015C92 RID: 89234 RVA: 0x008584FC File Offset: 0x008566FC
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
			this.m_dropList = new DropDownList();
			this.m_dropList.ID = "DropDownChoice";
			this.m_dropList.CssClass = "ms-RadioText";
			this.m_dropList.ToolTip = SPHttpUtility.NoEncode(base.FieldTitle);
			if (spfieldChoice.FillInChoice)
			{
				DropDownList dropList = this.m_dropList;
				dropList.ToolTip = dropList.ToolTip + ": " + SPHttpUtility.NoEncode(SPResource.GetString("DropDownChoiceDropDownToolTip", new object[0]));
			}
			this.m_dropList.DataSource = this.DataSource;
			this.m_dropList.DataValueField = "ValueField";
			this.m_dropList.DataTextField = "TextField";
			this.m_dropList.DataBind();
			this.Controls.Add(this.m_dropList);
			if (spfieldChoice.FillInChoice)
			{
				this.m_radioButton1 = new RadioButton();
				this.m_radioButton1.ID = "DropDownButton";
				this.m_radioButton1.GroupName = "FillInButton";
				this.m_radioButton1.ToolTip = SPHttpUtility.NoEncode(base.FieldTitle + ": " + SPResource.GetString("DropDownChoiceButtonToolTip", new object[0]));
				this.Controls.Add(this.m_radioButton1);
				this.m_radioButtonLabel1 = new HtmlGenericControl("label");
				this.m_radioButtonLabel1.Attributes["class"] = "ms-hidden";
				this.m_radioButtonLabel1.Attributes["for"] = this.m_radioButton1.ClientID;
				this.m_radioButtonLabel1.InnerHtml = SPHttpUtility.HtmlEncode(spfieldChoice.Title + ": " + SPResource.GetString("DropDownChoiceButtonToolTip", new object[0]));
				this.Controls.Add(this.m_radioButtonLabel1);
				this.m_radioButton2 = new RadioButton();
				this.m_radioButton2.ID = "FillInButton";
				this.m_radioButton2.Text = SPHttpUtility.HtmlEncode(this.FillInOptionText);
				this.m_radioButton2.ToolTip = SPHttpUtility.NoEncode(base.FieldTitle + ": " + this.FillInOptionText);
				this.m_radioButton2.CssClass = "ms-RadioText";
				this.m_radioButton2.GroupName = "FillInButton";
				this.Controls.Add(this.m_radioButton2);
				this.Controls.Add(base.FillInTextBoxControl);
			}
			if (this.Page == null || !this.Page.IsPostBack)
			{
				this.m_dropList.SelectedIndex = 0;
				if (spfieldChoice.FillInChoice)
				{
					this.m_radioButton1.Checked = true;
				}
			}
		}

		// Token: 0x06015C93 RID: 89235 RVA: 0x008587DC File Offset: 0x008569DC
		private void SetFirstFieldForDropDown(SPFieldChoice fld)
		{
			int num = this.m_dropList.SelectedIndex;
			if (this.m_bHasBlankChoice)
			{
				if (num == 0)
				{
					return;
				}
				num--;
			}
			if (fld.ChoicesJumpTo[num] != null)
			{
				base.ItemContext.FormContext.NextFieldName = fld.ChoicesJumpTo[num];
			}
		}

		// Token: 0x06015C94 RID: 89236 RVA: 0x00858830 File Offset: 0x00856A30
		internal void SetFirstFieldForNextPage()
		{
			this.EnsureChildControls();
			SPFieldChoice spfieldChoice = (SPFieldChoice)this.Field;
			if (spfieldChoice == null)
			{
				return;
			}
			if (spfieldChoice.FillInChoice)
			{
				if (this.m_radioButton1.Checked)
				{
					this.SetFirstFieldForDropDown(spfieldChoice);
				}
				if (this.m_radioButton2.Checked && spfieldChoice.FillinChoiceJumpTo != null)
				{
					base.ItemContext.FormContext.NextFieldName = spfieldChoice.FillinChoiceJumpTo;
					return;
				}
			}
			else
			{
				this.SetFirstFieldForDropDown(spfieldChoice);
			}
		}

		// Token: 0x0400E035 RID: 57397
		private DropDownList m_dropList;

		// Token: 0x0400E036 RID: 57398
		private RadioButton m_radioButton1;

		// Token: 0x0400E037 RID: 57399
		private RadioButton m_radioButton2;

		// Token: 0x0400E038 RID: 57400
		private HtmlGenericControl m_radioButtonLabel1;

		// Token: 0x0400E039 RID: 57401
		private bool m_bHasBlankChoice;

		// Token: 0x0400E03A RID: 57402
		private DataView m_dataSource;
	}
}
