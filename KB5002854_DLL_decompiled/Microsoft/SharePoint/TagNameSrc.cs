namespace Microsoft.SharePoint;

internal class TagNameSrc : RegisterDirectiveSuffix
{
	public readonly string TagName;

	public readonly string Src;

	public TagNameSrc(string tagName, string src)
	{
		TagName = tagName;
		Src = src;
	}
}
