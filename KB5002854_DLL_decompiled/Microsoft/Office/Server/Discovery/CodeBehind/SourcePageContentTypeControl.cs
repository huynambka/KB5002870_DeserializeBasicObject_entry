using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SourcePageContentTypeControl : FormComponent
{
	private DropDownList dropDown;

	public DropDownList DropDown => dropDown;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		TableRow tableRow = null;
		TableCell tableCell = null;
		HtmlGenericControl htmlGenericControl = null;
		TableCell tableCell2 = null;
		try
		{
			if ((int)SPContext.Current.FormContext.FormMode == 3)
			{
				tableRow = new TableRow();
				tableCell = new TableCell();
				tableCell.Attributes["class"] = "ms-formlabel";
				htmlGenericControl = new HtmlGenericControl("H3");
				htmlGenericControl.Attributes["class"] = "ms-standardheader";
				htmlGenericControl.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryContentTypeDisplayName;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				tableCell.Controls.Add(htmlGenericControl);
				tableRow.Cells.Add(tableCell);
				tableCell2 = new TableCell();
				dropDown = new DropDownList();
				tableCell2.Controls.Add(dropDown);
				tableRow.Cells.Add(tableCell2);
				((Control)(object)this).Controls.Add(tableRow);
			}
		}
		finally
		{
			tableRow?.Dispose();
			tableCell?.Dispose();
			htmlGenericControl?.Dispose();
			tableCell2?.Dispose();
		}
		((TemplateBasedControl)this).OnLoad(e);
	}
}
