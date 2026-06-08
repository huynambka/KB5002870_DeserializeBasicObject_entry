using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000B6 RID: 182
	internal class QueryResultImpressionResult : BaseSlapiEvent
	{
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x00084594 File Offset: 0x00082794
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x0008459C File Offset: 0x0008279C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int BlockType { get; private set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x000845A5 File Offset: 0x000827A5
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x000845AD File Offset: 0x000827AD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ResultPosition { get; private set; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x000845B6 File Offset: 0x000827B6
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x000845BE File Offset: 0x000827BE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string Url { get; private set; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x000845C7 File Offset: 0x000827C7
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x000845CF File Offset: 0x000827CF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PageImpressionId { get; private set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x000845D8 File Offset: 0x000827D8
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x000845E0 File Offset: 0x000827E0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DocId { get; private set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x000845E9 File Offset: 0x000827E9
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x000845F1 File Offset: 0x000827F1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SiteId { get; private set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x000845FA File Offset: 0x000827FA
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x00084602 File Offset: 0x00082802
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string WebId { get; private set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0008460B File Offset: 0x0008280B
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x00084613 File Offset: 0x00082813
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ListId { get; private set; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0008461C File Offset: 0x0008281C
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x00084624 File Offset: 0x00082824
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UniqueId { get; private set; }

		// Token: 0x06000593 RID: 1427 RVA: 0x00084630 File Offset: 0x00082830
		public QueryResultImpressionResult(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("BlockType", out obj) && obj is int)
			{
				this.BlockType = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ResultPosition", out obj) && obj is int)
			{
				this.ResultPosition = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Url", out obj))
			{
				this.Url = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PageImpressionId", out obj))
			{
				this.PageImpressionId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DocId", out obj) && obj is long)
			{
				this.DocId = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteId", out obj))
			{
				this.SiteId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("WebId", out obj))
			{
				this.WebId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ListId", out obj))
			{
				this.ListId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UniqueId", out obj))
			{
				this.UniqueId = obj as string;
			}
		}
	}
}
