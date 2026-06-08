using System;
using System.Collections.Generic;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsEnumMember : CsdlSemanticsElement, IEdmEnumMember, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly CsdlEnumMember member;

	private readonly CsdlSemanticsEnumTypeDefinition declaringType;

	private readonly Cache<CsdlSemanticsEnumMember, IEdmEnumMemberValue> valueCache = new Cache<CsdlSemanticsEnumMember, IEdmEnumMemberValue>();

	private static readonly Func<CsdlSemanticsEnumMember, IEdmEnumMemberValue> ComputeValueFunc = (CsdlSemanticsEnumMember me) => me.ComputeValue();

	public string Name => member.Name;

	public IEdmEnumType DeclaringType => declaringType;

	public IEdmEnumMemberValue Value => valueCache.GetValue(this, ComputeValueFunc, null);

	public override CsdlSemanticsModel Model => declaringType.Model;

	public override CsdlElement Element => member;

	public CsdlSemanticsEnumMember(CsdlSemanticsEnumTypeDefinition declaringType, CsdlEnumMember member)
		: base(member)
	{
		this.member = member;
		this.declaringType = declaringType;
	}

	protected override IEnumerable<IEdmVocabularyAnnotation> ComputeInlineVocabularyAnnotations()
	{
		return Model.WrapInlineVocabularyAnnotations(this, declaringType.Context);
	}

	private IEdmEnumMemberValue ComputeValue()
	{
		if (!member.Value.HasValue)
		{
			return new BadEdmEnumMemberValue(new EdmError[1]
			{
				new EdmError(member.Location ?? base.Location, EdmErrorCode.EnumMemberMustHaveValue, Strings.CsdlSemantics_EnumMemberMustHaveValue)
			});
		}
		return new EdmEnumMemberValue(member.Value.Value);
	}
}
