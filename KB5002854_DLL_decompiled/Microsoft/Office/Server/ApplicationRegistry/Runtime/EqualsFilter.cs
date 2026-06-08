using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class EqualsFilter : UserInputFilter
{
	public object Value
	{
		get
		{
			TypeDescriptor typeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
			return base[typeDescriptor.Id];
		}
		set
		{
			if (value == null)
			{
				return;
			}
			Type type = GetFilterValueType();
			foreach (TypeDescriptor typeDescriptor in base.FilterDescriptor.GetTypeDescriptors())
			{
				if (type.Equals(value.GetType()) || (type.IsGenericType && type.GetGenericTypeDefinition().FullName.Equals("System.Nullable`1") && type.GetGenericArguments()[0].Equals(value.GetType())))
				{
					base[typeDescriptor.Id] = value;
					continue;
				}
				throw new InvalidCastException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8878), new object[2]
				{
					type.FullName,
					value.GetType().FullName
				}));
			}
		}
	}

	public EqualsFilter(FilterDescriptor fd, MethodInstance mi)
		: base(fd, mi)
	{
	}
}
