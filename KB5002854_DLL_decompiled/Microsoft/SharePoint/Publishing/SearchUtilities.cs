using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing;

internal static class SearchUtilities
{
	internal const string AllPropertiesManagePropertyName = "ManagedProperties";

	internal const string ContentTypeIdPropertyName = "contenttypeid";

	internal const string PathPropertyName = "Path";

	internal const string SiteIdPropertyName = "SiteId";

	internal const string SitePropertyName = "site";

	internal const string WebIdPropertyName = "WebId";

	internal const string SPSiteUrlPropertyName = "spsiteurl";

	internal const string ListIdPropertyName = "listid";

	internal const string UsageAnalyticsIdPropertyName = "UsageAnalyticsId";

	internal const string TaxFieldPropertyNamePrefix = "owstaxid";

	internal const string UpdateLinksForCatalogItemsPropertyKey = "UpdateLinksForCatalogItems";

	internal const string DoNotOverwriteCatalogPathPropertyKey = "DoNotOverwriteCatalogPath";

	internal const string PropertyMappingResourceTokenRegex = "{[^}]+}";

	internal const string CatalogItemFilterProperties = "(contentclass:sts_listitem OR IsDocument:True)";

	internal static char TOKENOPEN = '{';

	internal static char TOKENCLOSE = '}';

	internal static Dictionary<string, string> DefaultPKeyMappings = new Dictionary<string, string>
	{
		{ "Title", "Title" },
		{ "ID", "ListItemID" }
	};

	internal static string[] ExcludedPropertyNames = new string[10] { "owstaxidmetadataalltagsinfo", "owstaxIdSPLocationInfo", "owstaxIdSPLocationList", "owstaxIdSPLocationSite", "owsmetadatafacetinfo", "RobotsNoIndexOWSBOOL", "SitemapChangeFrequencyOWSCHCS", "dlcDocIdOWSTEXT", "FileLeafRefOWSFILE", "UIVersionStringOWSTEXT" };

	internal static string TaxonomyLabelValuePrefix = "L0";

	internal static List<string> TaxonomyValuePrefixes = new List<string> { TaxonomyLabelValuePrefix, "GTSet", "GPP", "GP0" };

	internal static Regex newLineDelimiter = new Regex("\n\n+", RegexOptions.Compiled);

	internal static IEnumerable<ManagedPropertyInfo> GetAllManagedProperties(bool? retrievable, bool? sortable)
	{
		return GetAllManagedProperties(null, retrievable, sortable);
	}

	internal static IEnumerable<ManagedPropertyInfo> GetAllManagedProperties(SPSite site, bool? retrievable, bool? sortable)
	{
		return GetAllManagedProperties(site, retrievable, sortable, false);
	}

