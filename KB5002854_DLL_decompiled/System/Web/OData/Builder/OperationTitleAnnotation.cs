namespace System.Web.OData.Builder;

internal class OperationTitleAnnotation
{
	public string Title { get; private set; }

	public OperationTitleAnnotation(string title)
	{
		Title = title;
	}
}
