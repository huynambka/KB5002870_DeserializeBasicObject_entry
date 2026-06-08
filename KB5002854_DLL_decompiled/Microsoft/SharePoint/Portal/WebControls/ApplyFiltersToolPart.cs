using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ApplyFiltersToolPart : ToolPart
{
	private CheckBox showApplyFiltersCheckBox;

	private TextBox buttonTextTextBox;

	private DropDownList alignDropDownList;

	private CheckBox allowPersonalizeChoicesCheckBox;

	private RequiredFieldValidator buttonTextRequiredValidator;

	private ApplyFiltersWebPart ApplyFiltersWebPart => (ApplyFiltersWebPart)(object)((ToolPart)this).ParentToolPane.SelectedWebPart;

	public override void ApplyChanges()
	{
		((Control)(object)this).EnsureChildControls();
		if (showApplyFiltersCheckBox.Checked)
		{
			buttonTextRequiredValidator.Validate();
			if (!buttonTextRequiredValidator.IsValid)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.ApplyFiltersToolPart_ButtonLabelMissing));
			}
		}
		ApplyFiltersWebPart.AllowPersonalizeChoices = allowPersonalizeChoicesCheckBox.Checked;
		bool flag = showApplyFiltersCheckBox.Checked;
		ApplyFiltersWebPart.ShowApplyFiltersButton = flag;
		if (flag)
		{
			ApplyFiltersWebPart.Text = buttonTextTextBox.Text;
			ApplyFiltersWebPart.Align = (ApplyFiltersButtonAlign)int.Parse(alignDropDownList.SelectedValue, CultureInfo.InvariantCulture);
		}
		((ToolPart)this).ApplyChanges();
	}

	protected override void CreateChildControls()
	{
		((Part)(object)this).Title = ((Part)(object)((ToolPart)this).ParentToolPane.SelectedWebPart).Title;
		showApplyFiltersCheckBox = new CheckBox();
		showApplyFiltersCheckBox.ID = "saf";
		((Control)(object)this).Controls.Add(showApplyFiltersCheckBox);
		buttonTextTextBox = new TextBox();
		buttonTextTextBox.ID = "bt";
		buttonTextTextBox.MaxLength = 50;
		((Control)(object)this).Controls.Add(buttonTextTextBox);
		buttonTextRequiredValidator = new RequiredFieldValidator();
		buttonTextRequiredValidator.Display = ValidatorDisplay.None;
		buttonTextRequiredValidator.ErrorMessage = StringResourceManager.GetString(LocStringId.SlicerBaseToolpart_ValueRequired_Text);
		buttonTextRequiredValidator.EnableClientScript = false;
		buttonTextRequiredValidator.CssClass = "ms-ToolPaneError";
		buttonTextRequiredValidator.ControlToValidate = buttonTextTextBox.ID;
		buttonTextRequiredValidator.Visible = true;
		((Control)(object)this).Controls.Add(buttonTextRequiredValidator);
		alignDropDownList = new DropDownList();
		alignDropDownList.ID = "bta";
		alignDropDownList.Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.ApplyFiltersToolPart_AlignLeftLabel), "0"));
		alignDropDownList.Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.ApplyFiltersToolPart_AlignCenterLabel), "1"));
		alignDropDownList.Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.ApplyFiltersToolPart_AlignRightLabel), "2"));
		((Control)(object)this).Controls.Add(alignDropDownList);
		allowPersonalizeChoicesCheckBox = new CheckBox();
		allowPersonalizeChoicesCheckBox.ID = "apc";
		((Control)(object)this).Controls.Add(allowPersonalizeChoicesCheckBox);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		showApplyFiltersCheckBox.Checked = ApplyFiltersWebPart.ShowApplyFiltersButton;
		buttonTextTextBox.Text = ApplyFiltersWebPart.Text;
		alignDropDownList.SelectedValue = ((int)ApplyFiltersWebPart.Align).ToString(CultureInfo.InvariantCulture);
		allowPersonalizeChoicesCheckBox.Checked = ApplyFiltersWebPart.AllowPersonalizeChoices;
		TextBox textBox = buttonTextTextBox;
		bool enabled = (alignDropDownList.Enabled = showApplyFiltersCheckBox.Checked);
		textBox.Enabled = enabled;
		string text = ((Control)(object)this).ClientID + "_ShowAfChanged()";
		string text2 = "function " + text + "\r\n{\r\n    var showAf=document.getElementById('" + showApplyFiltersCheckBox.ClientID + "')\r\n    var btnText=document.getElementById('" + buttonTextTextBox.ClientID + "')\r\n    var align=document.getElementById('" + alignDropDownList.ClientID + "')\r\n    btnText.disabled=!showAf.checked\r\n    align.disabled=!showAf.checked\r\n}\r\n";
		string text3 = text + ";";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text3, text2);
		showApplyFiltersCheckBox.Attributes.Add("onclick", text3);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), text + "_startup", text3);
		((EditorPart)this).OnPreRender(e);
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		output.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		output.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0px");
		output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
		output.AddStyleAttribute(HtmlTextWriterStyle.BorderCollapse, "collapse");
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		RenderCheckBox(output, StringResourceManager.GetString(LocStringId.ApplyFiltersToolPart_ShowApplyFilters), showApplyFiltersCheckBox);
		RenderToolPartControl(output, SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ApplyFiltersToolPart_ButtonTextLabel)), buttonTextTextBox, addDottedLine: false, required: true, buttonTextRequiredValidator);
		RenderToolPartControl(output, SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ApplyFiltersToolPart_ButtonAlignLabel)), alignDropDownList, addDottedLine: true, required: false, null);
		RenderCheckBox(output, StringResourceManager.GetString(LocStringId.ApplyFiltersToolPart_AllowPersonalizeChoices), allowPersonalizeChoicesCheckBox);
		output.RenderEndTag();
	}

	private static void RenderCheckBox(HtmlTextWriter output, string label, CheckBox chkBox)
	{
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.AddAttribute(HtmlTextWriterAttribute.Width, "5px");
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		chkBox.RenderControl(output);
		output.RenderEndTag();
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		output.Write(SPHttpUtility.HtmlEncode(label));
		output.RenderEndTag();
		output.RenderEndTag();
	}

	private static void RenderToolPartControl(HtmlTextWriter output, string label, Control control, bool addDottedLine, bool required, RequiredFieldValidator validator)
	{
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		output.Write("&nbsp;");
		output.RenderEndTag();
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		if (string.IsNullOrEmpty(label))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			control.RenderControl(output);
			output.RenderEndTag();
		}
		else
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.Write(SPHttpUtility.HtmlEncode(label));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			control.RenderControl(output);
			if (required)
			{
				Label label2 = new Label();
				label2.Text = SPHttpUtility.NoEncode(StringResourceManager.GetString(LocStringId.RequiredValueMarker));
				label2.CssClass = "ms-ToolPaneError";
				label2.RenderControl(output);
			}
			output.RenderEndTag();
			if (validator != null && !validator.IsValid)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				Label label3 = new Label();
				label3.Text = SPHttpUtility.NoEncode(validator.ErrorMessage);
				label3.CssClass = "ms-ToolPaneError";
				label3.RenderControl(output);
				output.RenderEndTag();
			}
			output.RenderEndTag();
			output.RenderEndTag();
		}
		output.RenderEndTag();
		output.RenderEndTag();
		if (addDottedLine)
		{
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Colspan, "2");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserDottedLine");
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}
	}
}
