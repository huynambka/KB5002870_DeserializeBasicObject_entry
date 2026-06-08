using System;
using System.Collections.Generic;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsOperationParameter : CsdlSemanticsElement, IEdmOperationParameter, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly CsdlSemanticsOperation declaringOperation;

	private readonly CsdlOperationParameter parameter;

	private readonly Cache<CsdlSemanticsOperationParameter, IEdmTypeReference> typeCache = new Cache<CsdlSemanticsOperationParameter, IEdmTypeReference>();

	private static readonly Func<CsdlSemanticsOperationParameter, IEdmTypeReference> ComputeTypeFunc = (CsdlSemanticsOperationParameter me) => me.ComputeType();

	public override CsdlSemanticsModel Model => declaringOperation.Model;

	public override CsdlElement Element => parameter;

	public IEdmTypeReference Type => typeCache.GetValue(this, ComputeTypeFunc, null);

	public string Name => parameter.Name;

	public IEdmOperation DeclaringOperation => declaringOperation;

	public CsdlSemanticsOperationParameter(CsdlSemanticsOperation declaringOperation, CsdlOperationParameter parameter)
		: base(parameter)
	{
		this.parameter = parameter;
		this.declaringOperation = declaringOperation;
	}

	protected override IEnumerable<IEdmVocabularyAnnotation> ComputeInlineVocabularyAnnotations()
	{
		return Model.WrapInlineVocabularyAnnotations(this, declaringOperation.Context);
	}

	private IEdmTypeReference ComputeType()
	{
		return CsdlSemanticsModel.WrapTypeReference(declaringOperation.Context, parameter.Type);
	}
}
