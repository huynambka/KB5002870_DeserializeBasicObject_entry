namespace Microsoft.OData.Edm;

public class EdmTemporalTypeReference : EdmPrimitiveTypeReference, IEdmTemporalTypeReference, IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
{
	private readonly int? precision;

	public int? Precision => precision;

	public EdmTemporalTypeReference(IEdmPrimitiveType definition, bool isNullable)
		: this(definition, isNullable, 0)
	{
	}

	public EdmTemporalTypeReference(IEdmPrimitiveType definition, bool isNullable, int? precision)
		: base(definition, isNullable)
	{
		this.precision = precision;
	}
}
