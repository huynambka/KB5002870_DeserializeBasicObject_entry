namespace Microsoft.SharePoint.Publishing;

internal class ThemedCssFolderUrlProperty : InheritableStringProperty
{
	protected override string InheritFlagPropertyName => "__InheritsThemedCssFolderUrl";

	public ThemedCssFolderUrlProperty(PublishingWeb area)
		: base(area)
	{
	}

	protected override string GetDirectValue(SPWeb web)
	{
		return web.ThemedCssFolderUrl;
	}

	internal override void SetDirectValue(string value, SPWeb web)
	{
		web.ThemedCssFolderUrl = value;
	}
}
