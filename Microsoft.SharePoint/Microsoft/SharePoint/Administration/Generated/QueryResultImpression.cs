using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000B4 RID: 180
	internal class QueryResultImpression : BaseSlapiEvent
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00083F00 File Offset: 0x00082100
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x00083F08 File Offset: 0x00082108
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ClientType { get; private set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x00083F11 File Offset: 0x00082111
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x00083F19 File Offset: 0x00082119
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DidYouMean { get; private set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x00083F22 File Offset: 0x00082122
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x00083F2A File Offset: 0x0008212A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsAdvancedSearch { get; private set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00083F33 File Offset: 0x00082133
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x00083F3B File Offset: 0x0008213B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ProductVersion { get; private set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x00083F44 File Offset: 0x00082144
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x00083F4C File Offset: 0x0008214C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string Query { get; private set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x00083F55 File Offset: 0x00082155
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x00083F5D File Offset: 0x0008215D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string QueryHash { get; private set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00083F66 File Offset: 0x00082166
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x00083F6E File Offset: 0x0008216E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string QueryId { get; private set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00083F77 File Offset: 0x00082177
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x00083F7F File Offset: 0x0008217F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int QueryLocale { get; private set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x00083F88 File Offset: 0x00082188
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x00083F90 File Offset: 0x00082190
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool QuerySuggested { get; private set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x00083F99 File Offset: 0x00082199
		// (set) Token: 0x06000554 RID: 1364 RVA: 0x00083FA1 File Offset: 0x000821A1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string RankingModelId { get; private set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x00083FAA File Offset: 0x000821AA
		// (set) Token: 0x06000556 RID: 1366 RVA: 0x00083FB2 File Offset: 0x000821B2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Refiners { get; private set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00083FBB File Offset: 0x000821BB
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x00083FC3 File Offset: 0x000821C3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SessionId { get; private set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x00083FCC File Offset: 0x000821CC
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x00083FD4 File Offset: 0x000821D4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x00083FDD File Offset: 0x000821DD
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x00083FE5 File Offset: 0x000821E5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SourceId { get; private set; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00083FEE File Offset: 0x000821EE
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x00083FF6 File Offset: 0x000821F6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int TriggeredRulesCount { get; private set; }

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00083FFF File Offset: 0x000821FF
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x00084007 File Offset: 0x00082207
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UIVersion { get; private set; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x00084010 File Offset: 0x00082210
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x00084018 File Offset: 0x00082218
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid WebId { get; private set; }

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x00084021 File Offset: 0x00082221
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x00084029 File Offset: 0x00082229
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string WebTemplate { get; private set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00084032 File Offset: 0x00082232
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x0008403A File Offset: 0x0008223A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int WordsCount { get; private set; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x00084043 File Offset: 0x00082243
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x0008404B File Offset: 0x0008224B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PageImpressionId { get; private set; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x00084054 File Offset: 0x00082254
		// (set) Token: 0x0600056A RID: 1386 RVA: 0x0008405C File Offset: 0x0008225C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string BasePageImpressionId { get; private set; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x00084065 File Offset: 0x00082265
		// (set) Token: 0x0600056C RID: 1388 RVA: 0x0008406D File Offset: 0x0008226D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime SearchTime { get; private set; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x00084076 File Offset: 0x00082276
		// (set) Token: 0x0600056E RID: 1390 RVA: 0x0008407E File Offset: 0x0008227E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ClientFunction { get; private set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x00084087 File Offset: 0x00082287
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x0008408F File Offset: 0x0008228F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ClientFunctionDetails { get; private set; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x00084098 File Offset: 0x00082298
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x000840A0 File Offset: 0x000822A0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TenantId { get; private set; }

		// Token: 0x06000573 RID: 1395 RVA: 0x000840AC File Offset: 0x000822AC
		public QueryResultImpression(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("ClientType", out obj))
			{
				this.ClientType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DidYouMean", out obj))
			{
				this.DidYouMean = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("IsAdvancedSearch", out obj) && obj is bool)
			{
				this.IsAdvancedSearch = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("ProductVersion", out obj))
			{
				this.ProductVersion = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Query", out obj))
			{
				this.Query = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("QueryHash", out obj))
			{
				this.QueryHash = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("QueryId", out obj))
			{
				this.QueryId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("QueryLocale", out obj) && obj is int)
			{
				this.QueryLocale = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("QuerySuggested", out obj) && obj is bool)
			{
				this.QuerySuggested = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("RankingModelId", out obj))
			{
				this.RankingModelId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Refiners", out obj))
			{
				this.Refiners = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SessionId", out obj) && obj is Guid)
			{
				this.SessionId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SourceId", out obj) && obj is Guid)
			{
				this.SourceId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("TriggeredRulesCount", out obj) && obj is int)
			{
				this.TriggeredRulesCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("UIVersion", out obj))
			{
				this.UIVersion = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("WebId", out obj) && obj is Guid)
			{
				this.WebId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("WebTemplate", out obj))
			{
				this.WebTemplate = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("WordsCount", out obj) && obj is int)
			{
				this.WordsCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("PageImpressionId", out obj))
			{
				this.PageImpressionId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BasePageImpressionId", out obj))
			{
				this.BasePageImpressionId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SearchTime", out obj) && obj is DateTime)
			{
				this.SearchTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("ClientFunction", out obj))
			{
				this.ClientFunction = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ClientFunctionDetails", out obj))
			{
				this.ClientFunctionDetails = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TenantId", out obj) && obj is Guid)
			{
				this.TenantId = (Guid)obj;
			}
		}
	}
}
