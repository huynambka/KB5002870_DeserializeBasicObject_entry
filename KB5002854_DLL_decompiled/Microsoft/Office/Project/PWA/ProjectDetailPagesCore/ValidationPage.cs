namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class ValidationPage : IValidationPage
{
	private string aspName;

	private string name;

	private string[] items = new string[0];

	public string PageAspName => aspName;

	public string PageName => name;

	public ValidationPage(string pageAspName, string pageName, string[] invalidItems)
	{
		aspName = pageAspName;
		name = pageName;
		items = invalidItems;
	}

	public string[] FailingPageItems()
	{
		return items;
	}
}
