using System.Collections.Generic;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class BadTypeDefinition : BadType, IEdmTypeDefinition, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	private readonly string namespaceName;

	private readonly string name;

	public override EdmTypeKind TypeKind => EdmTypeKind.Enum;

	public IEdmPrimitiveType UnderlyingType => EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Int32);

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.TypeDefinition;

	public string Namespace => namespaceName;

	public string Name => name;

	public BadTypeDefinition(string qualifiedName, IEnumerable<EdmError> errors)
		: base(errors)
	{
		qualifiedName = qualifiedName ?? string.Empty;
		EdmUtil.TryGetNamespaceNameFromQualifiedName(qualifiedName, out namespaceName, out name);
	}
}
