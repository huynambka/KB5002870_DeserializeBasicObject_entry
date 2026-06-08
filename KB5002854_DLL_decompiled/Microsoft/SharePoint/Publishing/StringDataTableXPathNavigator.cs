using System;
using System.Collections;
using System.Data;
using System.Text;
using System.Xml;
using System.Xml.XPath;

namespace Microsoft.SharePoint.Publishing;

internal class StringDataTableXPathNavigator : XPathNavigator
{
	internal DataTable datatable;

	private int depth;

	private int rowIndex;

	private ArrayList attributeNames;

	private int attrIndex;

	private NameTable nameTable;

	private ArrayList requestedSlots;

	public override XPathNodeType NodeType
	{
		get
		{
			if (depth == 0)
			{
				return XPathNodeType.Root;
			}
			if (depth <= 3)
			{
				return XPathNodeType.Element;
			}
			if (depth == 4)
			{
				return XPathNodeType.Attribute;
			}
			return XPathNodeType.All;
		}
	}

	public override string LocalName => Name;

	public override string Name => depth switch
	{
		0 => "/", 
		1 => "dsQueryResponse", 
		2 => "Rows", 
		3 => "Row", 
		4 => attributeNames[attrIndex] as string, 
		_ => string.Empty, 
	};

	public override string NamespaceURI => string.Empty;

	public override string Prefix => string.Empty;

	public override string BaseURI => string.Empty;

	public override bool IsEmptyElement => depth == 3;

	public override string Value
	{
		get
		{
			if (depth != 4 || datatable.Rows.Count == 0)
			{
				return string.Empty;
			}
			return GetAttribute(attrIndex);
		}
	}

