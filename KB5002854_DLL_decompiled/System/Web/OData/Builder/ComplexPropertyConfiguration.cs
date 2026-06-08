using System.Reflection;

namespace System.Web.OData.Builder;

public class ComplexPropertyConfiguration : StructuralPropertyConfiguration
{
	public override PropertyKind Kind => PropertyKind.Complex;

	public override Type RelatedClrType => base.PropertyInfo.PropertyType;

	public ComplexPropertyConfiguration(PropertyInfo property, StructuralTypeConfiguration declaringType)
		: base(property, declaringType)
	{
	}

	public ComplexPropertyConfiguration IsOptional()
	{
		base.OptionalProperty = true;
		return this;
	}

	public ComplexPropertyConfiguration IsRequired()
	{
		base.OptionalProperty = false;
		return this;
	}
}
