using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[Serializable]
public sealed class PWADropdownItem : HtmlGenericControl, ISerializable
{
	private string _value;

	private string _text;

	private int _index;

	private bool _selected;

	public string Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
		}
	}

	public string Text
	{
		get
		{
			return _text;
		}
		set
		{
			_text = value;
		}
	}

	public int Index
	{
		get
		{
			return _index;
		}
		set
		{
			_index = value;
		}
	}

	public bool Selected
	{
		get
		{
			return _selected;
		}
		set
		{
			if (_selected && !value)
			{
				base.Attributes.Remove("selected");
			}
			else if (!_selected && value)
			{
				base.Attributes.Add("selected", "true");
			}
			_selected = value;
		}
	}

	public PWADropdownItem()
		: base("OPTION")
	{
	}

	public PWADropdownItem(object obj)
		: base("OPTION")
	{
	}

	public PWADropdownItem(string text, string value, int index)
		: base("OPTION")
	{
		_value = value;
		_text = text;
		_index = index;
		_selected = false;
	}

	private PWADropdownItem(SerializationInfo info, StreamingContext context)
		: base("OPTION")
	{
		_value = info.GetString("Value");
		_text = info.GetString("Text");
		_index = info.GetInt32("Index");
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.Attributes.Add("value", _value);
		InnerText = _text;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentException();
		}
		info.AddValue("Value", _value);
		info.AddValue("Text", _text);
		info.AddValue("Index", _index);
	}
}
