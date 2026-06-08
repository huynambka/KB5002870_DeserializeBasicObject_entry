namespace Microsoft.Office.Server.Search.Portability;

internal class SearchConfigurationImportContext
{
	private SearchConfigurationWarnings warnings;

	public SearchConfigurationWarnings Warnings => warnings;

	internal SearchConfigurationImportContext()
	{
		warnings = new SearchConfigurationWarnings();
	}
}
