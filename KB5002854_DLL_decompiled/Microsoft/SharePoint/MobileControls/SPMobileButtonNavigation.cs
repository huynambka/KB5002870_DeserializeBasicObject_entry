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
public class SPMobileButtonNavigation : SPMobileNavigation
{
	private CommandFormat m_buttonFormat;

	private Command commandControl;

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

	public virtual CommandFormat ButtonFormat
	{
		get
		{
			return m_buttonFormat;
		}
		set
		{
			m_buttonFormat = value;
		}
	}

	public virtual Command CommandControl
	{
		get
		{
			if (commandControl == null)
			{
				commandControl = new Command();
			}
			return commandControl;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		MobileControl mobileControl = AddAccessKey(CreateButtonControl());
		if (mobileControl != null)
		{
			Controls.Add(mobileControl);
		}
	}

	protected virtual MobileControl CreateButtonControl()
	{
		MobileControl result = null;
		if (DisplayNavigation && !string.IsNullOrEmpty(Text))
		{
			CommandControl.Text = TextWithAccessKey;
			CommandControl.Format = ButtonFormat;
			CommandControl.Click += OnClick;
			CommandControl.BreakAfter = BreakAfter;
			result = CommandControl;
		}
		return result;
	}

	[Obsolete("Use SPMobileUtility.Redirect instead.")]
	protected virtual void Redirect()
	{
		if (!string.IsNullOrEmpty(RedirectUrl) && base.Capability != null)
		{
			string key = "requires303Redirect";
			string value = base.Capability[key];
			bool result = false;
			if (bool.TryParse(value, out result) && result)
			{
				int statusCode = 303;
				string statusDescription = "See Other";
				Context.Response.Clear();
				Context.Response.StatusCode = statusCode;
				Context.Response.StatusDescription = statusDescription;
				Context.Response.RedirectLocation = RedirectUrl;
				Context.Response.End();
			}
			else
			{
				SPUtility.Redirect(RedirectUrl, SPRedirectFlags.DoNotEncodeUrl, Context);
			}
		}
	}

	protected virtual void OnClick(object sender, EventArgs e)
	{
		SPMobileUtility.Redirect(RedirectUrl, SPRedirectFlags.DoNotEncodeUrl, Context);
	}
}
