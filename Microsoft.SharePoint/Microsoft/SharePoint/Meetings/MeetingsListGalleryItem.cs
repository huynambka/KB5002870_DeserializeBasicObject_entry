using System;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02002E8D RID: 11917
	internal sealed class MeetingsListGalleryItem : WebPartGalleryItemBase
	{
		// Token: 0x0601CD37 RID: 118071 RVA: 0x009D6EA4 File Offset: 0x009D50A4
		public MeetingsListGalleryItem(WebPartGallerySource source, Page page, SPListTemplate template)
			: base(source, page)
		{
			this.template = template;
		}

		// Token: 0x17009584 RID: 38276
		// (get) Token: 0x0601CD38 RID: 118072 RVA: 0x009D6EB5 File Offset: 0x009D50B5
		public override string Category
		{
			get
			{
				return SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgListCategoryName"));
			}
		}

		// Token: 0x17009585 RID: 38277
		// (get) Token: 0x0601CD39 RID: 118073 RVA: 0x009D6EC6 File Offset: 0x009D50C6
		public override string Description
		{
			get
			{
				return this.template.Description;
			}
		}

		// Token: 0x17009586 RID: 38278
		// (get) Token: 0x0601CD3A RID: 118074 RVA: 0x009D6ED3 File Offset: 0x009D50D3
		public override string IconUrl
		{
			get
			{
				return this.template.ImageUrl;
			}
		}

		// Token: 0x17009587 RID: 38279
		// (get) Token: 0x0601CD3B RID: 118075 RVA: 0x009D6EE0 File Offset: 0x009D50E0
		public override string Id
		{
			get
			{
				return this.template.InternalName;
			}
		}

		// Token: 0x17009588 RID: 38280
		// (get) Token: 0x0601CD3C RID: 118076 RVA: 0x009D6EED File Offset: 0x009D50ED
		public override bool IsRecommended
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17009589 RID: 38281
		// (get) Token: 0x0601CD3D RID: 118077 RVA: 0x009D6EF0 File Offset: 0x009D50F0
		public override string Title
		{
			get
			{
				return this.template.Name;
			}
		}

		// Token: 0x0601CD3E RID: 118078 RVA: 0x009D6EFD File Offset: 0x009D50FD
		public override string GetPreviewHtml()
		{
			if (!this.template.Unique)
			{
				return null;
			}
			return base.GetPreviewHtml();
		}

		// Token: 0x0601CD3F RID: 118079 RVA: 0x009D6F14 File Offset: 0x009D5114
		public override global::System.Web.UI.WebControls.WebParts.WebPart Instantiate()
		{
			SPWeb web = SPContext.Current.Web;
			string newListForTemplateAndPreferredName = MtgUtility.GetNewListForTemplateAndPreferredName(web, this.template.Unique, this.template.Type, this.Title);
			return SearchSTS.CreateWebPartFromList(web.Lists[newListForTemplateAndPreferredName], web);
		}

		// Token: 0x0401802F RID: 98351
		private readonly SPListTemplate template;
	}
}
