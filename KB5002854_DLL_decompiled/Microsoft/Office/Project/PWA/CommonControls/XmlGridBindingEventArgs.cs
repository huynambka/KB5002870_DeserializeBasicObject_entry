using System;
using System.ComponentModel;
using System.Data;
using Microsoft.Office.Project.PWA.GridStructs;

namespace Microsoft.Office.Project.PWA.CommonControls;

public sealed class XmlGridBindingEventArgs : EventArgs
{
	private XmlGridRowCollection _rows;

	private bool _cancelevent;

	private DataView _dv;

	private DataTable _dt;

	private PropertyDescriptorCollection _propDescCol;

	private XmlGridStructure _gridstruct;

	private byte _grouplevels;

	private XmlGridRow _row;

	public XmlGridRowCollection Rows => _rows;

	public bool CancelEvent
	{
		get
		{
			return _cancelevent;
		}
		set
		{
			_cancelevent = value;
		}
	}

	public DataView dv => _dv;

	public DataTable dt => _dt;

	public PropertyDescriptorCollection PropertyDescriptorCollection => _propDescCol;

	public XmlGridStructure GridStructure => _gridstruct;

	public byte GroupLevels => _grouplevels;

	public XmlGridRow Row => _row;

	public XmlGridBindingEventArgs(XmlGridRowCollection rows, DataView dv, DataTable dt, PropertyDescriptorCollection propdesccol, XmlGridStructure gridstruct, byte groupcount)
	{
		_rows = rows;
		_dv = dv;
		_dt = dt;
		_propDescCol = propdesccol;
		_gridstruct = gridstruct;
		_grouplevels = groupcount;
	}

	public XmlGridBindingEventArgs(XmlGridRowCollection rows, DataView dv, DataTable dt, PropertyDescriptorCollection propdesccol, XmlGridStructure gridstruct, byte groupcount, XmlGridRow row)
		: this(rows, dv, dt, propdesccol, gridstruct, groupcount)
	{
		_row = row;
	}
}
