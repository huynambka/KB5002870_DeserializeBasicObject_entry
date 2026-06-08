using System;
using System.Globalization;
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
public sealed class SPMobilePeoplePickerForm : Form
{
	public override string ID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "__Mobile_PeoplePickerForm";
		}
	}

	public bool PeopleOnly
	{
		get
		{
			string key = "IsPeopleOnlyField";
			string text = base.MobilePage.HiddenVariables[key] as string;
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			return text.Equals("1");
		}
	}

	public int SelectionGroup
	{
		get
		{
			string key = "SelectionGroup";
			int result = 0;
			string text = base.MobilePage.HiddenVariables[key] as string;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) && result > 0)
			{
				return result;
			}
			return 0;
		}
	}
}
