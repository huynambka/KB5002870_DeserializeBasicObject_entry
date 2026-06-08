using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Microsoft.SharePoint.WebControls;

internal class InitiationParametersDescriptor : ICustomTypeDescriptor
{
	private ArrayList _names;

	private ArrayList _values;

	private ArrayList _types;

	private HybridDictionary _nameValueDict;

	public ArrayList Values => _values;

	private HybridDictionary NameValues
	{
		get
		{
			if (_nameValueDict == null)
			{
				_nameValueDict = new HybridDictionary(_names.Count);
				for (int i = 0; i < _names.Count; i++)
				{
					_nameValueDict.Add(_names[i], _values[i]);
				}
			}
			return _nameValueDict;
		}
	}

	public InitiationParametersDescriptor()
	{
		_names = new ArrayList();
		_values = new ArrayList();
		_types = new ArrayList();
	}

	public void Add(string name, string type, string startValue)
	{
		_names.Add(name);
		_types.Add(type);
		_values.Add(startValue);
		_nameValueDict = null;
	}

	public string GetValue(string name)
	{
		return (string)NameValues[name];
	}

	public bool Contains(string name)
	{
		return NameValues.Contains(name);
	}

	AttributeCollection ICustomTypeDescriptor.GetAttributes()
	{
		return AttributeCollection.Empty;
	}

	string ICustomTypeDescriptor.GetClassName()
	{
		return GetType().Name;
	}

	string ICustomTypeDescriptor.GetComponentName()
	{
		return null;
	}

	TypeConverter ICustomTypeDescriptor.GetConverter()
	{
		return null;
	}

	EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
	{
		return null;
	}

	PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
	{
		return null;
	}

	object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
	{
		return null;
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
	{
		return null;
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
	{
		return null;
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
	{
		return ((ICustomTypeDescriptor)this).GetProperties((Attribute[])null);
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
	{
		List<PropertyDescriptor> list = new List<PropertyDescriptor>();
		for (int i = 0; i < _names.Count; i++)
		{
			list.Add(new WorkflowDataSourcePropertyDescriptor((string)_names[i], i));
		}
		return new PropertyDescriptorCollection(list.ToArray());
	}

	object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
	{
		if (pd is WorkflowDataSourcePropertyDescriptor)
		{
			return this;
		}
		return null;
	}
}
