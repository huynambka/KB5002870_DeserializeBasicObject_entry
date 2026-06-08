using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormWorkbookUrl : Control, INamingContainer
{
	private AssetUrlSelector workbookUrlPicker;

	private Table workbookUrlControlTable;

	public string WorkBookUrl
	{
		get
		{
			EnsureChildControls();
			return workbookUrlPicker.AssetUrl;
		}
		set
		{
			EnsureChildControls();
			workbookUrlPicker.AssetUrl = value;
		}
	}

	public string WorkbookTextBoxClientId
	{
		get
		{
			EnsureChildControls();
			return workbookUrlPicker.PrimaryInputControl.ClientID;
		}
	}

	protected override void CreateChildControls()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		Panel panel = new Panel();
		panel.Style.Add(HtmlTextWriterStyle.PaddingBottom, "5px");
		workbookUrlPicker = new AssetUrlSelector();
		workbookUrlPicker.ButtonType = ButtonType.Image;
		((WebControl)(object)workbookUrlPicker).CssClass = "ms-authoringcontrols";
		workbookUrlPicker.AutoPostBack = false;
		workbookUrlPicker.DisplayLookInSection = false;
		((WebControl)(object)workbookUrlPicker).Width = new Unit(250.0, UnitType.Pixel);
		((Control)(object)workbookUrlPicker).ID = "ListUrlTextBox";
		string defaultOpenLocationUrl = DashboardHelper.FindReportsLibraryUrl();
		workbookUrlPicker.DefaultOpenLocationUrl = defaultOpenLocationUrl;
		workbookUrlPicker.DefaultToLastUsedLocation = false;
		panel.Controls.Add((Control)(object)workbookUrlPicker);
		panel.Controls.Add(new LiteralControl("<span class=\"required\" style=\"vertical-align:top\">&nbsp;*</span>"));
		workbookUrlControlTable = new Table();
		workbookUrlControlTable.CssClass = "ms-authoringcontrols";
		workbookUrlControlTable.Attributes.Add("width", "100%");
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.ColumnSpan = 2;
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2299)));
		tableRow.Cells.Add(tableCell);
		workbookUrlControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableRow.Cells.Add(KPIHelper.CreateIndentCell(1));
		tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2351)));
		tableRow.Cells.Add(tableCell);
		workbookUrlControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.HorizontalAlign = HorizontalAlign.Center;
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2302)));
		tableRow.Cells.Add(tableCell);
		tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2352)));
		tableRow.Cells.Add(tableCell);
		workbookUrlControlTable.Rows.Add(tableRow);
		Controls.Add(panel);
		Controls.Add(workbookUrlControlTable);
	}
}
