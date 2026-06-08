using System.Collections.Generic;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class AmbiguousOperationBinding : AmbiguousBinding<IEdmOperation>, IEdmOperation, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private IEdmOperation first;

	public IEdmTypeReference ReturnType => null;

	public string Namespace => first.Namespace;

	public IEnumerable<IEdmOperationParameter> Parameters => first.Parameters;

	public bool IsBound => first.IsBound;

	public IEdmPathExpression EntitySetPath => first.EntitySetPath;

	public EdmSchemaElementKind SchemaElementKind => first.SchemaElementKind;

	public AmbiguousOperationBinding(IEdmOperation first, IEdmOperation second)
		: base(first, second)
	{
		this.first = first;
	}

	public IEdmOperationParameter FindParameter(string name)
	{
		return first.FindParameter(name);
	}
}
