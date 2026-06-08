using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileButtonNavigation : SPMobileNavigation
{
	private LinkButton commandControl;

	public virtual string RedirectUrl { get; set; }

	protected override bool DisplayNavigation
	{
		get
		{
			bool result = true;
			switch (PageType)
			{
			case PAGETYPE.PAGE_NEWFORM:
				if (!AllowNew(List))
				{
					result = false;
				}
				break;
			case PAGETYPE.PAGE_EDITFORM:
				if (!AllowEdit(ListItem))
				{
					result = false;
				}
				break;
			case PAGETYPE.PAGE_EDITFORMDIALOG:
				if (!AllowDelete(ListItem))
				{
					result = false;
				}
				break;
			}
			return result;
		}
	}

	public virtual LinkButton CommandControl
	{
		get
		{
			if (commandControl == null)
			{
				commandControl = new LinkButton();
				commandControl.CausesValidation = false;
			}
			return commandControl;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Control control = CreateButtonControl();
		if (control != null)
		{
			Controls.Add(control);
		}
	}

	protected virtual Control CreateButtonControl()
	{
		Control result = null;
		if (DisplayNavigation && !string.IsNullOrEmpty(Text))
		{
			CommandControl.Text = Text;
			CommandControl.Click += OnClick;
			result = CommandControl;
		}
		return result;
	}

	protected virtual void OnClick(object sender, EventArgs e)
	{
		SPMobileUtility.Redirect(RedirectUrl, SPRedirectFlags.DoNotEncodeUrl, Context);
	}
}
