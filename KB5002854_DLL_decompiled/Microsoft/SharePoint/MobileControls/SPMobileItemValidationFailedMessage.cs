using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileItemValidationFailedMessage : SPMobileComponent
{
	private SPMobileLabel m_errorLabel;

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (IsForm && PageType != PAGETYPE.PAGE_DISPLAYFORM)
			{
				return null != SharePointContext.FormContext.ItemValidationFailure;
			}
			return false;
		}
	}

	private SPMobileLabel ErrorLabel
	{
		get
		{
			if (m_errorLabel == null)
			{
				m_errorLabel = new SPMobileLabel
				{
					StyleReference = "error"
				};
			}
			return m_errorLabel;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		Controls.Add(ErrorLabel);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ErrorLabel.Text = SharePointContext.FormContext.ItemValidationFailure.Message;
	}
}
