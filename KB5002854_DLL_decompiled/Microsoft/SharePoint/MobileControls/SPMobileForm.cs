using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileForm : Form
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
				string text3 = SPResource.GetString("MobileTitleSeparator");
				switch (PageType)
				{
				case SPMobilePageType.HomePage:
					text = context.Web.Title;
					text3 = string.Empty;
					break;
				case SPMobilePageType.DeletePage:
					text = ((context.List == null) ? string.Empty : context.List.Title);
					text2 = SPResource.GetString("MobileTitleDeleteItem");
					break;
				case SPMobilePageType.ErrorPage:
					text = SPResource.GetString("MobileTitleError");
					text3 = string.Empty;
					break;
				case SPMobilePageType.View:
					text = ((context.List == null) ? string.Empty : context.List.Title);
					text3 = string.Empty;
					break;
				case SPMobilePageType.NewForm:
					text = ((context.List == null) ? string.Empty : context.List.Title);
					text2 = SPResource.GetString("MobileTitleNewItem");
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
	protected override void OnActivate(EventArgs e)
	{
		string controlIdFromHiddenVariables = SPMobileUtility.GetControlIdFromHiddenVariables(base.MobilePage);
		string pickedUpUserValue = SPMobileUtility.GetPickedUpUserValue(base.MobilePage);
		if (!string.IsNullOrEmpty(controlIdFromHiddenVariables) && !string.IsNullOrEmpty(pickedUpUserValue))
		{
			Control control = SPMobileUtility.FindControl(controlIdFromHiddenVariables, this);
			if (control != null)
			{
				base.MobilePage.HiddenVariables[controlIdFromHiddenVariables] = pickedUpUserValue;
			}
			if (control is SPMobileSelectionList sPMobileSelectionList)
			{
				if (sPMobileSelectionList.Items.Count > 0)
				{
					int num = GroupBoardMobileUtility.ExtractUserIdAsInt(sPMobileSelectionList.Items[0].Value);
					if (num == -1)
					{
						sPMobileSelectionList.Items.RemoveAt(0);
					}
				}
				SPMobileUtility.InsertAsFirstUserItem(sPMobileSelectionList, pickedUpUserValue, 0);
			}
			else if (control is SPMobileLabel sPMobileLabel)
			{
				string text = SPMobileUtility.ExtractUserName(pickedUpUserValue);
				if (!string.IsNullOrEmpty(text))
				{
					sPMobileLabel.Text = text;
				}
			}
		}
		base.OnActivate(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		SPContext context = SPContext.GetContext(Context);
		if (context != null && context.MobileContext != null)
		{
			base.Title = SPHttpUtility.HtmlEncode(WindowTitle);
			switch (PageType)
			{
			case SPMobilePageType.HomePage:
				context.MobileContext.PageType = PAGETYPE.PAGE_DEFAULTVIEW;
				break;
			case SPMobilePageType.DeletePage:
				context.MobileContext.PageType = PAGETYPE.PAGE_EDITFORMDIALOG;
				break;
			case SPMobilePageType.ErrorPage:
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
			SPMobilePage sPMobilePage = base.MobilePage as SPMobilePage;
			if (sPMobilePage.Capability != null)
			{
				context.MobileContext.MarkupLanguage = sPMobilePage.Capability.PreferredRenderingType;
			}
			if (Paginate)
			{
				base.PagerStyle.NextPageText = SPResource.GetString("MobileNextPageNavigationText");
				base.PagerStyle.PreviousPageText = SPResource.GetString("MobilePreviousPageNavigationText");
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!base.MobilePage.IsPostBack && Paginate)
		{
			int currentPageNumber = SPMobileUtility.GetCurrentPageNumber();
			if (currentPageNumber > 0 && currentPageNumber <= base.PageCount)
			{
				base.CurrentPage = currentPageNumber;
			}
		}
	}
}
