using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Publishing;

internal sealed class CatalogInfoCollection
{
	private HashSet<CatalogConnectionSettings> allCatalogs = new HashSet<CatalogConnectionSettings>();

	private HashSet<CatalogConnectionSettings> catalogsToAdd = new HashSet<CatalogConnectionSettings>();

	private HashSet<CatalogConnectionSettings> catalogsToUpdate = new HashSet<CatalogConnectionSettings>();

	private HashSet<CatalogConnectionSettings> catalogsToDelete = new HashSet<CatalogConnectionSettings>();

	private ICatalogResultSource catalogSource;

	internal CatalogInfoCollection()
	{
	}

	internal CatalogInfoCollection(ICatalogResultSource catalogSourceImpl)
	{
		catalogSource = catalogSourceImpl;
	}

	internal bool Add(CatalogConnectionSettings catalogInfo)
	{
		if (catalogInfo == null)
		{
			return false;
		}
		if (allCatalogs.Add(catalogInfo))
		{
			InsertToCatalogList(catalogsToAdd, catalogInfo);
			RemoveFromCatalogList(catalogsToDelete, catalogInfo);
			return true;
		}
		return Update(catalogInfo);
	}

	internal bool Update(CatalogConnectionSettings catalogInfo)
	{
		if (catalogInfo == null)
		{
			return false;
		}
		if (!allCatalogs.Remove(catalogInfo))
		{
			return false;
		}
		if (!allCatalogs.Add(catalogInfo))
		{
			return false;
		}
		InsertToCatalogList(catalogsToUpdate, catalogInfo);
		return true;
	}

	internal bool Delete(string catalogUrl)
	{
		CatalogConnectionSettings catalog = GetCatalog(catalogUrl);
		if (catalog == null)
		{
			return false;
		}
		InsertToCatalogList(catalogsToDelete, catalog);
		RemoveFromCatalogList(catalogsToAdd, catalog);
		RemoveFromCatalogList(catalogsToUpdate, catalog);
		allCatalogs.Remove(catalog);
		return true;
	}

	internal bool Contains(string catalogIdentifier)
	{
		return GetCatalog(catalogIdentifier) != null;
	}

	internal CatalogConnectionSettings GetCatalog(string catalogIdentifier)
	{
		return allCatalogs.FirstOrDefault((CatalogConnectionSettings info) => info.CatalogUrl == catalogIdentifier);
	}

	internal IEnumerable<CatalogConnectionSettings> GetAll()
	{
		return allCatalogs.ToArray();
	}

	internal IEnumerable<CatalogConnectionSettings> GetCatalogs()
	{
		return allCatalogs.Where((CatalogConnectionSettings catalog) => !catalog.IsSite);
	}

	internal IEnumerable<CatalogConnectionSettings> GetSites()
	{
		return allCatalogs.Where((CatalogConnectionSettings catalog) => catalog.IsSite);
	}

	internal void Merge(IEnumerable<CatalogConnectionSettings> infosToMerge)
	{
		allCatalogs = new HashSet<CatalogConnectionSettings>(catalogsToAdd);
		allCatalogs.UnionWith(catalogsToUpdate);
		if (infosToMerge != null)
		{
			allCatalogs.UnionWith(infosToMerge);
		}
		allCatalogs.ExceptWith(catalogsToDelete);
		UpdateResultSource();
		catalogsToAdd.Clear();
		catalogsToUpdate.Clear();
		catalogsToDelete.Clear();
	}

	private static void InsertToCatalogList(ISet<CatalogConnectionSettings> infoSet, CatalogConnectionSettings infoToInsert)
	{
		infoSet.Add(infoToInsert);
	}

	private static void RemoveFromCatalogList(ISet<CatalogConnectionSettings> infoSet, CatalogConnectionSettings infoToRemove)
	{
		infoSet.Remove(infoToRemove);
	}

	private void UpdateResultSource()
	{
		if (catalogSource == null)
		{
			return;
		}
		foreach (CatalogConnectionSettings item in catalogsToAdd)
		{
			catalogSource.AddOrUpdateCatalogResultSource(item);
		}
		foreach (CatalogConnectionSettings item2 in catalogsToUpdate)
		{
			catalogSource.AddOrUpdateCatalogResultSource(item2);
		}
		foreach (CatalogConnectionSettings item3 in catalogsToDelete)
		{
			catalogSource.RemoveCatalogResultSource(item3);
		}
	}
}
