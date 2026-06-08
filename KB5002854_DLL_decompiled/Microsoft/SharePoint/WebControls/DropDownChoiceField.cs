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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DropDownChoiceField : BaseChoiceField
{
	private DropDownList m_dropList;

	private RadioButton m_radioButton1;

	private RadioButton m_radioButton2;

	private HtmlGenericControl m_radioButtonLabel1;

	private bool m_bHasBlankChoice;

	private DataView m_dataSource;

	public override object Value
	{
		get
		{
			if (base.ControlMode == SPControlMode.Display)
			{
				return ItemFieldValue;
			}
			SPFieldChoice sPFieldChoice = (SPFieldChoice)Field;
			if (sPFieldChoice == null)
			{
				return null;
			}
			EnsureChildControls();
			if (sPFieldChoice.FillInChoice)
			{
				if (m_radioButton1.Checked)
				{
					return m_dropList.SelectedValue;
				}
				if (m_radioButton2.Checked)
				{
					return base.FillInTextBoxControl.Text.Trim();
				}
				return null;
			}
			return m_dropList.SelectedValue;
		}
		set
		{
			SPFieldChoice sPFieldChoice = (SPFieldChoice)Field;
			if (sPFieldChoice == null)
			{
				return;
			}
			EnsureChildControls();
			if (m_dropList == null)
			{
				return;
			}
			if (value == null)
			{
				m_dropList.SelectedIndex = 0;
				if (sPFieldChoice.FillInChoice)
				{
					m_radioButton1.Checked = true;
				}
				return;
			}
			string text = value.ToString();
			for (int i = 0; i < base.NumberOfChoices; i++)
			{
				if (text == sPFieldChoice.Choices[i])
				{
					m_dropList.SelectedValue = value.ToString();
					if (sPFieldChoice.FillInChoice)
					{
						m_radioButton1.Checked = true;
					}
					return;
				}
			}
			if (sPFieldChoice.FillInChoice)
			{
				base.FillInTextBoxControl.Text = text;
				m_radioButton2.Checked = true;
			}
			else
			{
				m_dropList.SelectedIndex = 0;
			}
		}
	}

	internal DropDownList DropDownList
	{
		get
		{
			EnsureChildControls();
			return m_dropList;
		}
	}

	private ICollection DataSource
	{
		get
		{
			if (m_dataSource == null)
			{
				DataTable dataTable = new DataTable();
				dataTable.Locale = CultureInfo.InvariantCulture;
				dataTable.Columns.Add(new DataColumn("ValueField", typeof(string)));
				dataTable.Columns.Add(new DataColumn("TextField", typeof(string)));
				if (string.IsNullOrEmpty((string)ItemFieldValue))
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow[0] = string.Empty;
					dataRow[1] = string.Empty;
					dataTable.Rows.Add(dataRow);
					m_bHasBlankChoice = true;
				}
				for (int i = 0; i < base.NumberOfChoices; i++)
				{
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2[0] = ((SPFieldChoice)Field).Choices[i];
					dataRow2[1] = dataRow2[0];
					dataTable.Rows.Add(dataRow2);
				}
				m_dataSource = new DataView(dataTable);
			}
			return m_dataSource;
		}
	}

	protected override void RenderFieldForInput(HtmlTextWriter output)
	{
		SPFieldChoice sPFieldChoice = (SPFieldChoice)Field;
		if (sPFieldChoice != null)
		{
			if (!sPFieldChoice.FillInChoice)
			{
				m_dropList.RenderControl(output);
				output.Write("<br/>");
			}
			else
			{
				output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
				output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "1");
				output.RenderBeginTag(HtmlTextWriterTag.Table);
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				m_radioButton1.RenderControl(output);
				m_radioButtonLabel1.RenderControl(output);
				output.AddAttribute("onclick", "SetChoiceOption('" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_radioButton1.ClientID) + "')", fEndode: false);
				m_dropList.RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.AddAttribute("onclick", "SetFocusOnControl('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.FillInTextBoxControl.ClientID) + "')", fEndode: false);
				m_radioButton2.RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.Write("&#160;&#160;&#160;");
				string value = "SetChoiceOption('" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_radioButton2.ClientID) + "')";
				output.AddAttribute("onclick", value, fEndode: false);
				output.AddAttribute("onfocus", value, fEndode: false);
				base.FillInTextBoxControl.RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
			}
			base.RenderValidationMessage(output);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		if (!base.InDesign)
		{
			EnsureChildControls();
			if (m_dropList != null)
			{
				m_dropList.Focus();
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
		m_dropList = new DropDownList();
		m_dropList.ID = "DropDownChoice";
		m_dropList.CssClass = "ms-RadioText";
		m_dropList.ToolTip = SPHttpUtility.NoEncode(base.FieldTitle);
		if (sPFieldChoice.FillInChoice)
		{
			DropDownList dropList = m_dropList;
			dropList.ToolTip = dropList.ToolTip + ": " + SPHttpUtility.NoEncode(SPResource.GetString("DropDownChoiceDropDownToolTip"));
		}
		m_dropList.DataSource = DataSource;
		m_dropList.DataValueField = "ValueField";
		m_dropList.DataTextField = "TextField";
		m_dropList.DataBind();
		Controls.Add(m_dropList);
		if (sPFieldChoice.FillInChoice)
		{
			m_radioButton1 = new RadioButton();
			m_radioButton1.ID = "DropDownButton";
			m_radioButton1.GroupName = "FillInButton";
			m_radioButton1.ToolTip = SPHttpUtility.NoEncode(base.FieldTitle + ": " + SPResource.GetString("DropDownChoiceButtonToolTip"));
			Controls.Add(m_radioButton1);
			m_radioButtonLabel1 = new HtmlGenericControl("label");
			m_radioButtonLabel1.Attributes["class"] = "ms-hidden";
			m_radioButtonLabel1.Attributes["for"] = m_radioButton1.ClientID;
			m_radioButtonLabel1.InnerHtml = SPHttpUtility.HtmlEncode(sPFieldChoice.Title + ": " + SPResource.GetString("DropDownChoiceButtonToolTip"));
			Controls.Add(m_radioButtonLabel1);
			m_radioButton2 = new RadioButton();
			m_radioButton2.ID = "FillInButton";
			m_radioButton2.Text = SPHttpUtility.HtmlEncode(FillInOptionText);
			m_radioButton2.ToolTip = SPHttpUtility.NoEncode(base.FieldTitle + ": " + FillInOptionText);
			m_radioButton2.CssClass = "ms-RadioText";
			m_radioButton2.GroupName = "FillInButton";
			Controls.Add(m_radioButton2);
			Controls.Add(base.FillInTextBoxControl);
		}
		if (Page == null || !Page.IsPostBack)
		{
			m_dropList.SelectedIndex = 0;
			if (sPFieldChoice.FillInChoice)
			{
				m_radioButton1.Checked = true;
			}
		}
	}

	private void SetFirstFieldForDropDown(SPFieldChoice fld)
	{
		int num = m_dropList.SelectedIndex;
		if (m_bHasBlankChoice)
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

	internal void SetFirstFieldForNextPage()
	{
		EnsureChildControls();
		SPFieldChoice sPFieldChoice = (SPFieldChoice)Field;
		if (sPFieldChoice == null)
		{
			return;
		}
		if (sPFieldChoice.FillInChoice)
		{
			if (m_radioButton1.Checked)
			{
				SetFirstFieldForDropDown(sPFieldChoice);
			}
			if (m_radioButton2.Checked && sPFieldChoice.FillinChoiceJumpTo != null)
			{
				base.ItemContext.FormContext.NextFieldName = sPFieldChoice.FillinChoiceJumpTo;
			}
		}
		else
		{
			SetFirstFieldForDropDown(sPFieldChoice);
		}
	}
}
