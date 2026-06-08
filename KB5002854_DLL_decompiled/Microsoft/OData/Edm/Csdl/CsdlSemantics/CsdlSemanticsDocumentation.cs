using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsDocumentation : CsdlSemanticsElement, IEdmDocumentation, IEdmDirectValueAnnotation, IEdmNamedElement, IEdmElement
{
	private readonly CsdlDocumentation documentation;

	private readonly CsdlSemanticsModel model;

	public string Summary => documentation.Summary;

	public string Description => documentation.LongDescription;

	public override CsdlSemanticsModel Model => model;

	public override CsdlElement Element => documentation;

	public string NamespaceUri => "http://schemas.microsoft.com/ado/2011/04/edm/documentation";

	public string Name => "Documentation";

	object IEdmDirectValueAnnotation.Value => this;

	public CsdlSemanticsDocumentation(CsdlDocumentation documentation, CsdlSemanticsModel model)
		: base(documentation)
	{
		this.documentation = documentation;
		this.model = model;
	}
}
