using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class EqualsFilter : UserInputFilter
{
	public override int ValueCount => 1;

	public override object this[int index]
	{
		get
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return Value;
		}
		set
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			Value = value;
		}
	}

	public object Value
	{
		get
		{
			ITypeDescriptor typeDescriptor = ((IReadOnlyCollection<ITypeDescriptor>)(object)base.FilterDescriptor.GetTypeDescriptors())[0];
			return base[typeDescriptor];
		}
		set
		{
			if (value == null)
			{
				return;
			}
			Type filterValueTypeDescriptorsType = GetFilterValueTypeDescriptorsType();
			foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)base.FilterDescriptor.GetTypeDescriptors())
			{
				if (filterValueTypeDescriptorsType.Equals(value.GetType()) || (filterValueTypeDescriptorsType.IsGenericType && filterValueTypeDescriptorsType.GetGenericTypeDefinition().FullName.Equals("System.Nullable`1") && filterValueTypeDescriptorsType.GetGenericArguments()[0].Equals(value.GetType())))
				{
					base[item] = value;
					continue;
				}
				throw new InvalidCastException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EqualsFilter_cs0"), new object[2]
				{
					filterValueTypeDescriptorsType.FullName,
					value.GetType().FullName
				}));
			}
		}
	}

	public EqualsFilter(IFilterDescriptor fd, IMethodInstance mi)
		: base(fd, mi)
	{
	}
}
