using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.GridStructs;

[Serializable]
public sealed class XmlGridStructure : ISerializable
{
	private string _width;

	private string _height;

	private bool _clientvalidation;

	private bool _fixedlayout;

	private bool _headerrow;

	private XmlGridSelection _selection;

	private bool _allowmultiselect;

	private bool _allowrowdelete;

	private bool _allowrowinsert;

	private string _keycolumn;

	private string _readonlycolumn;

	private object _readonlyvalue;

	private List<XmlGridSortColumn> _sortcolumns;

	private List<XmlGridGroupColumn> _groupcolumns;

	private Dictionary<string, string> _changelistprops;

	private Dictionary<string, bool> _encodechangelistprops;

	private Dictionary<string, XmlGridDropdownKey> _dropdownkeys;

	private Dictionary<string, ContextMenu> _contextmenus;

	private Filter _gridfilter;

	private string _groupdisplaycolumn;

	private Unit _groupindentmargin;

	private bool _collapsegroups;

	public string Width
	{
		get
		{
			return _width;
		}
		set
		{
			_width = value;
		}
	}

	public string Height
	{
		get
		{
			return _height;
		}
		set
		{
			_height = value;
		}
	}

	public bool ClientValidation
	{
		get
		{
			return _clientvalidation;
		}
		set
		{
			_clientvalidation = value;
		}
	}

	public bool FixedLayout
	{
		get
		{
			return _fixedlayout;
		}
		set
		{
			_fixedlayout = value;
		}
	}

	public bool HeaderRow
	{
		get
		{
			return _headerrow;
		}
		set
		{
			_headerrow = value;
		}
	}

	public XmlGridSelection SelectionType
	{
		get
		{
			return _selection;
		}
		set
		{
			_selection = value;
		}
	}

	public bool AllowMultiSelect
	{
		get
		{
			return _allowmultiselect;
		}
		set
		{
			_allowmultiselect = value;
		}
	}

	public bool AllowRowDelete
	{
		get
		{
			return _allowrowdelete;
		}
		set
		{
			_allowrowdelete = value;
		}
	}

	public bool AllowRowInsert
	{
		get
		{
			return _allowrowinsert;
		}
		set
		{
			_allowrowinsert = value;
		}
	}

	public string KeyColumn
	{
		get
		{
			return _keycolumn;
		}
		set
		{
			_keycolumn = value;
		}
	}

	public string ReadOnlyColumn
	{
		get
		{
			return _readonlycolumn;
		}
		set
		{
			_readonlycolumn = value;
		}
	}

	public object ReadOnlyValue
	{
		get
		{
			return _readonlyvalue;
		}
		set
		{
			_readonlyvalue = value;
		}
	}

	public bool HasSortColumns => _sortcolumns.Count > 0;

	public List<XmlGridSortColumn> SortColumns => _sortcolumns;

	public List<XmlGridGroupColumn> GroupColumns => _groupcolumns;

	public Dictionary<string, string> ChangelistProps => _changelistprops;

	public Dictionary<string, bool> EncodeChangelistProps => _encodechangelistprops;

	public Dictionary<string, XmlGridDropdownKey> DropdownKeys => _dropdownkeys;

	public Dictionary<string, ContextMenu> ContextMenus => _contextmenus;

	public Filter GridFilter
	{
		get
		{
			return _gridfilter;
		}
		set
		{
			_gridfilter = value;
		}
	}

	public string GroupDisplayColumn
	{
		get
		{
			return _groupdisplaycolumn;
		}
		set
		{
			_groupdisplaycolumn = value;
		}
	}

	public Unit GroupIndentMargin
	{
		get
		{
			return _groupindentmargin;
		}
		set
		{
			_groupindentmargin = value;
		}
	}

	public bool CollapseGroups
	{
		get
		{
			return _collapsegroups;
		}
		set
		{
			_collapsegroups = value;
		}
	}

	public XmlGridColumnCollection Columns { get; set; }

	public XmlGridStructure()
	{
		Columns = new XmlGridColumnCollection();
		_changelistprops = new Dictionary<string, string>();
		_encodechangelistprops = new Dictionary<string, bool>();
		_dropdownkeys = new Dictionary<string, XmlGridDropdownKey>();
		_contextmenus = new Dictionary<string, ContextMenu>();
		_sortcolumns = new List<XmlGridSortColumn>();
		_groupcolumns = new List<XmlGridGroupColumn>();
		_groupindentmargin = Unit.Pixel(30);
	}

