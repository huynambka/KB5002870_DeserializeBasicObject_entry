using System;
using System.Collections;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPWebFeatureEnumerator : SPUserCodeFeatureEnumerator
{
	private SPWeb m_web;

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
		m_state = state;
		m_web = web;
		((IEnumerator)this).Reset();
	}

	internal override SPFeature GetNextFeatureFromRowset(GetFeaturesState state, SPChunkedDataReader reader)
	{
		return GetNextFeatureFromRowset(state, reader, m_web.Site);
	}

	internal override SPChunkedDataReader GetNextRowset(GetFeaturesState state)
	{
		return GetNextRowset(state, m_web.Site.ContentDatabase, m_web.Site, m_web, -1L);
	}
}
