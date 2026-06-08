using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsActionImport : CsdlSemanticsOperationImport, IEdmActionImport, IEdmOperationImport, IEdmEntityContainerElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	public IEdmAction Action => (IEdmAction)base.Operation;

	public override EdmContainerElementKind ContainerElementKind => EdmContainerElementKind.ActionImport;

	public CsdlSemanticsActionImport(CsdlSemanticsEntityContainer container, CsdlActionImport actionImport, IEdmAction backingAction)
		: base(container, actionImport, backingAction)
	{
	}
}
