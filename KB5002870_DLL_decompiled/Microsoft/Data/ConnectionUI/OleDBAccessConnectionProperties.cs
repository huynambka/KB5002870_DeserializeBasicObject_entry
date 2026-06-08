using System;
using System.ComponentModel;

namespace Microsoft.Data.ConnectionUI;

public class OleDBAccessConnectionProperties : OleDBSpecializedConnectionProperties
{
	public override bool IsComplete
	{
		get
		{
			if (!base.IsComplete)
			{
				return false;
			}
			if (!(base.ConnectionStringBuilder["Data Source"] is string) || (base.ConnectionStringBuilder["Data Source"] as string).Length == 0)
			{
				return false;
			}
			return true;
		}
	}

	public OleDBAccessConnectionProperties()
		: base("Microsoft.Jet.OLEDB.4.0")
	{
	}

	public override string ToDisplayString()
	{
		string text = null;
		if (base.ConnectionStringBuilder.ContainsKey("Jet OLEDB:Database Password") && base.ConnectionStringBuilder.ShouldSerialize("Jet OLEDB:Database Password"))
		{
			text = base.ConnectionStringBuilder["Jet OLEDB:Database Password"] as string;
			base.ConnectionStringBuilder.Remove("Jet OLEDB:Database Password");
		}
		string result = base.ToDisplayString();
		if (text != null)
		{
			base.ConnectionStringBuilder["Jet OLEDB:Database Password"] = text;
		}
		return result;
	}

	protected override PropertyDescriptorCollection GetProperties(Attribute[] attributes)
	{
		PropertyDescriptorCollection propertyDescriptorCollection = base.GetProperties(attributes);
		PropertyDescriptor propertyDescriptor = propertyDescriptorCollection.Find("Jet OLEDB:Database Password", ignoreCase: true);
		if (propertyDescriptor != null)
		{
			int num = propertyDescriptorCollection.IndexOf(propertyDescriptor);
			PropertyDescriptor[] array = new PropertyDescriptor[propertyDescriptorCollection.Count];
			propertyDescriptorCollection.CopyTo(array, 0);
			array[num] = new DynamicPropertyDescriptor(propertyDescriptor, PasswordPropertyTextAttribute.Yes);
			propertyDescriptorCollection = new PropertyDescriptorCollection(array, readOnly: true);
		}
		return propertyDescriptorCollection;
	}
}
