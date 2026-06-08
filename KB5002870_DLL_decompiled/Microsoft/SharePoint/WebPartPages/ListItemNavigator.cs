using System;
using System.Xml;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebPartPages;

internal class ListItemNavigator : XPathNavigator
{
	internal bool m_flagAttr;

	internal int m_nodeLevel;

	internal int m_nodeIndex;

	internal int m_attrIndex;

	internal string m_resultRoot = string.Empty;

	internal string m_resultRow = string.Empty;

	internal object[,] m_listItems;

	internal string[] m_schemaCollection;

	internal bool[] m_isLookupArray;

	internal int m_rowCount;

	private static NameTable m_nameTable;

	public override string BaseURI => string.Empty;

	public override bool HasChildren
	{
		get
		{
			if (m_nodeLevel <= 2)
			{
				return true;
			}
			return false;
		}
	}

	public string Path
	{
		get
		{
			if (m_nodeLevel == 0)
			{
				return "/";
			}
			if (m_nodeLevel == 1)
			{
				return "/dsQueryResponse";
			}
			if (m_nodeLevel == 2)
			{
				return "/dsQueryResponse/" + m_resultRoot;
			}
			return "/dsQueryResponse/" + m_resultRoot + "/" + m_resultRow;
		}
		set
		{
		}
	}

	public override bool HasAttributes
	{
		get
		{
			if (m_nodeLevel <= 2)
			{
				return false;
			}
			return true;
		}
	}

	public override bool IsEmptyElement
	{
		get
		{
			if (m_nodeLevel <= 2 || m_flagAttr)
			{
				return false;
			}
			return true;
		}
	}

	public override string LocalName => m_nameTable.Add(Name);

	public override string Name
	{
		get
		{
			if (m_nodeLevel == 0)
			{
				return "";
			}
			if (m_nodeLevel == 1)
			{
				return m_nameTable.Add("dsQueryResponse");
			}
			if (m_nodeLevel == 2)
			{
				return m_nameTable.Add(m_resultRoot);
			}
			if (m_flagAttr)
			{
				return m_nameTable.Add(m_schemaCollection[m_attrIndex]);
			}
			return m_nameTable.Add(m_resultRow);
		}
	}

	public override string NamespaceURI => string.Empty;

	public override XmlNameTable NameTable => m_nameTable;

	public override XPathNodeType NodeType
	{
		get
		{
			if (m_flagAttr)
			{
				return XPathNodeType.Attribute;
			}
			if (isRoot())
			{
				return XPathNodeType.Root;
			}
			return XPathNodeType.Element;
		}
	}

	public override string Prefix => string.Empty;

	public override string Value
	{
		get
		{
			if (m_flagAttr && m_listItems[m_attrIndex, m_nodeIndex] != null && m_listItems[m_attrIndex, m_nodeIndex] != DBNull.Value)
			{
				if (m_isLookupArray != null && m_isLookupArray[m_attrIndex])
				{
					return RemoveSeparator((string)m_listItems[m_attrIndex, m_nodeIndex]);
				}
				return (string)m_listItems[m_attrIndex, m_nodeIndex];
			}
			return "";
		}
	}

	public override string XmlLang => string.Empty;

	public ListItemNavigator()
	{
		m_nameTable = new NameTable();
	}

	public ListItemNavigator(ListItemNavigator nav)
	{
		m_nodeLevel = nav.m_nodeLevel;
		m_attrIndex = nav.m_attrIndex;
		m_listItems = nav.m_listItems;
		m_nodeIndex = nav.m_nodeIndex;
		m_schemaCollection = nav.m_schemaCollection;
		m_isLookupArray = nav.m_isLookupArray;
		m_rowCount = nav.m_rowCount;
		m_flagAttr = nav.m_flagAttr;
		m_resultRow = nav.m_resultRow;
		m_resultRoot = nav.m_resultRoot;
	}

	public ListItemNavigator(object[,] listItems, string[] schemaCollection, bool[] isLookupArray, uint rowCount, string resultRoot, string resultRow)
	{
		m_listItems = listItems;
		m_schemaCollection = schemaCollection;
		m_isLookupArray = isLookupArray;
		m_rowCount = (int)rowCount;
		m_resultRoot = resultRoot;
		m_resultRow = resultRow;
		m_nameTable = new NameTable();
	}

	public override XPathNavigator Clone()
	{
		return new ListItemNavigator(this);
	}

	public bool isRoot()
	{
		if (m_nodeLevel == 0)
		{
			return true;
		}
		return false;
	}

	public static string RemoveSeparator(string szval)
	{
		int num = szval.IndexOf(";#");
		if (num == -1)
		{
			return szval;
		}
		szval = szval.Remove(0, num + 2);
		return szval;
	}

