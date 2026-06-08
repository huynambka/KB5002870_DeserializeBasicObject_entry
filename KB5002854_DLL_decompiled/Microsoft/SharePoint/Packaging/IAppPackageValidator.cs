namespace Microsoft.SharePoint.Packaging;

internal interface IAppPackageValidator
{
	bool IsValid(SPAppPackage appPackage, out string[] validationErrors);
}
