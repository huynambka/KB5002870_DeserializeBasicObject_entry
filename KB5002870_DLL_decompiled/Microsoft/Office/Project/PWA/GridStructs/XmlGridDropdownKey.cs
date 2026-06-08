using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.GridStructs;

[Serializable]
public sealed class XmlGridDropdownKey : NameObjectCollectionBase
{
	private string _keyname;

	private string _datatextfield;

	private string _datavaluefield;

	private object _datasource;

	public string KeyName
	{
		get
		{
			return _keyname;
		}
		set
		{
			_keyname = value;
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

	public object DataSource
	{
		get
		{
			return _datasource;
		}
		set
		{
			_datasource = value;
		}
	}

	public XmlGridDropdownOption this[int index] => (XmlGridDropdownOption)BaseGet(index);

	public XmlGridDropdownOption this[string key]
	{
		get
		{
			return (XmlGridDropdownOption)BaseGet(key);
		}
		set
		{
			BaseSet(key, value);
		}
	}

	public XmlGridDropdownKey(string id)
	{
		_keyname = id;
	}

	private XmlGridDropdownKey(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		_keyname = info.GetString("KeyName");
		_datatextfield = info.GetString("DataTextField");
		_datavaluefield = info.GetString("DataValueField");
		base.OnDeserialization(info);
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException();
		}
		info.AddValue("KeyName", _keyname);
		info.AddValue("DataTextField", _datatextfield);
		info.AddValue("DataValueField", _datavaluefield);
		base.GetObjectData(info, context);
	}

	public void DataBind()
	{
		if (_datasource == null)
		{
			return;
		}
		IEnumerable enumerable = null;
		if (_datasource is IListSource)
		{
			IList list = ((IListSource)_datasource).GetList();
			ITypedList typedList = (ITypedList)list;
			PropertyDescriptorCollection itemProperties = typedList.GetItemProperties(new PropertyDescriptor[0]);
			PropertyDescriptor propertyDescriptor = itemProperties[0];
			object value = propertyDescriptor.GetValue(list[0]);
			enumerable = (IEnumerable)value;
		}
		if (_datasource is IEnumerable)
		{
			enumerable = (IEnumerable)_datasource;
		}
		if (enumerable == null)
		{
			throw new HttpException("Dropdown list column must be bound to either an IListSource or IEnumerable");
		}
		BaseClear();
		foreach (object item in enumerable)
		{
			string key;
			string value2;
			if (_datavaluefield != null && _datatextfield != null)
			{
				key = DataBinder.GetPropertyValue(item, _datavaluefield, null);
				value2 = DataBinder.GetPropertyValue(item, _datatextfield, null);
			}
			else
			{
				key = (value2 = item.ToString());
			}
			Add(key, value2);
		}
	}

	public XmlGridDropdownOption Add(string key, string value)
	{
		XmlGridDropdownOption xmlGridDropdownOption = new XmlGridDropdownOption(key, value, Count);
		BaseAdd(key, xmlGridDropdownOption);
		return xmlGridDropdownOption;
	}

	public void Clear()
	{
		BaseClear();
	}
}
