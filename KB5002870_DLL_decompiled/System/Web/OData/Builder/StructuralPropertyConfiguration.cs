using System.Reflection;
using System.Web.OData.Formatter;

namespace System.Web.OData.Builder;

public abstract class StructuralPropertyConfiguration : PropertyConfiguration
{
	public bool OptionalProperty { get; set; }

	public bool ConcurrencyToken { get; set; }

	protected StructuralPropertyConfiguration(PropertyInfo property, StructuralTypeConfiguration declaringType)
		: base(property, declaringType)
	{
		OptionalProperty = EdmLibHelpers.IsNullable(property.PropertyType);
	}
}
