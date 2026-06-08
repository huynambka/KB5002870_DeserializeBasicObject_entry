using System.Collections.Generic;
using System.Web.UI;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings;

internal sealed class MeetingsListGallerySource : WebPartGallerySourceBase
{
	public MeetingsListGallerySource(Page page)
		: base(page)
	{
	}

	protected override WebPartGalleryItemBase[] GetItemsCore()
	{
		List<WebPartGalleryItemBase> list = new List<WebPartGalleryItemBase>();
		foreach (SPListTemplate listTemplate in SPContext.Current.Web.ListTemplates)
		{
			if (MtgUtility.IsListTemplateShownForInsert(listTemplate.Type))
			{
				list.Add(new MeetingsListGalleryItem(this, base.Page, listTemplate));
			}
		}
		return list.ToArray();
	}
}
