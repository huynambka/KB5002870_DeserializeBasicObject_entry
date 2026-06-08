using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages;

internal class DataTableNavigator : XPathNavigator
{
	private FieldNameHelper _nameHelper = new FieldNameHelper();

	private DataView _dataView;

	private DataRow _dataRow;

	private bool _originalData;

	private string _rdrName = "Rows";

	private string _rdvName = "Row";

	private int _depth;

	private int _rowIndex;

	private int _attrIndex;

	private NameTable _nameTable;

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
				return NameTable.Add("/");
			}
			if (_depth == 1)
			{
				return NameTable.Add("dsQueryResponse");
			}
			if (_depth == 2)
			{
				return NameTable.Add(_rdrName);
			}
			if (_depth == 3)
			{
				return NameTable.Add(_rdvName);
			}
			if (_depth == 4 && _dataView != null)
			{
				return NameTable.Add(_nameHelper.FieldNameEncode(_dataView.Table.Columns[_attrIndex].ColumnName));
			}
			return string.Empty;
		}
	}

	public override string NamespaceURI => NameTable.Add(string.Empty);

	public override string Prefix => NameTable.Add(string.Empty);

	public override string BaseURI => NameTable.Add(string.Empty);

	public override bool IsEmptyElement => _depth == 3;

	public override string Value
	{
		get
		{
			if (_depth != 4 || _dataView == null || _dataRow == null)
			{
				return string.Empty;
			}
			return GetValue(_dataRow[_attrIndex]);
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
			foreach (DataRowView item in _dataView)
			{
				stringBuilder.Append("\t\t<");
				stringBuilder.Append(_rdvName);
				foreach (DataColumn column in _dataView.Table.Columns)
				{
					stringBuilder.Append(" ");
					stringBuilder.Append(_nameHelper.FieldNameEncode(column.ColumnName));
					stringBuilder.Append("=\"");
					stringBuilder.Append(item.Row[column]);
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
			}
			return _nameTable;
		}
	}

	public DataTableNavigator()
	{
	}

	public DataTableNavigator(DataTable dataTable, string rootName)
		: this(dataTable.DefaultView, rootName, originalData: false)
	{
	}

	public DataTableNavigator(DataView dataView, string rootName, bool originalData)
	{
		_dataView = dataView;
		_rdrName = rootName;
		_originalData = originalData;
	}

	public DataTableNavigator(DataTableNavigator nav)
	{
		if (nav != null)
		{
			_depth = nav._depth;
			_attrIndex = nav._attrIndex;
			_rowIndex = nav._rowIndex;
			_dataView = nav._dataView;
			_dataRow = nav._dataRow;
			_nameTable = nav._nameTable;
			_rdrName = nav._rdrName;
			_rdvName = nav._rdvName;
			_originalData = nav._originalData;
		}
	}

	private string GetValue(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		if (value.GetType().IsEnum)
		{
			try
			{
				return Enum.Format(value.GetType(), value, "G");
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(946615350u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", ex);
			}
			catch (FormatException ex2)
			{
				ULS.SendTraceTag(946615351u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", ex2);
			}
		}
		if (value is DateTime && !_originalData)
		{
			return ((DateTime)value).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", DateTimeFormatInfo.InvariantInfo);
		}
		return value.ToString();
	}

	public override XPathNavigator Clone()
	{
		return new DataTableNavigator(this);
	}

	public override string GetAttribute(string localName, string namespaceURI)
	{
		if (_depth == 3 && _dataRow != null)
		{
			return GetValue(_dataRow[localName]);
		}
		return string.Empty;
	}

	public override bool MoveToFirstAttribute()
	{
		if (_depth != 3 || _dataView == null || _dataRow == null)
		{
			return false;
		}
		if (_dataView.Table.Columns.Count == 0)
		{
			return false;
		}
		_depth = 4;
		_attrIndex = 0;
		return true;
	}

	public override bool MoveToNextAttribute()
	{
		if (_depth != 4)
		{
			return false;
		}
		if (_dataView != null && _dataView.Table.Columns.Count - 1 > _attrIndex)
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
		if (_depth != 3 || _dataView == null)
		{
			return false;
		}
		if (_dataView.Count - 1 > _rowIndex)
		{
			_rowIndex++;
			_dataRow = _dataView[_rowIndex].Row;
			return true;
		}
		return false;
	}

	public override bool MoveToPrevious()
	{
		if (_depth != 3 || _rowIndex < 1 || _dataView == null)
		{
			return false;
		}
		_rowIndex--;
		_dataRow = _dataView[_rowIndex].Row;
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
			_depth++;
			return true;
		}
		if (_depth == 2)
		{
			if (_dataView == null || _dataView.Count == 0)
			{
				return false;
			}
			_depth = 3;
			_rowIndex = 0;
			_dataRow = _dataView[0].Row;
			return true;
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
		_depth--;
		if (_depth == 2)
		{
			_dataRow = null;
		}
		return true;
	}

	public override bool MoveTo(XPathNavigator targetNavigator)
	{
		if (targetNavigator is DataTableNavigator dataTableNavigator)
		{
			_depth = dataTableNavigator._depth;
			_attrIndex = dataTableNavigator._attrIndex;
			_rowIndex = dataTableNavigator._rowIndex;
			_dataView = dataTableNavigator._dataView;
			_dataRow = dataTableNavigator._dataRow;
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
		_dataRow = null;
	}

	public override bool IsSamePosition(XPathNavigator targetNavigator)
	{
		if (!(targetNavigator is DataTableNavigator dataTableNavigator))
		{
			return false;
		}
		if (dataTableNavigator._depth == _depth)
		{
			if (dataTableNavigator._depth < 3)
			{
				return true;
			}
			if (dataTableNavigator._rowIndex == _rowIndex)
			{
				if (dataTableNavigator._depth == 3)
				{
					return true;
				}
				if (dataTableNavigator._attrIndex == _attrIndex)
				{
					return true;
				}
			}
		}
		return false;
	}
}
