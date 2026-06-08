using System;
using System.Collections.Generic;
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
public abstract class FilterBase
{
	private uint filterDescriptorId;

	private string name;

	[NonSerialized]
	private IDictionary<uint, object> filterValuesByTypeDescriptor;

	public bool ContainsLocalizedDisplayName => FilterDescriptor.GetById(filterDescriptorId).ContainsLocalizedDisplayName();

	public string Name => name;

	public string LocalizedDisplayName => FilterDescriptor.GetById(filterDescriptorId).GetLocalizedDisplayName();

	internal FilterDescriptor FilterDescriptor => FilterDescriptor.GetById(filterDescriptorId);

	internal object this[uint typeDescriptorId]
	{
		get
		{
			if (filterValuesByTypeDescriptor.ContainsKey(typeDescriptorId))
			{
				return filterValuesByTypeDescriptor[typeDescriptorId];
			}
			throw new ArgumentOutOfRangeException("typeDescriptorId", "typeDescriptorId", "The TypeDescriptor Id does not belong to this Filter");
		}
		set
		{
			TypeDescriptor byId = TypeDescriptor.GetById(typeDescriptorId);
			Type dotNetType = byId.GetParameter().TypeReflector.GetDotNetType(byId);
			if ((value != null && dotNetType.IsAssignableFrom(value.GetType())) || (value == null && !typeof(ValueType).IsAssignableFrom(dotNetType)) || (value == null && dotNetType.IsGenericType && dotNetType.GetGenericTypeDefinition().FullName.Equals("System.Nullable`1")))
			{
				filterValuesByTypeDescriptor[typeDescriptorId] = value;
				return;
			}
			throw new ArgumentOutOfRangeException("value", string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8675), new object[3]
			{
				value,
				(value != null) ? value.GetType().FullName : "<unknown>",
				dotNetType.FullName
			}));
		}
	}

	internal int FilterValueCount
	{
		get
		{
			if (filterValuesByTypeDescriptor.Count != 0)
			{
				return filterValuesByTypeDescriptor.Count;
			}
			return FilterDescriptor.GetTypeDescriptors().Count;
		}
	}

	protected FilterBase(FilterDescriptor fd)
	{
		filterDescriptorId = fd.Id;
		name = fd.Name;
		filterValuesByTypeDescriptor = new Dictionary<uint, object>();
	}
}
