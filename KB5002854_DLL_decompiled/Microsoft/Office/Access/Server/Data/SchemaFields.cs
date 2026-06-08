using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Server.Data;

[Serializable]
internal class SchemaFields : IEnumerable<SchemaField>, IEnumerable
{
	private Dictionary<string, SchemaField> m_fields;

	private SchemaField m_keyField;

	internal int Count => m_fields.Count;

	internal SchemaField KeyField
	{
		get
		{
			if (m_keyField == null)
			{
				foreach (SchemaField value in m_fields.Values)
				{
					if (value.IsKey)
					{
						m_keyField = value;
						break;
					}
				}
			}
			return m_keyField;
		}
	}

	public SchemaFields()
	{
		m_fields = new Dictionary<string, SchemaField>(StringComparer.InvariantCultureIgnoreCase);
	}

	public IEnumerator<SchemaField> GetEnumerator()
	{
		return m_fields.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(SchemaField field)
	{
		m_fields.Add(field.DisplayName, field);
	}

	public void Remove(SchemaField field)
	{
		m_fields.Remove(field.DisplayName);
	}

	public SchemaField FindByDisplayName(string displayName)
	{
		if (m_fields.TryGetValue(displayName, out var value))
		{
			return value;
		}
		return null;
	}

	internal SchemaField FindBySPInternalName(string internalName)
	{
		foreach (SchemaField value in m_fields.Values)
		{
			if (string.Compare(value.SPInternalName, internalName, StringComparison.Ordinal) == 0)
			{
				return value;
			}
		}
		return null;
	}
}
