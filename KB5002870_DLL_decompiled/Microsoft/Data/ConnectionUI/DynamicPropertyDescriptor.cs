using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Data.ConnectionUI;

internal class DynamicPropertyDescriptor : PropertyDescriptor
{
	private string _name;

	private string _category;

	private string _description;

	private Type _propertyType;

	private string _converterTypeName;

	private TypeConverter _converter;

	private List<Attribute> _attributes;

	private GetValueHandler _getValueHandler;

	private SetValueHandler _setValueHandler;

	private CanResetValueHandler _canResetValueHandler;

	private ResetValueHandler _resetValueHandler;

	private ShouldSerializeValueHandler _shouldSerializeValueHandler;

	private GetChildPropertiesHandler _getChildPropertiesHandler;

	private Type _componentType;

	private PropertyDescriptor _baseDescriptor;

	public override string Name
	{
		get
		{
			if (_name != null)
			{
				return _name;
			}
			return base.Name;
		}
	}

	public override string Category
	{
		get
		{
			if (_category != null)
			{
				return _category;
			}
			return base.Category;
		}
	}

	public override string Description
	{
		get
		{
			if (_description != null)
			{
				return _description;
			}
			return base.Description;
		}
	}

	public override Type PropertyType
	{
		get
		{
			if (_propertyType != null)
			{
				return _propertyType;
			}
			if (_baseDescriptor != null)
			{
				return _baseDescriptor.PropertyType;
			}
			return null;
		}
	}

	public override bool IsReadOnly => ReadOnlyAttribute.Yes.Equals(Attributes[typeof(ReadOnlyAttribute)]);

	public override TypeConverter Converter
	{
		get
		{
			if (_converterTypeName != null)
			{
				if (_converter == null)
				{
					Type typeFromName = GetTypeFromName(_converterTypeName);
					if (typeof(TypeConverter).IsAssignableFrom(typeFromName))
					{
						_converter = (TypeConverter)CreateInstance(typeFromName);
					}
				}
				if (_converter != null)
				{
					return _converter;
				}
			}
			return base.Converter;
		}
	}

	public override AttributeCollection Attributes
	{
		get
		{
			if (_attributes != null)
			{
				Dictionary<object, Attribute> dictionary = new Dictionary<object, Attribute>();
				Attribute[] attributeArray = AttributeArray;
				foreach (Attribute attribute in attributeArray)
				{
					dictionary[attribute.TypeId] = attribute;
				}
				foreach (Attribute attribute2 in _attributes)
				{
					if (!attribute2.IsDefaultAttribute())
					{
						dictionary[attribute2.TypeId] = attribute2;
					}
					else if (dictionary.ContainsKey(attribute2.TypeId))
					{
						dictionary.Remove(attribute2.TypeId);
					}
					if (attribute2 is CategoryAttribute categoryAttribute)
					{
						_category = categoryAttribute.Category;
					}
					if (attribute2 is DescriptionAttribute descriptionAttribute)
					{
						_description = descriptionAttribute.Description;
					}
					if (attribute2 is TypeConverterAttribute typeConverterAttribute)
					{
						_converterTypeName = typeConverterAttribute.ConverterTypeName;
						_converter = null;
					}
				}
				Attribute[] array = new Attribute[dictionary.Values.Count];
				dictionary.Values.CopyTo(array, 0);
				AttributeArray = array;
				_attributes = null;
			}
			return base.Attributes;
		}
	}

	public GetValueHandler GetValueHandler
	{
		get
		{
			return _getValueHandler;
		}
		set
		{
			_getValueHandler = value;
		}
	}

	public SetValueHandler SetValueHandler
	{
		get
		{
			return _setValueHandler;
		}
		set
		{
			_setValueHandler = value;
		}
	}

	public CanResetValueHandler CanResetValueHandler
	{
		get
		{
			return _canResetValueHandler;
		}
		set
		{
			_canResetValueHandler = value;
		}
	}

	public ResetValueHandler ResetValueHandler
	{
		get
		{
			return _resetValueHandler;
		}
		set
		{
			_resetValueHandler = value;
		}
	}

	public ShouldSerializeValueHandler ShouldSerializeValueHandler
	{
		get
		{
			return _shouldSerializeValueHandler;
		}
		set
		{
			_shouldSerializeValueHandler = value;
		}
	}

	public GetChildPropertiesHandler GetChildPropertiesHandler
	{
		get
		{
			return _getChildPropertiesHandler;
		}
		set
		{
			_getChildPropertiesHandler = value;
		}
	}

	public override Type ComponentType
	{
		get
		{
			if (_componentType != null)
			{
				return _componentType;
			}
			if (_baseDescriptor != null)
			{
				return _baseDescriptor.ComponentType;
			}
			return null;
		}
	}

	protected override int NameHashCode
	{
		get
		{
			if (_name != null)
			{
				return _name.GetHashCode();
			}
			return base.NameHashCode;
		}
	}

	public DynamicPropertyDescriptor(string name)
		: base(name, null)
	{
	}

	public DynamicPropertyDescriptor(string name, params Attribute[] attributes)
		: base(name, FilterAttributes(attributes))
	{
	}

