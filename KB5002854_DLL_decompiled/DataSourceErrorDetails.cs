using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

[Serializable]
internal class DataSourceErrorDetails : ISerializable
{
	private List<string> m_pDictionaryKeys;

	private List<string> m_pDictionaryValues;

	public DataSourceErrorDetails()
	{
		m_pDictionaryKeys = new List<string>();
		m_pDictionaryValues = new List<string>();
	}

	protected DataSourceErrorDetails(SerializationInfo info, StreamingContext context)
	{
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		long num = 0L;
		if (0 < m_pDictionaryKeys.Count)
		{
			do
			{
				int index = (int)num;
				info.AddValue(m_pDictionaryKeys[index], m_pDictionaryValues[index]);
				num++;
			}
			while (num < m_pDictionaryKeys.Count);
		}
	}

	public void Add(string key, string value)
	{
		m_pDictionaryKeys.Add(key);
		m_pDictionaryValues.Add(value);
	}

	public void Clear()
	{
		m_pDictionaryKeys.Clear();
		m_pDictionaryValues.Clear();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsEmpty()
	{
		return m_pDictionaryKeys.Count == 0;
	}
}
