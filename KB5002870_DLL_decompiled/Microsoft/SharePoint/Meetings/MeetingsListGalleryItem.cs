using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings;

internal sealed class MeetingsListGalleryItem : WebPartGalleryItemBase
{
	private readonly SPListTemplate template;

	public override string Category => SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgListCategoryName"));

	public override string Description => template.Description;

	public override string IconUrl => template.ImageUrl;

	public override string Id => template.InternalName;

	public override bool IsRecommended => true;

	public override string Title => template.Name;

	public MeetingsListGalleryItem(WebPartGallerySource source, Page page, SPListTemplate template)
		: base(source, page)
	{
		this.template = template;
	}

	public override string GetPreviewHtml()
	{
		if (!template.Unique)
		{
			return null;
		}
		return base.GetPreviewHtml();
	}

	public override System.Web.UI.WebControls.WebParts.WebPart Instantiate()
	{
		SPWeb web = SPContext.Current.Web;
		string newListForTemplateAndPreferredName = MtgUtility.GetNewListForTemplateAndPreferredName(web, template.Unique, template.Type, Title);
		return SearchSTS.CreateWebPartFromList(web.Lists[newListForTemplateAndPreferredName], web);
	}
}
