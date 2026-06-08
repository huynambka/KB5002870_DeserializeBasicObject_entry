namespace Microsoft.SharePoint.Utilities.Mime;

internal class MimeHeader
{
	private string name;

	private string value;

	public string Name => name;

	public string Value => value;

	public MimeHeader(string name, string value)
	{
		if (name == null)
		{
			throw DiagnosticUtility.ExceptionUtility.ThrowHelperArgumentNull("name");
		}
		this.name = name;
		this.value = value;
	}
}
