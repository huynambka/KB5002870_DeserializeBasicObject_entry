using System;
using System.Collections;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013D8 RID: 5080
	internal class SPWebFeatureEnumerator : SPUserCodeFeatureEnumerator
	{
		// Token: 0x0600CB06 RID: 51974 RVA: 0x00515190 File Offset: 0x00513390
		internal SPWebFeatureEnumerator(GetFeaturesState state, SPWeb web)
		{
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.m_state = state;
			this.m_web = web;
			((IEnumerator)this).Reset();
		}

		// Token: 0x0600CB07 RID: 51975 RVA: 0x005151D5 File Offset: 0x005133D5
		internal override SPFeature GetNextFeatureFromRowset(GetFeaturesState state, SPChunkedDataReader reader)
		{
			return base.GetNextFeatureFromRowset(state, reader, this.m_web.Site);
		}

		// Token: 0x0600CB08 RID: 51976 RVA: 0x005151EA File Offset: 0x005133EA
		internal override SPChunkedDataReader GetNextRowset(GetFeaturesState state)
		{
			return base.GetNextRowset(state, this.m_web.Site.ContentDatabase, this.m_web.Site, this.m_web, -1L);
		}

		// Token: 0x040082E5 RID: 33509
		private SPWeb m_web;
	}
}
