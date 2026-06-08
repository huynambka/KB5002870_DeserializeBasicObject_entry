using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.XPath;

namespace Microsoft.SharePoint.Publishing;

internal class SummaryLinkNavigator : XPathNavigator
{
	internal SummaryLinkCollection summaryLinks;

	private int depth;

	private int rowIndex;

	private ArrayList attributeNames;

	private int attrIndex;

	private NameTable nameTable;

	private ArrayList selectedDataSchema;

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
			if (depth != 4 || summaryLinks.Count == 0)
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
			IEnumerator enumerator = summaryLinks.GetEnumerator();
			while (enumerator.MoveNext())
			{
				stringBuilder.Append("\t\t<");
				stringBuilder.Append("Row");
				for (int i = 0; i < attributeNames.Count; i = checked(i + 1))
				{
					stringBuilder.Append(" ");
					stringBuilder.Append(attributeNames[i]);
					stringBuilder.Append("=\"");
					stringBuilder.Append(GetAttribute(i));
					stringBuilder.Append("\"");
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

	public SummaryLinkNavigator(SummaryLinkCollection summaryLinks)
	{
		this.summaryLinks = summaryLinks;
		attributeNames = getSchema();
		nameTable = new NameTable();
		nameTable.Add("/");
		nameTable.Add("dsQueryResponse");
		nameTable.Add("Rows");
		nameTable.Add("Row");
		foreach (object attributeName in attributeNames)
		{
			nameTable.Add(attributeName as string);
		}
	}

	public SummaryLinkNavigator(SummaryLinkNavigator nav)
	{
		if (nav != null)
		{
			depth = nav.depth;
			attrIndex = nav.attrIndex;
			rowIndex = nav.rowIndex;
			summaryLinks = nav.summaryLinks;
			attributeNames = nav.attributeNames;
			nameTable = nav.nameTable;
		}
	}

	public override XPathNavigator Clone()
	{
		return new SummaryLinkNavigator(this);
	}

	private string GetAttribute(int attributeIndex)
	{
		SummaryLink summaryLink = summaryLinks[rowIndex];
		return attributeIndex switch
		{
			0 => summaryLink.Order.ToString(CultureInfo.InvariantCulture), 
			1 => summaryLink.IsGroupHeader.ToString(CultureInfo.InvariantCulture), 
			2 => summaryLink.BeginColumn.ToString(CultureInfo.InvariantCulture), 
			3 => summaryLink.Title, 
			4 => summaryLink.LinkUrl, 
			5 => summaryLink.Group, 
			6 => summaryLink.Style, 
			7 => summaryLink.GroupStyle, 
			8 => summaryLink.Description, 
			9 => summaryLink.ImageUrl, 
			10 => summaryLink.ImageUrlAltText, 
			11 => summaryLink.LinkToolTip, 
			12 => summaryLink.OpenInNewWindow.ToString(CultureInfo.InvariantCulture), 
			13 => summaryLink.LoginName, 
			14 => summaryLink.SipAddress, 
			_ => string.Empty, 
		};
	}

	private ArrayList getSchema()
	{
		if (selectedDataSchema == null)
		{
			selectedDataSchema = new ArrayList();
			selectedDataSchema.Add("Order");
			selectedDataSchema.Add("IsGroupHeader");
			selectedDataSchema.Add("BeginColumn");
			selectedDataSchema.Add("Title");
			selectedDataSchema.Add("LinkUrl");
			selectedDataSchema.Add("Group");
			selectedDataSchema.Add("Style");
			selectedDataSchema.Add("GroupStyle");
			selectedDataSchema.Add("Description");
			selectedDataSchema.Add("ImageUrl");
			selectedDataSchema.Add("ImageUrlAltText");
			selectedDataSchema.Add("LinkToolTip");
			selectedDataSchema.Add("OpenInNewWindow");
			selectedDataSchema.Add("LoginName");
			selectedDataSchema.Add("SipAddress");
		}
		return selectedDataSchema;
	}

	public override string GetAttribute(string localName, string namespaceURI)
	{
		if (depth == 3)
		{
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
			if (rowIndex + 1 >= summaryLinks.Count)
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
				if (summaryLinks.Count == 0)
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
		if (targetNavigator is SummaryLinkNavigator summaryLinkNavigator)
		{
			depth = summaryLinkNavigator.depth;
			attrIndex = summaryLinkNavigator.attrIndex;
			rowIndex = summaryLinkNavigator.rowIndex;
			attributeNames = summaryLinkNavigator.attributeNames;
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
		if (!(targetNavigator is SummaryLinkNavigator summaryLinkNavigator))
		{
			return false;
		}
		if (summaryLinkNavigator.depth == depth)
		{
			if (summaryLinkNavigator.depth < 3)
			{
				return true;
			}
			if (summaryLinkNavigator.rowIndex == rowIndex)
			{
				if (summaryLinkNavigator.depth == 3)
				{
					return true;
				}
				if (summaryLinkNavigator.attrIndex == attrIndex)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override XPathNodeIterator SelectChildren(string name, string namespaceURI)
	{
		return new SummaryLinkNavigatorIterator(this);
	}
}
