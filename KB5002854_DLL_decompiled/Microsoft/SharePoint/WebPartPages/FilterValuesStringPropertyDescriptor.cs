using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Microsoft.SharePoint.WebPartPages;

internal class FilterValuesStringPropertyDescriptor : PropertyDescriptor
{
	private ITransformableFilterValues provider;

	private ReadOnlyCollection<string> values;

	public bool IsAllValue
	{
		get
		{
			if (values == null)
			{
				values = provider.ParameterValues;
			}
			if (values != null)
			{
				return values.Count == 0;
			}
			return true;
		}
	}

	public override Type ComponentType => provider.GetType();

	public override bool IsReadOnly => true;

	public override Type PropertyType => typeof(string);

	public FilterValuesStringPropertyDescriptor(ITransformableFilterValues provider)
		: base(provider.ParameterName, null)
	{
		this.provider = provider;
	}

	public override bool CanResetValue(object component)
	{
		return false;
	}

	public override PropertyDescriptorCollection GetChildProperties(object instance, Attribute[] filter)
	{
		return new PropertyDescriptorCollection(null);
	}

	public override object GetValue(object component)
	{
		if (values == null)
		{
			values = provider.ParameterValues;
		}
		if (values != null && values.Count != 0)
		{
			return values[0];
		}
		return null;
	}

	public override void ResetValue(object component)
	{
	}

	public override void SetValue(object component, object value)
	{
	}

	public override bool ShouldSerializeValue(object component)
	{
		return false;
	}
}
