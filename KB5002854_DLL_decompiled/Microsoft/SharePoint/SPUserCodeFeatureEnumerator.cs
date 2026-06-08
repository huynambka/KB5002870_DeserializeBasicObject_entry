using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal abstract class SPUserCodeFeatureEnumerator : SPFeatureEnumeratorBase, IEnumerator<SPFeature>, IDisposable, IEnumerator
{
	private SPChunkedDataReader m_reader;

	SPFeature IEnumerator<SPFeature>.Current => m_feature;

	object IEnumerator.Current => m_feature;

	internal abstract SPFeature GetNextFeatureFromRowset(GetFeaturesState state, SPChunkedDataReader reader);

	internal abstract SPChunkedDataReader GetNextRowset(GetFeaturesState state);

	bool IEnumerator.MoveNext()
	{
		if (m_reader == null)
		{
			return false;
		}
		m_feature = GetNextFeatureFromRowset(m_state, m_reader);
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
		m_reader = GetNextRowset(m_state);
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