	internal static IEnumerable<ManagedPropertyInfo> GetAllManagedProperties(SPSite site, bool? retrievable, bool? sortable, bool? onlyBuiltInProps)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		SearchServiceApplicationProxy val2;
		try
		{
			SPServiceContext val = ((site == null) ? SPServiceContext.Current : SPServiceContext.GetContext(site));
			val2 = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(val);
		}
		catch (SearchServiceNotFoundException)
		{
			ULS.SendTraceTag(1352197u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "SearchUtilities.GetAllManagedProperties: Unable to get a valid reference to search service application proxy.");
			return null;
		}
		if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null || ((SPPersistedObject)val2).Id == Guid.Empty)
		{
			ULS.SendTraceTag(1352198u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "SearchUtilities.GetAllManagedProperties: Unable to get a valid reference to search service application proxy.");
			return null;
		}
		if (SPContext.Current == null || SPContext.Current.Site == null)
		{
			return null;
		}
		IEnumerable enumerable;
		try
		{
			SearchObjectOwner val3 = ((onlyBuiltInProps == true) ? new SearchObjectOwner((SearchObjectLevel)3) : new SearchObjectOwner((SearchObjectLevel)1, SPContext.Current.Site.RootWeb));
			enumerable = ((IEnumerable<ManagedPropertyInfo>)val2.QueryManagedProperties((string)null, int.MaxValue, (string)null, true, 0, false, val3)).AsQueryable();
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1352199u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "SearchUtilities.GetAllManagedProperties: Unable to get a valid search schema from search service application proxy: {0}", ex2.Message);
			enumerable = null;
		}
		if (enumerable == null)
		{
			return null;
		}
		bool checkRetrievable = retrievable.HasValue && retrievable.HasValue;
		bool checkSort = sortable.HasValue && sortable.HasValue;
		return (from ManagedPropertyInfo info in enumerable
			where (!checkRetrievable || info.Retrievable == retrievable.Value) && (!checkSort || info.Sortable == sortable.Value)
			select info).ToList();
	}

	internal static IEnumerable<ManagedPropertyInfo> GetRefinementsWithSchema(SPSite site, IEnumerable<Refinement> refinementProperties, bool? retrievable, bool? sortable)
	{
		List<string> list = refinementProperties?.Select((Refinement info) => info.RefinementValue).ToList();
		List<ManagedPropertyInfo> result = null;
		if (list != null && list.Count > 0)
		{
			List<ManagedPropertyInfo> allManagedProperties = (List<ManagedPropertyInfo>)GetAllManagedProperties(site, retrievable, sortable);
			if (allManagedProperties != null)
			{
				ParallelQuery<ManagedPropertyInfo> source = from prop in list.AsParallel()
					from info in allManagedProperties
					where ((BaseInfo)info).Name == prop
					select info;
				result = source.ToList();
			}
		}
		return result;
	}

	internal static string GetCatalogKey(string catalogUrl)
	{
		if (!string.IsNullOrEmpty(catalogUrl))
		{
			catalogUrl = catalogUrl.TrimEnd("/".ToCharArray());
			int num = catalogUrl.ToUpperInvariant().IndexOf("/FORMS", StringComparison.Ordinal);
			if (num == -1 && catalogUrl.ToUpperInvariant().EndsWith(".ASPX", StringComparison.Ordinal))
			{
				num = catalogUrl.LastIndexOf("/", StringComparison.Ordinal);
			}
			string empty = string.Empty;
			if (num > -1)
			{
				return catalogUrl.Substring(0, num);
			}
			return catalogUrl;
		}
		return string.Empty;
	}

	internal static string PrepValueForSearch(string searchValue)
	{
		if (string.IsNullOrWhiteSpace(searchValue))
		{
			return string.Empty;
		}
		if (!searchValue.Contains(' '))
		{
			return searchValue;
		}
		return "\"" + searchValue + "\"";
	}

	internal static string PrepIdValueForSearch(string idValue)
	{
		if (string.IsNullOrEmpty(idValue))
		{
			return string.Empty;
		}
		return idValue.TrimStart(TOKENOPEN).TrimEnd(TOKENCLOSE);
	}

	internal static Dictionary<string, List<KeyValuePair<string, string>>> ParseTaxonomyProperty(string managedPropertyValue)
	{
		string[] array = null;
		Dictionary<string, List<KeyValuePair<string, string>>> dictionary = new Dictionary<string, List<KeyValuePair<string, string>>>();
		string text = "None";
		if (managedPropertyValue.IndexOf(';') >= 0)
		{
			array = managedPropertyValue.Split(new char[1] { ';' }, StringSplitOptions.None);
			text = ";";
		}
		else if (managedPropertyValue.IndexOf("   ", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			array = managedPropertyValue.Split(new string[1] { "   " }, StringSplitOptions.None);
			text = "3-spaces";
		}
		else if (newLineDelimiter.IsMatch(managedPropertyValue))
		{
			array = newLineDelimiter.Split(managedPropertyValue);
			text = "2+-newlines";
		}
		else
		{
			array = managedPropertyValue.Split(new char[1] { ' ' }, StringSplitOptions.None);
			text = "1-space";
		}
		ULS.SendTraceTag(1864645u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SearchUtilities.ParseTaxonomyProperty: Parsed Taxonomy search value {0} on delimiter {1}", managedPropertyValue, text);
		if (array != null)
		{
			string text2 = string.Empty;
			string key = string.Empty;
			string text3 = string.Empty;
			string[] array2 = array;
			foreach (string text4 in array2)
			{
				string[] array3 = text4.Split(new char[1] { '|' }, StringSplitOptions.None);
				if (array3.Length >= 2)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						dictionary[text2].Add(new KeyValuePair<string, string>(key, text3));
						text2 = (key = (text3 = string.Empty));
					}
					if (TaxonomyValuePrefixes.Contains(array3[0]))
					{
						text2 = array3[0];
						if (!dictionary.ContainsKey(text2))
						{
							dictionary[text2] = new List<KeyValuePair<string, string>>();
						}
						int num = ((!(text2 == TaxonomyLabelValuePrefix)) ? 1 : 2);
						key = array3[1].Substring(num, checked(array3[1].Length - num));
						text3 = ((array3.Length == 3) ? array3[2] : string.Empty);
					}
					else
					{
						ULS.SendTraceTag(1864646u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "SearchUtilities.ParseTaxonomyProperty: Unexpected data when parsing individual term information in Taxonomy search value {0}", managedPropertyValue);
					}
				}
				else
				{
					text3 = text3 + " " + text4;
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				dictionary[text2].Add(new KeyValuePair<string, string>(key, text3));
			}
		}
		return dictionary;
	}

	internal static string GetFieldManagedPropertyName(SPField fld, bool filterQueryableProperties = true)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (fld == null || fld.Hidden)
		{
			return string.Empty;
		}
		if (DefaultPKeyMappings.ContainsKey(fld.InternalName))
		{
			return DefaultPKeyMappings[fld.InternalName];
		}
		bool flag = fld.TypeAsString == "TaxonomyFieldType" || fld.TypeAsString == "TaxonomyFieldTypeMulti";
		string text = AutoCreatedPropertyUtils.HexToUnicodeString(fld.InternalName);
		if (flag)
		{
			string empty = string.Empty;
			empty = (CatalogConnectionManager.CatalogImprovementKillSwitchIsActivated ? "ows_taxid_" : "ows_taxId_");
			return AutoCreatedPropertyUtils.CrawledPropertyNameToManagedPropertyName(empty + text);
		}
		string text2 = default(string);
		bool flag2 = default(bool);
		if (AutoCreatedPropertyUtils.IsAutoDiscoveredField(text, ((object)fld.Type).ToString(), fld.TypeAsString, ref text2, ref flag2) && (flag2 || !filterQueryableProperties))
		{
			string text3 = AutoCreatedPropertyUtils.InternalNameToCrawledPropertyName("ows_" + text2);
			return AutoCreatedPropertyUtils.CrawledPropertyNameToManagedPropertyName(text3);
		}
		return string.Empty;
	}
}
