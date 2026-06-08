using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedType : BadType, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement, IUnresolvedElement
{
	private readonly string namespaceName;

	private readonly string name;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.TypeDefinition;

	public string Namespace => namespaceName;

	public string Name => name;

	public UnresolvedType(string qualifiedName, EdmLocation location)
		: base(new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadUnresolvedType, Strings.Bad_UnresolvedType(qualifiedName))
		})
	{
		qualifiedName = qualifiedName ?? string.Empty;
		EdmUtil.TryGetNamespaceNameFromQualifiedName(qualifiedName, out namespaceName, out name);
	}
}
