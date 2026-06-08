using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E78 RID: 11896
	internal sealed class LocalizedWebCategoryNameAttribute : SPWebCategoryNameAttribute
	{
		// Token: 0x0601CCA4 RID: 117924 RVA: 0x009D3D92 File Offset: 0x009D1F92
		internal LocalizedWebCategoryNameAttribute()
		{
		}

		// Token: 0x0601CCA5 RID: 117925 RVA: 0x009D3D9A File Offset: 0x009D1F9A
		internal LocalizedWebCategoryNameAttribute(string resKey)
			: base(resKey)
		{
		}

		// Token: 0x17009561 RID: 38241
		// (get) Token: 0x0601CCA6 RID: 117926 RVA: 0x009D3DA3 File Offset: 0x009D1FA3
		public override string CategoryName
		{
			get
			{
				return WebPartPageResource.GetString(base.CategoryNameValue);
			}
		}
	}
}
