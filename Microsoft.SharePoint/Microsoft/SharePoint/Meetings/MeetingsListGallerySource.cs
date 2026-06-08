using System;
using System.Collections.Generic;
using System.Web.UI;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02002E90 RID: 11920
	internal sealed class MeetingsListGallerySource : WebPartGallerySourceBase
	{
		// Token: 0x0601CD4E RID: 118094 RVA: 0x009D7183 File Offset: 0x009D5383
		public MeetingsListGallerySource(Page page)
			: base(page)
		{
		}

		// Token: 0x0601CD4F RID: 118095 RVA: 0x009D718C File Offset: 0x009D538C
		protected override WebPartGalleryItemBase[] GetItemsCore()
		{
			List<WebPartGalleryItemBase> list = new List<WebPartGalleryItemBase>();
			foreach (object obj in SPContext.Current.Web.ListTemplates)
			{
				SPListTemplate splistTemplate = (SPListTemplate)obj;
				if (MtgUtility.IsListTemplateShownForInsert(splistTemplate.Type))
				{
					list.Add(new MeetingsListGalleryItem(this, base.Page, splistTemplate));
				}
			}
			return list.ToArray();
		}
	}
}
