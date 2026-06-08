using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsFunctionImport : CsdlSemanticsOperationImport, IEdmFunctionImport, IEdmOperationImport, IEdmEntityContainerElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly CsdlFunctionImport functionImport;

	private readonly CsdlSemanticsSchema csdlSchema;

	public IEdmFunction Function => (IEdmFunction)base.Operation;

	public bool IncludeInServiceDocument => functionImport.IncludeInServiceDocument;

	public override EdmContainerElementKind ContainerElementKind => EdmContainerElementKind.FunctionImport;

	public CsdlSemanticsFunctionImport(CsdlSemanticsEntityContainer container, CsdlFunctionImport functionImport, IEdmFunction backingfunction)
		: base(container, functionImport, backingfunction)
	{
		csdlSchema = container.Context;
		this.functionImport = functionImport;
	}
}
