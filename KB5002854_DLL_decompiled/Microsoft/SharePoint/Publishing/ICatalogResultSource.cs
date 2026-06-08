namespace Microsoft.SharePoint.Publishing;

internal interface ICatalogResultSource
{
	void AddOrUpdateCatalogResultSource(CatalogConnectionSettings catalogInfo);

	void RemoveCatalogResultSource(CatalogConnectionSettings catalogInfo);
}
