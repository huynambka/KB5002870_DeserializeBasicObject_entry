using System.Reflection;

namespace System.Web.OData.Builder;

public class EnumPropertyConfiguration : StructuralPropertyConfiguration
{
	public override PropertyKind Kind => PropertyKind.Enum;

	public override Type RelatedClrType => base.PropertyInfo.PropertyType;

	public EnumPropertyConfiguration(PropertyInfo property, StructuralTypeConfiguration declaringType)
		: base(property, declaringType)
	{
	}

	public EnumPropertyConfiguration IsOptional()
	{
		base.OptionalProperty = true;
		return this;
	}

	public EnumPropertyConfiguration IsRequired()
	{
		base.OptionalProperty = false;
		return this;
	}

	public EnumPropertyConfiguration IsConcurrencyToken()
	{
		base.ConcurrencyToken = true;
		return this;
	}
}
