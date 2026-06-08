using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025A9 RID: 9641
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileForm : HtmlForm
	{
		// Token: 0x170070FE RID: 28926
		// (get) Token: 0x060178DD RID: 96477 RVA: 0x008F807B File Offset: 0x008F627B
		// (set) Token: 0x060178DE RID: 96478 RVA: 0x008F8083 File Offset: 0x008F6283
		public string EncType { get; set; }

		// Token: 0x170070FF RID: 28927
		// (get) Token: 0x060178DF RID: 96479 RVA: 0x008F808C File Offset: 0x008F628C
		public override string ID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "__Mobile_StandardForm";
			}
		}

		// Token: 0x060178E0 RID: 96480 RVA: 0x008F8094 File Offset: 0x008F6294
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			SPContext context = SPContext.GetContext(this.Context);
			if (context == null || context.MobileContext == null)
			{
				return;
			}
			this.Page.Title = SPHttpUtility.HtmlEncode(this.WindowTitle);
			switch (this.PageType)
			{
			case SPMobilePageType.HomePage:
				context.MobileContext.PageType = PAGETYPE.PAGE_DEFAULTVIEW;
				return;
			case SPMobilePageType.DeletePage:
				context.MobileContext.PageType = PAGETYPE.PAGE_EDITFORMDIALOG;
				return;
			case SPMobilePageType.View:
				context.MobileContext.PageType = PAGETYPE.PAGE_VIEW;
				return;
			case SPMobilePageType.NewForm:
				context.MobileContext.PageType = PAGETYPE.PAGE_NEWFORM;
				return;
			case SPMobilePageType.EditForm:
				context.MobileContext.PageType = PAGETYPE.PAGE_EDITFORM;
				return;
			case SPMobilePageType.DispForm:
				context.MobileContext.PageType = PAGETYPE.PAGE_DISPLAYFORM;
				return;
			case SPMobilePageType.ErrorPage:
			case SPMobilePageType.NotificationPage:
				context.MobileContext.PageType = PAGETYPE.PAGE_DIALOGVIEW;
				return;
			}
			context.MobileContext.PageType = PAGETYPE.PAGE_INVALID;
		}

		// Token: 0x060178E1 RID: 96481 RVA: 0x008F8170 File Offset: 0x008F6370
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
		}

		// Token: 0x17007100 RID: 28928
		// (get) Token: 0x060178E2 RID: 96482 RVA: 0x008F817C File Offset: 0x008F637C
		// (set) Token: 0x060178E3 RID: 96483 RVA: 0x008F8373 File Offset: 0x008F6573
		public string WindowTitle
		{
			get
			{
				SPContext context = SPContext.GetContext(this.Context);
				if (string.IsNullOrEmpty(this.m_WindowTitle) && context != null)
				{
					string text = string.Empty;
					string text2 = string.Empty;
					string text3 = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileTitleSeparator", new object[0]);
					switch (this.PageType)
					{
					case SPMobilePageType.HomePage:
						text = context.Web.Title;
						text3 = string.Empty;
						break;
					case SPMobilePageType.DeletePage:
						text = ((context.List == null) ? string.Empty : context.List.Title);
						text2 = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileTitleDeleteItem", new object[0]);
						break;
					case SPMobilePageType.View:
						text = ((context.List == null) ? string.Empty : context.List.Title);
						text3 = string.Empty;
						break;
					case SPMobilePageType.NewForm:
						text = ((context.List == null) ? string.Empty : context.List.Title);
						text2 = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileTitleNewItem", new object[0]);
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
						text = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileTitleError", new object[0]);
						text3 = string.Empty;
						break;
					case SPMobilePageType.NotificationPage:
						text = (string)HttpContext.GetGlobalResourceObject("wss", "mobile_SharePoint_Notification_Title", CultureInfo.CurrentUICulture);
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

		// Token: 0x17007101 RID: 28929
		// (get) Token: 0x060178E4 RID: 96484 RVA: 0x008F837C File Offset: 0x008F657C
		// (set) Token: 0x060178E5 RID: 96485 RVA: 0x008F8384 File Offset: 0x008F6584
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

		// Token: 0x0400F255 RID: 62037
		private string m_WindowTitle = string.Empty;

		// Token: 0x0400F256 RID: 62038
		private SPMobilePageType m_PageType = SPMobilePageType.Invalid;
	}
}
