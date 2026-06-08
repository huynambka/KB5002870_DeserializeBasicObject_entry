using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmActionImport : EdmOperationImport, IEdmActionImport, IEdmOperationImport, IEdmEntityContainerElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private const string ActionArgumentNullParameterName = "action";

	public IEdmAction Action { get; private set; }

	public override EdmContainerElementKind ContainerElementKind => EdmContainerElementKind.ActionImport;

	public EdmActionImport(IEdmEntityContainer container, string name, IEdmAction action)
		: this(container, name, action, null)
	{
	}

	public EdmActionImport(IEdmEntityContainer container, string name, IEdmAction action, IEdmExpression entitySetExpression)
		: base(container, action, name, entitySetExpression)
	{
		EdmUtil.CheckArgumentNull(action, "action");
		Action = action;
	}

	protected override string OperationArgumentNullParameterName()
	{
		return "action";
	}
}
