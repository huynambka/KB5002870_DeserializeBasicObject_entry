namespace Microsoft.OData.Edm;

public class EdmDecimalTypeReference : EdmPrimitiveTypeReference, IEdmDecimalTypeReference, IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
{
	private readonly int? precision;

	private readonly int? scale;

	public int? Precision => precision;

	public int? Scale => scale;

	public EdmDecimalTypeReference(IEdmPrimitiveType definition, bool isNullable)
		: this(definition, isNullable, null, 0)
	{
	}

	public EdmDecimalTypeReference(IEdmPrimitiveType definition, bool isNullable, int? precision, int? scale)
		: base(definition, isNullable)
	{
		this.precision = precision;
		this.scale = scale;
	}
}
