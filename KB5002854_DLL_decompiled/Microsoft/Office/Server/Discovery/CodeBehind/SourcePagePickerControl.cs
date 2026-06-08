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
public class SourcePagePickerControl : FormComponent
{
	private const string LocationPickerId = "location";

	private DiscoverySourceAdder mailBoxPicker;

	private DiscoverySourceAdder locationPicker;

	internal DiscoverySourceAdder MailBoxPicker => mailBoxPicker;

	internal DiscoverySourceAdder LocationPicker => locationPicker;

	protected override void OnLoad(EventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if ((int)SPContext.Current.FormContext.FormMode == 3)
		{
			TableRow tableRow = null;
			TableCell tableCell = null;
			HtmlGenericControl htmlGenericControl = null;
			HtmlGenericControl htmlGenericControl2 = null;
			TableCell tableCell2 = null;
			try
			{
				tableRow = new TableRow();
				tableCell = new TableCell();
				tableCell.Attributes["class"] = "ms-formlabel";
				htmlGenericControl = new HtmlGenericControl("H3");
				htmlGenericControl.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoverySourceId;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				htmlGenericControl.Attributes["class"] = "ms-standardheader";
				htmlGenericControl2 = new HtmlGenericControl("SPAN");
				htmlGenericControl2.InnerText = " *";
				htmlGenericControl2.Attributes["class"] = "ms-formvalidation";
				htmlGenericControl2.Attributes["title"] = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySourceRequiredFieldText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				htmlGenericControl.Controls.Add(htmlGenericControl2);
				tableCell.Controls.Add(htmlGenericControl);
				tableRow.Cells.Add(tableCell);
				tableCell2 = new TableCell();
				locationPicker = new DiscoverySourceAdder();
				locationPicker.ValidateUniqueness = true;
				locationPicker.IsLocation = true;
				locationPicker.ID = "location";
				locationPicker.IsRequired = true;
				tableCell2.Controls.Add(locationPicker);
				mailBoxPicker = new DiscoverySourceAdder();
				mailBoxPicker.ValidateUniqueness = true;
				mailBoxPicker.IsLocation = false;
				mailBoxPicker.ID = "mail";
				mailBoxPicker.IsRequired = true;
				tableCell2.Controls.Add(mailBoxPicker);
				tableRow.Cells.Add(tableCell2);
				((Control)(object)this).Controls.Add(tableRow);
			}
			finally
			{
				tableRow?.Dispose();
				tableCell?.Dispose();
				htmlGenericControl?.Dispose();
				tableCell2?.Dispose();
				htmlGenericControl2?.Dispose();
			}
		}
		((TemplateBasedControl)this).OnLoad(e);
	}
}