	private XmlGridStructure(SerializationInfo info, StreamingContext context)
		: this()
	{
		_width = info.GetString("Width");
		_height = info.GetString("Height");
		_clientvalidation = info.GetBoolean("ClientValidation");
		_fixedlayout = info.GetBoolean("FixedLayout");
		_headerrow = info.GetBoolean("HeaderRow");
		_selection = (XmlGridSelection)info.GetValue("Selection", typeof(XmlGridSelection));
		_allowmultiselect = info.GetBoolean("AllowMultiSelect");
		_allowrowdelete = info.GetBoolean("AllowRowDelete");
		_allowrowinsert = info.GetBoolean("AllowRowInsert");
		_keycolumn = info.GetString("KeyColumn");
		_readonlycolumn = info.GetString("ReadOnlyColumn");
		_readonlyvalue = info.GetValue("ReadOnlyValue", typeof(object));
		_sortcolumns = (List<XmlGridSortColumn>)info.GetValue("SortColumns", typeof(List<XmlGridSortColumn>));
		_groupcolumns = (List<XmlGridGroupColumn>)info.GetValue("GroupColumns", typeof(List<XmlGridGroupColumn>));
		_groupdisplaycolumn = info.GetString("GroupDisplayColumn");
		_groupindentmargin = (Unit)info.GetValue("GroupIndentMargin", typeof(Unit));
		_collapsegroups = info.GetBoolean("CollapseGroups");
		_changelistprops = (Dictionary<string, string>)info.GetValue("ChangelistProps", typeof(Dictionary<string, string>));
		_contextmenus = (Dictionary<string, ContextMenu>)info.GetValue("ContextMenus", typeof(Dictionary<string, ContextMenu>));
		_gridfilter = (Filter)info.GetValue("GridFilter", typeof(Filter));
		try
		{
			_encodechangelistprops = (Dictionary<string, bool>)info.GetValue("EncodeChangelistProps", typeof(Dictionary<string, bool>));
		}
		catch (SerializationException)
		{
			_encodechangelistprops = new Dictionary<string, bool>();
		}
		XmlGridDropdownKey[] array = (XmlGridDropdownKey[])info.GetValue("DropdownKeys", typeof(XmlGridDropdownKey[]));
		for (int i = 0; i < array.Length; i++)
		{
			AddDropdown(array[i]);
		}
		Columns = (XmlGridColumnCollection)info.GetValue("XmlGridColumns", typeof(XmlGridColumnCollection));
	}

	public XmlGridDropdownKey AddDropdown(XmlGridDropdownKey dropdown)
	{
		if (dropdown == null)
		{
			throw new ArgumentNullException();
		}
		_dropdownkeys.Add(dropdown.KeyName, dropdown);
		return dropdown;
	}

	public void AddSortColumn(string datasrc, ListSortDirection order)
	{
		XmlGridSortColumn item = default(XmlGridSortColumn);
		item.datasrc = datasrc;
		item.order = order;
		_sortcolumns.Add(item);
	}

	public void AddSortColumn(XmlGridSortColumn sortcol)
	{
		_sortcolumns.Add(sortcol);
	}

	public void AddGroupColumn(string datasrc, ListSortDirection order)
	{
		XmlGridGroupColumn item = default(XmlGridGroupColumn);
		item.datasrc = datasrc;
		item.order = order;
		_groupcolumns.Add(item);
	}

	public void AddGroupColumn(XmlGridGroupColumn groupcol)
	{
		_groupcolumns.Add(groupcol);
	}

	public void AddContextMenu(ContextMenu menu)
	{
		if (menu == null)
		{
			throw new ArgumentNullException();
		}
		_contextmenus.Add(menu.ID, menu);
	}

	public bool IsSortedBy(XmlGridColumn column, ref XmlGridSortColumn sortcol)
	{
		if (column == null)
		{
			throw new ArgumentNullException();
		}
		foreach (XmlGridSortColumn sortcolumn in _sortcolumns)
		{
			if (sortcolumn.datasrc == column.SortExpression)
			{
				sortcol = sortcolumn;
				return true;
			}
		}
		return false;
	}

	public XmlGridColumn LookupColumnBySortExpression(string sortfield)
	{
		for (int i = 0; i < Columns.Count; i++)
		{
			if (sortfield == Columns[i].SortExpression)
			{
				return Columns[i];
			}
		}
		return null;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException();
		}
		info.SetType(typeof(XmlGridStructure));
		info.AddValue("Width", _width);
		info.AddValue("Height", _height);
		info.AddValue("ClientValidation", _clientvalidation);
		info.AddValue("FixedLayout", _fixedlayout);
		info.AddValue("HeaderRow", _headerrow);
		info.AddValue("Selection", _selection);
		info.AddValue("AllowMultiSelect", _allowmultiselect);
		info.AddValue("AllowRowDelete", _allowrowdelete);
		info.AddValue("AllowRowInsert", _allowrowinsert);
		info.AddValue("KeyColumn", _keycolumn);
		info.AddValue("ReadOnlyColumn", _readonlycolumn);
		info.AddValue("ReadOnlyValue", _readonlyvalue);
		info.AddValue("SortColumns", _sortcolumns);
		info.AddValue("GroupColumns", _groupcolumns);
		info.AddValue("GroupDisplayColumn", _groupdisplaycolumn);
		info.AddValue("GroupIndentMargin", _groupindentmargin);
		info.AddValue("CollapseGroups", _collapsegroups);
		info.AddValue("ChangelistProps", _changelistprops);
		info.AddValue("EncodeChangelistProps", _encodechangelistprops);
		info.AddValue("ContextMenus", _contextmenus);
		info.AddValue("GridFilter", _gridfilter);
		XmlGridDropdownKey[] array = new XmlGridDropdownKey[_dropdownkeys.Count];
		Dictionary<string, XmlGridDropdownKey>.Enumerator enumerator = _dropdownkeys.GetEnumerator();
		int num = 0;
		while (enumerator.MoveNext())
		{
			array[num++] = enumerator.Current.Value;
		}
		info.AddValue("DropdownKeys", array);
		info.AddValue("XmlGridColumns", Columns);
	}
}
