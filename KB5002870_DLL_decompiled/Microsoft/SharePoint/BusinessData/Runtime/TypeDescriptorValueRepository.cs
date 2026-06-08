using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class TypeDescriptorValueRepository
{
	internal object Value { get; private set; }

	internal TypeDescriptorValueRepository(object value)
	{
		Value = value;
	}

	internal virtual object GetValueForTypeDescriptor(TypeDescriptorPropertyValuePair tdProp)
	{
		return Value;
	}

	internal virtual void CollectValueFromTypeDescriptor(TypeDescriptorPropertyValuePair tdProp, object tdValue)
	{
		Value = tdValue;
	}
}
