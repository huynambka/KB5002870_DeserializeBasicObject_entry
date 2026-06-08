using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Extended.Administration.Common;
using Microsoft.SharePoint.Search.Extended.Administration.Common;
using Microsoft.SharePoint.Search.Extended.Administration.Schema;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal class CrawledCategoryHelper : CentralAdminOMHelperBase
{
	private string _appID = "";

	private CategoryCollection _categoryCollection;

	internal CrawledCategoryHelper(Guid appId)
		: base(appId)
	{
		_appID = appId.ToString();
		GetSchemaContext();
	}

	internal CrawledCategoryHelper()
	{
	}

	internal bool DeleteCategory(string categoryName)
	{
		bool flag = false;
		try
		{
			GetCrawledCategoryCollection()[categoryName].Delete();
			return true;
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			_lastError = "Failed to delete crawled category.";
			ULS.SendExceptionTag(1684813676u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
	}

	internal object CrawledCategoryList(string searchValue, int offset, int pageSize, string sortField, SortDirection sortDirection, ref int totalRecords)
	{
		List<CrawledCategory> list = new List<CrawledCategory>();
		IEnumerator<Category> crawledCategoryEnumerator = GetCrawledCategoryEnumerator();
		searchValue = Regex.Replace(searchValue, SearchAdminConstants.WILDCARD_REGEX, string.Empty);
		if (crawledCategoryEnumerator != null)
		{
			while (crawledCategoryEnumerator.MoveNext())
			{
				Category current = crawledCategoryEnumerator.Current;
				if (searchValue.Length > 0)
				{
					if (Regex.Match(current.Name, searchValue, RegexOptions.IgnoreCase).Success)
					{
						CrawledCategory item = new CrawledCategory(current.Name, current.CrawledPropertyCount, SPHttpUtility.UrlKeyValueEncode(_appID));
						list.Add(item);
					}
				}
				else
				{
					CrawledCategory item2 = new CrawledCategory(current.Name, current.CrawledPropertyCount, SPHttpUtility.UrlKeyValueEncode(_appID));
					list.Add(item2);
				}
			}
		}
		List<ExtendedSearchSort> list2 = new List<ExtendedSearchSort>();
		list2.Add(new ExtendedSearchSort(sortField, sortDirection));
		CrawledCategoryComparer comparer = new CrawledCategoryComparer(list2);
		list.Sort(comparer);
		totalRecords = list.Count;
		if (totalRecords > 0)
		{
			int count = ((offset + pageSize <= totalRecords) ? pageSize : (totalRecords - offset));
			return list.GetRange(offset, count);
		}
		return list;
	}

	protected CategoryCollection GetCrawledCategoryCollection()
	{
		try
		{
			if (_categoryCollection == null)
			{
				_categoryCollection = _schemaContext.Schema.AllCategories;
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			_lastError = "Failed to get cralwed category collection.";
			ULS.SendExceptionTag(1684813677u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
		return _categoryCollection;
	}

	protected IEnumerator<Category> GetCrawledCategoryEnumerator()
	{
		IEnumerator<Category> enumerator = null;
		try
		{
			return ((IEnumerable<Category>)_schemaContext.Schema.AllCategories).GetEnumerator();
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			_lastError = "Failed to crawled category enumerator.";
			ULS.SendExceptionTag(1684813678u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
	}

	internal Dictionary<string, string> GetCrawledCategory(string categoryName)
	{
		Dictionary<string, string> dictionary = null;
		try
		{
			Category adminCrawledCategory = GetAdminCrawledCategory(categoryName);
			if (adminCrawledCategory != null)
			{
				dictionary = new Dictionary<string, string>();
				dictionary.Add("Name", adminCrawledCategory.Name);
				dictionary.Add("DiscoverNewproperties", adminCrawledCategory.DiscoverNewProperties.ToString());
				dictionary.Add("MapToContents", adminCrawledCategory.MapToContents.ToString());
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813679u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
		return dictionary;
	}

	protected Category GetAdminCrawledCategory(string categoryName)
	{
		Category result = null;
		if (GetCrawledCategoryCollection() != null)
		{
			if (GetCrawledCategoryCollection().Contains(categoryName))
			{
				result = GetCrawledCategoryCollection()[categoryName];
			}
			else
			{
				_lastError = "Failed to get crawled category.";
			}
		}
		return result;
	}

	internal bool SaveCategory(string categoryName, bool discoverNewProp, bool mapToContents, bool deleteUnMapped, string newCategoryName)
	{
		Category val = null;
		try
		{
			if (_schemaContext.Schema.AllCategories.Contains(categoryName))
			{
				val = _schemaContext.Schema.AllCategories[categoryName];
			}
			if (val == null)
			{
				_lastError = "Failed to get crawled category: " + categoryName;
				return false;
			}
			val.Name = newCategoryName;
			val.DiscoverNewProperties = discoverNewProp;
			val.MapToContents = mapToContents;
			if (deleteUnMapped)
			{
				val.DeleteUnmappedProperties();
			}
			val.Update();
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813680u, ULSCat.msoulscat_SEARCH_Admin, ex);
			_lastError = ex.ToString();
			throw;
		}
		return true;
	}
}
