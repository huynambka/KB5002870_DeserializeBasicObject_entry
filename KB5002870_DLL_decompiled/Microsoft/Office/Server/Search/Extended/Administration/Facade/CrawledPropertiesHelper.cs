using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Search.Extended.Administration.Common;
using Microsoft.SharePoint.Search.Extended.Administration.Schema;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal class CrawledPropertiesHelper : CrawledCategoryHelper
{
	private string _appID = "";

	internal CrawledPropertiesHelper(Guid appId)
		: base(appId)
	{
		_appID = appId.ToString();
		GetSchemaContext();
	}

	internal CrawledPropertiesHelper()
	{
	}

	internal object CrawledPropertyList(string CategoryName, string searchValue, int offset, int pageSize, ref int totalRecords)
	{
		totalRecords = offset;
		List<CrawledProperty> list = new List<CrawledProperty>();
		IEnumerator<CrawledProperty> enumerator = null;
		CrawledProperty val = null;
		Category adminCrawledCategory = GetAdminCrawledCategory(CategoryName);
		if (adminCrawledCategory != null)
		{
			enumerator = adminCrawledCategory.QueryCrawledProperties(searchValue, offset, pageSize + 1).GetEnumerator();
		}
		if (enumerator == null)
		{
			return null;
		}
		string empty = string.Empty;
		string empty2 = string.Empty;
		while (enumerator.MoveNext())
		{
			if (totalRecords < pageSize + offset)
			{
				val = enumerator.Current;
				empty2 = VariantTypeToString(val.VariantType);
				empty = (val.IsNameEnum ? (SPHttpUtility.HtmlEncode(val.CategoryName) + ":" + SPHttpUtility.HtmlEncode(val.Name)) : SPHttpUtility.HtmlEncode(val.Name)) + "(" + empty2 + ")";
				CrawledProperty item = new CrawledProperty(SPHttpUtility.UrlKeyValueEncode(_appID), SPHttpUtility.UrlKeyValueEncode(val.CategoryName), empty, SPHttpUtility.UrlKeyValueEncode(val.Propset.ToString()), empty2, GetMappingsForProperty(val), CentralAdminOMHelperBase.GetYesNoLocalized(val.IsMappedToContents), CentralAdminOMHelperBase.GetYesNoLocalized(val.IsMultiValued), val.VariantType, SPHttpUtility.UrlKeyValueEncode(val.Name));
				list.Add(item);
			}
			totalRecords++;
		}
		return list;
	}

	internal object CrawledPropertyListForPopUp(string CategoryName, string searchValue, int offset, int pageSize, ref int totalRecords)
	{
		totalRecords = offset;
		string empty = string.Empty;
		string empty2 = string.Empty;
		CrawledProperty val = null;
		IEnumerator<CrawledProperty> enumerator = null;
		List<CrawledProperty> list = new List<CrawledProperty>();
		if (string.IsNullOrEmpty(CategoryName))
		{
			enumerator = _schemaContext.Schema.QueryCrawledProperties(searchValue, offset, pageSize + 1).GetEnumerator();
		}
		else
		{
			Category adminCrawledCategory = GetAdminCrawledCategory(CategoryName);
			if (adminCrawledCategory != null)
			{
				enumerator = adminCrawledCategory.QueryCrawledProperties(searchValue, offset, pageSize + 1).GetEnumerator();
			}
		}
		while (enumerator.MoveNext())
		{
			val = enumerator.Current;
			if (totalRecords < pageSize + offset)
			{
				empty2 = VariantTypeToString(val.VariantType);
				empty = (val.IsNameEnum ? (SPHttpUtility.HtmlEncode(val.CategoryName) + ":" + SPHttpUtility.HtmlEncode(val.Name)) : SPHttpUtility.HtmlEncode(val.Name)) + "(" + empty2 + ")";
				CrawledProperty item = new CrawledProperty(SPHttpUtility.UrlKeyValueEncode(_appID), SPHttpUtility.UrlKeyValueEncode(val.CategoryName), empty, SPHttpUtility.UrlKeyValueEncode(val.Propset.ToString()), empty2, GetMappingsForProperty(val), CentralAdminOMHelperBase.GetYesNoLocalized(val.IsMappedToContents), CentralAdminOMHelperBase.GetYesNoLocalized(val.IsMultiValued), val.VariantType, SPHttpUtility.UrlKeyValueEncode(val.Name));
				list.Add(item);
			}
			totalRecords++;
		}
		return list;
	}

	private static string GetMappingsForProperty(CrawledProperty property)
	{
		List<string> list = new List<string>();
		foreach (ManagedProperty mappedManagedProperty in property.GetMappedManagedProperties())
		{
			list.Add(mappedManagedProperty.Name);
		}
		return string.Join(",", list.ToArray());
	}

	internal static string VariantTypeToString(int variantType)
	{
		string result = string.Empty;
		switch (variantType)
		{
		case 11:
			result = StringResourceManager.GetString(LocStringId.FSAdmin_ManagedProperty_Type_Boolean);
			break;
		case 8:
		case 30:
		case 31:
		case 72:
			result = StringResourceManager.GetString(LocStringId.FSAdmin_ManagedProperty_Type_Text);
			break;
		case 4:
		case 5:
		case 14:
			result = StringResourceManager.GetString(LocStringId.FSAdmin_ManagedProperty_Type_Decimal);
			break;
		case 2:
		case 3:
		case 6:
		case 16:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
		case 22:
		case 23:
			result = StringResourceManager.GetString(LocStringId.FSAdmin_ManagedProperty_Type_Integer);
			break;
		case 7:
		case 64:
			result = StringResourceManager.GetString(LocStringId.FSAdmin_ManagedProperty_Type_Datetime);
			break;
		}
		return result;
	}

	internal Dictionary<string, object> GetCrawledProperty(string categoryName, string propertyName, Guid propSet, int variantType)
	{
		Dictionary<string, object> dictionary = null;
		try
		{
			CrawledProperty val = null;
			if (GetAdminCrawledCategory(categoryName) != null)
			{
				val = GetAdminCrawledCategory(categoryName).GetCrawledProperty(propSet, propertyName, variantType);
				if (val != null)
				{
					dictionary = new Dictionary<string, object>();
					dictionary.Add("PropertyName", SPHttpUtility.HtmlEncode(val.Name));
					dictionary.Add("CategoryName", SPHttpUtility.HtmlEncode(val.CategoryName));
					dictionary.Add("PropSetGuid", val.Propset);
					dictionary.Add("VariantType", val.VariantType);
					dictionary.Add("DataType", VariantTypeToString(val.VariantType));
					dictionary.Add("MultiValued", CentralAdminOMHelperBase.GetYesNoLocalized(val.IsMultiValued));
					dictionary.Add("IncludeValues", val.IsMappedToContents);
					dictionary.Add("ManagedProps", null);
					IEnumerator<ManagedProperty> enumerator = val.GetMappedManagedProperties().GetEnumerator();
					if (enumerator != null)
					{
						List<string> list = new List<string>();
						while (enumerator.MoveNext())
						{
							list.Add(enumerator.Current.Name);
						}
						dictionary["ManagedProps"] = list;
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813681u, ULSCat.msoulscat_SEARCH_Admin, ex);
			_lastError = StringResourceManager.GetString(LocStringId.FSADMIN_Crawled_Property_Fetch_Err_Msg) + propertyName;
			throw;
		}
		return dictionary;
	}

	internal bool SaveCrawledProperty(string categoryName, string propertyName, List<string> managedPropList, bool isMappedToConents, Guid propSet, int variantType)
	{
		try
		{
			CrawledProperty val = null;
			Category adminCrawledCategory = GetAdminCrawledCategory(categoryName);
			if (adminCrawledCategory == null)
			{
				_lastError = StringResourceManager.GetString(LocStringId.FSADMIN_Crawled_Category_Fetch_Err_Msg) + categoryName;
				return false;
			}
			val = adminCrawledCategory.GetCrawledProperty(propSet, propertyName, variantType);
			if (val == null)
			{
				_lastError = StringResourceManager.GetString(LocStringId.FSADMIN_Crawled_Property_Fetch_Err_Msg) + propertyName;
				return false;
			}
			val.IsMappedToContents = isMappedToConents;
			IEnumerator<ManagedProperty> enumerator = val.GetMappedManagedProperties().GetEnumerator();
			while (enumerator.MoveNext())
			{
				ManagedProperty current = enumerator.Current;
				CrawledPropertyMapping crawledPropertyMappings = current.GetCrawledPropertyMappings();
				CrawledProperty item = null;
				foreach (CrawledProperty item2 in (IEnumerable<CrawledProperty>)crawledPropertyMappings)
				{
					if (string.Compare(item2.Name, val.Name, StringComparison.OrdinalIgnoreCase) == 0 && item2.Propset.CompareTo(val.Propset) == 0 && item2.VariantType == val.VariantType)
					{
						item = item2;
					}
				}
				((ICollection<CrawledProperty>)crawledPropertyMappings).Remove(item);
				current.SetCrawledPropertyMappings(crawledPropertyMappings);
			}
			foreach (string managedProp in managedPropList)
			{
				ManagedProperty current = _schemaContext.Schema.AllManagedProperties[managedProp];
				CrawledPropertyMapping crawledPropertyMappings = current.GetCrawledPropertyMappings();
				((ICollection<CrawledProperty>)crawledPropertyMappings).Add(val);
				current.SetCrawledPropertyMappings(crawledPropertyMappings);
			}
			val.Update();
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813682u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
		return true;
	}
}