	public DynamicPropertyDescriptor(PropertyDescriptor baseDescriptor)
		: this(baseDescriptor, (Attribute[])null)
	{
	}

	public DynamicPropertyDescriptor(PropertyDescriptor baseDescriptor, params Attribute[] newAttributes)
		: base(baseDescriptor, newAttributes)
	{
		AttributeArray = FilterAttributes(AttributeArray);
		_baseDescriptor = baseDescriptor;
	}

	public void SetName(string value)
	{
		if (value == null)
		{
			value = string.Empty;
		}
		_name = value;
	}

	public void SetDisplayName(string value)
	{
		if (value == null)
		{
			value = DisplayNameAttribute.Default.DisplayName;
		}
		SetAttribute(new DisplayNameAttribute(value));
	}

	public void SetCategory(string value)
	{
		if (value == null)
		{
			value = CategoryAttribute.Default.Category;
		}
		_category = value;
		SetAttribute(new CategoryAttribute(value));
	}

	public void SetDescription(string value)
	{
		if (value == null)
		{
			value = DescriptionAttribute.Default.Description;
		}
		_description = value;
		SetAttribute(new DescriptionAttribute(value));
	}

	public void SetPropertyType(Type value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		_propertyType = value;
	}

	public void SetDesignTimeOnly(bool value)
	{
		SetAttribute(new DesignOnlyAttribute(value));
	}

	public void SetIsBrowsable(bool value)
	{
		SetAttribute(new BrowsableAttribute(value));
	}

	public void SetIsLocalizable(bool value)
	{
		SetAttribute(new LocalizableAttribute(value));
	}

	public void SetIsReadOnly(bool value)
	{
		SetAttribute(new ReadOnlyAttribute(value));
	}

	public void SetConverterType(Type value)
	{
		_converterTypeName = value?.AssemblyQualifiedName;
		if (_converterTypeName != null)
		{
			SetAttribute(new TypeConverterAttribute(value));
		}
		else
		{
			SetAttribute(TypeConverterAttribute.Default);
		}
		_converter = null;
	}

	public void SetAttribute(Attribute value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("attribute");
		}
		if (_attributes == null)
		{
			_attributes = new List<Attribute>();
		}
		_attributes.Add(value);
	}

	public void SetAttributes(params Attribute[] values)
	{
		foreach (Attribute attribute in values)
		{
			SetAttribute(attribute);
		}
	}

	public void SetComponentType(Type value)
	{
		_componentType = value;
	}

	public override object GetValue(object component)
	{
		if (GetValueHandler != null)
		{
			return GetValueHandler(component);
		}
		if (_baseDescriptor != null)
		{
			return _baseDescriptor.GetValue(component);
		}
		return null;
	}

	public override void SetValue(object component, object value)
	{
		if (SetValueHandler != null)
		{
			SetValueHandler(component, value);
			OnValueChanged(component, EventArgs.Empty);
		}
		else if (_baseDescriptor != null)
		{
			_baseDescriptor.SetValue(component, value);
			OnValueChanged(component, EventArgs.Empty);
		}
	}

	public override bool CanResetValue(object component)
	{
		if (CanResetValueHandler != null)
		{
			return CanResetValueHandler(component);
		}
		if (_baseDescriptor != null)
		{
			return _baseDescriptor.CanResetValue(component);
		}
		return Attributes[typeof(DefaultValueAttribute)] != null;
	}

	public override void ResetValue(object component)
	{
		if (ResetValueHandler != null)
		{
			ResetValueHandler(component);
		}
		else if (_baseDescriptor != null)
		{
			_baseDescriptor.ResetValue(component);
		}
		else if (Attributes[typeof(DefaultValueAttribute)] is DefaultValueAttribute defaultValueAttribute)
		{
			SetValue(component, defaultValueAttribute.Value);
		}
	}

	public override bool ShouldSerializeValue(object component)
	{
		if (ShouldSerializeValueHandler != null)
		{
			return ShouldSerializeValueHandler(component);
		}
		if (_baseDescriptor != null)
		{
			return _baseDescriptor.ShouldSerializeValue(component);
		}
		if (Attributes[typeof(DefaultValueAttribute)] is DefaultValueAttribute defaultValueAttribute)
		{
			return !object.Equals(GetValue(component), defaultValueAttribute.Value);
		}
		return false;
	}

	public override PropertyDescriptorCollection GetChildProperties(object instance, Attribute[] filter)
	{
		if (GetChildPropertiesHandler != null)
		{
			return GetChildPropertiesHandler(instance, filter);
		}
		if (_baseDescriptor != null)
		{
			return _baseDescriptor.GetChildProperties(instance, filter);
		}
		return base.GetChildProperties(instance, filter);
	}

	private static Attribute[] FilterAttributes(Attribute[] attributes)
	{
		Dictionary<object, Attribute> dictionary = new Dictionary<object, Attribute>();
		foreach (Attribute attribute in attributes)
		{
			if (!attribute.IsDefaultAttribute())
			{
				dictionary.Add(attribute.TypeId, attribute);
			}
		}
		Attribute[] array = new Attribute[dictionary.Values.Count];
		dictionary.Values.CopyTo(array, 0);
		return array;
	}
}
