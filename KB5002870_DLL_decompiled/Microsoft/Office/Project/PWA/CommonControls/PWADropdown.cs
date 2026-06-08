using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultEvent("SelectedIndexChanged")]
[DefaultProperty("DataSource")]
[ParseChildren(true, "Items")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ValidationProperty("SelectedItem")]
public sealed class PWADropdown : WebControl, IPostBackDataHandler, IPostBackEventHandler
{
	public delegate void PWADropdownEvent(PWADropdown sender, PWADropdownEventArgs args);

	private static readonly object EventSelectedIndexChanged = new object();

	private static readonly object EventItemBound = new object();

	private bool _appendDataBoundItems;

	private bool _autopostback;

	private int _cachedSelectedIndex;

	private string _cachedSelectedValue;

	private object _dataSource;

	private string _datatextfield;

	private string _datatextformatstring;

	private string _datavaluefield;

	private PWADropdownItemList _items;

	private int _selectedIndex;

	private string _datamember;

	public bool AppendDataBoundItems
	{
		get
		{
			return _appendDataBoundItems;
		}
		set
		{
			_appendDataBoundItems = value;
		}
	}

	public bool AutoPostBack
	{
		get
		{
			return _autopostback;
		}
		set
		{
			_autopostback = value;
		}
	}

	public string DataTextField
	{
		get
		{
			return _datatextfield;
		}
		set
		{
			_datatextfield = value;
		}
	}

	public string DataTextFormatString
	{
		get
		{
			return _datatextformatstring;
		}
		set
		{
			_datatextformatstring = value;
		}
	}

	public string DataValueField
	{
		get
		{
			return _datavaluefield;
		}
		set
		{
			_datavaluefield = value;
		}
	}

	public PWADropdownItemList Items
	{
		get
		{
			return _items;
		}
		set
		{
			_items = value;
		}
	}

	public string DataMember
	{
		get
		{
			return _datamember;
		}
		set
		{
			_datamember = value;
		}
	}

	[Bindable(true)]
	public object DataSource
	{
		get
		{
			return _dataSource;
		}
		set
		{
			_dataSource = value;
		}
	}

	public PWADropdownItem SelectedItem
	{
		get
		{
			if (_selectedIndex >= 0 && _items.Count > _selectedIndex)
			{
				return _items[_selectedIndex];
			}
			return null;
		}
	}

	public int SelectedIndex
	{
		get
		{
			return _selectedIndex;
		}
		set
		{
			if (_items.Count == 0)
			{
				_cachedSelectedIndex = value;
			}
			else if (value < _items.Count)
			{
				if (_selectedIndex >= 0 && _selectedIndex < _items.Count)
				{
					_items[_selectedIndex].Selected = false;
				}
				_selectedIndex = value;
				if (_selectedIndex >= 0 && _selectedIndex < _items.Count)
				{
					_items[_selectedIndex].Selected = true;
				}
			}
		}
	}

	public string SelectedValue
	{
		get
		{
			if (_selectedIndex >= 0 && _items.Count > _selectedIndex)
			{
				return _items[_selectedIndex].Value;
			}
			return _cachedSelectedValue;
		}
		set
		{
			if (_items.Count == 0)
			{
				_cachedSelectedValue = value;
			}
			else if (_items[value] != null)
			{
				if (_selectedIndex >= 0)
				{
					_items[_selectedIndex].Selected = false;
				}
				_selectedIndex = _items[value].Index;
				_items[_selectedIndex].Selected = true;
			}
		}
	}

	public event PWADropdownEvent SelectedIndexChanged
	{
		add
		{
			base.Events.AddHandler(EventSelectedIndexChanged, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventSelectedIndexChanged, value);
		}
	}

	public event PWADropdownEvent ItemBound
	{
		add
		{
			base.Events.AddHandler(EventItemBound, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventItemBound, value);
		}
	}

	public PWADropdown()
		: base("select")
	{
		_items = new PWADropdownItemList();
		_dataSource = null;
		_cachedSelectedIndex = -1;
		_cachedSelectedValue = string.Empty;
		_autopostback = false;
		_datatextfield = string.Empty;
		_datavaluefield = string.Empty;
		_datatextformatstring = string.Empty;
		_selectedIndex = -1;
	}

	public void ClearSelection()
	{
		_selectedIndex = -1;
	}

	public void Clear()
	{
		if (_items.Count > 0)
		{
			_items.Clear();
		}
		if (Controls.Count > 0)
		{
			Controls.Clear();
		}
		_selectedIndex = -1;
		_cachedSelectedIndex = -1;
	}

