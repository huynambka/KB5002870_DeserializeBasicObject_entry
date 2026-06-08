using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileDeleteMessageLabel : SPMobileComponent
{
	private Label m_Label;

	internal Label LabelControl
	{
		get
		{
			if (m_Label == null)
			{
				m_Label = new Label();
			}
			return m_Label;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		string empty = string.Empty;
		empty = ((!base.RecycleBinEnabled) ? SPResource.GetString(CultureInfo.CurrentUICulture, "MobileDeleteConfirmation") : SPResource.GetString(CultureInfo.CurrentUICulture, "MobileRecycleConfirmation"));
		LabelControl.Text = empty;
		Controls.Add(LabelControl);
	}
}
