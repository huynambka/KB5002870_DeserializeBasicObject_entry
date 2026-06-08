using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmOperationParameter : EdmNamedElement, IEdmOperationParameter, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	public IEdmTypeReference Type { get; private set; }

	public IEdmOperation DeclaringOperation { get; private set; }

	public EdmOperationParameter(IEdmOperation declaringOperation, string name, IEdmTypeReference type)
		: base(name)
	{
		EdmUtil.CheckArgumentNull(declaringOperation, "declaringFunction");
		EdmUtil.CheckArgumentNull(name, "name");
		EdmUtil.CheckArgumentNull(type, "type");
		Type = type;
		DeclaringOperation = declaringOperation;
	}
}
