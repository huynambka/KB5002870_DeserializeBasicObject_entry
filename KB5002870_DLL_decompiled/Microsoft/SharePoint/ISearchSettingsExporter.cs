namespace Microsoft.SharePoint;

internal interface ISearchSettingsExporter
{
	string ExportSearchConfiguration(SPWeb web);
}
