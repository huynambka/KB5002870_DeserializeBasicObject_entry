using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsAnnotations
{
	private readonly CsdlAnnotations annotations;

	private readonly CsdlSemanticsSchema context;

	public CsdlSemanticsSchema Context => context;

	public CsdlAnnotations Annotations => annotations;

	public CsdlSemanticsAnnotations(CsdlSemanticsSchema context, CsdlAnnotations annotations)
	{
		this.context = context;
		this.annotations = annotations;
	}
}
