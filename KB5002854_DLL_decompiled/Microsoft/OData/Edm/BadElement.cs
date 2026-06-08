using System.Collections.Generic;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class BadElement : IEdmCheckable, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly IEnumerable<EdmError> errors;

	public IEnumerable<EdmError> Errors => errors;

	public BadElement(IEnumerable<EdmError> errors)
	{
		this.errors = errors;
	}
}
