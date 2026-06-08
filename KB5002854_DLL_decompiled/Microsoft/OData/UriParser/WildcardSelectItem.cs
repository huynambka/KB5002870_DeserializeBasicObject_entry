namespace Microsoft.OData.UriParser;

public sealed class WildcardSelectItem : SelectItem
{
	public override T TranslateWith<T>(SelectItemTranslator<T> translator)
	{
		return translator.Translate(this);
	}

	public override void HandleWith(SelectItemHandler handler)
	{
		handler.Handle(this);
	}
}
