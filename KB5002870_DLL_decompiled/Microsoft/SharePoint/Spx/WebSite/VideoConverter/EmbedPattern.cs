namespace Microsoft.SharePoint.Spx.WebSite.VideoConverter;

public class EmbedPattern
{
	private string attr;

	private string pattern;

	public string Attr => attr;

	public string Pattern => pattern;

	public EmbedPattern(string attr, string pattern)
	{
		this.attr = attr;
		this.pattern = pattern;
	}
}
