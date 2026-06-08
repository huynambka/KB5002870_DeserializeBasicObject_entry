using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x0200356F RID: 13679
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CLConfirmationsField : BaseFieldControl
	{
		// Token: 0x1700A377 RID: 41847
		// (get) Token: 0x0601FD3C RID: 130364 RVA: 0x00B0810E File Offset: 0x00B0630E
		protected override string DefaultTemplateName
		{
			get
			{
				return "GroupBoardCirlucationConfirmationsField";
			}
		}

		// Token: 0x1700A378 RID: 41848
		// (get) Token: 0x0601FD3D RID: 130365 RVA: 0x00B08115 File Offset: 0x00B06315
		public override string DisplayTemplateName
		{
			get
			{
				return "GroupBoardCirlucationConfirmationsField";
			}
		}

		// Token: 0x0601FD3E RID: 130366 RVA: 0x00B0811C File Offset: 0x00B0631C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			if (base.ControlMode != SPControlMode.Display || (this.Web != null && !this.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo)))
			{
				return;
			}
			this.m_table = (Table)this.TemplateContainer.FindControl("tblConfirmations");
			if (this.m_table == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "tblConfirmations" }));
			}
			CirculationConfirmFields circulationConfirmFields = new CirculationConfirmFields(this.ListItem);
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
			tableCell.Text = SPEncode.HtmlEncode(SPResource.GetString("CLConfirmationsHeaderBy", new object[0]));
			tableCell2.Text = SPEncode.HtmlEncode(SPResource.GetString("CLConfirmationsHeaderConfirmed", new object[0]));
			tableCell3.Text = SPEncode.HtmlEncode(SPResource.GetString("CLConfirmationsHeaderDate", new object[0]));
			tableRow.Cells.Add(tableCell);
			tableRow.Cells.Add(tableCell2);
			tableRow.Cells.Add(tableCell3);
			this.m_table.Rows.Add(tableRow);
			foreach (int num in circulationConfirmFields.ConfirmedIDs())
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
				SPUser byID = this.Web.SiteUsers.GetByID(num);
				tableCell4.Text = SPEncode.HtmlEncode(byID.Name);
				tableCell5.Text = SPEncode.HtmlEncode(SPResource.GetString("CLConfirmed", new object[0]));
				SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
				string confirmedDateStringISO = circulationConfirmFields.GetConfirmedDateStringISO8601(num);
				if (!string.IsNullOrEmpty(confirmedDateStringISO))
				{
					DateTime dateTime = SPUtility.CreateDateTimeFromISO8601DateTimeString(confirmedDateStringISO);
					dateTime = timeZone.LocalTimeToUTC(dateTime);
					tableCell6.Text = SPFieldDateTime.GetFieldValueAsHtml(dateTime, this.Web, SPDateFormat.DateTime);
				}
				tableRow2.Cells.Add(tableCell4);
				tableRow2.Cells.Add(tableCell5);
				tableRow2.Cells.Add(tableCell6);
				this.m_table.Rows.Add(tableRow2);
			}
			foreach (int num2 in circulationConfirmFields.NotConfirmedIDs())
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
				SPUser byID2 = this.Web.SiteUsers.GetByID(num2);
				tableCell7.Text = SPEncode.HtmlEncode(byID2.Name);
				tableCell8.Text = SPEncode.HtmlEncode(SPResource.GetString("CLNotConfirmed", new object[0]));
				tableCell9.Text = string.Empty;
				tableRow3.Cells.Add(tableCell7);
				tableRow3.Cells.Add(tableCell8);
				tableRow3.Cells.Add(tableCell9);
				this.m_table.Rows.Add(tableRow3);
			}
		}

		// Token: 0x04019FB8 RID: 106424
		private Table m_table;
	}
}
