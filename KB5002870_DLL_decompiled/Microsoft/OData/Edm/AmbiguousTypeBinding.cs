using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class AmbiguousTypeBinding : AmbiguousBinding<IEdmSchemaType>, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	private readonly string namespaceName;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.TypeDefinition;

	public string Namespace => namespaceName;

	public EdmTypeKind TypeKind => EdmTypeKind.None;

	public AmbiguousTypeBinding(IEdmSchemaType first, IEdmSchemaType second)
		: base(first, second)
	{
		namespaceName = first.Namespace ?? string.Empty;
	}
}
