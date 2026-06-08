using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmAction : EdmOperation, IEdmAction, IEdmOperation, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	public override EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.Action;

	public EdmAction(string namespaceName, string name, IEdmTypeReference returnType, bool isBound, IEdmPathExpression entitySetPathExpression)
		: base(namespaceName, name, returnType, isBound, entitySetPathExpression)
	{
	}

	public EdmAction(string namespaceName, string name, IEdmTypeReference returnType)
		: base(namespaceName, name, returnType)
	{
	}
}
