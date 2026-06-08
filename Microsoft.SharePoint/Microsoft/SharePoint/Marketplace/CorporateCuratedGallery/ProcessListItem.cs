using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001C92 RID: 7314
	// (Invoke) Token: 0x0601213E RID: 74046
	internal delegate bool ProcessListItem<T>(SPListItem listItem, ref List<T> resultList);
}
