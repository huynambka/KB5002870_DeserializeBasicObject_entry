namespace Microsoft.SharePoint.Sharing.UrlUtility;

internal class FileHintInfo
{
	private string[] extensions;

	private string hint;

	public string[] Extensions => extensions;

	public string Hint => hint;

	public FileHintInfo(string[] extensions, string hint)
	{
		this.extensions = extensions;
		this.hint = hint;
	}
}
