using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;

namespace System.Web.OData.Builder;

public class LowerCamelCaser
{
	private readonly NameResolverOptions _options;

	public LowerCamelCaser()
		: this(NameResolverOptions.ProcessReflectedPropertyNames | NameResolverOptions.ProcessDataMemberAttributePropertyNames | NameResolverOptions.ProcessExplicitPropertyNames)
	{
	}

	public LowerCamelCaser(NameResolverOptions options)
	{
		_options = options;
	}

	public void ApplyLowerCamelCase(ODataConventionModelBuilder builder)
	{
		foreach (StructuralTypeConfiguration structuralType in builder.StructuralTypes)
		{
			foreach (PropertyConfiguration property in structuralType.Properties)
			{
				if (ShouldApplyLowerCamelCase(property))
				{
					property.Name = ToLowerCamelCase(property.Name);
				}
			}
		}
	}

	public virtual string ToLowerCamelCase(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name;
		}
		if (!char.IsUpper(name[0]))
		{
			return name;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < name.Length; i++)
		{
			if (i != 0 && i + 1 < name.Length && !char.IsUpper(name[i + 1]))
			{
				stringBuilder.Append(name.Substring(i));
				break;
			}
			stringBuilder.Append(char.ToLower(name[i], CultureInfo.InvariantCulture));
		}
		return stringBuilder.ToString();
	}

	private bool ShouldApplyLowerCamelCase(PropertyConfiguration property)
	{
		if (property.AddedExplicitly)
		{
			return _options.HasFlag(NameResolverOptions.ProcessExplicitPropertyNames);
		}
		DataMemberAttribute customAttribute = property.PropertyInfo.GetCustomAttribute<DataMemberAttribute>(inherit: false);
		if (customAttribute != null && !string.IsNullOrWhiteSpace(customAttribute.Name))
		{
			return _options.HasFlag(NameResolverOptions.ProcessDataMemberAttributePropertyNames);
		}
		return _options.HasFlag(NameResolverOptions.ProcessReflectedPropertyNames);
	}
}
