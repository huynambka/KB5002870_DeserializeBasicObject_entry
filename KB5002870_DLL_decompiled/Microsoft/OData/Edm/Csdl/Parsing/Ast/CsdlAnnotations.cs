using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlAnnotations
{
	private readonly List<CsdlAnnotation> annotations;

	private readonly string target;

	private readonly string qualifier;

	public IEnumerable<CsdlAnnotation> Annotations => annotations;

	public string Qualifier => qualifier;

	public string Target => target;

	public CsdlAnnotations(IEnumerable<CsdlAnnotation> annotations, string target, string qualifier)
	{
		this.annotations = new List<CsdlAnnotation>(annotations);
		this.target = target;
		this.qualifier = qualifier;
	}
}
