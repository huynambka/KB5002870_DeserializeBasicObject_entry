using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsEntitySet : CsdlSemanticsNavigationSource, IEdmEntitySet, IEdmEntitySetBase, IEdmNavigationSource, IEdmEntityContainerElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	public override IEdmType Type => new EdmCollectionType(new EdmEntityTypeReference(typeCache.GetValue(this, CsdlSemanticsNavigationSource.ComputeElementTypeFunc, null), isNullable: false));

	public override EdmContainerElementKind ContainerElementKind => EdmContainerElementKind.EntitySet;

	public CsdlSemanticsEntitySet(CsdlSemanticsEntityContainer container, CsdlEntitySet entitySet)
		: base(container, entitySet)
	{
	}

	protected override IEdmEntityType ComputeElementType()
	{
		string elementType = ((CsdlEntitySet)navigationSource).ElementType;
		return (container.Context.FindType(elementType) as IEdmEntityType) ?? new UnresolvedEntityType(elementType, base.Location);
	}
}
