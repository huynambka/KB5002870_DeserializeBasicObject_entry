using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm;

internal class BadBinaryTypeReference : EdmBinaryTypeReference, IEdmCheckable
{
	private readonly IEnumerable<EdmError> errors;

	public IEnumerable<EdmError> Errors => errors;

	public BadBinaryTypeReference(string qualifiedName, bool isNullable, IEnumerable<EdmError> errors)
		: base(new BadPrimitiveType(qualifiedName, EdmPrimitiveTypeKind.Binary, errors), isNullable, isUnbounded: false, null)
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
