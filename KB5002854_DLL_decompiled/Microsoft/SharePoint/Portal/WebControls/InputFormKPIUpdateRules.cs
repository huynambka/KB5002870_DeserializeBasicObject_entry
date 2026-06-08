using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormKPIUpdateRules : Control, IValidator
{
	private InputFormCustomValidator Validator;

	private Table updateControlTable;

	private InputFormRadioButtonList updateRadioList;

	private bool controlValid;

	public bool ValidatorEnabled
	{
		get
		{
			if (ViewState["ValidatorEnabled"] == null)
			{
				ViewState["ValidatorEnabled"] = true;
				return true;
			}
			return (bool)ViewState["ValidatorEnabled"];
		}
		set
		{
			ViewState["ValidatorEnabled"] = value;
		}
	}

	public string ErrorMessage
	{
		get
		{
			return Validator.ErrorMessage;
		}
		set
		{
			Validator.ErrorMessage = value;
		}
	}

	public bool IsValid
	{
		get
		{
			if (ValidatorEnabled)
			{
				return controlValid;
			}
			return true;
		}
		set
		{
			controlValid = value;
		}
	}

	public string UpdateChoice
	{
		get
		{
			return updateRadioList.SelectedValue;
		}
		set
		{
			updateRadioList.SelectedIndex = 0;
			if (value == "UpdateRulesRecalcValue")
			{
				updateRadioList.SelectedIndex = 0;
			}
			else if ("UpdateRulesStoreValue" == value)
			{
				updateRadioList.SelectedIndex = 1;
			}
		}
	}

	public InputFormKPIUpdateRules()
	{
		Validator = new InputFormCustomValidator();
		controlValid = true;
	}

	public void Validate()
	{
		controlValid = true;
		if (ValidatorEnabled && updateRadioList.SelectedIndex < 0)
		{
			controlValid = false;
		}
	}

	protected override void CreateChildControls()
	{
		updateControlTable = new Table();
		updateControlTable.CellPadding = 0;
		updateControlTable.CellSpacing = 0;
		updateControlTable.CssClass = "ms-authoringcontrols";
		updateControlTable.Attributes.Add("width", "100%");
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		updateRadioList = new InputFormRadioButtonList();
		updateRadioList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2281), "UpdateRulesRecalcValue"));
		updateRadioList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2280), "UpdateRulesStoreValue"));
		tableCell.Controls.Add(updateRadioList);
		tableRow.Cells.Add(tableCell);
		updateControlTable.Rows.Add(tableRow);
		if (!Page.IsPostBack)
		{
			updateRadioList.SelectedIndex = 0;
		}
		Controls.Add(new LiteralControl("\n<!-- KPI Update Rules control begins -->\n"));
		Controls.Add(new LiteralControl("<tr width=\"100%\"><td class=ms-formspacer></td><td width=\"100%\">"));
		Controls.Add(updateControlTable);
		Controls.Add(new LiteralControl("</td></tr>"));
		Controls.Add(new LiteralControl("\n<!-- KPI Update Rules control ends -->\n"));
		base.CreateChildControls();
	}

	protected override void OnInit(EventArgs e)
	{
		Page.Validators.Add(this);
		EnsureChildControls();
		base.OnInit(e);
	}
}
