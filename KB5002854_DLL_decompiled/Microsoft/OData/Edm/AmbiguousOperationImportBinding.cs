using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class AmbiguousOperationImportBinding : AmbiguousBinding<IEdmOperationImport>, IEdmOperationImport, IEdmEntityContainerElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly IEdmOperationImport first;

	public IEdmOperation Operation => first.Operation;

	public IEdmTypeReference ReturnType => null;

	public IEdmEntityContainer Container => first.Container;

	public EdmContainerElementKind ContainerElementKind => first.ContainerElementKind;

	public IEdmExpression EntitySet => null;

	public AmbiguousOperationImportBinding(IEdmOperationImport first, IEdmOperationImport second)
		: base(first, second)
	{
		this.first = first;
	}
}
