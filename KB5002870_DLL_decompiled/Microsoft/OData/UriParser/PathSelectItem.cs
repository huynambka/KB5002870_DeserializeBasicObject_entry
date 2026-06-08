namespace Microsoft.OData.UriParser;

public sealed class PathSelectItem : SelectItem
{
	private readonly ODataSelectPath selectedPath;

	public ODataSelectPath SelectedPath => selectedPath;

	public PathSelectItem(ODataSelectPath selectedPath)
	{
		ExceptionUtils.CheckArgumentNotNull(selectedPath, "selectedPath");
		this.selectedPath = selectedPath;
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
