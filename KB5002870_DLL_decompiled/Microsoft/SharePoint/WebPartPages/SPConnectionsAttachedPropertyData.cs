using System;
using System.Collections;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

[Serializable]
internal class SPConnectionsAttachedPropertyData : IList, ICollection, IEnumerable
{
	internal object[] m_spDynamicConnectionState;

	private int[] m_indexingMap;

	private int? _count = null;

	public object this[int index]
	{
		get
		{
			if (m_indexingMap == null)
			{
				CreateIndexMap();
			}
			return m_spDynamicConnectionState[m_indexingMap[index]];
		}
		set
		{
			if (m_indexingMap == null)
			{
				CreateIndexMap();
			}
			m_spDynamicConnectionState[m_indexingMap[index]] = value;
		}
	}

	public int Count
	{
		get
		{
			if (!_count.HasValue)
			{
				if (m_indexingMap == null)
				{
					CreateIndexMap();
				}
				_count = ((m_indexingMap != null) ? m_indexingMap.Length : 0);
			}
			return _count.Value;
		}
	}

	public bool IsReadOnly => false;

	public bool IsFixedSize => true;

	public object SyncRoot
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public bool IsSynchronized => false;

	private void CreateIndexMap()
	{
		ArrayList arrayList = null;
		for (int i = 0; i < m_spDynamicConnectionState.Length; i += 12)
		{
			if (!string.IsNullOrEmpty(m_spDynamicConnectionState[i + 8] as string))
			{
				if (arrayList == null)
				{
					arrayList = new ArrayList();
				}
				arrayList.Add(i + 8);
			}
			if (!string.IsNullOrEmpty(m_spDynamicConnectionState[i + 9] as string))
			{
				if (arrayList == null)
				{
					arrayList = new ArrayList();
				}
				arrayList.Add(i + 9);
			}
		}
		if (arrayList != null && arrayList.Count > 0)
		{
			m_indexingMap = new int[arrayList.Count];
			arrayList.CopyTo(m_indexingMap, 0);
		}
	}

	public int Add(object value)
	{
		throw new NotImplementedException();
	}

	public bool Contains(object value)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		throw new NotImplementedException();
	}

	public int IndexOf(object value)
	{
		throw new NotImplementedException();
	}

	public void Insert(int index, object value)
	{
		throw new NotImplementedException();
	}

	public void Remove(object value)
	{
		throw new NotImplementedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotImplementedException();
	}

	public void CopyTo(Array array, int index)
	{
		throw new NotImplementedException();
	}

	public IEnumerator GetEnumerator()
	{
		throw new NotImplementedException();
	}

	public static SPConnectionsAttachedPropertyData Create(ArrayList spConnections, SPWebPartManager WebPartManager)
	{
		SPConnectionsAttachedPropertyData sPConnectionsAttachedPropertyData = new SPConnectionsAttachedPropertyData();
		object[] array = new object[spConnections.Count * 12];
		for (int i = 0; i < spConnections.Count; i++)
		{
			SPWebPartConnection sPWebPartConnection = (SPWebPartConnection)spConnections[i];
			WebPartTransformer transformer = sPWebPartConnection.Transformer;
			array[12 * i] = sPWebPartConnection.ID;
			array[12 * i + 1] = sPWebPartConnection.ConsumerID;
			array[12 * i + 2] = sPWebPartConnection.ConsumerConnectionPointID;
			array[12 * i + 3] = sPWebPartConnection.ProviderID;
			array[12 * i + 4] = sPWebPartConnection.ProviderConnectionPointID;
			if (transformer != null)
			{
				array[12 * i + 5] = transformer.GetType();
				array[12 * i + 6] = WebPartManager.SaveConfigurationState(transformer);
			}
			array[12 * i + 7] = sPWebPartConnection.CrossPageConnectionID;
			array[12 * i + 8] = sPWebPartConnection.SourcePageUrl;
			array[12 * i + 9] = sPWebPartConnection.TargetPageUrl;
			array[12 * i + 10] = sPWebPartConnection.CrossPageSchema;
		}
		sPConnectionsAttachedPropertyData.m_spDynamicConnectionState = array;
		return sPConnectionsAttachedPropertyData;
	}
}
