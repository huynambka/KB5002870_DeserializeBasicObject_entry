using System;
using System.ComponentModel;

namespace Microsoft.Office.InfoPath.Server.Controls.WebUI;

internal class NamedPropertyDescriptor : PropertyDescriptor
{
	private PropertyDescriptor _propertyDescriptor;

	private string _displayName;

	public override string DisplayName => _displayName;

	public override AttributeCollection Attributes => _propertyDescriptor.Attributes;

	public override Type ComponentType => _propertyDescriptor.ComponentType;

	public override Type PropertyType => _propertyDescriptor.PropertyType;

	public override bool IsReadOnly => _propertyDescriptor.IsReadOnly;

	public override bool IsBrowsable => _propertyDescriptor.IsBrowsable;

	internal NamedPropertyDescriptor(PropertyDescriptor prop, string displayName)
		: base(prop.Name, null)
	{
		_propertyDescriptor = prop;
		if (!string.IsNullOrEmpty(displayName))
		{
			_displayName = displayName;
		}
		else
		{
			_displayName = prop.Name;
		}
	}

	public override bool Equals(object other)
	{
		return _propertyDescriptor.Equals(other);
	}

	public override int GetHashCode()
	{
		return _propertyDescriptor.GetHashCode();
	}

	public override bool CanResetValue(object component)
	{
		return _propertyDescriptor.CanResetValue(component);
	}

	public override object GetValue(object component)
	{
		return _propertyDescriptor.GetValue(component);
	}

	public override void ResetValue(object component)
	{
		_propertyDescriptor.ResetValue(component);
	}

	public override void SetValue(object component, object value)
	{
		_propertyDescriptor.SetValue(component, value);
	}

	public override bool ShouldSerializeValue(object component)
	{
		return _propertyDescriptor.ShouldSerializeValue(component);
	}
}
