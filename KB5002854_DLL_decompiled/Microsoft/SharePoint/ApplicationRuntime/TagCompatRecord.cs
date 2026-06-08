namespace Microsoft.SharePoint.ApplicationRuntime;

internal abstract class TagCompatRecord : CompatRecord
{
	private TagParser _tagParser;

	private string _originalMarkup = string.Empty;

	protected TagParser Tag => _tagParser;

	protected bool IsDirective => _tagParser.IsDirective;

	internal override string OriginalMarkup => _originalMarkup;

	protected TagCompatRecord(TagParser tagParser)
	{
		_tagParser = tagParser;
		_originalMarkup = tagParser.TagText;
	}

	internal override bool WriteRecord(CompatibilityParser compatParser)
	{
		return !compatParser._ghostedPage;
	}
}
