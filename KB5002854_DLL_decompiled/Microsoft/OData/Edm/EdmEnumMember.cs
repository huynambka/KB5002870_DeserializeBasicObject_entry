using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmEnumMember : EdmNamedElement, IEdmEnumMember, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly IEdmEnumType declaringType;

	private IEdmEnumMemberValue value;

	public IEdmEnumType DeclaringType => declaringType;

	public IEdmEnumMemberValue Value => value;

	public EdmEnumMember(IEdmEnumType declaringType, string name, IEdmEnumMemberValue value)
		: base(name)
	{
		EdmUtil.CheckArgumentNull(declaringType, "declaringType");
		EdmUtil.CheckArgumentNull(value, "value");
		this.declaringType = declaringType;
		this.value = value;
	}
}
