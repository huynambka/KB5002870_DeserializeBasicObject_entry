using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public abstract class EdmOperationImport : EdmNamedElement, IEdmOperationImport, IEdmEntityContainerElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	public IEdmOperation Operation { get; private set; }

	public IEdmExpression EntitySet { get; private set; }

	public abstract EdmContainerElementKind ContainerElementKind { get; }

	public IEdmEntityContainer Container { get; private set; }

	protected EdmOperationImport(IEdmEntityContainer container, IEdmOperation operation, string name, IEdmExpression entitySet)
		: base(name)
	{
		EdmUtil.CheckArgumentNull(container, "container");
		EdmUtil.CheckArgumentNull(operation, OperationArgumentNullParameterName());
		Container = container;
		Operation = operation;
		EntitySet = entitySet;
	}

	protected abstract string OperationArgumentNullParameterName();
}
