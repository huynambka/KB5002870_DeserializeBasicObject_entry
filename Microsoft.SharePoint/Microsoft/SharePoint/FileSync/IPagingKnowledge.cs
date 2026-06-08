using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003474 RID: 13428
	internal interface IPagingKnowledge
	{
		// Token: 0x1700A19C RID: 41372
		// (get) Token: 0x0601F55D RID: 128349
		SPChangeToken ChangeToken { get; }

		// Token: 0x1700A19D RID: 41373
		// (get) Token: 0x0601F55E RID: 128350
		int MaxItemCount { get; }

		// Token: 0x1700A19E RID: 41374
		// (get) Token: 0x0601F55F RID: 128351
		bool IsFirstPage { get; }

		// Token: 0x1700A19F RID: 41375
		// (get) Token: 0x0601F560 RID: 128352
		PagingKnowledgeType PageKnowledgeType { get; }

		// Token: 0x1700A1A0 RID: 41376
		// (get) Token: 0x0601F561 RID: 128353
		string PageKnowledge { get; }

		// Token: 0x1700A1A1 RID: 41377
		// (get) Token: 0x0601F562 RID: 128354
		int NumItemsReturned { get; }

		// Token: 0x1700A1A2 RID: 41378
		// (get) Token: 0x0601F563 RID: 128355
		bool HasMoreData { get; }

		// Token: 0x0601F564 RID: 128356
		void InitializePageKnowledge(SPList list);

		// Token: 0x0601F565 RID: 128357
		void AddPageKnowledgeToQuery(SPQuery query);

		// Token: 0x0601F566 RID: 128358
		void ExtractPageKnowledgeFromResults(SPListItemCollection listItemCollection);

		// Token: 0x0601F567 RID: 128359
		void AddPageKnowledgeToQuery(SPChangeQuery query);

		// Token: 0x0601F568 RID: 128360
		void ExtractPageKnowledgeFromResults(SPChangeToken lastChangeToken, int nItemsReturned, SPChangeToken actualChangeTokenFromQuery);
	}
}
