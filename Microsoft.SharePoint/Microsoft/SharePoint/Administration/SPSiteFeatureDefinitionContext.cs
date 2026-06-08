using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009E2 RID: 2530
	internal sealed class SPSiteFeatureDefinitionContext : SPUserCodeFeatureDefinitionContext
	{
		// Token: 0x0600698D RID: 27021 RVA: 0x0031FA1A File Offset: 0x0031DC1A
		internal SPSiteFeatureDefinitionContext(SPUserSolution solution, Guid solutionId, string signature)
			: base(solution, solutionId, signature)
		{
		}

		// Token: 0x17001DDE RID: 7646
		// (get) Token: 0x0600698E RID: 27022 RVA: 0x0031FA25 File Offset: 0x0031DC25
		internal override SPFeatureDefinitionScope FeatureDefinitionScope
		{
			get
			{
				return SPFeatureDefinitionScope.Site;
			}
		}
	}
}
