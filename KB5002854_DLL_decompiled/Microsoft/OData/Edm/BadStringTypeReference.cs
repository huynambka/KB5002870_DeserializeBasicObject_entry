using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm;

internal class BadStringTypeReference : EdmStringTypeReference, IEdmCheckable
{
	private readonly IEnumerable<EdmError> errors;

	public IEnumerable<EdmError> Errors => errors;

	public BadStringTypeReference(string qualifiedName, bool isNullable, IEnumerable<EdmError> errors)
		: base(new BadPrimitiveType(qualifiedName, EdmPrimitiveTypeKind.String, errors), isNullable, isUnbounded: false, null, false)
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
