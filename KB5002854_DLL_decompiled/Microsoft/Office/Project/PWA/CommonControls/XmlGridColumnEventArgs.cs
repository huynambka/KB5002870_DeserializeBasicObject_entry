using System;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.GridStructs;

namespace Microsoft.Office.Project.PWA.CommonControls;

public sealed class XmlGridColumnEventArgs : EventArgs
{
	private XmlGridRow _row;

	private TableCell _cell;

	private string _datavalue;

	private bool _cancel;

	private int _pageLCID;

	public XmlGridRow Row => _row;

	public TableCell Cell => _cell;

	public string DataValue => _datavalue;

	public bool Cancel
	{
		get
		{
			return _cancel;
		}
		set
		{
			_cancel = value;
		}
	}

	public int PageLCID => _pageLCID;

	public XmlGridColumnEventArgs(XmlGridRow row, TableCell cell, string datavalue, int pageLCID)
	{
		_row = row;
		_cell = cell;
		_datavalue = datavalue;
		_pageLCID = pageLCID;
	}
}
