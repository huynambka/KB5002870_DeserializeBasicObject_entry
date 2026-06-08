using System;
using System.Collections;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint;

internal class SPVersionHistory
{
	public const int MaxVersions = 8;

	internal const char valueDelim = ':';

	private const char guidDelim = ',';

	private const string guidFormat = "N";

	private string m_strVersionHistory;

	private SortedList m_versions;

	private int m_oldestIndex = -1;

	private uint m_currentVersion;

	public SPVersionHistory(string versionHistory)
	{
		m_strVersionHistory = ((versionHistory != null) ? versionHistory : string.Empty);
	}

	public void SetVersion(Guid guid, uint version)
	{
		if (version == 0)
		{
			return;
		}
		if (m_versions == null)
		{
			if (m_strVersionHistory.Length > 0)
			{
				object strVersionHistory = m_strVersionHistory;
				m_strVersionHistory = string.Concat(strVersionHistory, ',', guid.ToString("N"), ':', version.ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				m_strVersionHistory = guid.ToString("N") + ':' + version.ToString(CultureInfo.InvariantCulture);
			}
		}
		else
		{
			RemoveVersion(guid);
			m_versions.Add(version, guid);
		}
	}

	public uint CurrentVersion()
	{
		EnsureParsedVH();
		if (m_versions.Count > 0)
		{
			return (uint)m_versions.GetKey(m_versions.Count - 1);
		}
		return 0u;
	}

	public uint RemoveVersion(Guid guid)
	{
		EnsureParsedVH();
		uint result = 0u;
		for (int i = 0; i < m_versions.Count; i++)
		{
			if ((Guid)m_versions.GetByIndex(i) == guid)
			{
				result = (uint)m_versions.GetKey(i);
				m_versions.RemoveAt(i);
			}
		}
		m_strVersionHistory = null;
		return result;
	}

	public uint RemoveOldVersions(uint changes)
	{
		EnsureParsedVH();
		while (m_currentVersion + changes - (uint)m_versions.GetKey(m_oldestIndex) > int.MaxValue)
		{
			m_versions.RemoveAt(m_oldestIndex);
			if (m_oldestIndex == m_versions.Count)
			{
				m_oldestIndex = 0;
			}
		}
		return m_currentVersion;
	}

	public override string ToString()
	{
		if (m_strVersionHistory != null)
		{
			return m_strVersionHistory;
		}
		StringBuilder stringBuilder = new StringBuilder(256);
		IList keyList = m_versions.GetKeyList();
		IList valueList = m_versions.GetValueList();
		for (int i = 0; i < m_versions.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append(((Guid)valueList[i]).ToString("N"));
			stringBuilder.Append(':');
			stringBuilder.Append(((uint)keyList[i]).ToString(CultureInfo.InvariantCulture));
		}
		m_strVersionHistory = stringBuilder.ToString();
		return m_strVersionHistory;
	}

	private void EnsureParsedVH()
	{
		if (m_versions != null)
		{
			return;
		}
		Hashtable hashtable = new Hashtable(8);
		m_versions = new SortedList(8);
		string[] array = m_strVersionHistory.Split(':', ',');
		for (int i = 0; i < array.Length; i += 2)
		{
			Guid guid = new Guid(array[i]);
			uint num = uint.Parse(array[i + 1], CultureInfo.InvariantCulture);
			if (hashtable.Contains(guid))
			{
				m_versions.RemoveAt((int)hashtable[guid]);
			}
			m_versions.Add(num, guid);
			hashtable[guid] = m_versions.IndexOfKey(num);
		}
		if (m_versions.Count <= 0)
		{
			return;
		}
		m_oldestIndex = 0;
		m_currentVersion = (uint)m_versions.GetKey(m_versions.Count - 1);
		uint num2 = (uint)m_versions.GetKey(0);
		if (m_currentVersion - num2 > int.MaxValue)
		{
			for (int j = 1; j < m_versions.Count; j++)
			{
				uint num3 = (uint)m_versions.GetKey(j);
				if (num3 - num2 > int.MaxValue)
				{
					m_oldestIndex = j;
					m_currentVersion = num2;
					break;
				}
				num2 = num3;
			}
		}
		while (m_versions.Count > 8)
		{
			m_versions.RemoveAt(m_oldestIndex);
			if (m_oldestIndex == m_versions.Count)
			{
				m_oldestIndex = 0;
			}
		}
	}
}
