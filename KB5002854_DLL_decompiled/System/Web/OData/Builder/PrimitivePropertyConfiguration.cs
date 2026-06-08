using System.Reflection;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public class PrimitivePropertyConfiguration : StructuralPropertyConfiguration
{
	public override PropertyKind Kind => PropertyKind.Primitive;

	public override Type RelatedClrType => base.PropertyInfo.PropertyType;

	public EdmPrimitiveTypeKind? TargetEdmTypeKind { get; internal set; }

	public PrimitivePropertyConfiguration(PropertyInfo property, StructuralTypeConfiguration declaringType)
		: base(property, declaringType)
	{
	}

	public PrimitivePropertyConfiguration IsOptional()
	{
		base.OptionalProperty = true;
		return this;
	}

	public PrimitivePropertyConfiguration IsRequired()
	{
		base.OptionalProperty = false;
		return this;
	}

	public PrimitivePropertyConfiguration IsConcurrencyToken()
	{
		base.ConcurrencyToken = true;
		return this;
	}
}
