using System;
using System.Collections;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013D7 RID: 5079
	internal class SPSiteFeatureEnumerator : SPUserCodeFeatureEnumerator
	{
		// Token: 0x0600CB03 RID: 51971 RVA: 0x0051511C File Offset: 0x0051331C
		internal SPSiteFeatureEnumerator(GetFeaturesState state, SPSite site)
		{
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			this.m_state = state;
			this.m_site = site;
			((IEnumerator)this).Reset();
		}

		// Token: 0x0600CB04 RID: 51972 RVA: 0x00515161 File Offset: 0x00513361
		internal override SPFeature GetNextFeatureFromRowset(GetFeaturesState state, SPChunkedDataReader reader)
		{
			return base.GetNextFeatureFromRowset(state, reader, this.m_site);
		}

		// Token: 0x0600CB05 RID: 51973 RVA: 0x00515171 File Offset: 0x00513371
		internal override SPChunkedDataReader GetNextRowset(GetFeaturesState state)
		{
			return base.GetNextRowset(state, this.m_site.ContentDatabase, this.m_site, null, -1L);
		}

		// Token: 0x040082E4 RID: 33508
		private SPSite m_site;
	}
}
