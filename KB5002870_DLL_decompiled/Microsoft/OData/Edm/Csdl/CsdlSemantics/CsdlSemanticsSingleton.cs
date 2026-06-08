using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsSingleton : CsdlSemanticsNavigationSource, IEdmSingleton, IEdmEntityContainerElement, IEdmVocabularyAnnotatable, IEdmNavigationSource, IEdmNamedElement, IEdmElement
{
	public override IEdmType Type => typeCache.GetValue(this, CsdlSemanticsNavigationSource.ComputeElementTypeFunc, null);

	public override EdmContainerElementKind ContainerElementKind => EdmContainerElementKind.Singleton;

	public CsdlSemanticsSingleton(CsdlSemanticsEntityContainer container, CsdlSingleton singleton)
		: base(container, singleton)
	{
	}

	protected override IEdmEntityType ComputeElementType()
	{
		string type = ((CsdlSingleton)navigationSource).Type;
		return (container.Context.FindType(type) as IEdmEntityType) ?? new UnresolvedEntityType(type, base.Location);
	}
}
