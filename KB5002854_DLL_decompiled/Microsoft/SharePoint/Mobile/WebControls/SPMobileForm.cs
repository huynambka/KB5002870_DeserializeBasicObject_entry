using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileForm : HtmlForm
{
	private string m_WindowTitle = string.Empty;

	private SPMobilePageType m_PageType = SPMobilePageType.Invalid;

	public string EncType { get; set; }

	public override string ID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "__Mobile_StandardForm";
		}
	}

	public string WindowTitle
	{
		get
		{
			SPContext context = SPContext.GetContext(Context);
			if (string.IsNullOrEmpty(m_WindowTitle) && context != null)
			{
				string text = string.Empty;
				string text2 = string.Empty;
				string text3 = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileTitleSeparator");
				switch (PageType)
				{
				case SPMobilePageType.HomePage:
					text = context.Web.Title;
					text3 = string.Empty;
					break;
				case SPMobilePageType.DeletePage:
					text = ((context.List == null) ? string.Empty : context.List.Title);
					text2 = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileTitleDeleteItem");
					break;
				case SPMobilePageType.ErrorPage:
					text = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileTitleError");
					text3 = string.Empty;
					break;
				case SPMobilePageType.NotificationPage:
					text = (string)HttpContext.GetGlobalResourceObject("wss", "mobile_SharePoint_Notification_Title", CultureInfo.CurrentUICulture);
					text3 = string.Empty;
					break;
				case SPMobilePageType.View:
					text = ((context.List == null) ? string.Empty : context.List.Title);
					text3 = string.Empty;
					break;
				case SPMobilePageType.NewForm:
					text = ((context.List == null) ? string.Empty : context.List.Title);
					text2 = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileTitleNewItem");
					break;
				case SPMobilePageType.EditForm:
					text = ((context.List == null) ? string.Empty : context.List.Title);
					text2 = ((context.ListItem == null) ? string.Empty : context.ListItem.DisplayName);
					break;
				case SPMobilePageType.DispForm:
					text = ((context.List == null) ? string.Empty : context.List.Title);
					text2 = ((context.ListItem == null) ? string.Empty : context.ListItem.DisplayName);
					break;
				}
				m_WindowTitle = text + text3 + text2;
			}
			return m_WindowTitle;
		}
		set
		{
			m_WindowTitle = value;
		}
	}

	public SPMobilePageType PageType
	{
		get
		{
			return m_PageType;
		}
		set
		{
			m_PageType = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		SPContext context = SPContext.GetContext(Context);
		if (context != null && context.MobileContext != null)
		{
			Page.Title = SPHttpUtility.HtmlEncode(WindowTitle);
			switch (PageType)
			{
			case SPMobilePageType.HomePage:
				context.MobileContext.PageType = PAGETYPE.PAGE_DEFAULTVIEW;
				break;
			case SPMobilePageType.DeletePage:
				context.MobileContext.PageType = PAGETYPE.PAGE_EDITFORMDIALOG;
				break;
			case SPMobilePageType.ErrorPage:
			case SPMobilePageType.NotificationPage:
				context.MobileContext.PageType = PAGETYPE.PAGE_DIALOGVIEW;
				break;
			case SPMobilePageType.View:
				context.MobileContext.PageType = PAGETYPE.PAGE_VIEW;
				break;
			case SPMobilePageType.NewForm:
				context.MobileContext.PageType = PAGETYPE.PAGE_NEWFORM;
				break;
			case SPMobilePageType.EditForm:
				context.MobileContext.PageType = PAGETYPE.PAGE_EDITFORM;
				break;
			case SPMobilePageType.DispForm:
				context.MobileContext.PageType = PAGETYPE.PAGE_DISPLAYFORM;
				break;
			default:
				context.MobileContext.PageType = PAGETYPE.PAGE_INVALID;
				break;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}
}
