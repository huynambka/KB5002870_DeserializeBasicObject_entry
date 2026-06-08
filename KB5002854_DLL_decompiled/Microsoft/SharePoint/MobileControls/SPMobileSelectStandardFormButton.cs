using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileSelectStandardFormButton : SPMobileButtonNavigation
{
	protected override bool DisplayNavigation
	{
		get
		{
			if (!(base.Form is SPMobilePeoplePickerForm) || MobileStandardForm == null)
			{
				return false;
			}
			return true;
		}
	}

	private SPMobileForm MobileStandardForm
	{
		get
		{
			if (base.MobilePage.Forms != null && base.MobilePage.Forms.Count > 0)
			{
				foreach (Form form in base.MobilePage.Forms)
				{
					if (form != null && form is SPMobileForm { ID: "__Mobile_StandardForm" } sPMobileForm)
					{
						return sPMobileForm;
					}
				}
			}
			ULS.SendTraceTag(926430311u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMobileSelectStandardFormButton: {0} does not contain {1}.", base.MobilePage, typeof(SPMobileForm));
			return null;
		}
	}

	protected override void OnClick(object sender, EventArgs e)
	{
		if (MobileStandardForm == null)
		{
			ULS.SendTraceTag(926430305u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileSelectStandardFormButton: Cannot activate {0}.", typeof(SPMobileForm));
			throw new SPException(SPResource.GetString("MobileCannotActivateStandardFormMessage"));
		}
		string key = "PeopleSearchResult";
		base.MobilePage.HiddenVariables.Remove(key);
		string key2 = "IsPeopleOnlyField";
		base.MobilePage.HiddenVariables.Remove(key2);
		string key3 = "SelectionGroup";
		base.MobilePage.HiddenVariables.Remove(key3);
		base.MobilePage.ActiveForm = MobileStandardForm;
	}
}
