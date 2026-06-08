using System;
using System.Collections;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A72 RID: 2674
	internal class SPWebFeatureDefinitionProvider : SPUserCodeFeatureDefinitionProvider, ISPPersistedStoreProvider
	{
		// Token: 0x06007198 RID: 29080 RVA: 0x003498EE File Offset: 0x00347AEE
		internal SPWebFeatureDefinitionProvider(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.m_web = web;
		}

		// Token: 0x170020A6 RID: 8358
		// (get) Token: 0x06007199 RID: 29081 RVA: 0x0034990B File Offset: 0x00347B0B
		internal SPWeb SPWeb
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x0600719A RID: 29082 RVA: 0x00349913 File Offset: 0x00347B13
		protected override IEnumerable GetSolutions()
		{
			return this.m_web.Solutions;
		}

		// Token: 0x0600719B RID: 29083 RVA: 0x00349920 File Offset: 0x00347B20
		protected override SPUserSolution GetUserSolutionForDelayLoad(SPFeature feature)
		{
			SPUserSolutionCollection solutions = this.m_web.Solutions;
			if (solutions != null)
			{
				return solutions.GetUserSolutionForDelayLoad(feature);
			}
			return null;
		}

		// Token: 0x170020A7 RID: 8359
		// (get) Token: 0x0600719C RID: 29084 RVA: 0x00349945 File Offset: 0x00347B45
		protected override int SiteCompatibilityLevel
		{
			get
			{
				return this.m_web.Site.CompatibilityLevel;
			}
		}

		// Token: 0x040041E8 RID: 16872
		private SPWeb m_web;
	}
}
