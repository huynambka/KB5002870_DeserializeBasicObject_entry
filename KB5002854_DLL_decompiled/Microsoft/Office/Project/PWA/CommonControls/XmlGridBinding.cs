using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class XmlGridBinding : IEnumerable<XmlGridRow>, ICollection, IEnumerable, IDisposable
{
	public delegate void XmlGridBindingEvent(XmlGridBinding sender, XmlGridBindingEventArgs args);

	protected EventHandlerList Events;

	protected bool hasROCol;

	private static readonly object _OnBeforeCreateGridRows = new object();

	private static readonly object _OnAfterCreateGridRows = new object();

	private static readonly object _OnCreateGridRow = new object();

	private static readonly object _OnCreateGridHeaderRow = new object();

	private static readonly object _OnAfterCreateGridRow = new object();

	protected DataView _dv;

	protected DataTable _dt;

	protected PropertyDescriptorCollection _propDescCol;

	protected XmlGridRowCollection rows;

	protected Dictionary<string, RowErrorCollection> _griderrors;

	protected XmlGridStructure _gridstruct;

	protected byte _grouplevels;

	public bool IsSynchronized => ((ICollection)_dv).IsSynchronized;

	public int Count => Rows.Count;

	public object SyncRoot => ((ICollection)_dv).SyncRoot;

	public PropertyDescriptorCollection GetPropertyDescriptorCollection => _propDescCol;

	public XmlGridStructure GridStructure => _gridstruct;

	public byte GroupLevels => _grouplevels;

	public XmlGridRowCollection Rows => rows;

	public virtual object DataSource => _dt;

	public Dictionary<string, RowErrorCollection> GridErrors => _griderrors;

	public XmlGridRow this[int index]
	{
		get
		{
			if (rows == null)
			{
				DataRow row = _dv[index].Row;
				return new XmlGridRow(this, row, 0, isHeader: false, hasROCol && row[_gridstruct.ReadOnlyColumn].Equals(_gridstruct.ReadOnlyValue), null);
			}
			return rows[index];
		}
	}

	public XmlGridRow this[string key]
	{
		get
		{
			if (rows == null)
			{
				DataRow dataRow = FindRow(key);
				if (dataRow == null)
				{
					return null;
				}
				return new XmlGridRow(this, dataRow, 0, isHeader: false, hasROCol && dataRow[_gridstruct.ReadOnlyColumn].Equals(_gridstruct.ReadOnlyValue), null);
			}
			return rows[key];
		}
	}

	public virtual bool HasErrors => _griderrors.Count > 0;

	public event XmlGridBindingEvent OnBeforeCreateGridRows
	{
		add
		{
			Events.AddHandler(_OnBeforeCreateGridRows, value);
		}
		remove
		{
			Events.RemoveHandler(_OnBeforeCreateGridRows, value);
		}
	}

	public event XmlGridBindingEvent OnAfterCreateGridRows
	{
		add
		{
			Events.AddHandler(_OnAfterCreateGridRows, value);
		}
		remove
		{
			Events.RemoveHandler(_OnAfterCreateGridRows, value);
		}
	}

	public event XmlGridBindingEvent OnCreateGridRow
	{
		add
		{
			Events.AddHandler(_OnCreateGridRow, value);
		}
		remove
		{
			Events.RemoveHandler(_OnCreateGridRow, value);
		}
	}

	public event XmlGridBindingEvent OnCreateGridHeaderRow
	{
		add
		{
			Events.AddHandler(_OnCreateGridHeaderRow, value);
		}
		remove
		{
			Events.RemoveHandler(_OnCreateGridHeaderRow, value);
		}
	}

	public event XmlGridBindingEvent OnAfterCreateGridRow
	{
		add
		{
			Events.AddHandler(_OnAfterCreateGridRow, value);
		}
		remove
		{
			Events.RemoveHandler(_OnAfterCreateGridRow, value);
		}
	}

	void IDisposable.Dispose()
	{
		if (Events != null)
		{
			Events.Dispose();
		}
	}

	public XmlGridBinding(XmlGridStructure gridstruct)
	{
		_gridstruct = gridstruct;
		_grouplevels = 0;
		_griderrors = new Dictionary<string, RowErrorCollection>();
		Events = new EventHandlerList();
		_propDescCol = new PropertyDescriptorCollection(new XmlGridPropertyDescriptor[0]);
	}

	public XmlGridBinding(DataTable dt, XmlGridStructure gridstruct)
		: this(gridstruct)
	{
		_dt = dt;
		_dv = _dt.DefaultView;
		hasROCol = _gridstruct.ReadOnlyColumn != null && _dv.Table.Columns.Contains(_gridstruct.ReadOnlyColumn);
		GeneratePropDescCol();
	}

	protected virtual DataRow FindRow(object key)
	{
		DataRow dataRow = _dt.Rows.Find(key);
		if (dataRow == null && key is string && _dt.PrimaryKey[0].DataType.Equals(typeof(Guid)))
		{
			try
			{
				dataRow = _dt.Rows.Find(new Guid((string)key));
			}
			catch
			{
			}
		}
		return dataRow;
	}

	public virtual string NewRow()
	{
		if (_dt == null)
		{
			return null;
		}
		DataRow dataRow = _dt.NewRow();
		Guid guid = PSUtility.NewSequentialUid();
		dataRow[_gridstruct.KeyColumn] = guid;
		for (int i = 0; i < _gridstruct.Columns.Count; i++)
		{
			XmlGridColumn xmlGridColumn = _gridstruct.Columns[i];
			if (xmlGridColumn.DefaultValue != null && xmlGridColumn.DataSrc != null)
			{
				dataRow[xmlGridColumn.DataSrc] = xmlGridColumn.DefaultValue;
			}
		}
		_dt.Rows.Add(dataRow);
		return guid.ToString();
	}

	public virtual void DeleteRow(string rowid)
	{
		DataRow dataRow = FindRow(rowid);
		if (dataRow == null)
		{
			throw new Exception("DHTML Grid Binding Provider: Invalid Row ID passed into DeleteRow()");
		}
		dataRow.Delete();
	}

	public virtual void UpdateRow(string rowid, string colid, object value)
	{
		DataRow dataRow = FindRow(rowid);
		if (dataRow == null || dataRow[colid] == null)
		{
			return;
		}
		if (dataRow.Table.Columns[colid].DataType == typeof(bool))
		{
			if (value == null)
			{
				throw new ArgumentException();
			}
			if (value.ToString() == "0")
			{
				value = false;
			}
			else if (value.ToString() == "1")
			{
				value = true;
			}
		}
		if (dataRow[colid] != value)
		{
			dataRow[colid] = ((value == null) ? DBNull.Value : value);
			ClearDataError(dataRow, colid);
		}
	}

	public virtual object GetCell(string rowid, string colid)
	{
		DataRow dataRow = FindRow(rowid);
		if (dataRow == null || dataRow[colid] == null)
		{
			return null;
		}
		return dataRow[colid];
	}

	public virtual void SetDataError(string rowid, string colid, string badvalue, string errmsg)
	{
		if (!_griderrors.ContainsKey(rowid))
		{
			RowErrorCollection value = new RowErrorCollection(colid, new XmlGridError(badvalue, errmsg));
			_griderrors.Add(rowid, value);
		}
		else
		{
			RowErrorCollection value = _griderrors[rowid];
			value[colid] = new XmlGridError(badvalue, errmsg);
		}
	}

	public virtual XmlGridError GetDataError(string rowid, string colid)
	{
		if (_griderrors.ContainsKey(rowid))
		{
			return _griderrors[rowid][colid];
		}
		return null;
	}

	public virtual void ClearDataError(string rowid, string colid)
	{
		if (_griderrors.ContainsKey(rowid) && _griderrors[rowid][colid] != null)
		{
			_griderrors[rowid].Remove(colid);
		}
	}

	public virtual void ClearDataError(DataRow row, string colid)
	{
		if (row == null)
		{
			throw new ArgumentException();
		}
		if (row.GetColumnError(colid) != null)
		{
			row.SetColumnError(colid, null);
		}
	}

	public virtual void CreateGridRows()
	{
		rows = new XmlGridRowCollection();
		XmlGridBindingEvent xmlGridBindingEvent = (XmlGridBindingEvent)Events[_OnBeforeCreateGridRows];
		XmlGridBindingEvent xmlGridBindingEvent2 = (XmlGridBindingEvent)Events[_OnAfterCreateGridRows];
		XmlGridBindingEvent xmlGridBindingEvent3 = (XmlGridBindingEvent)Events[_OnCreateGridRow];
		XmlGridBindingEvent xmlGridBindingEvent4 = (XmlGridBindingEvent)Events[_OnCreateGridHeaderRow];
		_ = (XmlGridBindingEvent)Events[_OnAfterCreateGridRow];
		StringBuilder stringBuilder = new StringBuilder();
		for (short num = 0; num < GridStructure.GroupColumns.Count; num++)
		{
			stringBuilder.AppendFormat("{0}{1}{2}", (num > 0) ? ", " : "", GridStructure.GroupColumns[num].datasrc, (GridStructure.GroupColumns[num].order == ListSortDirection.Descending) ? " DESC" : "");
		}
		_dv.Sort = stringBuilder.ToString();
		if (xmlGridBindingEvent != null)
		{
			XmlGridBindingEventArgs e = new XmlGridBindingEventArgs(rows, _dv, _dt, _propDescCol, _gridstruct, _grouplevels);
			xmlGridBindingEvent(this, e);
			if (e.CancelEvent)
			{
				return;
			}
		}
		object[] array = new object[_gridstruct.GroupColumns.Count];
		byte b = 0;
		Stack<XmlGridRow> stack = new Stack<XmlGridRow>();
		XmlGridRow parentRow = null;
		_ = string.Empty;
		if (GridStructure.Columns[GridStructure.GroupDisplayColumn] != null)
		{
			_ = GridStructure.Columns[GridStructure.GroupDisplayColumn].DataSrc;
		}
		else if (_gridstruct.GroupColumns.Count > 0)
		{
			throw new Exception("XMLGrid has defined groups, but no GroupDisplayColumn set.  Please set GridStructure.GroupDisplayColumn to a valid Column ID.");
		}
		for (int i = 0; i < _dv.Count; i++)
		{
			for (byte b2 = 0; b2 < _gridstruct.GroupColumns.Count; b2++)
			{
				XmlGridGroupColumn xmlGridGroupColumn = _gridstruct.GroupColumns[b2];
				object obj = _dv[i].Row[xmlGridGroupColumn.datasrc];
				if (array[b2] == null || (obj != DBNull.Value && obj.ToString() != array[b2].ToString()))
				{
					if (b > 0 && b < b2 + 1)
					{
						stack.Pop();
					}
					array[b2] = obj;
					b = (byte)(b2 + 1);
					if (stack.Count > 0)
					{
						parentRow = stack.Peek();
					}
					DataRow dataRow = _dt.NewRow();
					dataRow[_gridstruct.KeyColumn] = PSUtility.NewSequentialUid();
					short num2 = 0;
					while (num2 < _gridstruct.GroupColumns.Count && num2 <= b2)
					{
						dataRow[_gridstruct.GroupColumns[num2].datasrc] = _dv[i][_gridstruct.GroupColumns[num2].datasrc];
						num2++;
					}
					XmlGridRow xmlGridRow = new XmlGridRow(this, dataRow, b2, isHeader: true, isReadonly: true, parentRow);
					xmlGridRow.GroupData = obj;
					xmlGridBindingEvent4?.Invoke(this, new XmlGridBindingEventArgs(rows, _dv, _dt, _propDescCol, _gridstruct, _grouplevels, xmlGridRow));
					rows.Add(dataRow[_gridstruct.KeyColumn].ToString(), xmlGridRow);
					stack.Push(xmlGridRow);
				}
			}
			string key = _dv[i][_gridstruct.KeyColumn].ToString();
			XmlGridRow xmlGridRow2 = new XmlGridRow(this, _dv[i].Row, b, isHeader: false, hasROCol && _dv[i].Row[_gridstruct.ReadOnlyColumn].Equals(_gridstruct.ReadOnlyValue), parentRow);
			if (_griderrors.ContainsKey(key))
			{
				Dictionary<string, XmlGridError>.Enumerator enumerator = _griderrors[key].GetEnumerator();
				while (enumerator.MoveNext())
				{
					xmlGridRow2.SetColumnError(enumerator.Current.Key, enumerator.Current.Value);
				}
			}
			rows.Add(_dv[i][_gridstruct.KeyColumn].ToString(), xmlGridRow2);
			xmlGridBindingEvent3?.Invoke(this, new XmlGridBindingEventArgs(rows, _dv, _dt, _propDescCol, _gridstruct, _grouplevels, xmlGridRow2));
		}
		xmlGridBindingEvent2?.Invoke(this, new XmlGridBindingEventArgs(rows, _dv, _dt, _propDescCol, _gridstruct, _grouplevels, null));
	}

	public int AddColumn(DataColumn col)
	{
		return _propDescCol.Add(new XmlGridPropertyDescriptor(col));
	}

	private void GeneratePropDescCol()
	{
		foreach (DataColumn column in _dt.Columns)
		{
			AddColumn(column);
		}
	}

	public void CopyTo(Array array, int index)
	{
		if (array == null)
		{
			throw new ArgumentException();
		}
		for (int i = 0; i < rows.Count; i++)
		{
			array.SetValue(rows[i], i + index);
		}
	}

	public virtual bool Contains(string colid)
	{
		return _dt.Columns.Contains(colid);
	}

	IEnumerator<XmlGridRow> IEnumerable<XmlGridRow>.GetEnumerator()
	{
		return rows.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return rows.GetEnumerator();
	}
}
