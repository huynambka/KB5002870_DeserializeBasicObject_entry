namespace Microsoft.SharePoint.Publishing;

internal class AlternateCssUrlProperty : InheritableStringProperty
{
	protected override string InheritFlagPropertyName => "__InheritsAlternateCssUrl";

	public AlternateCssUrlProperty(PublishingWeb area)
		: base(area)
	{
	}

	protected override string GetDirectValue(SPWeb web)
	{
		return web.AlternateCssUrl;
	}

	internal override void SetDirectValue(string value, SPWeb web)
	{
		web.AlternateCssUrl = value;
	}
}
