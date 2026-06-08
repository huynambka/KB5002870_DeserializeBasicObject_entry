using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm;

internal class BadDecimalTypeReference : EdmDecimalTypeReference, IEdmCheckable
{
	private readonly IEnumerable<EdmError> errors;

	public IEnumerable<EdmError> Errors => errors;

	public BadDecimalTypeReference(string qualifiedName, bool isNullable, IEnumerable<EdmError> errors)
		: base(new BadPrimitiveType(qualifiedName, EdmPrimitiveTypeKind.Decimal, errors), isNullable, null, null)
	{
		this.errors = errors;
	}

	public override string ToString()
	{
		EdmError edmError = Errors.FirstOrDefault();
		string text = ((edmError != null) ? (edmError.ErrorCode.ToString() + ":") : "");
		return text + this.ToTraceString();
	}
}
