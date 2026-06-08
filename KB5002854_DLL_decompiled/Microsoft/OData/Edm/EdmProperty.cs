using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public abstract class EdmProperty : EdmNamedElement, IEdmProperty, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly IEdmStructuredType declaringType;

	private readonly IEdmTypeReference type;

	public IEdmTypeReference Type => type;

	public IEdmStructuredType DeclaringType => declaringType;

	public abstract EdmPropertyKind PropertyKind { get; }

	protected EdmProperty(IEdmStructuredType declaringType, string name, IEdmTypeReference type)
		: base(name)
	{
		EdmUtil.CheckArgumentNull(declaringType, "declaringType");
		EdmUtil.CheckArgumentNull(type, "type");
		this.declaringType = declaringType;
		this.type = type;
	}
}
