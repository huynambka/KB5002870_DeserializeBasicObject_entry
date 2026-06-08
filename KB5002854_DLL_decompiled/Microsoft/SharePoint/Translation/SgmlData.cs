namespace Microsoft.SharePoint.Translation;

internal abstract class SgmlData
{
	internal TagType Type { get; private set; }

	internal string Content { get; private set; }

	internal SgmlData(TagType type, string content)
	{
		Type = type;
		Content = content;
	}

	internal abstract string ToXliff();
}
