using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobilePageContents : SPMobileComponent
{
	public override string DefaultTemplateName => "Adv_MobileHomePageContents";

	public override string TemplateName
	{
		get
		{
			if (string.IsNullOrEmpty(base.TemplateName) || base.TemplateName == DefaultTemplateName)
			{
				string templateName = null;
				if (IsView)
				{
					switch ((SPMobilePageViewMode)SPMobileUtility.GetViewMode())
					{
					case SPMobilePageViewMode.Simple:
						templateName = "Adv_MobileSimpleViewContents";
						break;
					case SPMobilePageViewMode.Detail:
						templateName = "Adv_MobileViewContents";
						break;
					case SPMobilePageViewMode.Thumbnail:
						templateName = "Adv_MobileThumbnailViewContents";
						break;
					}
				}
				else if (!IsForm)
				{
					templateName = ((PageType == PAGETYPE.PAGE_DIALOGVIEW) ? "Adv_MobileErrorPageContents" : ((PageType != PAGETYPE.PAGE_EDITFORMDIALOG) ? DefaultTemplateName : "Adv_MobileDeletePageContents"));
				}
				else
				{
					switch (PageType)
					{
					case PAGETYPE.PAGE_DISPLAYFORM:
						templateName = "Adv_MobileDispFormContents";
						break;
					case PAGETYPE.PAGE_EDITFORM:
						templateName = "Adv_MobileEditFormContents";
						break;
					case PAGETYPE.PAGE_NEWFORM:
						templateName = "Adv_MobileNewFormContents";
						break;
					}
				}
				base.TemplateName = templateName;
			}
			return base.TemplateName;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-page-content");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		RenderContents(writer);
		writer.RenderEndTag();
	}
}
