using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm;

internal class BadTypeReference : EdmTypeReference, IEdmCheckable
{
	private readonly IEnumerable<EdmError> errors;

	public IEnumerable<EdmError> Errors => errors;

	public BadTypeReference(BadType definition, bool isNullable)
		: base(definition, isNullable)
	{
		errors = definition.Errors;
	}

	public override string ToString()
	{
		EdmError edmError = Errors.FirstOrDefault();
		string text = ((edmError != null) ? (edmError.ErrorCode.ToString() + ":") : "");
		return text + this.ToTraceString();
	}
}
