namespace Microsoft.SharePoint.Translation;

internal class SgmlComment : SgmlData
{
	internal SgmlComment(string content)
		: base(TagType.HtmlComment, content)
	{
	}

	internal override string ToXliff()
	{
		return base.Content;
	}
}
