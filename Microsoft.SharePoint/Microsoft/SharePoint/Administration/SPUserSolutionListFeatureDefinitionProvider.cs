using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A0A RID: 2570
	internal class SPUserSolutionListFeatureDefinitionProvider : SPUserCodeFeatureDefinitionProvider, ISPPersistedStoreProvider
	{
		// Token: 0x06006BCA RID: 27594 RVA: 0x0032C88E File Offset: 0x0032AA8E
		internal SPUserSolutionListFeatureDefinitionProvider(List<SPUserSolution> solutions, int siteCompatibilityLevel)
		{
			if (solutions == null)
			{
				throw new ArgumentNullException("solutions");
			}
			this.m_solutions = solutions;
			this.m_siteCompatibilityLevel = siteCompatibilityLevel;
		}

		// Token: 0x06006BCB RID: 27595 RVA: 0x0032C8B2 File Offset: 0x0032AAB2
		protected override IEnumerable GetSolutions()
		{
			return this.m_solutions;
		}

		// Token: 0x06006BCC RID: 27596 RVA: 0x0032C8BA File Offset: 0x0032AABA
		protected override SPUserSolution GetUserSolutionForDelayLoad(SPFeature feature)
		{
			ULS.SendTraceTag(2238423U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "SPUserSolutinListFeatureDefinitionProvider.GetUserSolutionForDelay shoud not be called.");
			throw new NotImplementedException();
		}

		// Token: 0x17001E8C RID: 7820
		// (get) Token: 0x06006BCD RID: 27597 RVA: 0x0032C8D7 File Offset: 0x0032AAD7
		protected override int SiteCompatibilityLevel
		{
			get
			{
				return this.m_siteCompatibilityLevel;
			}
		}

		// Token: 0x04003F67 RID: 16231
		private List<SPUserSolution> m_solutions;

		// Token: 0x04003F68 RID: 16232
		private int m_siteCompatibilityLevel;
	}
}
