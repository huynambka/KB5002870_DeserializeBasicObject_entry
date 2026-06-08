namespace Microsoft.SharePoint.Packaging;

internal interface IAppPartValidator
{
	bool IsValid(SPAppPart appPart, out string[] validationErrors);
}