	protected override object SaveViewState()
	{
		return new object[3]
		{
			base.SaveViewState(),
			Items.SaveViewState(),
			_selectedIndex
		};
	}

	protected override void LoadViewState(object savedState)
	{
		object[] array = (object[])savedState;
		base.LoadViewState(array[0]);
		Items.LoadViewState(array[1]);
		_selectedIndex = (int)array[2];
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Name, UniqueID);
		if (_autopostback && Page != null)
		{
			string text = Page.ClientScript.GetPostBackEventReference(this, "");
			if (base.HasAttributes)
			{
				string text2 = base.Attributes["onchange"];
				if (text2 != null)
				{
					text = text2 + text;
					base.Attributes.Remove("onchange");
				}
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Onchange, text);
			writer.AddAttribute("language", "javascript");
		}
		base.AddAttributesToRender(writer);
	}

	protected override void OnDataBinding(EventArgs e)
	{
		if (_dataSource == null)
		{
			return;
		}
		if (!_appendDataBoundItems)
		{
			_items.Clear();
		}
		IEnumerable enumerable = null;
		if (_dataSource is IEnumerable)
		{
			enumerable = (IEnumerable)_dataSource;
		}
		else if (_dataSource is IListSource)
		{
			IListSource listSource = (IListSource)_dataSource;
			IList list = listSource.GetList();
			if (!listSource.ContainsListCollection)
			{
				enumerable = list;
			}
			else if (list != null && list is ITypedList)
			{
				ITypedList typedList = (ITypedList)list;
				PropertyDescriptorCollection itemProperties = typedList.GetItemProperties(new PropertyDescriptor[0]);
				if (itemProperties != null && itemProperties.Count != 0)
				{
					PropertyDescriptor propertyDescriptor = null;
					propertyDescriptor = ((_datamember != null && _datamember.Length != 0) ? itemProperties.Find(_datamember, ignoreCase: true) : itemProperties[0]);
					if (propertyDescriptor != null)
					{
						object component = list[0];
						object value = propertyDescriptor.GetValue(component);
						if (value != null && value is IEnumerable)
						{
							enumerable = (IEnumerable)value;
						}
					}
				}
			}
		}
		if (enumerable == null)
		{
			throw new Exception("Invalid Data Source: PWADropdown control can only bind to IEnumerable or IListSource");
		}
		bool flag = _datatextfield.Length != 0 || _datavaluefield.Length != 0;
		bool flag2 = _datatextformatstring.Length != 0;
		PWADropdownEvent pWADropdownEvent = (PWADropdownEvent)base.Events[EventItemBound];
		foreach (object item in enumerable)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			if (flag)
			{
				if (_datatextfield.Length > 0)
				{
					text = DataBinder.GetPropertyValue(item, _datatextfield, _datatextformatstring);
				}
				if (_datavaluefield.Length > 0)
				{
					text2 = DataBinder.GetPropertyValue(item, _datavaluefield, null);
				}
			}
			else
			{
				text = ((!flag2) ? item.ToString() : PJUtility.FormatString(_datatextformatstring, item));
				text2 = item.ToString();
			}
			PWADropdownItem pWADropdownItem = _items.Add(text2, text);
			if (_cachedSelectedIndex == pWADropdownItem.Index || (_cachedSelectedValue == text2 && text2 != ""))
			{
				pWADropdownItem.Selected = true;
				_selectedIndex = pWADropdownItem.Index;
			}
			if (pWADropdownEvent != null)
			{
				pWADropdownEvent(this, new PWADropdownEventArgs(pWADropdownItem, item));
				if (pWADropdownItem.Selected && pWADropdownItem.Index != _selectedIndex)
				{
					_selectedIndex = pWADropdownItem.Index;
				}
			}
		}
		if (_selectedIndex == -1 && Items.Count > 0)
		{
			_selectedIndex = 0;
		}
	}

	protected override void CreateChildControls()
	{
		for (int i = 0; i < _items.Count; i++)
		{
			Controls.Add(_items[i]);
		}
	}

	private void OnSelectedIndexChanged(EventArgs e)
	{
		((PWADropdownEvent)base.Events[EventSelectedIndexChanged])?.Invoke(this, new PWADropdownEventArgs(SelectedItem, SelectedValue));
	}

	public bool LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		if (postCollection == null)
		{
			throw new ArgumentException();
		}
		string[] values = postCollection.GetValues(postDataKey);
		if (values != null)
		{
			SelectedValue = values[0];
			return true;
		}
		return false;
	}

	public void RaisePostDataChangedEvent()
	{
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		OnSelectedIndexChanged(EventArgs.Empty);
	}
}
