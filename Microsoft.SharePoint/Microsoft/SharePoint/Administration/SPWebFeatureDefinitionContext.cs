using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A71 RID: 2673
	internal sealed class SPWebFeatureDefinitionContext : SPUserCodeFeatureDefinitionContext
	{
		// Token: 0x06007194 RID: 29076 RVA: 0x003498C0 File Offset: 0x00347AC0
		internal SPWebFeatureDefinitionContext(SPUserSolution solution, Guid solutionId, Guid? solutionWebId, SPSolutionLevel solutionLevel, string signature)
			: base(solution, solutionId, signature)
		{
			this.m_solutionWebId = solutionWebId;
			this.m_SolutionLevel = solutionLevel;
		}

		// Token: 0x170020A3 RID: 8355
		// (get) Token: 0x06007195 RID: 29077 RVA: 0x003498DB File Offset: 0x00347ADB
		internal override Guid? SolutionWebId
		{
			get
			{
				return this.m_solutionWebId;
			}
		}

		// Token: 0x170020A4 RID: 8356
		// (get) Token: 0x06007196 RID: 29078 RVA: 0x003498E3 File Offset: 0x00347AE3
		internal override SPSolutionLevel SolutionLevel
		{
			get
			{
				return this.m_SolutionLevel;
			}
		}

		// Token: 0x170020A5 RID: 8357
		// (get) Token: 0x06007197 RID: 29079 RVA: 0x003498EB File Offset: 0x00347AEB
		internal override SPFeatureDefinitionScope FeatureDefinitionScope
		{
			get
			{
				return SPFeatureDefinitionScope.Web;
			}
		}

		// Token: 0x040041E6 RID: 16870
		private Guid? m_solutionWebId;

		// Token: 0x040041E7 RID: 16871
		private SPSolutionLevel m_SolutionLevel;
	}
}
