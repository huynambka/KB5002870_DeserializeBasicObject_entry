using System;
using System.Collections.Generic;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsEnumTypeDefinition : CsdlSemanticsTypeDefinition, IEdmEnumType, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	private readonly CsdlEnumType enumeration;

	private readonly Cache<CsdlSemanticsEnumTypeDefinition, IEdmPrimitiveType> underlyingTypeCache = new Cache<CsdlSemanticsEnumTypeDefinition, IEdmPrimitiveType>();

	private static readonly Func<CsdlSemanticsEnumTypeDefinition, IEdmPrimitiveType> ComputeUnderlyingTypeFunc = (CsdlSemanticsEnumTypeDefinition me) => me.ComputeUnderlyingType();

	private readonly Cache<CsdlSemanticsEnumTypeDefinition, IEnumerable<IEdmEnumMember>> membersCache = new Cache<CsdlSemanticsEnumTypeDefinition, IEnumerable<IEdmEnumMember>>();

	private static readonly Func<CsdlSemanticsEnumTypeDefinition, IEnumerable<IEdmEnumMember>> ComputeMembersFunc = (CsdlSemanticsEnumTypeDefinition me) => me.ComputeMembers();

	IEdmPrimitiveType IEdmEnumType.UnderlyingType => underlyingTypeCache.GetValue(this, ComputeUnderlyingTypeFunc, null);

	public IEnumerable<IEdmEnumMember> Members => membersCache.GetValue(this, ComputeMembersFunc, null);

	bool IEdmEnumType.IsFlags => enumeration.IsFlags;

	EdmSchemaElementKind IEdmSchemaElement.SchemaElementKind => EdmSchemaElementKind.TypeDefinition;

	public string Namespace => Context.Namespace;

	string IEdmNamedElement.Name => enumeration.Name;

	public override EdmTypeKind TypeKind => EdmTypeKind.Enum;

	public override CsdlSemanticsModel Model => Context.Model;

	public override CsdlElement Element => enumeration;

	public CsdlSemanticsSchema Context { get; private set; }

	public CsdlSemanticsEnumTypeDefinition(CsdlSemanticsSchema context, CsdlEnumType enumeration)
		: base(enumeration)
	{
		Context = context;
		this.enumeration = enumeration;
	}

	protected override IEnumerable<IEdmVocabularyAnnotation> ComputeInlineVocabularyAnnotations()
	{
		return Model.WrapInlineVocabularyAnnotations(this, Context);
	}

	private IEdmPrimitiveType ComputeUnderlyingType()
	{
		if (enumeration.UnderlyingTypeName != null)
		{
			EdmPrimitiveTypeKind primitiveTypeKind = EdmCoreModel.Instance.GetPrimitiveTypeKind(enumeration.UnderlyingTypeName);
			if (primitiveTypeKind == EdmPrimitiveTypeKind.None)
			{
				return new UnresolvedPrimitiveType(enumeration.UnderlyingTypeName, base.Location);
			}
			return EdmCoreModel.Instance.GetPrimitiveType(primitiveTypeKind);
		}
		return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Int32);
	}

	private IEnumerable<IEdmEnumMember> ComputeMembers()
	{
		List<IEdmEnumMember> list = new List<IEdmEnumMember>();
		long num = -1L;
		foreach (CsdlEnumMember member in enumeration.Members)
		{
			long? num2 = null;
			IEdmEnumMember edmEnumMember;
			if (!member.Value.HasValue)
			{
				if (num < long.MaxValue)
				{
					num2 = num + 1;
					num = num2.Value;
					member.Value = num2;
					edmEnumMember = new CsdlSemanticsEnumMember(this, member);
				}
				else
				{
					edmEnumMember = new CsdlSemanticsEnumMember(this, member);
				}
				edmEnumMember.SetIsValueExplicit(Model, false);
			}
			else
			{
				num = member.Value.Value;
				edmEnumMember = new CsdlSemanticsEnumMember(this, member);
				edmEnumMember.SetIsValueExplicit(Model, true);
			}
			list.Add(edmEnumMember);
		}
		return list;
	}
}
