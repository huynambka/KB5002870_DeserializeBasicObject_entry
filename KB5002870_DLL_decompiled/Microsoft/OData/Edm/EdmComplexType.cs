using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmComplexType : EdmStructuredType, IEdmComplexType, IEdmStructuredType, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	private readonly string namespaceName;

	private readonly string name;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.TypeDefinition;

	public string Namespace => namespaceName;

	public string Name => name;

	public override EdmTypeKind TypeKind => EdmTypeKind.Complex;

	public EdmComplexType(string namespaceName, string name)
		: this(namespaceName, name, null, isAbstract: false)
	{
	}

	public EdmComplexType(string namespaceName, string name, IEdmComplexType baseType)
		: this(namespaceName, name, baseType, isAbstract: false, isOpen: false)
	{
	}

	public EdmComplexType(string namespaceName, string name, IEdmComplexType baseType, bool isAbstract)
		: this(namespaceName, name, baseType, isAbstract, isOpen: false)
	{
	}

	public EdmComplexType(string namespaceName, string name, IEdmComplexType baseType, bool isAbstract, bool isOpen)
		: base(isAbstract, isOpen, baseType)
	{
		EdmUtil.CheckArgumentNull(namespaceName, "namespaceName");
		EdmUtil.CheckArgumentNull(name, "name");
		this.namespaceName = namespaceName;
		this.name = name;
	}
}
