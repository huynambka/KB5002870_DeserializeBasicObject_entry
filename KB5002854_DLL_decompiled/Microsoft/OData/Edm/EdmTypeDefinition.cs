using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmTypeDefinition : EdmType, IEdmTypeDefinition, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	private readonly IEdmPrimitiveType underlyingType;

	private readonly string namespaceName;

	private readonly string name;

	public override EdmTypeKind TypeKind => EdmTypeKind.TypeDefinition;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.TypeDefinition;

	public string Namespace => namespaceName;

	public string Name => name;

	public IEdmPrimitiveType UnderlyingType => underlyingType;

	public EdmTypeDefinition(string namespaceName, string name, EdmPrimitiveTypeKind underlyingType)
		: this(namespaceName, name, EdmCoreModel.Instance.GetPrimitiveType(underlyingType))
	{
	}

	public EdmTypeDefinition(string namespaceName, string name, IEdmPrimitiveType underlyingType)
	{
		EdmUtil.CheckArgumentNull(underlyingType, "underlyingType");
		EdmUtil.CheckArgumentNull(namespaceName, "namespaceName");
		EdmUtil.CheckArgumentNull(name, "name");
		this.underlyingType = underlyingType;
		this.name = name;
		this.namespaceName = namespaceName;
	}
}
