namespace Microsoft.SharePoint.Utilities;

internal class MarkupOption
{
	private static MarkupOption m_none = new MarkupOption();

	private static MarkupOption m_propertiesOnly = new MarkupOption();

	private static MarkupOption m_previewAndProperties = new MarkupOption();

	public static MarkupOption None => m_none;

	public static MarkupOption PropertiesOnly => m_propertiesOnly;

	public static MarkupOption PreviewAndProperties => m_previewAndProperties;

	private MarkupOption()
	{
	}

	public bool ShouldGetProperties()
	{
		if (this != PreviewAndProperties)
		{
			return this == PropertiesOnly;
		}
		return true;
	}

	public bool ShouldGetPreview()
	{
		return this == PreviewAndProperties;
	}
}
