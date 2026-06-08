namespace Microsoft.OData.UriParser;

public abstract class SelectItem
{
	public abstract T TranslateWith<T>(SelectItemTranslator<T> translator);

	public abstract void HandleWith(SelectItemHandler handler);
}
