using System;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedEnumMember : BadElement, IEdmEnumMember, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly string name;

	private readonly IEdmEnumType declaringType;

	private readonly Cache<UnresolvedEnumMember, IEdmEnumMemberValue> value = new Cache<UnresolvedEnumMember, IEdmEnumMemberValue>();

	private static readonly Func<UnresolvedEnumMember, IEdmEnumMemberValue> ComputeValueFunc = (UnresolvedEnumMember me) => me.ComputeValue();

	public string Name => name;

	public IEdmEnumMemberValue Value => value.GetValue(this, ComputeValueFunc, null);

	public IEdmEnumType DeclaringType => declaringType;

	public UnresolvedEnumMember(string name, IEdmEnumType declaringType, EdmLocation location)
		: base(new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadUnresolvedEnumMember, Strings.Bad_UnresolvedEnumMember(name))
		})
	{
		this.name = name ?? string.Empty;
		this.declaringType = declaringType;
	}

	private IEdmEnumMemberValue ComputeValue()
	{
		return new EdmEnumMemberValue(0L);
	}
}
