using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobilePeoplePickerTitle : MobileControl
{
	private Label m_pickerTitleLabel;

	internal Label PickerTitleLabel
	{
		get
		{
			if (m_pickerTitleLabel == null)
			{
				m_pickerTitleLabel = new Label();
				m_pickerTitleLabel.BreakAfter = BreakAfter;
			}
			return m_pickerTitleLabel;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.Form is SPMobilePeoplePickerForm sPMobilePeoplePickerForm)
		{
			string text = (sPMobilePeoplePickerForm.PeopleOnly ? SPResource.GetString("MobilePeopleOnlyPickerTitle") : SPResource.GetString("MobilePeopleAndGroupPickerTitle"));
			PickerTitleLabel.Text = text;
			Controls.Add(PickerTitleLabel);
		}
	}
}
