using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal class TabularListNavigator : XPathNavigator
{
	internal IEnumerable _dataEnumeration;

	private FieldNameHelper _nameHelper = new FieldNameHelper();

	private string _rdrName = "Rows";

	private string _rdvName = "Row";

	private static readonly string StyleName = "StyleName";

	private IEnumerator _dataIterator;

	private int _depth;

	private int _rowIndex;

	private ArrayList _attributeNames;

	private int _attrIndex;

	private bool _atVirtualAttribute;

	private NameTable _nameTable;

	internal string _viewStyleId;

	internal string _baseViewId;

	internal string _templateType;

	internal string _rowLimit;

	internal string _groupName;

	internal string _groupName2;

	public override XPathNodeType NodeType
	{
		get
		{
			if (_depth == 0)
			{
				return XPathNodeType.Root;
			}
			if (_depth <= 3)
			{
				return XPathNodeType.Element;
			}
			if (_depth == 4)
			{
				return XPathNodeType.Attribute;
			}
			return XPathNodeType.All;
		}
	}

	public override string LocalName => Name;

	public override string Name
	{
		get
		{
			if (_depth == 0)
			{
				return "/";
			}
			if (_depth == 1)
			{
				if (_atVirtualAttribute)
				{
					return StyleName;
				}
				return "dsQueryResponse";
			}
			if (_depth == 2)
			{
				return _rdrName;
			}
			if (_depth == 3)
			{
				return _rdvName;
			}
			if (_depth == 4)
			{
				if (DataIterator != null && DataIterator.Current is SPDataSourceViewResultItem)
				{
					return ((SchemaFieldInfo)_attributeNames[_attrIndex]).fieldName;
				}
				return _nameHelper.FieldNameEncode(((SchemaFieldInfo)_attributeNames[_attrIndex]).fieldName);
			}
			return string.Empty;
		}
	}

	public override string NamespaceURI => string.Empty;

	public override string Prefix => string.Empty;

	public override string BaseURI => string.Empty;

	public override bool IsEmptyElement => _depth == 3;

	public override string Value
	{
		get
		{
			if (_depth == 1 && _atVirtualAttribute)
			{
				return _viewStyleId;
			}
			if (_depth != 4 || DataIterator == null)
			{
				return string.Empty;
			}
			if (DataIterator.Current is SPDataSourceViewResultItem { ResultItem: not null } sPDataSourceViewResultItem && sPDataSourceViewResultItem.ResultItem is SPListItem)
			{
				string text = null;
				Type fieldType = ((SchemaFieldInfo)_attributeNames[_attrIndex]).fieldType;
				string fieldName = ((SchemaFieldInfo)_attributeNames[_attrIndex]).fieldName;
				SPListItem sPListItem = sPDataSourceViewResultItem.ResultItem as SPListItem;
				bool flag = false;
				SPField sPField = ((SchemaFieldInfo)_attributeNames[_attrIndex]).spField;
				if (sPField == null)
				{
					sPField = sPListItem.Fields.GetFieldByInternalName(fieldName, bThrowException: false);
				}
				if (fieldType == typeof(DateTime))
				{
					object obj = sPListItem[((SchemaFieldInfo)_attributeNames[_attrIndex]).fieldName];
					if (obj != null)
					{
						text = obj.ToString();
						int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
						if (num > 0)
						{
							text = text.Substring(num + 2);
						}
						CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
						text = DateTime.Parse(text, currentCulture).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", DateTimeFormatInfo.InvariantInfo);
					}
				}
				else if (fieldType == typeof(bool))
				{
					object obj2 = sPListItem[((SchemaFieldInfo)_attributeNames[_attrIndex]).fieldName];
					text = ((obj2 != null && (bool)obj2) ? "1" : "0");
				}
				else if ((!flag && !((SchemaFieldInfo)_attributeNames[_attrIndex]).isSimpleType) || fieldType == typeof(object) || sPField is SPFieldCalculated || sPField is SPFieldMultiLineText || (sPField is SPFieldNumber && sPField.Type == SPFieldType.Number) || (sPField is SPFieldCurrency && sPField.Type == SPFieldType.Currency))
				{
					text = sPListItem.GetFormattedValue(fieldName);
				}
				else if (!flag && sPField is SPFieldModStat)
				{
					object value = sPListItem[fieldName];
					text = SPFieldModStat.TextFieldValueFromValue(value);
				}
				else
				{
					object obj3 = sPListItem[fieldName];
					if (obj3 != null)
					{
						text = obj3.ToString();
						if (flag)
						{
							int num2 = text.IndexOf('#');
							if (num2 > 0)
							{
								text = text.Substring(num2 + 1);
								num2 = text.IndexOf(',');
								if (num2 > 0)
								{
									text = text.Substring(0, num2);
								}
							}
						}
					}
				}
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			SchemaFieldInfo schemaFieldInfo = (SchemaFieldInfo)_attributeNames[_attrIndex];
			string propertyValue = DataBinder.GetPropertyValue(DataIterator.Current, schemaFieldInfo.fieldName, null);
			if (schemaFieldInfo.fieldType.IsEnum)
			{
				try
				{
					Enum value2 = (Enum)Enum.Parse(schemaFieldInfo.fieldType, propertyValue);
					return Enum.Format(schemaFieldInfo.fieldType, value2, "G");
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(946615348u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", ex);
					return propertyValue;
				}
				catch (FormatException ex2)
				{
					ULS.SendTraceTag(946615349u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", ex2);
					return propertyValue;
				}
			}
			return propertyValue;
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
			stringBuilder.Append(_rdrName);
			stringBuilder.Append(">\n");
			IEnumerator enumerator = _dataEnumeration.GetEnumerator();
			while (enumerator.MoveNext())
			{
				stringBuilder.Append("\t\t<");
				stringBuilder.Append(_rdvName);
				for (int i = 0; i < _attributeNames.Count; i++)
				{
					stringBuilder.Append(" ");
					stringBuilder.Append(_nameHelper.FieldNameEncode(((SchemaFieldInfo)_attributeNames[i]).fieldName, enumerator.Current is SPDataSourceViewResultItem));
					stringBuilder.Append("=\"");
					stringBuilder.Append(EncodeValue(DataBinder.GetPropertyValue(enumerator.Current, ((SchemaFieldInfo)_attributeNames[i]).fieldName, null)));
					stringBuilder.Append("\"");
				}
				stringBuilder.Append(" />\n");
			}
			stringBuilder.Append("\t</");
			stringBuilder.Append(_rdrName);
			stringBuilder.Append(">\n");
			return stringBuilder.ToString();
		}
	}

	public override XmlNameTable NameTable
	{
		get
		{
			if (_nameTable == null)
			{
				_nameTable = new NameTable();
				_nameTable.Add(string.Empty);
				_nameTable.Add("/");
				_nameTable.Add(StyleName);
				_nameTable.Add("dsQueryResponse");
				_nameTable.Add(_rdrName);
				_nameTable.Add(_rdvName);
				if (DataIterator != null)
				{
					if (DataIterator.Current is SPDataSourceViewResultItem)
					{
						for (int i = 0; i < _attributeNames.Count; i++)
						{
							_nameTable.Add(((SchemaFieldInfo)_attributeNames[i]).fieldName);
						}
					}
					else
					{
						for (int j = 0; j < _attributeNames.Count; j++)
						{
							_nameTable.Add(_nameHelper.FieldNameEncode(((SchemaFieldInfo)_attributeNames[j]).fieldName));
						}
					}
				}
			}
			return _nameTable;
		}
	}

	internal IEnumerator DataIterator
	{
		get
		{
			if (_dataIterator == null)
			{
				_dataIterator = _dataEnumeration.GetEnumerator();
				_dataIterator.Reset();
				for (int i = 0; i <= _rowIndex; i++)
				{
					if (!_dataIterator.MoveNext())
					{
						return null;
					}
				}
			}
			return _dataIterator;
		}
	}

	public TabularListNavigator()
	{
	}

	public TabularListNavigator(IEnumerable dataEnumeration, ArrayList attributes)
	{
		_dataEnumeration = dataEnumeration;
		_attributeNames = attributes;
	}

	public TabularListNavigator(IEnumerable dataEnumeration, ArrayList attributes, string repeatingDataRegionName, string repeatingDataValueName)
	{
		_dataEnumeration = dataEnumeration;
		if (attributes != null && attributes.Count > 0 && attributes[0] is string)
		{
			_attributeNames = new ArrayList();
			for (int i = 0; i < attributes.Count; i++)
			{
				SchemaFieldInfo value = new SchemaFieldInfo((string)attributes[i], typeof(object));
				_attributeNames.Add(value);
			}
		}
		else
		{
			_attributeNames = attributes;
		}
		if (repeatingDataRegionName != null)
		{
			_rdrName = repeatingDataRegionName;
		}
		if (repeatingDataValueName != null)
		{
			_rdvName = repeatingDataValueName;
		}
	}

	public TabularListNavigator(TabularListNavigator nav)
	{
		if (nav != null)
		{
			_depth = nav._depth;
			_attrIndex = nav._attrIndex;
			_viewStyleId = nav._viewStyleId;
			_atVirtualAttribute = nav._atVirtualAttribute;
			_baseViewId = nav._baseViewId;
			_templateType = nav._templateType;
			_rowLimit = nav._rowLimit;
			_groupName = nav._groupName;
			_groupName2 = nav._groupName2;
			_rowIndex = nav._rowIndex;
			_dataEnumeration = nav._dataEnumeration;
			_attributeNames = nav._attributeNames;
			_nameTable = nav._nameTable;
			_rdrName = nav._rdrName;
			_rdvName = nav._rdvName;
		}
	}

	internal string EncodeValue(string szData)
	{
		StringBuilder stringBuilder = new StringBuilder(szData);
		stringBuilder.Replace("&", "&amp;");
		stringBuilder.Replace("<", "&lt;");
		stringBuilder.Replace(">", "&gt;");
		stringBuilder.Replace("\"", "&quot;");
		return stringBuilder.ToString();
	}

	public override XPathNavigator Clone()
	{
		return new TabularListNavigator(this);
	}

	public override string GetAttribute(string localName, string namespaceURI)
	{
		if (_depth == 3 && DataIterator != null)
		{
			return DataBinder.GetPropertyValue(DataIterator.Current, localName, null);
		}
		if (_depth == 1 && _atVirtualAttribute && localName == StyleName && string.IsNullOrEmpty(namespaceURI))
		{
			return _viewStyleId;
		}
		return string.Empty;
	}

	public override bool MoveToFirstAttribute()
	{
		if (!_atVirtualAttribute && _depth == 1 && _viewStyleId != null)
		{
			_atVirtualAttribute = true;
			_attrIndex = 0;
			return true;
		}
		if (_depth != 3)
		{
			return false;
		}
		if (_attributeNames.Count == 0)
		{
			return false;
		}
		_depth = 4;
		_attrIndex = 0;
		return true;
	}

	public override bool MoveToNextAttribute()
	{
		if (_atVirtualAttribute)
		{
			return false;
		}
		if (_depth != 4)
		{
			return false;
		}
		if (_attributeNames.Count - 1 > _attrIndex)
		{
			_attrIndex++;
			return true;
		}
		return false;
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
		if (_depth != 3 || DataIterator == null)
		{
			return false;
		}
		if (DataIterator.MoveNext())
		{
			_rowIndex++;
			return true;
		}
		DataIterator.Reset();
		for (int i = 0; i <= _rowIndex; i++)
		{
			DataIterator.MoveNext();
		}
		return false;
	}

	public override bool MoveToPrevious()
	{
		if (_depth != 3 || _rowIndex < 1)
		{
			return false;
		}
		_dataIterator = null;
		_rowIndex--;
		return true;
	}

	public override bool MoveToFirstChild()
	{
		if (_depth == 0)
		{
			_depth++;
			return true;
		}
		if (_depth == 1)
		{
			if (_atVirtualAttribute)
			{
				return false;
			}
			_depth++;
			return true;
		}
		if (_depth == 2)
		{
			if (DataIterator == null)
			{
				return false;
			}
			DataIterator.Reset();
			if (DataIterator.MoveNext())
			{
				_depth = 3;
				_rowIndex = 0;
				return true;
			}
			return false;
		}
		if (_depth == 3)
		{
			return false;
		}
		return false;
	}

	public override bool MoveToParent()
	{
		if (_depth == 0)
		{
			return false;
		}
		if (_depth == 1 && _atVirtualAttribute)
		{
			_atVirtualAttribute = false;
			return true;
		}
		_depth--;
		_attrIndex = 0;
		return true;
	}

	public override bool MoveTo(XPathNavigator targetNavigator)
	{
		if (targetNavigator is TabularListNavigator tabularListNavigator)
		{
			_depth = tabularListNavigator._depth;
			_attrIndex = tabularListNavigator._attrIndex;
			_atVirtualAttribute = tabularListNavigator._atVirtualAttribute;
			_rowIndex = tabularListNavigator._rowIndex;
			_dataIterator = null;
			_attributeNames = tabularListNavigator._attributeNames;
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
		_depth = 0;
		_rowIndex = 0;
		_attrIndex = 0;
		_atVirtualAttribute = false;
	}

	public override bool IsSamePosition(XPathNavigator targetNavigator)
	{
		if (!(targetNavigator is TabularListNavigator tabularListNavigator))
		{
			return false;
		}
		if (tabularListNavigator._depth == _depth)
		{
			if (tabularListNavigator._depth < 3 && tabularListNavigator._atVirtualAttribute == _atVirtualAttribute)
			{
				return true;
			}
			if (tabularListNavigator._rowIndex == _rowIndex)
			{
				if (tabularListNavigator._depth == 3)
				{
					return true;
				}
				if (((SchemaFieldInfo)tabularListNavigator._attributeNames[tabularListNavigator._attrIndex]).fieldName == ((SchemaFieldInfo)_attributeNames[_attrIndex]).fieldName)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override XPathNodeIterator SelectChildren(string name, string namespaceURI)
	{
		return new TabularListNavigatorIterator(this);
	}
}
