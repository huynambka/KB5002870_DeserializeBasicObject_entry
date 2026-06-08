using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000032 RID: 50
	internal class SearchSettingsPortabilityUsage : SPSimpleUsageEvent
	{
		// Token: 0x060002AF RID: 687 RVA: 0x00073E58 File Offset: 0x00072058
		public SearchSettingsPortabilityUsage(bool pIsExport, string pProductVersion, Guid pWebId, string pWebTemplate, Guid pSiteId, bool pDefaultSourceIsChanged, bool pQueryRulesIsChanged, bool pSearchSourcesIsChanged, bool pRankingModelIsChanged, bool pResultTypesIsChanged)
		{
			this.IsExport = pIsExport;
			this.ProductVersion = pProductVersion;
			this.WebId = pWebId;
			this.WebTemplate = pWebTemplate;
			this.SiteId = pSiteId;
			this.DefaultSourceIsChanged = pDefaultSourceIsChanged;
			this.QueryRulesIsChanged = pQueryRulesIsChanged;
			this.SearchSourcesIsChanged = pSearchSourcesIsChanged;
			this.RankingModelIsChanged = pRankingModelIsChanged;
			this.ResultTypesIsChanged = pResultTypesIsChanged;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00073EB8 File Offset: 0x000720B8
		internal SearchSettingsPortabilityUsage()
		{
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x00073EC0 File Offset: 0x000720C0
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "IsExport", this.IsExport },
					{ "ProductVersion", this.ProductVersion },
					{ "WebId", this.WebId },
					{ "WebTemplate", this.WebTemplate },
					{ "SiteId", this.SiteId },
					{ "DefaultSourceIsChanged", this.DefaultSourceIsChanged },
					{ "QueryRulesIsChanged", this.QueryRulesIsChanged },
					{ "SearchSourcesIsChanged", this.SearchSourcesIsChanged },
					{ "RankingModelIsChanged", this.RankingModelIsChanged },
					{ "ResultTypesIsChanged", this.ResultTypesIsChanged }
				};
			}
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00073FA6 File Offset: 0x000721A6
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SearchSettingsPortabilityUsage", this.PropertyDictionary);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00073FB8 File Offset: 0x000721B8
		public static void WriteLog(bool pIsExport, string pProductVersion, Guid pWebId, string pWebTemplate, Guid pSiteId, bool pDefaultSourceIsChanged, bool pQueryRulesIsChanged, bool pSearchSourcesIsChanged, bool pRankingModelIsChanged, bool pResultTypesIsChanged)
		{
			SPSimpleUsageEventLog.WriteLog("SearchSettingsPortabilityUsage", new Dictionary<string, object>
			{
				{ "IsExport", pIsExport },
				{ "ProductVersion", pProductVersion },
				{ "WebId", pWebId },
				{ "WebTemplate", pWebTemplate },
				{ "SiteId", pSiteId },
				{ "DefaultSourceIsChanged", pDefaultSourceIsChanged },
				{ "QueryRulesIsChanged", pQueryRulesIsChanged },
				{ "SearchSourcesIsChanged", pSearchSourcesIsChanged },
				{ "RankingModelIsChanged", pRankingModelIsChanged },
				{ "ResultTypesIsChanged", pResultTypesIsChanged }
			});
		}

		// Token: 0x0400009B RID: 155
		internal bool IsExport;

		// Token: 0x0400009C RID: 156
		internal string ProductVersion;

		// Token: 0x0400009D RID: 157
		internal Guid WebId;

		// Token: 0x0400009E RID: 158
		internal string WebTemplate;

		// Token: 0x0400009F RID: 159
		internal Guid SiteId;

		// Token: 0x040000A0 RID: 160
		internal bool DefaultSourceIsChanged;

		// Token: 0x040000A1 RID: 161
		internal bool QueryRulesIsChanged;

		// Token: 0x040000A2 RID: 162
		internal bool SearchSourcesIsChanged;

		// Token: 0x040000A3 RID: 163
		internal bool RankingModelIsChanged;

		// Token: 0x040000A4 RID: 164
		internal bool ResultTypesIsChanged;
	}
}
