using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class BoolPropertyTypeDescriptorValueRepository : TypeDescriptorValueRepository
{
	internal BoolPropertyTypeDescriptorValueRepository(object value)
		: base(value)
	{
	}

	internal override object GetValueForTypeDescriptor(TypeDescriptorPropertyValuePair tdProp)
	{
		if (IsPropertyValueTrue(tdProp))
		{
			return base.GetValueForTypeDescriptor(tdProp);
		}
		return null;
	}

	internal override void CollectValueFromTypeDescriptor(TypeDescriptorPropertyValuePair tdProp, object tdValue)
	{
		if (IsPropertyValueTrue(tdProp))
		{
			base.CollectValueFromTypeDescriptor(tdProp, tdValue);
		}
	}

	private bool IsPropertyValueTrue(TypeDescriptorPropertyValuePair tdProp)
	{
		bool? flag = null;
		flag = tdProp.PropertyValue as bool?;
		if (flag.HasValue)
		{
			return flag.Value;
		}
		return false;
	}
}
