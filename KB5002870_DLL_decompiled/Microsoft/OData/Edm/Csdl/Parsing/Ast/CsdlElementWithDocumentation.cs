namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal abstract class CsdlElementWithDocumentation : CsdlElement
{
	private readonly CsdlDocumentation documentation;

	public CsdlDocumentation Documentation => documentation;

	public override bool HasDirectValueAnnotations
	{
		get
		{
			if (documentation == null)
			{
				return base.HasDirectValueAnnotations;
			}
			return true;
		}
	}

	public CsdlElementWithDocumentation(CsdlDocumentation documentation, CsdlLocation location)
		: base(location)
	{
		this.documentation = documentation;
	}
}
