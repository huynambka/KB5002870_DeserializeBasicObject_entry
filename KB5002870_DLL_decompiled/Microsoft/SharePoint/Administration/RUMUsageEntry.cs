using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class RUMUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid m_pcId = Guid.Empty;

	private Dictionary<string, object> m_values = new Dictionary<string, object>();

	public override Type ParentType => typeof(RUMUsageProvider);

	public override Guid CorrelationId
	{
		get
		{
			if (m_pcId == Guid.Empty)
			{
				return base.CorrelationId;
			}
			return m_pcId;
		}
	}

	public RUMUsageEntry()
	{
	}

	internal RUMUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		List<RUMColl> list = SPRUMConstants.TsNames[0u];
		for (int i = 0; i < list.Count; i++)
		{
			if (info.TryGetValue<object>(list[i].name, out var value))
			{
				m_values[list[i].name] = value;
			}
		}
	}

	internal RUMUsageEntry(object[] values)
		: base(values)
	{
		Initialize(values);
	}

	internal RUMUsageEntry(Guid pageCorrelationId, uint teamId, Dictionary<uint, object> values)
	{
		Initialize(pageCorrelationId, teamId, values);
	}

	private void Initialize(object[] values)
	{
		List<RUMColl> list = SPRUMConstants.TsNames[0u];
		int num = SPUsageEntry.CommonColumnCount;
		for (int i = 0; i < list.Count; i++)
		{
			object value = values[num];
			if (Convert.IsDBNull(value))
			{
				value = list[i].defaultValue;
			}
			m_values[list[i].name] = value;
			num++;
		}
	}

	private void Initialize(Guid pageCorrelationId, uint teamId, Dictionary<uint, object> values)
	{
		List<RUMColl> list = SPRUMConstants.TsNames[teamId];
		m_pcId = pageCorrelationId;
		for (uint num = 0u; num < list.Count; num++)
		{
			string name = list[(int)num].name;
			if (values.ContainsKey(num))
			{
				if (!m_values.ContainsKey(name))
				{
					m_values.Add(name, values[num]);
				}
				else
				{
					m_values[name] = values[num];
				}
			}
			else
			{
				m_values[name] = 0;
			}
		}
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		GetBaseObjectData(info);
		List<RUMColl> list = SPRUMConstants.TsNames[0u];
		for (int i = 0; i < list.Count; i++)
		{
			info.AddValue(list[i].name, m_values[list[i].name]);
		}
	}
}
