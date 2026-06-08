using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class RangeFilter : UserInputFilter
{
	private static string minPropertyName = "Min";

	private static string maxPropertyName = "Max";

	public object Min
	{
		get
		{
			TypeDescriptor minTypeDescriptor = GetMinTypeDescriptor();
			return base[minTypeDescriptor.Id];
		}
		set
		{
			TypeDescriptor minTypeDescriptor = GetMinTypeDescriptor();
			base[minTypeDescriptor.Id] = value;
		}
	}

	public object Max
	{
		get
		{
			TypeDescriptor maxTypeDescriptor = GetMaxTypeDescriptor();
			return base[maxTypeDescriptor.Id];
		}
		set
		{
			TypeDescriptor maxTypeDescriptor = GetMaxTypeDescriptor();
			base[maxTypeDescriptor.Id] = value;
		}
	}

	public RangeFilter(FilterDescriptor fd, MethodInstance mi)
		: base(fd, mi)
	{
		if (base.FilterValueCount != 2)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8889), new object[2]
			{
				base.FilterDescriptor.Id,
				base.FilterValueCount
			}), base.FilterDescriptor, "TypeDescriptors");
		}
	}

	protected virtual TypeDescriptor GetMinTypeDescriptor()
	{
		TypeDescriptorCollection typeDescriptors = base.FilterDescriptor.GetTypeDescriptors();
		if (typeDescriptors.Count != 2)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8890), new object[1] { base.FilterDescriptor.Id }));
		}
		TypeDescriptor typeDescriptor = null;
		if (typeDescriptors[0].GetProperties().ContainsKey(minPropertyName) && !typeDescriptors[0].GetProperties().ContainsKey(maxPropertyName))
		{
			return typeDescriptors[0];
		}
		if (typeDescriptors[1].GetProperties().ContainsKey(minPropertyName) && !typeDescriptors[1].GetProperties().ContainsKey(maxPropertyName))
		{
			return typeDescriptors[1];
		}
		throw new MissingMetadataPropertyException(StringResourceManager.GetString((LocStringId)8891));
	}

	protected virtual TypeDescriptor GetMaxTypeDescriptor()
	{
		TypeDescriptorCollection typeDescriptors = base.FilterDescriptor.GetTypeDescriptors();
		if (typeDescriptors.Count != 2)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8890), new object[1] { base.FilterDescriptor.Id }));
		}
		TypeDescriptor typeDescriptor = null;
		if (typeDescriptors[0].GetProperties().ContainsKey(maxPropertyName) && !typeDescriptors[0].GetProperties().ContainsKey(minPropertyName))
		{
			return typeDescriptors[0];
		}
		if (typeDescriptors[1].GetProperties().ContainsKey(maxPropertyName) && !typeDescriptors[1].GetProperties().ContainsKey(minPropertyName))
		{
			return typeDescriptors[1];
		}
		throw new MissingMetadataPropertyException(StringResourceManager.GetString((LocStringId)8891));
	}
}
