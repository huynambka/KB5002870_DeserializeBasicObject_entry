using System;
using System.Collections;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009E4 RID: 2532
	internal class SPSiteFeatureDefinitionProvider : SPUserCodeFeatureDefinitionProvider, ISPPersistedStoreProvider
	{
		// Token: 0x060069A5 RID: 27045 RVA: 0x0031FFBC File Offset: 0x0031E1BC
		internal SPSiteFeatureDefinitionProvider(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException();
			}
			this.m_site = site;
		}

		// Token: 0x17001DE4 RID: 7652
		// (get) Token: 0x060069A6 RID: 27046 RVA: 0x0031FFD4 File Offset: 0x0031E1D4
		internal SPSite Site
		{
			get
			{
				return this.m_site;
			}
		}

		// Token: 0x060069A7 RID: 27047 RVA: 0x0031FFDC File Offset: 0x0031E1DC
		protected override IEnumerable GetSolutions()
		{
			return this.m_site.Solutions;
		}

		// Token: 0x060069A8 RID: 27048 RVA: 0x0031FFEC File Offset: 0x0031E1EC
		protected override SPUserSolution GetUserSolutionForDelayLoad(SPFeature feature)
		{
			SPUserSolutionCollection solutions = this.m_site.Solutions;
			if (solutions != null)
			{
				return solutions.GetUserSolutionForDelayLoad(feature);
			}
			return null;
		}

		// Token: 0x17001DE5 RID: 7653
		// (get) Token: 0x060069A9 RID: 27049 RVA: 0x00320011 File Offset: 0x0031E211
		protected override int SiteCompatibilityLevel
		{
			get
			{
				return this.m_site.CompatibilityLevel;
			}
		}

		// Token: 0x04003E41 RID: 15937
		private SPSite m_site;
	}
}
