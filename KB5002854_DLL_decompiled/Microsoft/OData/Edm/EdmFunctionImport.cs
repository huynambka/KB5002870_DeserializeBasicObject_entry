using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmFunctionImport : EdmOperationImport, IEdmFunctionImport, IEdmOperationImport, IEdmEntityContainerElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private const string FunctionArgumentNullParameterName = "function";

	public IEdmFunction Function { get; private set; }

	public override EdmContainerElementKind ContainerElementKind => EdmContainerElementKind.FunctionImport;

	public bool IncludeInServiceDocument { get; private set; }

	public EdmFunctionImport(IEdmEntityContainer container, string name, IEdmFunction function)
		: this(container, name, function, null, includeInServiceDocument: false)
	{
	}

	public EdmFunctionImport(IEdmEntityContainer container, string name, IEdmFunction function, IEdmExpression entitySetExpression, bool includeInServiceDocument)
		: base(container, function, name, entitySetExpression)
	{
		EdmUtil.CheckArgumentNull(function, "function");
		Function = function;
		IncludeInServiceDocument = includeInServiceDocument;
	}

	protected override string OperationArgumentNullParameterName()
	{
		return "function";
	}
}
