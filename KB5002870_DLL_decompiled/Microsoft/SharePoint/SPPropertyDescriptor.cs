using System;
using System.ComponentModel;

namespace Microsoft.SharePoint;

internal class SPPropertyDescriptor : PropertyDescriptor
{
	private PropertyDescriptor m_prop;

	private string m_displayName;

	private bool? m_isLookupField;

	public bool? IsLookupField
	{
		get
		{
			return m_isLookupField;
		}
		set
		{
			m_isLookupField = value;
		}
	}

	public override string DisplayName => m_displayName;

	public override AttributeCollection Attributes => m_prop.Attributes;

	public override Type ComponentType => m_prop.ComponentType;

	public override Type PropertyType => m_prop.PropertyType;

	public override bool IsReadOnly => m_prop.IsReadOnly;

	public override bool IsBrowsable => m_prop.IsBrowsable;

	internal SPPropertyDescriptor(PropertyDescriptor prop, string displayName)
		: base(prop.Name, null)
	{
		m_prop = prop;
		if (displayName != null && displayName.Length > 0)
		{
			m_displayName = displayName;
		}
		else
		{
			m_displayName = prop.Name;
		}
	}

	internal SPPropertyDescriptor(PropertyDescriptor prop, string displayName, bool? isFieldLookup)
		: this(prop, displayName)
	{
		m_isLookupField = isFieldLookup;
	}

	public override bool Equals(object other)
	{
		return m_prop.Equals(other);
	}

	public override int GetHashCode()
	{
		return m_prop.GetHashCode();
	}

	public override bool CanResetValue(object component)
	{
		return m_prop.CanResetValue(component);
	}

	public override object GetValue(object component)
	{
		return m_prop.GetValue(component);
	}

	public override void ResetValue(object component)
	{
		m_prop.ResetValue(component);
	}

	public override void SetValue(object component, object value)
	{
		m_prop.SetValue(component, value);
	}

	public override bool ShouldSerializeValue(object component)
	{
		return m_prop.ShouldSerializeValue(component);
	}
}
