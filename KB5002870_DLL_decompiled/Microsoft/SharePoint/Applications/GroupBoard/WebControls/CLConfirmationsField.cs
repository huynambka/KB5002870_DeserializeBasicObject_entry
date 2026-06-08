using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CLConfirmationsField : BaseFieldControl
{
	private Table m_table;

	protected override string DefaultTemplateName => "GroupBoardCirlucationConfirmationsField";

	public override string DisplayTemplateName => "GroupBoardCirlucationConfirmationsField";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (base.ControlMode != SPControlMode.Display || (Web != null && !Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo)))
		{
			return;
		}
		m_table = (Table)TemplateContainer.FindControl("tblConfirmations");
		if (m_table == null)
		{
			throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "tblConfirmations"));
		}
		CirculationConfirmFields circulationConfirmFields = new CirculationConfirmFields(ListItem);
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		TableCell tableCell2 = new TableCell();
		TableCell tableCell3 = new TableCell();
		tableCell.CssClass = "ms-radiotext";
		tableCell2.CssClass = "ms-radiotext";
		tableCell3.CssClass = "ms-radiotext";
		tableCell.Attributes["style"] = "padding-left:1em";
		tableCell2.Attributes["style"] = "padding-left:1em";
		tableCell3.Attributes["style"] = "padding-left:1em";
		tableCell.Text = SPEncode.HtmlEncode(SPResource.GetString("CLConfirmationsHeaderBy"));
		tableCell2.Text = SPEncode.HtmlEncode(SPResource.GetString("CLConfirmationsHeaderConfirmed"));
		tableCell3.Text = SPEncode.HtmlEncode(SPResource.GetString("CLConfirmationsHeaderDate"));
		tableRow.Cells.Add(tableCell);
		tableRow.Cells.Add(tableCell2);
		tableRow.Cells.Add(tableCell3);
		m_table.Rows.Add(tableRow);
		foreach (int item in circulationConfirmFields.ConfirmedIDs())
		{
			TableRow tableRow2 = new TableRow();
			TableCell tableCell4 = new TableCell();
			TableCell tableCell5 = new TableCell();
			TableCell tableCell6 = new TableCell();
			tableCell4.CssClass = "ms-radiotext";
			tableCell5.CssClass = "ms-radiotext";
			tableCell6.CssClass = "ms-radiotext";
			tableCell4.Attributes["style"] = "padding-left:1em";
			tableCell5.Attributes["style"] = "padding-left:1em";
			tableCell6.Attributes["style"] = "padding-left:1em";
			SPUser byID = Web.SiteUsers.GetByID(item);
			tableCell4.Text = SPEncode.HtmlEncode(byID.Name);
			tableCell5.Text = SPEncode.HtmlEncode(SPResource.GetString("CLConfirmed"));
			SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
			string confirmedDateStringISO = circulationConfirmFields.GetConfirmedDateStringISO8601(item);
			if (!string.IsNullOrEmpty(confirmedDateStringISO))
			{
				DateTime date = SPUtility.CreateDateTimeFromISO8601DateTimeString(confirmedDateStringISO);
				date = timeZone.LocalTimeToUTC(date);
				tableCell6.Text = SPFieldDateTime.GetFieldValueAsHtml(date, Web, SPDateFormat.DateTime);
			}
			tableRow2.Cells.Add(tableCell4);
			tableRow2.Cells.Add(tableCell5);
			tableRow2.Cells.Add(tableCell6);
			m_table.Rows.Add(tableRow2);
		}
		foreach (int item2 in circulationConfirmFields.NotConfirmedIDs())
		{
			TableRow tableRow3 = new TableRow();
			TableCell tableCell7 = new TableCell();
			TableCell tableCell8 = new TableCell();
			TableCell tableCell9 = new TableCell();
			tableCell7.CssClass = "ms-radiotext";
			tableCell8.CssClass = "ms-radiotext";
			tableCell9.CssClass = "ms-radiotext";
			tableCell7.Attributes["style"] = "padding-left:1em";
			tableCell8.Attributes["style"] = "padding-left:1em";
			tableCell9.Attributes["style"] = "padding-left:1em";
			SPUser byID2 = Web.SiteUsers.GetByID(item2);
			tableCell7.Text = SPEncode.HtmlEncode(byID2.Name);
			tableCell8.Text = SPEncode.HtmlEncode(SPResource.GetString("CLNotConfirmed"));
			tableCell9.Text = string.Empty;
			tableRow3.Cells.Add(tableCell7);
			tableRow3.Cells.Add(tableCell8);
			tableRow3.Cells.Add(tableCell9);
			m_table.Rows.Add(tableRow3);
		}
	}
}