	public override string OuterXml
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<");
			stringBuilder.Append("dsQueryResponse");
			stringBuilder.Append(">\n");
			stringBuilder.Append(InnerXml);
			stringBuilder.Append("</");
			stringBuilder.Append("dsQueryResponse");
			stringBuilder.Append(">\n");
			return stringBuilder.ToString();
		}
	}

	public override string InnerXml
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\t<");
			stringBuilder.Append("Rows");
			stringBuilder.Append(">\n");
			foreach (DataRow row in datatable.Rows)
			{
				stringBuilder.Append("\t\t<");
				stringBuilder.Append("Row");
				object[] itemArray = row.ItemArray;
				int num = 0;
				object[] array = itemArray;
				foreach (object obj in array)
				{
					stringBuilder.Append(" ");
					stringBuilder.Append(attributeNames[num]);
					stringBuilder.Append("=\"");
					stringBuilder.Append(obj as string);
					stringBuilder.Append("\"");
					num = checked(num + 1);
				}
				stringBuilder.Append(" />\n");
			}
			stringBuilder.Append("\t</");
			stringBuilder.Append("Rows");
			stringBuilder.Append(">\n");
			return stringBuilder.ToString();
		}
	}

	public override XmlNameTable NameTable
	{
		get
		{
			if (nameTable == null)
			{
				nameTable = new NameTable();
			}
			return nameTable;
		}
	}

	public ArrayList RequestedSlots
	{
		get
		{
			if (requestedSlots == null)
			{
				requestedSlots = new ArrayList();
			}
			return requestedSlots;
		}
	}

	public StringDataTableXPathNavigator(DataTable data)
	{
		datatable = data;
		attributeNames = new ArrayList(data.Columns.Count);
		foreach (DataColumn column in datatable.Columns)
		{
			string text = XmlConvert.EncodeName(column.ColumnName);
			text = text.Replace("-", "_x002D_");
			attributeNames.Add(text);
		}
		nameTable = new NameTable();
		nameTable.Add("/");
		nameTable.Add("dsQueryResponse");
		nameTable.Add("Rows");
		nameTable.Add("Row");
		foreach (object attributeName in attributeNames)
		{
			nameTable.Add(attributeName as string);
		}
		requestedSlots = new ArrayList();
	}

	public StringDataTableXPathNavigator(StringDataTableXPathNavigator nav)
	{
		if (nav != null)
		{
			depth = nav.depth;
			attrIndex = nav.attrIndex;
			rowIndex = nav.rowIndex;
			datatable = nav.datatable;
			attributeNames = nav.attributeNames;
			nameTable = nav.nameTable;
			requestedSlots = nav.requestedSlots;
		}
	}

	public override XPathNavigator Clone()
	{
		return new StringDataTableXPathNavigator(this);
	}

	private bool isNewRequestedSlot(string slotName)
	{
		return !requestedSlots.Contains(slotName);
	}

	private string GetAttribute(int attributeIndex)
	{
		string text = attributeNames[attributeIndex] as string;
		if (isNewRequestedSlot(text))
		{
			requestedSlots.Add(text);
		}
		return datatable.Rows[rowIndex][attributeIndex].ToString();
	}

	public override string GetAttribute(string localName, string namespaceURI)
	{
		if (depth == 3)
		{
			if (isNewRequestedSlot(localName))
			{
				requestedSlots.Add(localName);
			}
			int num = 0;
			foreach (object attributeName in attributeNames)
			{
				string strA = attributeName as string;
				if (string.Compare(strA, localName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return GetAttribute(num);
				}
				num = checked(num + 1);
			}
		}
		return string.Empty;
	}

	public override bool MoveToFirstAttribute()
	{
		if (depth != 3)
		{
			return false;
		}
		depth = 4;
		attrIndex = 0;
		return true;
	}

	public override bool MoveToAttribute(string localName, string namespaceURI)
	{
		if (depth == 3)
		{
			if (isNewRequestedSlot(localName))
			{
				requestedSlots.Add(localName);
			}
			for (int i = 0; i < attributeNames.Count; i = checked(i + 1))
			{
				if (string.Compare(localName, attributeNames[i] as string, StringComparison.Ordinal) == 0)
				{
					depth = 4;
					attrIndex = i;
					return true;
				}
			}
			return false;
		}
		return base.MoveToAttribute(localName, namespaceURI);
	}

	public override bool MoveToNextAttribute()
	{
		if (depth != 4)
		{
			return false;
		}
		checked
		{
			if (attributeNames.Count - 1 > attrIndex)
			{
				attrIndex++;
				return true;
			}
			return false;
		}
	}

	public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
	{
		return false;
	}

	public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
	{
		return false;
	}

	public override bool MoveToNext()
	{
		if (depth != 3)
		{
			return false;
		}
		checked
		{
			if (rowIndex + 1 >= datatable.Rows.Count)
			{
				return false;
			}
			rowIndex++;
			return true;
		}
	}

	public override bool MoveToPrevious()
	{
		if (depth != 3 || rowIndex < 1)
		{
			return false;
		}
		checked
		{
			rowIndex--;
			return true;
		}
	}

	public override bool MoveToFirstChild()
	{
		checked
		{
			if (depth == 0)
			{
				depth++;
				return true;
			}
			if (depth == 1)
			{
				depth++;
				return true;
			}
			if (depth == 2)
			{
				if (datatable.Rows.Count == 0)
				{
					return false;
				}
				depth = 3;
				rowIndex = 0;
				return true;
			}
			if (depth == 3)
			{
				return false;
			}
			return false;
		}
	}

	public override bool MoveToParent()
	{
		if (depth == 0)
		{
			return false;
		}
		checked
		{
			depth--;
			return true;
		}
	}

	public override bool MoveTo(XPathNavigator targetNavigator)
	{
		if (targetNavigator is StringDataTableXPathNavigator stringDataTableXPathNavigator)
		{
			depth = stringDataTableXPathNavigator.depth;
			attrIndex = stringDataTableXPathNavigator.attrIndex;
			rowIndex = stringDataTableXPathNavigator.rowIndex;
			attributeNames = stringDataTableXPathNavigator.attributeNames;
			return true;
		}
		return false;
	}

	public override bool MoveToId(string theId)
	{
		return false;
	}

	public override void MoveToRoot()
	{
		depth = 0;
		rowIndex = 0;
		attrIndex = 0;
	}

	public override bool IsSamePosition(XPathNavigator targetNavigator)
	{
		if (!(targetNavigator is StringDataTableXPathNavigator stringDataTableXPathNavigator))
		{
			return false;
		}
		if (stringDataTableXPathNavigator.depth == depth)
		{
			if (stringDataTableXPathNavigator.depth < 3)
			{
				return true;
			}
			if (stringDataTableXPathNavigator.rowIndex == rowIndex)
			{
				if (stringDataTableXPathNavigator.depth == 3)
				{
					return true;
				}
				if (stringDataTableXPathNavigator.attrIndex == attrIndex)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override XPathNodeIterator SelectChildren(string name, string namespaceURI)
	{
		return new StringDataTableXPathIterator(this);
	}
}
