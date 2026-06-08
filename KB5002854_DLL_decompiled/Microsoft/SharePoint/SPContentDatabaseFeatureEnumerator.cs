using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPContentDatabaseFeatureEnumerator : SPFeatureEnumeratorBase, IEnumerator<SPFeature>, IDisposable, IEnumerator
{
	private SPContentDatabase m_contentDB;

	private SPChunkedDataReader m_reader;

	private long m_pageNumber;

	SPFeature IEnumerator<SPFeature>.Current => m_feature;

	object IEnumerator.Current => m_feature;

	internal SPContentDatabaseFeatureEnumerator(GetFeaturesState state, SPContentDatabase contentDB, long pageNumber = -1L)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		if (null == contentDB)
		{
			throw new ArgumentNullException("contentDB");
		}
		m_state = state;
		m_contentDB = contentDB;
		m_pageNumber = pageNumber;
		((IEnumerator)this).Reset();
	}

	bool IEnumerator.MoveNext()
	{
		if (m_reader == null)
		{
			return false;
		}
		m_feature = GetNextFeatureFromRowset(m_state, m_reader, null);
		if (m_feature == null)
		{
			m_reader.Close();
			m_reader = null;
			m_feature = null;
			return false;
		}
		return true;
	}

	void IEnumerator.Reset()
	{
		m_reader = GetNextRowset(m_state, m_contentDB, null, null, m_pageNumber);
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
