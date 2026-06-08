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
		empty = ((!base.RecycleBinEnabled) ? SPResource.GetString("MobileDeleteConfirmation") : SPResource.GetString("MobileRecycleConfirmation"));
		LabelControl.Text = empty;
		Controls.Add(LabelControl);
	}
}
