namespace Microsoft.Office.Access.Services;

internal enum PackageAppOperationType
{
	QueueWorkItem,
	ManageWorkItem,
	LoadAccessWebApp,
	LoadSharePointSite,
	QueryDatabase,
	CreateDocumentLibrary,
	CreateAppPackageFile,
	SaveAppPackageFile,
	ValidateAppPackageFile,
	RecycleApp,
	CleanUpAfterFailure
}
