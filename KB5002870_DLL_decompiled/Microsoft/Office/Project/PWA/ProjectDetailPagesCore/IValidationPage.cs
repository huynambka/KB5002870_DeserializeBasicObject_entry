namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal interface IValidationPage
{
	string PageAspName { get; }

	string PageName { get; }

	string[] FailingPageItems();
}
