using System;

namespace Microsoft.OData.Edm;

public class EdmStringTypeReference : EdmPrimitiveTypeReference, IEdmStringTypeReference, IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
{
	private readonly bool isUnbounded;

	private readonly int? maxLength;

	private readonly bool? isUnicode;

	public bool IsUnbounded => isUnbounded;

	public int? MaxLength => maxLength;

	public bool? IsUnicode => isUnicode;

	public EdmStringTypeReference(IEdmPrimitiveType definition, bool isNullable)
		: this(definition, isNullable, isUnbounded: false, null, true)
	{
	}

	public EdmStringTypeReference(IEdmPrimitiveType definition, bool isNullable, bool isUnbounded, int? maxLength, bool? isUnicode)
		: base(definition, isNullable)
	{
		if (isUnbounded && maxLength.HasValue)
		{
			throw new InvalidOperationException(Strings.EdmModel_Validator_Semantic_IsUnboundedCannotBeTrueWhileMaxLengthIsNotNull);
		}
		this.isUnbounded = isUnbounded;
		this.maxLength = maxLength;
		this.isUnicode = isUnicode;
	}
}
