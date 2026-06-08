using System;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B14 RID: 2836
	internal class SPRoutingRuleCollectionEvaluator : SPRequestManagementRuleEvaluator<SPRoutingRule>
	{
		// Token: 0x060079ED RID: 31213 RVA: 0x00384F31 File Offset: 0x00383131
		public SPRoutingRuleCollectionEvaluator(SPRequestManagementSettings settings)
			: base(settings)
		{
		}

		// Token: 0x060079EE RID: 31214 RVA: 0x00384F3C File Offset: 0x0038313C
		internal SPRoutingTargetPoolCollection EvaluateRoutingRules(HttpRequest request)
		{
			base.EnsureFreshData();
			SPRoutingTargetPoolCollection sproutingTargetPoolCollection = new SPRoutingTargetPoolCollection();
			if (this.m_LookupHelpers != null)
			{
				foreach (int num in this.m_LookupHelpers.Keys)
				{
					ULS.SendTraceTag(1120162U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Evaluating rules for execution group '{0}'", new object[] { num });
					SPRoutingRuleLookupHelper sproutingRuleLookupHelper = this.m_LookupHelpers[num] as SPRoutingRuleLookupHelper;
					if (sproutingRuleLookupHelper != null)
					{
						sproutingTargetPoolCollection = sproutingRuleLookupHelper.EvaluateRoutingRules(request);
						if (sproutingTargetPoolCollection.Count > 0)
						{
							ULS.SendTraceTag(1120163U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found matching rule in execution group '{0}'", new object[] { num });
							break;
						}
					}
				}
			}
			return sproutingTargetPoolCollection;
		}

		// Token: 0x060079EF RID: 31215 RVA: 0x00385030 File Offset: 0x00383230
		protected override SPRequestManagementRuleLookupHelper<SPRoutingRule> CreateLookupHelper()
		{
			return new SPRoutingRuleLookupHelper(this.m_Settings);
		}

		// Token: 0x060079F0 RID: 31216 RVA: 0x0038503D File Offset: 0x0038323D
		protected override SPRequestManagementRuleCollection<SPRoutingRule> GetPersistedRules()
		{
			return this.m_Settings.RoutingRules;
		}

		// Token: 0x060079F1 RID: 31217 RVA: 0x0038504A File Offset: 0x0038324A
		protected override bool IsUpdateEnabled()
		{
			return this.m_Settings.RoutingEnabled && this.m_Settings.IsRequestManagementServiceOnline();
		}
	}
}
