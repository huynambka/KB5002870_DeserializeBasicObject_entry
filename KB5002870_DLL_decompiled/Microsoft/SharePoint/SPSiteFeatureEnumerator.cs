using System;
using System.Collections;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPSiteFeatureEnumerator : SPUserCodeFeatureEnumerator
{
	private SPSite m_site;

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
		m_state = state;
		m_site = site;
		((IEnumerator)this).Reset();
	}

	internal override SPFeature GetNextFeatureFromRowset(GetFeaturesState state, SPChunkedDataReader reader)
	{
		return GetNextFeatureFromRowset(state, reader, m_site);
	}

	internal override SPChunkedDataReader GetNextRowset(GetFeaturesState state)
	{
		return GetNextRowset(state, m_site.ContentDatabase, m_site, null, -1L);
	}
}
