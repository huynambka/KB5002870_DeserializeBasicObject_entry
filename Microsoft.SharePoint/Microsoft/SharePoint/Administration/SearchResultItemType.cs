using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000033 RID: 51
	internal class SearchResultItemType : SPSimpleUsageEvent
	{
		// Token: 0x060002B4 RID: 692 RVA: 0x0007407C File Offset: 0x0007227C
		public SearchResultItemType(Guid pResultItemTypeId, string pAction, string pResultItemTypeName, Guid pWebId, Guid pSiteId, string pRules, int pRulePriority, string pDisplayProperties, string pDisplayTemplateUrl, Guid pSourceId, bool pOptimizeForFrequentUse)
		{
			this.ResultItemTypeId = pResultItemTypeId;
			this.Action = pAction;
			this.ResultItemTypeName = pResultItemTypeName;
			this.WebId = pWebId;
			this.SiteId = pSiteId;
			this.Rules = pRules;
			this.RulePriority = pRulePriority;
			this.DisplayProperties = pDisplayProperties;
			this.DisplayTemplateUrl = pDisplayTemplateUrl;
			this.SourceId = pSourceId;
			this.OptimizeForFrequentUse = pOptimizeForFrequentUse;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x000740E4 File Offset: 0x000722E4
		internal SearchResultItemType()
		{
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x000740EC File Offset: 0x000722EC
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "ResultItemTypeId", this.ResultItemTypeId },
					{ "Action", this.Action },
					{ "ResultItemTypeName", this.ResultItemTypeName },
					{ "WebId", this.WebId },
					{ "SiteId", this.SiteId },
					{ "Rules", this.Rules },
					{ "RulePriority", this.RulePriority },
					{ "DisplayProperties", this.DisplayProperties },
					{ "DisplayTemplateUrl", this.DisplayTemplateUrl },
					{ "SourceId", this.SourceId },
					{ "OptimizeForFrequentUse", this.OptimizeForFrequentUse }
				};
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x000741D9 File Offset: 0x000723D9
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SearchResultItemType", this.PropertyDictionary);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x000741EC File Offset: 0x000723EC
		public static void WriteLog(Guid pResultItemTypeId, string pAction, string pResultItemTypeName, Guid pWebId, Guid pSiteId, string pRules, int pRulePriority, string pDisplayProperties, string pDisplayTemplateUrl, Guid pSourceId, bool pOptimizeForFrequentUse)
		{
			SPSimpleUsageEventLog.WriteLog("SearchResultItemType", new Dictionary<string, object>
			{
				{ "ResultItemTypeId", pResultItemTypeId },
				{ "Action", pAction },
				{ "ResultItemTypeName", pResultItemTypeName },
				{ "WebId", pWebId },
				{ "SiteId", pSiteId },
				{ "Rules", pRules },
				{ "RulePriority", pRulePriority },
				{ "DisplayProperties", pDisplayProperties },
				{ "DisplayTemplateUrl", pDisplayTemplateUrl },
				{ "SourceId", pSourceId },
				{ "OptimizeForFrequentUse", pOptimizeForFrequentUse }
			});
		}

		// Token: 0x040000A5 RID: 165
		internal Guid ResultItemTypeId;

		// Token: 0x040000A6 RID: 166
		internal string Action;

		// Token: 0x040000A7 RID: 167
		internal string ResultItemTypeName;

		// Token: 0x040000A8 RID: 168
		internal Guid WebId;

		// Token: 0x040000A9 RID: 169
		internal Guid SiteId;

		// Token: 0x040000AA RID: 170
		internal string Rules;

		// Token: 0x040000AB RID: 171
		internal int RulePriority;

		// Token: 0x040000AC RID: 172
		internal string DisplayProperties;

		// Token: 0x040000AD RID: 173
		internal string DisplayTemplateUrl;

		// Token: 0x040000AE RID: 174
		internal Guid SourceId;

		// Token: 0x040000AF RID: 175
		internal bool OptimizeForFrequentUse;
	}
}
