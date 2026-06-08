namespace Microsoft.OData.Edm.Vocabularies;

public class EdmEnumValue : EdmValue, IEdmEnumValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	private readonly IEdmEnumMemberValue value;

	public IEdmEnumMemberValue Value => value;

	public override EdmValueKind ValueKind => EdmValueKind.Enum;

	public EdmEnumValue(IEdmEnumTypeReference type, IEdmEnumMember member)
		: this(type, member.Value)
	{
	}

	public EdmEnumValue(IEdmEnumTypeReference type, IEdmEnumMemberValue value)
		: base(type)
	{
		this.value = value;
	}
}
