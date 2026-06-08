using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

[DebuggerDisplay("CsdlSemanticsTerm({Name})")]
internal class CsdlSemanticsTerm : CsdlSemanticsElement, IEdmTerm, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	protected readonly CsdlSemanticsSchema Context;

	protected CsdlTerm term;

	private readonly Cache<CsdlSemanticsTerm, IEdmTypeReference> typeCache = new Cache<CsdlSemanticsTerm, IEdmTypeReference>();

	private static readonly Func<CsdlSemanticsTerm, IEdmTypeReference> ComputeTypeFunc = (CsdlSemanticsTerm me) => me.ComputeType();

	public string Name => term.Name;

	public string Namespace => Context.Namespace;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.Term;

	public IEdmTypeReference Type => typeCache.GetValue(this, ComputeTypeFunc, null);

	public string AppliesTo => term.AppliesTo;

	public string DefaultValue => term.DefaultValue;

	public override CsdlSemanticsModel Model => Context.Model;

	public override CsdlElement Element => term;

	public CsdlSemanticsTerm(CsdlSemanticsSchema context, CsdlTerm valueTerm)
		: base(valueTerm)
	{
		Context = context;
		term = valueTerm;
	}

	protected override IEnumerable<IEdmVocabularyAnnotation> ComputeInlineVocabularyAnnotations()
	{
		return Model.WrapInlineVocabularyAnnotations(this, Context);
	}

	private IEdmTypeReference ComputeType()
	{
		return CsdlSemanticsModel.WrapTypeReference(Context, term.Type);
	}
}
