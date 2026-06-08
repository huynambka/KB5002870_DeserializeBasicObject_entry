using System.Reflection;
using System.Web.Http;
using System.Web.OData.Properties;

namespace System.Web.OData.Builder;

public class CollectionPropertyConfiguration : StructuralPropertyConfiguration
{
	private Type _elementType;

	public override PropertyKind Kind => PropertyKind.Collection;

	public override Type RelatedClrType => ElementType;

	public Type ElementType => _elementType;

	public CollectionPropertyConfiguration(PropertyInfo property, StructuralTypeConfiguration declaringType)
		: base(property, declaringType)
	{
		if (!property.PropertyType.IsCollection(out _elementType))
		{
			throw Error.Argument("property", SRResources.CollectionPropertiesMustReturnIEnumerable, property.Name, property.DeclaringType.FullName);
		}
	}

	public CollectionPropertyConfiguration IsOptional()
	{
		base.OptionalProperty = true;
		return this;
	}

	public CollectionPropertyConfiguration IsRequired()
	{
		base.OptionalProperty = false;
		return this;
	}
}
