using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPWebApplicationFeatureEnumerator : SPFeatureEnumeratorBase, IEnumerator<SPFeature>, IDisposable, IEnumerator
{
	private SPChunkedDataReader m_reader;

	private IList<SPFeature> m_features;

	private IEnumerator m_contentDBEnumerator;

	private IEnumerator m_featuresEnumerator;

	private SPContentDatabase m_contentDB;

	SPFeature IEnumerator<SPFeature>.Current => m_feature;

	object IEnumerator.Current => m_feature;

	internal SPWebApplicationFeatureEnumerator(GetFeaturesState state, SPWebApplication webApp)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		if (null == webApp)
		{
			throw new ArgumentNullException("webApp");
		}
		m_state = state;
		m_webApp = webApp;
		SPContentDatabaseCollection contentDatabases = m_webApp.ContentDatabases;
		if (contentDatabases != null)
		{
			m_contentDBEnumerator = ((IEnumerable)contentDatabases).GetEnumerator();
		}
		((IEnumerator)this).Reset();
	}

	bool IEnumerator.MoveNext()
	{
		m_feature = null;
		while (m_feature == null)
		{
			if (SPFeatureScope.WebApplication == m_state.FeatureScope)
			{
				if (null == m_webApp)
				{
					return false;
				}
				if (m_features == null)
				{
					m_features = ReorderForUpgrade(m_webApp.Features);
				}
				if (m_features != null && m_features.Count > 0)
				{
					if (m_state.FilterOnId)
					{
						m_feature = FindFeatureById(m_features, m_state.FeatureId);
						m_feature = FilterFeature(m_feature, m_state);
						m_webApp = null;
						continue;
					}
					if (m_featuresEnumerator == null)
					{
						m_featuresEnumerator = ((IEnumerable)m_features).GetEnumerator();
					}
					if (m_featuresEnumerator == null)
					{
						continue;
					}
					do
					{
						if (!m_featuresEnumerator.MoveNext())
						{
							m_webApp = null;
							break;
						}
						m_feature = (SPFeature)m_featuresEnumerator.Current;
						m_feature = FilterFeature(m_feature, m_state);
					}
					while (m_feature == null);
				}
				else
				{
					m_webApp = null;
				}
				continue;
			}
			if (m_reader == null)
			{
				if (m_contentDBEnumerator != null && m_contentDBEnumerator.MoveNext())
				{
					m_contentDB = (SPContentDatabase)m_contentDBEnumerator.Current;
					m_reader = GetNextRowset(m_state, m_contentDB, null, null, -1L);
				}
				if (m_reader == null)
				{
					return false;
				}
			}
			m_feature = GetNextFeatureFromRowset(m_state, m_reader, null);
			if (m_feature == null)
			{
				m_reader.Close();
				m_reader = null;
			}
		}
		return true;
	}

	void IEnumerator.Reset()
	{
		m_feature = null;
		m_contentDBEnumerator.Reset();
		if (m_reader != null)
		{
			m_reader.Close();
			m_reader = null;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDisposable.Dispose()
	{
		if (m_reader != null)
		{
			m_reader.Close();
			m_reader = null;
		}
		Dispose();
	}
}