	public override string GetAttribute(string localName, string namespaceURI)
	{
		if (m_flagAttr || m_nodeLevel <= 2)
		{
			return string.Empty;
		}
		int num = Array.IndexOf(m_schemaCollection, localName);
		if (num != -1)
		{
			if (m_listItems[num, m_nodeIndex] != null && m_listItems[num, m_nodeIndex] != DBNull.Value)
			{
				if (m_isLookupArray != null && m_isLookupArray[num])
				{
					return RemoveSeparator((string)m_listItems[num, m_nodeIndex]);
				}
				return (string)m_listItems[num, m_nodeIndex];
			}
			return "";
		}
		return string.Empty;
	}

	public override string GetNamespace(string name)
	{
		return string.Empty;
	}

	public override bool IsDescendant(XPathNavigator nav)
	{
		if (nav.GetType() == GetType() && ((ListItemNavigator)nav).Path.StartsWith(Path))
		{
			return true;
		}
		return false;
	}

	public override bool IsSamePosition(XPathNavigator other)
	{
		if (other.GetType() == GetType() && ((ListItemNavigator)other).Path.Equals(Path) && ((ListItemNavigator)other).m_nodeIndex == m_nodeIndex && ((ListItemNavigator)other).m_flagAttr == m_flagAttr && (!m_flagAttr || ((ListItemNavigator)other).m_attrIndex == m_attrIndex))
		{
			return true;
		}
		return false;
	}

	public override bool MoveTo(XPathNavigator other)
	{
		if (other.GetType() == GetType())
		{
			m_nodeLevel = ((ListItemNavigator)other).m_nodeLevel;
			m_attrIndex = ((ListItemNavigator)other).m_attrIndex;
			m_listItems = ((ListItemNavigator)other).m_listItems;
			m_nodeIndex = ((ListItemNavigator)other).m_nodeIndex;
			m_schemaCollection = ((ListItemNavigator)other).m_schemaCollection;
			m_flagAttr = ((ListItemNavigator)other).m_flagAttr;
			m_rowCount = ((ListItemNavigator)other).m_rowCount;
			m_resultRow = ((ListItemNavigator)other).m_resultRow;
			m_resultRoot = ((ListItemNavigator)other).m_resultRoot;
			return true;
		}
		return false;
	}

	public override bool MoveToAttribute(string localName, string namespaceURI)
	{
		if (!m_flagAttr && m_nodeLevel == 3 && HasAttributes)
		{
			int num = Array.IndexOf(m_schemaCollection, localName);
			if (num != -1 && m_listItems[num, m_nodeIndex] != null && m_listItems[num, m_nodeIndex] != DBNull.Value)
			{
				m_attrIndex = num;
				m_flagAttr = true;
				return true;
			}
		}
		return false;
	}

	public override bool MoveToFirstAttribute()
	{
		if (!m_flagAttr && m_nodeLevel == 3 && m_schemaCollection.Length != 0 && HasAttributes)
		{
			m_attrIndex = 0;
			m_flagAttr = true;
			return true;
		}
		return false;
	}

	public override bool MoveToNextAttribute()
	{
		if (m_flagAttr && m_nodeLevel == 3 && m_schemaCollection.Length - 1 > m_attrIndex)
		{
			int attrIndex = m_attrIndex;
			m_attrIndex++;
			while (m_schemaCollection.Length - 1 >= m_attrIndex && (m_listItems[m_attrIndex, m_nodeIndex] == null || m_listItems[m_attrIndex, m_nodeIndex] == DBNull.Value))
			{
				m_attrIndex++;
			}
			if (m_attrIndex == m_schemaCollection.Length)
			{
				m_attrIndex = attrIndex;
				return false;
			}
			return true;
		}
		return false;
	}

	public override bool MoveToFirstChild()
	{
		if (!m_flagAttr && m_nodeLevel < 3)
		{
			try
			{
				m_nodeIndex = 0;
				m_nodeLevel++;
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
		return false;
	}

	public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
	{
		return false;
	}

	public override bool MoveToId(string id)
	{
		return false;
	}

	public override bool MoveToNamespace(string name)
	{
		return false;
	}

	public override bool MoveToNext()
	{
		if (!m_flagAttr && m_nodeLevel == 3)
		{
			m_nodeIndex++;
			if (m_nodeIndex < m_rowCount)
			{
				return true;
			}
			m_nodeIndex = m_rowCount - 1;
		}
		return false;
	}

	public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
	{
		return false;
	}

	public override bool MoveToParent()
	{
		if (m_flagAttr)
		{
			m_flagAttr = false;
			return true;
		}
		if (m_nodeLevel > 0)
		{
			m_nodeIndex = 0;
			m_nodeLevel--;
			return true;
		}
		return false;
	}

	public override bool MoveToPrevious()
	{
		if (!m_flagAttr && m_nodeLevel == 3)
		{
			m_nodeIndex--;
			if (m_nodeIndex < 0)
			{
				m_nodeIndex = 0;
				return false;
			}
			return true;
		}
		return false;
	}

	public override bool MoveToFirst()
	{
		if (!m_flagAttr)
		{
			m_nodeIndex = 0;
			return true;
		}
		return false;
	}

	public override void MoveToRoot()
	{
		m_flagAttr = false;
		m_nodeLevel = 0;
		m_nodeIndex = 0;
		m_attrIndex = 0;
	}
}
