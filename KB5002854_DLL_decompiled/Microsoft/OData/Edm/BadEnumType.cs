using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class BadEnumType : BadType, IEdmEnumType, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	private readonly string namespaceName;

	private readonly string name;

	public IEnumerable<IEdmEnumMember> Members => Enumerable.Empty<IEdmEnumMember>();

	public override EdmTypeKind TypeKind => EdmTypeKind.Enum;

	public IEdmPrimitiveType UnderlyingType => EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Int32);

	public bool IsFlags => false;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.TypeDefinition;

	public string Namespace => namespaceName;

	public string Name => name;

	public BadEnumType(string qualifiedName, IEnumerable<EdmError> errors)
		: base(errors)
	{
		qualifiedName = qualifiedName ?? string.Empty;
		EdmUtil.TryGetNamespaceNameFromQualifiedName(qualifiedName, out namespaceName, out name);
	}
}
