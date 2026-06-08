namespace Microsoft.SharePoint.Translation;

internal class SgmlContent : SgmlData
{
	internal SgmlContent(string content)
		: base(TagType.None, content)
	{
	}

	internal override string ToXliff()
	{
		return base.Content;
	}
}
