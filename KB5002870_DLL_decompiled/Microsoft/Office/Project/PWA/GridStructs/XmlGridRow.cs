using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Security.Permissions;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.GridStructs;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class XmlGridRow : ICustomTypeDescriptor
{
	private XmlGridBinding _griddata;

	private Dictionary<string, object> _rowdata;

	private object _groupdata;

	private byte _groupoffset;

	private bool _isgroupheader;

	private bool _readonly;

	private object _rowid;

	private XmlGridRow _parentRow;

	private Hashtable _colerrors;

	private bool _isselected;

	public XmlGridBinding GridData => _griddata;

	public byte GroupOffset => _groupoffset;

	public bool IsGroupHeader => _isgroupheader;

	public object RowID => _rowid;

	public int ColumnCount => _rowdata.Count;

	public bool ReadOnly
	{
		get
		{
			return _readonly;
		}
		set
		{
			_readonly = value;
		}
	}

	public XmlGridRow ParentRow => _parentRow;

	public object GroupData
	{
		get
		{
			return _groupdata;
		}
		set
		{
			_groupdata = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return _isselected;
		}
		set
		{
			_isselected = value;
		}
	}

	public object this[string key]
	{
		get
		{
			if (!_rowdata.ContainsKey(key))
			{
				return null;
			}
			return _rowdata[key];
		}
		set
		{
			if (_rowdata.ContainsKey(key))
			{
				_rowdata[key] = value;
			}
			else
			{
				AddColumn(key, value);
			}
		}
	}

	public XmlGridRow(XmlGridBinding griddata, DataRow row, byte groupOffset, bool isHeader, bool isReadonly, XmlGridRow parentRow)
	{
		_griddata = griddata;
		_groupoffset = groupOffset;
		_isgroupheader = isHeader;
		_rowdata = new Dictionary<string, object>();
		_readonly = isReadonly;
		_parentRow = parentRow;
		_isselected = false;
		if (row == null || row.Table == null || row.Table.Columns == null)
		{
			return;
		}
		if (_griddata.GridStructure.KeyColumn != null)
		{
			_rowid = row[_griddata.GridStructure.KeyColumn];
		}
		for (int i = 0; i < row.Table.Columns.Count; i++)
		{
			if (row.Table.Columns[i] != null)
			{
				_rowdata.Add(row.Table.Columns[i].ColumnName, row[i]);
			}
		}
	}

	public XmlGridRow(XmlGridBinding griddata, DataRow row, string auxKey, byte groupOffset, bool isHeader, bool isReadonly, XmlGridRow parentRow)
		: this(griddata, row, groupOffset, isHeader, isReadonly, parentRow)
	{
		_rowid = string.Concat(_rowid, auxKey);
	}

	public XmlGridRow(XmlGridBinding griddata, object rowid, byte groupOffset, bool isHeader, bool isReadonly, XmlGridRow parentRow)
		: this(griddata, null, groupOffset, isHeader, isReadonly, parentRow)
	{
		_rowid = rowid;
		_rowdata.Add(_griddata.GridStructure.KeyColumn, rowid);
	}

	public void AddColumn(string name, object value)
	{
		_rowdata.Add(name, value);
	}

	public object[] GetColArray()
	{
		object[] array = new object[_rowdata.Count];
		_rowdata.Values.CopyTo(array, 0);
		return array;
	}

	public XmlGridError GetColumnError(string col)
	{
		if (_colerrors == null || _colerrors[col] == null)
		{
			return null;
		}
		return _colerrors[col] as XmlGridError;
	}

	public void SetColumnError(string col, XmlGridError err)
	{
		if (_colerrors == null)
		{
			_colerrors = new Hashtable();
		}
		_colerrors[col] = err;
	}

	public bool HasColumn(string col)
	{
		return _rowdata.ContainsKey(col);
	}

	public TypeConverter GetConverter()
	{
		return null;
	}

	public EventDescriptorCollection GetEvents(Attribute[] attributes)
	{
		return new EventDescriptorCollection(null);
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
	{
		return new EventDescriptorCollection(null);
	}

	public string GetComponentName()
	{
		return null;
	}

	public object GetPropertyOwner(PropertyDescriptor pd)
	{
		return this;
	}

	public AttributeCollection GetAttributes()
	{
		return new AttributeCollection((Attribute[])null);
	}

	public PropertyDescriptorCollection GetProperties(Attribute[] attributes)
	{
		return _griddata.GetPropertyDescriptorCollection;
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
	{
		return ((ICustomTypeDescriptor)this).GetProperties((Attribute[])null);
	}

	public object GetEditor(Type editorBaseType)
	{
		return null;
	}

	public PropertyDescriptor GetDefaultProperty()
	{
		return null;
	}

	public EventDescriptor GetDefaultEvent()
	{
		return null;
	}

	public string GetClassName()
	{
		return null;
	}
}
