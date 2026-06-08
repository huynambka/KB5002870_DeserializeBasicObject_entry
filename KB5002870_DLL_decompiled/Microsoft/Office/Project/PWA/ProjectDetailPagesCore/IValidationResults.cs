namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal interface IValidationResults
{
	bool IsSuccessful { get; }

	IValidationPage InvalidDriverPage { get; }

	IValidationPage[] InvalidFieldPages();

	IValidationPage[] InvalidWebPartPages();
}
