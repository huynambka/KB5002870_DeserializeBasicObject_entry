using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025AC RID: 9644
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobilePageContents : SPMobileComponent
	{
		// Token: 0x17007104 RID: 28932
		// (get) Token: 0x060178EB RID: 96491 RVA: 0x008F8474 File Offset: 0x008F6674
		public override string DefaultTemplateName
		{
			get
			{
				return "Adv_MobileHomePageContents";
			}
		}

		// Token: 0x17007105 RID: 28933
		// (get) Token: 0x060178EC RID: 96492 RVA: 0x008F847C File Offset: 0x008F667C
		public override string TemplateName
		{
			get
			{
				if (string.IsNullOrEmpty(base.TemplateName) || base.TemplateName == this.DefaultTemplateName)
				{
					string text = null;
					if (this.IsView)
					{
						switch (SPMobileUtility.GetViewMode())
						{
						case SPMobilePageViewMode.Simple:
							text = "Adv_MobileSimpleViewContents";
							break;
						case SPMobilePageViewMode.Detail:
							text = "Adv_MobileViewContents";
							break;
						case SPMobilePageViewMode.Thumbnail:
							text = "Adv_MobileThumbnailViewContents";
							break;
						}
					}
					else if (this.IsForm)
					{
						switch (this.PageType)
						{
						case PAGETYPE.PAGE_DISPLAYFORM:
							text = "Adv_MobileDispFormContents";
							break;
						case PAGETYPE.PAGE_EDITFORM:
							text = "Adv_MobileEditFormContents";
							break;
						case PAGETYPE.PAGE_NEWFORM:
							text = "Adv_MobileNewFormContents";
							break;
						}
					}
					else if (this.PageType == PAGETYPE.PAGE_DIALOGVIEW)
					{
						text = "Adv_MobileErrorPageContents";
					}
					else if (this.PageType == PAGETYPE.PAGE_EDITFORMDIALOG)
					{
						text = "Adv_MobileDeletePageContents";
					}
					else
					{
						text = this.DefaultTemplateName;
					}
					base.TemplateName = text;
				}
				return base.TemplateName;
			}
		}

		// Token: 0x060178ED RID: 96493 RVA: 0x008F8566 File Offset: 0x008F6766
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-page-content");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			this.RenderContents(writer);
			writer.RenderEndTag();
		}
	}
}
