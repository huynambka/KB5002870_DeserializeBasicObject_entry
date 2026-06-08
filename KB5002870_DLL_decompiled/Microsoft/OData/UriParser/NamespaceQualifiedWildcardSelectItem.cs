namespace Microsoft.OData.UriParser;

public sealed class NamespaceQualifiedWildcardSelectItem : SelectItem
{
	public string Namespace { get; private set; }

	public NamespaceQualifiedWildcardSelectItem(string namespaceName)
	{
		ExceptionUtils.CheckArgumentNotNull(namespaceName, "namespaceName");
		Namespace = namespaceName;
	}

	public override T TranslateWith<T>(SelectItemTranslator<T> translator)
	{
		return translator.Translate(this);
	}

	public override void HandleWith(SelectItemHandler handler)
	{
		handler.Handle(this);
	}
}
