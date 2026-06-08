namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlDocumentation : CsdlElement
{
	private readonly string summary;

	private readonly string longDescription;

	public string Summary => summary;

	public string LongDescription => longDescription;

	public CsdlDocumentation(string summary, string longDescription, CsdlLocation location)
		: base(location)
	{
		this.summary = summary;
		this.longDescription = longDescription;
	}
}
