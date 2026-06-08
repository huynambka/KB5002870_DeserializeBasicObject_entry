namespace Microsoft.OData.Edm.Vocabularies;

public class EdmTerm : EdmNamedElement, IEdmTerm, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly string namespaceName;

	private readonly IEdmTypeReference type;

	private readonly string appliesTo;

	private readonly string defaultValue;

	public string Namespace => namespaceName;

	public IEdmTypeReference Type => type;

	public string AppliesTo => appliesTo;

	public string DefaultValue => defaultValue;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.Term;

	public EdmTerm(string namespaceName, string name, EdmPrimitiveTypeKind type)
		: this(namespaceName, name, type, null)
	{
	}

	public EdmTerm(string namespaceName, string name, EdmPrimitiveTypeKind type, string appliesTo)
		: this(namespaceName, name, EdmCoreModel.Instance.GetPrimitive(type, isNullable: true), appliesTo)
	{
	}

	public EdmTerm(string namespaceName, string name, IEdmTypeReference type)
		: this(namespaceName, name, type, null)
	{
	}

	public EdmTerm(string namespaceName, string name, IEdmTypeReference type, string appliesTo)
		: this(namespaceName, name, type, appliesTo, null)
	{
	}

	public EdmTerm(string namespaceName, string name, IEdmTypeReference type, string appliesTo, string defaultValue)
		: base(name)
	{
		EdmUtil.CheckArgumentNull(namespaceName, "namespaceName");
		EdmUtil.CheckArgumentNull(type, "type");
		this.namespaceName = namespaceName;
		this.type = type;
		this.appliesTo = appliesTo;
		this.defaultValue = defaultValue;
	}
}
