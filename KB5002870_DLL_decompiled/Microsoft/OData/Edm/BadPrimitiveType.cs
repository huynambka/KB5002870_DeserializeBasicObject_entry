using System.Collections.Generic;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class BadPrimitiveType : BadType, IEdmPrimitiveType, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	private readonly EdmPrimitiveTypeKind primitiveKind;

	private readonly string name;

	private readonly string namespaceName;

	public EdmPrimitiveTypeKind PrimitiveKind => primitiveKind;

	public string Namespace => namespaceName;

	public string Name => name;

	public override EdmTypeKind TypeKind => EdmTypeKind.Primitive;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.TypeDefinition;

	public BadPrimitiveType(string qualifiedName, EdmPrimitiveTypeKind primitiveKind, IEnumerable<EdmError> errors)
		: base(errors)
	{
		this.primitiveKind = primitiveKind;
		qualifiedName = qualifiedName ?? string.Empty;
		EdmUtil.TryGetNamespaceNameFromQualifiedName(qualifiedName, out namespaceName, out name);
	}
}
