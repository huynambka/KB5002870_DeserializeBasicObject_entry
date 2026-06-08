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
public sealed class SPMobilePaginateNavigation : MobileControl
{
	private SPMobileButtonNavigation firstPageLinkControl;

	private SPMobileButtonNavigation lastPageLinkControl;

	private Label m_WhiteSpaceControl;

	internal SPMobileButtonNavigation FirstPageLinkControl
	{
		get
		{
			if (firstPageLinkControl == null)
			{
				firstPageLinkControl = new SPMobileButtonNavigation();
				firstPageLinkControl.BreakAfter = false;
				firstPageLinkControl.ButtonFormat = CommandFormat.Link;
				firstPageLinkControl.CommandControl.Click += OnFirstPageLinkClick;
			}
			return firstPageLinkControl;
		}
	}

	public string FirstPageText
	{
		get
		{
			return FirstPageLinkControl.Text;
		}
		set
		{
			FirstPageLinkControl.Text = value;
		}
	}

	public string FirstPageAccessKey
	{
		get
		{
			return FirstPageLinkControl.AccessKey;
		}
		set
		{
			FirstPageLinkControl.AccessKey = value;
		}
	}

	internal string LastPageIndexKey => base.MobilePage.ActiveForm.UniqueID + "_LastPage";

	internal int LastPageIndex
	{
		get
		{
			object obj = base.MobilePage.HiddenVariables[LastPageIndexKey];
			if (obj != null)
			{
				return Convert.ToInt32(obj, CultureInfo.InvariantCulture);
			}
			return -1;
		}
		set
		{
			string value2 = Convert.ToString(value, CultureInfo.InvariantCulture);
			base.MobilePage.HiddenVariables[LastPageIndexKey] = value2;
		}
	}

	internal SPMobileButtonNavigation LastPageLinkControl
	{
		get
		{
			if (lastPageLinkControl == null)
			{
				lastPageLinkControl = new SPMobileButtonNavigation();
				lastPageLinkControl.BreakAfter = BreakAfter;
				lastPageLinkControl.ButtonFormat = CommandFormat.Link;
				lastPageLinkControl.CommandControl.Click += OnLastPageLinkClick;
			}
			return lastPageLinkControl;
		}
	}

	public string LastPageText
	{
		get
		{
			return LastPageLinkControl.Text;
		}
		set
		{
			LastPageLinkControl.Text = value;
		}
	}

	public string LastPageAccessKey
	{
		get
		{
			return LastPageLinkControl.AccessKey;
		}
		set
		{
			LastPageLinkControl.AccessKey = value;
		}
	}

	internal Label WhiteSpaceControl
	{
		get
		{
			if (m_WhiteSpaceControl == null)
			{
				m_WhiteSpaceControl = new Label();
				m_WhiteSpaceControl.Text = " ";
				m_WhiteSpaceControl.BreakAfter = false;
			}
			return m_WhiteSpaceControl;
		}
	}

	private void OnFirstPageLinkClick(object sender, EventArgs e)
	{
		base.MobilePage.ActiveForm.CurrentPage = 1;
	}

	private void OnLastPageLinkClick(object sender, EventArgs e)
	{
		base.MobilePage.ActiveForm.CurrentPage = LastPageIndex;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Controls.Add(FirstPageLinkControl);
		Controls.Add(WhiteSpaceControl);
		Controls.Add(LastPageLinkControl);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (LastPageIndex == -1)
		{
			LastPageIndex = base.MobilePage.ActiveForm.PageCount;
		}
		int currentPage = base.MobilePage.ActiveForm.CurrentPage;
		FirstPageLinkControl.Visible = currentPage != 1;
		WhiteSpaceControl.Visible = currentPage != 1;
		LastPageLinkControl.Visible = currentPage != LastPageIndex;
	}
}
