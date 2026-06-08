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
public class ComparisonFilter : UserInputFilter
{
	public enum Comparator
	{
		Equals,
		NotEquals,
		GreaterThan,
		LessThan,
		GreaterThanEquals,
		LessThanEquals
	}

	public const string ComparatorPropertyName = "Comparator";

	private Comparator comparator;

	public virtual Comparator Operator => comparator;

	public virtual object Value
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

	public ComparisonFilter(FilterDescriptor fd, MethodInstance mi)
		: base(fd, mi)
	{
		if (fd == null)
		{
			throw new ArgumentNullException("fd");
		}
		NamedPropertyDictionary properties = fd.GetProperties();
		if (!properties.ContainsKey("Comparator") || properties["Comparator"] == null)
		{
			return;
		}
		if (properties["Comparator"] is string text)
		{
			if (text.Equals("=") || text.Equals("==") || text.StartsWith("equal", StringComparison.OrdinalIgnoreCase))
			{
				comparator = Comparator.Equals;
				return;
			}
			if (text.Equals("!=") || text.Equals("<>") || text.StartsWith("notequal", StringComparison.OrdinalIgnoreCase))
			{
				comparator = Comparator.NotEquals;
				return;
			}
			if (text.Equals(">=") || text.StartsWith("greaterthanequal", StringComparison.OrdinalIgnoreCase))
			{
				comparator = Comparator.GreaterThanEquals;
				return;
			}
			if (text.Equals(">") || text.StartsWith("greaterthan", StringComparison.OrdinalIgnoreCase))
			{
				comparator = Comparator.GreaterThan;
				return;
			}
			if (text.Equals("<=") || text.StartsWith("lessthanequal", StringComparison.OrdinalIgnoreCase) || text.StartsWith("lesserthanequal", StringComparison.OrdinalIgnoreCase))
			{
				comparator = Comparator.LessThanEquals;
				return;
			}
			if (text.Equals("<") || text.StartsWith("lessthan", StringComparison.OrdinalIgnoreCase) || text.StartsWith("lesserthan", StringComparison.OrdinalIgnoreCase))
			{
				comparator = Comparator.LessThan;
				return;
			}
			throw new InvalidMetadataPropertyException("Comparator", fd.Name, fd.GetType());
		}
		throw new InvalidMetadataPropertyException("Comparator", fd.Name, fd.GetType());
	}
}
