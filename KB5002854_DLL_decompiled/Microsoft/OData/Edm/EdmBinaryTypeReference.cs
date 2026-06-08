using System;

namespace Microsoft.OData.Edm;

public class EdmBinaryTypeReference : EdmPrimitiveTypeReference, IEdmBinaryTypeReference, IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
{
	private readonly bool isUnbounded;

	private readonly int? maxLength;

	public bool IsUnbounded => isUnbounded;

	public int? MaxLength => maxLength;

	public EdmBinaryTypeReference(IEdmPrimitiveType definition, bool isNullable)
		: this(definition, isNullable, isUnbounded: false, null)
	{
	}

	public EdmBinaryTypeReference(IEdmPrimitiveType definition, bool isNullable, bool isUnbounded, int? maxLength)
		: base(definition, isNullable)
	{
		if (isUnbounded && maxLength.HasValue)
		{
			throw new InvalidOperationException(Strings.EdmModel_Validator_Semantic_IsUnboundedCannotBeTrueWhileMaxLengthIsNotNull);
		}
		this.isUnbounded = isUnbounded;
		this.maxLength = maxLength;
	}
}
