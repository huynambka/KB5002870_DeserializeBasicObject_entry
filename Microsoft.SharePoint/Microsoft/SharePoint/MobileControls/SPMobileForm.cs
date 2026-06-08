using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200264E RID: 9806
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileForm : Form
	{
		// Token: 0x170072BD RID: 29373
		// (get) Token: 0x06017CAA RID: 97450 RVA: 0x00905D86 File Offset: 0x00903F86
		// (set) Token: 0x06017CAB RID: 97451 RVA: 0x00905D8E File Offset: 0x00903F8E
		public string EncType { get; set; }

		// Token: 0x170072BE RID: 29374
		// (get) Token: 0x06017CAC RID: 97452 RVA: 0x00905D97 File Offset: 0x00903F97
		public override string ID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "__Mobile_StandardForm";
			}
		}

		// Token: 0x06017CAD RID: 97453 RVA: 0x00905DA0 File Offset: 0x00903FA0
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
				SPMobileSelectionList spmobileSelectionList = control as SPMobileSelectionList;
				if (spmobileSelectionList != null)
				{
					if (spmobileSelectionList.Items.Count > 0)
					{
						int num = GroupBoardMobileUtility.ExtractUserIdAsInt(spmobileSelectionList.Items[0].Value);
						if (num == -1)
						{
							spmobileSelectionList.Items.RemoveAt(0);
						}
					}
					SPMobileUtility.InsertAsFirstUserItem(spmobileSelectionList, pickedUpUserValue, 0);
				}
				else
				{
					SPMobileLabel spmobileLabel = control as SPMobileLabel;
					if (spmobileLabel != null)
					{
						string text = SPMobileUtility.ExtractUserName(pickedUpUserValue);
						if (!string.IsNullOrEmpty(text))
						{
							spmobileLabel.Text = text;
						}
					}
				}
			}
			base.OnActivate(e);
		}

		// Token: 0x06017CAE RID: 97454 RVA: 0x00905E70 File Offset: 0x00904070
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			SPContext context = SPContext.GetContext(this.Context);
			if (context == null || context.MobileContext == null)
			{
				return;
			}
			base.Title = SPHttpUtility.HtmlEncode(this.WindowTitle);
			switch (this.PageType)
			{
			case SPMobilePageType.HomePage:
				context.MobileContext.PageType = PAGETYPE.PAGE_DEFAULTVIEW;
				goto IL_00CD;
			case SPMobilePageType.DeletePage:
				context.MobileContext.PageType = PAGETYPE.PAGE_EDITFORMDIALOG;
				goto IL_00CD;
			case SPMobilePageType.View:
				context.MobileContext.PageType = PAGETYPE.PAGE_VIEW;
				goto IL_00CD;
			case SPMobilePageType.NewForm:
				context.MobileContext.PageType = PAGETYPE.PAGE_NEWFORM;
				goto IL_00CD;
			case SPMobilePageType.EditForm:
				context.MobileContext.PageType = PAGETYPE.PAGE_EDITFORM;
				goto IL_00CD;
			case SPMobilePageType.DispForm:
				context.MobileContext.PageType = PAGETYPE.PAGE_DISPLAYFORM;
				goto IL_00CD;
			case SPMobilePageType.ErrorPage:
				context.MobileContext.PageType = PAGETYPE.PAGE_DIALOGVIEW;
				goto IL_00CD;
			}
			context.MobileContext.PageType = PAGETYPE.PAGE_INVALID;
			IL_00CD:
			SPMobilePage spmobilePage = base.MobilePage as SPMobilePage;
			if (spmobilePage.Capability != null)
			{
				context.MobileContext.MarkupLanguage = spmobilePage.Capability.PreferredRenderingType;
			}
			if (this.Paginate)
			{
				base.PagerStyle.NextPageText = SPResource.GetString("MobileNextPageNavigationText", new object[0]);
				base.PagerStyle.PreviousPageText = SPResource.GetString("MobilePreviousPageNavigationText", new object[0]);
			}
		}

		// Token: 0x06017CAF RID: 97455 RVA: 0x00905FB4 File Offset: 0x009041B4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!base.MobilePage.IsPostBack && this.Paginate)
			{
				int currentPageNumber = SPMobileUtility.GetCurrentPageNumber();
				if (currentPageNumber > 0 && currentPageNumber <= base.PageCount)
				{
					base.CurrentPage = currentPageNumber;
				}
			}
		}

		// Token: 0x170072BF RID: 29375
		// (get) Token: 0x06017CB0 RID: 97456 RVA: 0x00905FF8 File Offset: 0x009041F8
		// (set) Token: 0x06017CB1 RID: 97457 RVA: 0x009061B2 File Offset: 0x009043B2
		public string WindowTitle
		{
			get
			{
				SPContext context = SPContext.GetContext(this.Context);
				if (string.IsNullOrEmpty(this.m_WindowTitle) && context != null)
				{
					string text = string.Empty;
					string text2 = string.Empty;
					string text3 = SPResource.GetString("MobileTitleSeparator", new object[0]);
					switch (this.PageType)
					{
					case SPMobilePageType.HomePage:
						text = context.Web.Title;
						text3 = string.Empty;
						break;
					case SPMobilePageType.DeletePage:
						text = ((context.List == null) ? string.Empty : context.List.Title);
						text2 = SPResource.GetString("MobileTitleDeleteItem", new object[0]);
						break;
					case SPMobilePageType.View:
						text = ((context.List == null) ? string.Empty : context.List.Title);
						text3 = string.Empty;
						break;
					case SPMobilePageType.NewForm:
						text = ((context.List == null) ? string.Empty : context.List.Title);
						text2 = SPResource.GetString("MobileTitleNewItem", new object[0]);
						break;
					case SPMobilePageType.EditForm:
						text = ((context.List == null) ? string.Empty : context.List.Title);
						text2 = ((context.ListItem == null) ? string.Empty : context.ListItem.DisplayName);
						break;
					case SPMobilePageType.DispForm:
						text = ((context.List == null) ? string.Empty : context.List.Title);
						text2 = ((context.ListItem == null) ? string.Empty : context.ListItem.DisplayName);
						break;
					case SPMobilePageType.ErrorPage:
						text = SPResource.GetString("MobileTitleError", new object[0]);
						text3 = string.Empty;
						break;
					}
					this.m_WindowTitle = text + text3 + text2;
				}
				return this.m_WindowTitle;
			}
			set
			{
				this.m_WindowTitle = value;
			}
		}

		// Token: 0x170072C0 RID: 29376
		// (get) Token: 0x06017CB2 RID: 97458 RVA: 0x009061BB File Offset: 0x009043BB
		// (set) Token: 0x06017CB3 RID: 97459 RVA: 0x009061C3 File Offset: 0x009043C3
		public SPMobilePageType PageType
		{
			get
			{
				return this.m_PageType;
			}
			set
			{
				this.m_PageType = value;
			}
		}

		// Token: 0x0400F303 RID: 62211
		private string m_WindowTitle = string.Empty;

		// Token: 0x0400F304 RID: 62212
		private SPMobilePageType m_PageType = SPMobilePageType.Invalid;
	}
}
