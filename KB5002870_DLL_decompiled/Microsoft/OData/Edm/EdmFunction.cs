using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmFunction : EdmOperation, IEdmFunction, IEdmOperation, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	public override EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.Function;

	public bool IsComposable { get; private set; }

	public EdmFunction(string namespaceName, string name, IEdmTypeReference returnType, bool isBound, IEdmPathExpression entitySetPathExpression, bool isComposable)
		: base(namespaceName, name, returnType, isBound, entitySetPathExpression)
	{
		EdmUtil.CheckArgumentNull(returnType, "returnType");
		IsComposable = isComposable;
	}

	public EdmFunction(string namespaceName, string name, IEdmTypeReference returnType)
		: this(namespaceName, name, returnType, isBound: false, null, isComposable: false)
	{
	}
}
