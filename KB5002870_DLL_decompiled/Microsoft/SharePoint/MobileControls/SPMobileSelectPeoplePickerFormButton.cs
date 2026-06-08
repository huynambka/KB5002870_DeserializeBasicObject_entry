using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileSelectPeoplePickerFormButton : SPMobileButtonNavigation
{
	public string TargetControlId { get; set; }

	public bool IsPeopleOnly { get; set; }

	public int SelectionGroup { get; set; }

	protected override bool DisplayNavigation
	{
		get
		{
			if (Web == null)
			{
				ULS.SendTraceTag(926430058u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobilePeoplePickerFormButton: {0} is null.", Web);
				throw new SPException(SPResource.GetString("NoWebException"));
			}
			SPIisSettings iisSettings = SPMobileUtility.GetIisSettings(Context);
			if (Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo) && iisSettings != null)
			{
				return !iisSettings.UseClaimsAuthentication;
			}
			return false;
		}
	}

	private SPMobilePeoplePickerForm PeoplePickerForm
	{
		get
		{
			if (base.MobilePage.Forms != null && base.MobilePage.Forms.Count > 0)
			{
				foreach (Form form in base.MobilePage.Forms)
				{
					if (form != null && form is SPMobilePeoplePickerForm { ID: "__Mobile_PeoplePickerForm" } sPMobilePeoplePickerForm)
					{
						return sPMobilePeoplePickerForm;
					}
				}
			}
			return null;
		}
	}

	protected override void OnClick(object sender, EventArgs e)
	{
		RemovePickedUpUserFromHiddenVariable();
		SavePickerParametersToHiddenVariable();
		if (PeoplePickerForm != null)
		{
			base.MobilePage.ActiveForm = PeoplePickerForm;
		}
	}

	private void RemovePickedUpUserFromHiddenVariable()
	{
		base.MobilePage.HiddenVariables.Remove("PickedUpUserValue");
	}

	private void SavePickerParametersToHiddenVariable()
	{
		string key = "IsPeopleOnlyField";
		string value = (IsPeopleOnly ? "1" : "0");
		base.MobilePage.HiddenVariables[key] = value;
		string key2 = "TargetControlId";
		base.MobilePage.HiddenVariables[key2] = TargetControlId;
		string key3 = "SelectionGroup";
		string value2 = SelectionGroup.ToString(CultureInfo.InvariantCulture);
		base.MobilePage.HiddenVariables[key3] = value2;
	}
}
