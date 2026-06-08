namespace Microsoft.OData.Edm;

internal class EdmDocumentation : IEdmDocumentation
{
	private readonly string summary;

	private readonly string description;

	public string Summary => summary;

	public string Description => description;

	public EdmDocumentation(string summary, string description)
	{
		this.summary = summary;
		this.description = description;
	}
}
