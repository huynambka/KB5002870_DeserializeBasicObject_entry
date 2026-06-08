using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileViewFilterSaveNavigation : SPMobileButtonNavigation
{
	private string FilterFieldName
	{
		get
		{
			if (!(SPMobileUtility.FindControl(ViewFieldSelectorId, base.Form) is SPMobileFilterFieldSelectionControl sPMobileFilterFieldSelectionControl))
			{
				return string.Empty;
			}
			return sPMobileFilterFieldSelectionControl.SelectedViewFieldName;
		}
	}

	private string FilterFieldValue
	{
		get
		{
			if (!(SPMobileUtility.FindControl(ViewFilterValueInputId, base.Form) is TextBox textBox))
			{
				return string.Empty;
			}
			return textBox.Text;
		}
	}

	public string ViewFieldSelectorId { get; set; }

	public string ViewFilterValueInputId { get; set; }

	public override string RedirectUrl
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (string.IsNullOrEmpty(base.RedirectUrl) && View != null)
			{
				string text = SPMobileUtility.GetViewUrl(List, View, SharePointContext, MobileContext.CurrentFolder);
				if (!string.IsNullOrEmpty(FilterFieldName))
				{
					text = SPMobileUtility.AppendFilterFieldQueryString(text, FilterFieldName);
					text = SPMobileUtility.AppendFilterValueQueryString(text, FilterFieldValue);
				}
				SPMobilePageViewMode viewMode = SPMobileUtility.GetViewMode();
				if (viewMode != SPMobilePageViewMode.Simple)
				{
					text = SPMobileUtility.AppendViewModeQueryString(text, viewMode);
				}
				base.RedirectUrl = text;
			}
			return base.RedirectUrl;
		}
	}
}
