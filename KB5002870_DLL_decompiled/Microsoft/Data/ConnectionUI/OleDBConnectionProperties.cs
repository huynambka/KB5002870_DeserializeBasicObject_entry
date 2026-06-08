using System;
using System.ComponentModel;

namespace Microsoft.Data.ConnectionUI;

public class OleDBConnectionProperties : AdoDotNetConnectionProperties
{
	private bool _disableProviderSelection;

	public bool DisableProviderSelection
	{
		get
		{
			return _disableProviderSelection;
		}
		set
		{
			_disableProviderSelection = value;
		}
	}

	public override bool IsComplete
	{
		get
		{
			if (!(base.ConnectionStringBuilder["Provider"] is string) || (base.ConnectionStringBuilder["Provider"] as string).Length == 0)
			{
				return false;
			}
			return true;
		}
	}

	public OleDBConnectionProperties()
		: base("System.Data.OleDb")
	{
	}

	protected override PropertyDescriptorCollection GetProperties(Attribute[] attributes)
	{
		PropertyDescriptorCollection propertyDescriptorCollection = base.GetProperties(attributes);
		if (_disableProviderSelection)
		{
			PropertyDescriptor propertyDescriptor = propertyDescriptorCollection.Find("Provider", ignoreCase: true);
			if (propertyDescriptor != null)
			{
				int num = propertyDescriptorCollection.IndexOf(propertyDescriptor);
				PropertyDescriptor[] array = new PropertyDescriptor[propertyDescriptorCollection.Count];
				propertyDescriptorCollection.CopyTo(array, 0);
				array[num] = new DynamicPropertyDescriptor(propertyDescriptor, ReadOnlyAttribute.Yes);
				(array[num] as DynamicPropertyDescriptor).CanResetValueHandler = CanResetProvider;
				propertyDescriptorCollection = new PropertyDescriptorCollection(array, readOnly: true);
			}
		}
		return propertyDescriptorCollection;
	}

	private bool CanResetProvider(object component)
	{
		return false;
	}
}
