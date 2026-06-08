namespace Microsoft.SharePoint.Packaging;

internal class StringTokenValue : ITokenValue
{
	private string value;

	public string Value => value;

	public StringTokenValue(string value)
	{
		this.value = value;
	}
}
