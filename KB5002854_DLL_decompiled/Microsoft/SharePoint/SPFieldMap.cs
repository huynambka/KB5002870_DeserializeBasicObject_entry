using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint;

internal class SPFieldMap
{
	private SPList m_List;

	private StringCollection m_scFieldNames;

	private StringCollection m_scNoFieldMap;

	private Dictionary<string, int> m_dFieldToColumnNumber;

	private SPField[] m_arrFields;

	private SPFieldCollection m_Fields;

	public StringCollection FieldNames
	{
		get
		{
			StringCollection stringCollection = new StringCollection();
			StringEnumerator enumerator = m_scFieldNames.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					stringCollection.Add(current);
				}
				return stringCollection;
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
	}

	public SPFieldMap(SPList list, StringCollection scFieldNames)
	{
		m_List = list;
		m_scFieldNames = scFieldNames;
	}

	public SPFieldMap(SPList list, string strSchema)
	{
		m_List = list;
		InitFromSchema(strSchema);
	}

	public SPFieldMap(SPFieldCollection fields, StringCollection scFieldNames)
	{
		m_Fields = fields;
		m_scFieldNames = scFieldNames;
	}

	public SPFieldMap(SPFieldCollection fields, string strSchema)
	{
		m_Fields = fields;
		InitFromSchema(strSchema);
	}

	public string GetFieldName(int columnNumber)
	{
		if (columnNumber < 0 || columnNumber >= m_scFieldNames.Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		return m_scFieldNames[columnNumber];
	}

	public SPField GetFieldObject(int columnNumber)
	{
		EnsureFieldArray();
		if (columnNumber < 0 || columnNumber >= m_arrFields.Length)
		{
			throw new ArgumentOutOfRangeException();
		}
		return m_arrFields[columnNumber];
	}

	public bool HasColumn(string strFieldName)
	{
		EnsureFieldNameToColumnNumberMap();
		string key = "ows_" + strFieldName;
		return m_dFieldToColumnNumber.ContainsKey(key);
	}

	public int GetColumnNumber(string strFieldName)
	{
		return GetColumnNumber(strFieldName, bThrow: true);
	}

	internal int GetColumnNumber(string strFieldName, bool bThrow)
	{
		if (!EnsureFieldNameToColumnNumberMap(bThrow))
		{
			return -1;
		}
		string key = "ows_" + strFieldName;
		if (m_dFieldToColumnNumber.TryGetValue(key, out var value))
		{
			return value;
		}
		if (bThrow)
		{
			throw new ArgumentException();
		}
		return -1;
	}

	private void InitFromSchema(string strSchema)
	{
		if (string.IsNullOrEmpty(strSchema))
		{
			return;
		}
		StringReader input = new StringReader(strSchema);
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.MoveToContent();
		bool flag = false;
		do
		{
			if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name == "s:ElementType")
			{
				flag = true;
				break;
			}
		}
		while (xmlTextReader.Read());
		if (!flag)
		{
			throw new ArgumentException();
		}
		m_scFieldNames = new StringCollection();
		m_scNoFieldMap = new StringCollection();
		while (true)
		{
			if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name == "s:AttributeType")
			{
				string attribute = xmlTextReader.GetAttribute("rs:nofieldmap");
				xmlTextReader.MoveToAttribute("name");
				m_scFieldNames.Add(xmlTextReader.Value);
				if (attribute != null)
				{
					m_scNoFieldMap.Add(xmlTextReader.Value);
				}
				xmlTextReader.Skip();
			}
			else if (!xmlTextReader.Read())
			{
				break;
			}
		}
		if (m_scFieldNames != null)
		{
			return;
		}
		throw new ArgumentException();
	}

	private void EnsureFieldArray()
	{
		if (m_arrFields != null)
		{
			return;
		}
		m_arrFields = new SPField[m_scFieldNames.Count];
		for (int i = 0; i < m_scFieldNames.Count; i++)
		{
			string text = m_scFieldNames[i];
			if (text == null || (m_scNoFieldMap != null && m_scNoFieldMap.Contains(text)))
			{
				continue;
			}
			if (m_scNoFieldMap == null)
			{
				int num = text.IndexOf(' ');
				if (num > 0)
				{
					text = text.Substring(0, num);
				}
			}
			if (m_Fields == null)
			{
				m_arrFields[i] = m_List.Fields.GetFieldByInternalName(text, bThrowException: false);
			}
			else
			{
				m_arrFields[i] = m_Fields.GetFieldByInternalName(text, bThrowException: false);
			}
		}
	}

	private void EnsureFieldNameToColumnNumberMap()
	{
		EnsureFieldNameToColumnNumberMap(bThrow: true);
	}

	private bool EnsureFieldNameToColumnNumberMap(bool bThrow)
	{
		if (m_dFieldToColumnNumber == null)
		{
			if (m_scFieldNames == null && !bThrow)
			{
				return false;
			}
			m_dFieldToColumnNumber = new Dictionary<string, int>(m_scFieldNames.Count);
			for (int i = 0; i < m_scFieldNames.Count; i++)
			{
				if (m_scFieldNames[i] != null)
				{
					m_dFieldToColumnNumber.Add(m_scFieldNames[i], i);
				}
			}
		}
		return true;
	}
}
