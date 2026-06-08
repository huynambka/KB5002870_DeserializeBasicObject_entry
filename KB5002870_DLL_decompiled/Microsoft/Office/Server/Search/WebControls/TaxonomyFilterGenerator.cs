using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TaxonomyFilterGenerator : RefinementFilterGenerator
{
	private const char MetadataInfoSeperator = '|';

	private const string MetadataFieldSeperator = ";#";

	private const string _FilterType = "Microsoft.Office.Server.Search.WebControls.TaxonomyFilterGenerator";

	private static char[] managedPropertyBadCharacters;

	private List<string> _PreConfiguredFilter;

	private string _QueryString;

	private bool _ShowTaggingControl;

	private List<MetadataInfo> _MetadataResults;

	private List<MetadataInfo> _SocialTagResults;

	private bool _HasResult;

	private Dictionary<string, string> _titleToConfigIdMap = new Dictionary<string, string>();

	public new static string FilterType => "Microsoft.Office.Server.Search.WebControls.TaxonomyFilterGenerator";

	private static char[] ManagedPropertyBadCharacters
	{
		get
		{
			if (managedPropertyBadCharacters == null)
			{
				managedPropertyBadCharacters = PopulateBadCharacters();
			}
			return managedPropertyBadCharacters;
		}
	}

	internal bool IsFastSearch
	{
		get
		{
			if (base.ParentRefinementManager != null && base.ParentRefinementManager.Runtime != null)
			{
				return base.ParentRefinementManager.Runtime is FASTSearchRuntime;
			}
			return false;
		}
	}

	public TaxonomyFilterGenerator()
	{
	}

	public TaxonomyFilterGenerator(RefinementManager parentRefMngr, List<FilterCategory> filterCategories)
	{
		base.ParentRefinementManager = parentRefMngr;
		SetRelevantFilterCategories(filterCategories, FilterType);
	}

	public static string ConstructQueryString(string propertyId, string value, bool includeDescendents)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (includeDescendents)
		{
			stringBuilder.Append(propertyId);
		}
		else
		{
			stringBuilder.Append(GetIdForExcludeDescendents(propertyId));
		}
		stringBuilder.Append('=');
		stringBuilder.Append(value);
		return stringBuilder.ToString();
	}

	private static string ProcessInternalName(string originalName)
	{
		string[] array = originalName.Split(ManagedPropertyBadCharacters, StringSplitOptions.RemoveEmptyEntries);
		return string.Concat(array);
	}

	private static char[] PopulateBadCharacters()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(":;,()[]{}%$_+!*=&?@#\\~ '\"<>|`^");
		for (int i = 0; i < 33; i++)
		{
			stringBuilder.Append((char)i);
		}
		for (int j = 128; j < 161; j++)
		{
			stringBuilder.Append((char)j);
		}
		for (int k = 8192; k < 8304; k++)
		{
			stringBuilder.Append((char)k);
		}
		for (int l = 65280; l < 65296; l++)
		{
			stringBuilder.Append((char)l);
		}
		for (int m = 65306; m < 65312; m++)
		{
			stringBuilder.Append((char)m);
		}
		return stringBuilder.ToString().ToCharArray();
	}

	private static bool IsAllTagFilter(string filterName)
	{
		if (!string.Equals("owstaxId" + filterName, "owstaxIdMetadataAllTagsInfo", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(filterName, "socialtagId", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static bool IsIncludeDescendants(string Id)
	{
		return false;
	}

	private static string GetIdForExcludeDescendents(string Id)
	{
		return Id;
	}

	private static Guid DecodeBase64EncodedGuid(string base64Guid)
	{
		return new Guid(Convert.FromBase64String(base64Guid));
	}

	public static List<MetadataInfo> ParseMetadataProperty(string compressedPropertyValue, long count)
	{
		List<MetadataInfo> list = new List<MetadataInfo>();
		string[] array = compressedPropertyValue.Split(new string[1] { ";#" }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('|');
			if (array2.Length == 6)
			{
				MetadataInfo metadataInfo = new MetadataInfo();
				metadataInfo.ColumnInternalName = ProcessInternalName(array2[0]);
				metadataInfo.ColumnDisplayName = array2[1];
				try
				{
					metadataInfo.TermStoreId = DecodeBase64EncodedGuid(array2[2]);
					metadataInfo.TermSetId = DecodeBase64EncodedGuid(array2[3]);
					metadataInfo.TermId = new Guid(array2[4].Substring(1));
				}
				catch (FormatException)
				{
					break;
				}
				metadataInfo.CurrentLabel = array2[5];
				metadataInfo.Count = count;
				list.Add(metadataInfo);
			}
		}
		return list;
	}

	public static List<MetadataInfo> ParseSocialTagProperty(string compressedPropertyValue, long count)
	{
		List<MetadataInfo> list = new List<MetadataInfo>();
		string[] array = compressedPropertyValue.Split(new string[1] { ";#" }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('|');
			if (array2.Length == 6)
			{
				MetadataInfo metadataInfo = new MetadataInfo();
				metadataInfo.ColumnInternalName = "socialtagId";
				metadataInfo.ColumnDisplayName = "Tags";
				try
				{
					metadataInfo.TermStoreId = new Guid(array2[2]);
					metadataInfo.TermSetId = Guid.Empty;
					metadataInfo.TermId = new Guid(array2[4]);
				}
				catch (FormatException)
				{
					break;
				}
				metadataInfo.CurrentLabel = array2[5];
				metadataInfo.Count = count;
				list.Add(metadataInfo);
			}
		}
		return list;
	}

	public override List<XmlElement> GetRefinement(Dictionary<string, Dictionary<string, RefinementDataElement>> refinedData, XmlDocument filterXml, int maxFilterCats)
	{
		if (!_IsInitialized)
		{
			ULS.SendTraceTag(1684943728u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "This generator hasn't yet been initialized with filter categories info.");
			return null;
		}
		if (filterXml == null)
		{
			ULS.SendTraceTag(1684943729u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "The refinement filter XML document, which stores the resulting filters, is null.");
			return null;
		}
		if (refinedData == null)
		{
			ULS.SendTraceTag(1684943730u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Trying to get refinement filters while there is no refinement data available yet.");
			return null;
		}
		if (base.NumberOfCharsToDisplay <= 0)
		{
			ULS.SendTraceTag(1684943731u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "NumberOfCharsToDisplay is less than or equal to 0.");
			return null;
		}
		List<XmlElement> list = new List<XmlElement>();
		_MetadataResults = new List<MetadataInfo>();
		_SocialTagResults = new List<MetadataInfo>();
		if (refinedData.Count > 0)
		{
			_HasResult = true;
		}
		bool flag = ParseQueryStringFilters();
		if (!_HasResult && !flag)
		{
			return null;
		}
		_ShowTaggingControl = base.ParentRefinementManager.HasMoreResults();
		int num = 0;
		ParseRefinementData(refinedData);
		ParsePreConfiguredFilters();
		FilterCategory filterCategory = null;
		FilterCategory filterCategory2 = null;
		bool includeAutoFilters = false;
		foreach (FilterCategory category in _Categories)
		{
			if (category.Title.Equals(StringResourceManager.GetString(LocStringId.RefinementPanel_OOBConfig_Tags), StringComparison.InvariantCultureIgnoreCase))
			{
				filterCategory = category;
			}
			else if (category.Title.Equals("Managed Metadata Columns"))
			{
				filterCategory2 = category;
				includeAutoFilters = true;
			}
			else
			{
				filterCategory2 = category;
			}
		}
		if (_HasResult && filterCategory2 != null)
		{
			List<XmlElement> list2 = CreateMetadataColumnFilters(filterXml, _MetadataResults, maxFilterCats, filterCategory2, includeAutoFilters);
			list.AddRange(list2);
			num += list2.Count;
		}
		if (filterCategory != null)
		{
			XmlElement xmlElement = CreateTagsColumnFilters(filterXml, filterCategory);
			if (xmlElement != null && xmlElement.ChildNodes.Count > 1)
			{
				list.Add(xmlElement);
				num++;
			}
		}
		return list;
	}

	private XmlElement CreateFilterResultElement(XmlDocument filterXml, string filterId, string displayName, FilterCategory filterCategory, string mappedProperties, SortedList<FilterCountName, MetadataFilterValue> filterValueList, string associateTermSets)
	{
		if (filterValueList == null || filterValueList.Count == 0)
		{
			return null;
		}
		string text = string.Format("{0}_{1}", "Metadata", filterId);
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Replace('-', '_');
		}
		XmlElement xmlElement = filterXml.CreateElement("FilterCategory");
		xmlElement.SetAttribute("Id", text);
		xmlElement.SetAttribute("ConfigId", GetConfigId(filterId));
		xmlElement.SetAttribute("Type", filterCategory.FilterType);
		xmlElement.SetAttribute("DisplayName", RefinementFilterGenerator.TruncatedString(displayName, base.NumberOfCharsToDisplay));
		xmlElement.SetAttribute("ManagedProperty", mappedProperties);
		xmlElement.SetAttribute("ShowMoreLink", filterCategory.ShowMoreLink);
		xmlElement.SetAttribute("MoreLinkText", filterCategory.MoreLinkText);
		xmlElement.SetAttribute("LessLinkText", filterCategory.LessLinkText);
		xmlElement.SetAttribute("ShowCounts", filterCategory.ShowCounts);
		XmlElement xmlElement2 = filterXml.CreateElement("Filters");
		XmlElement xmlElement3 = filterXml.CreateElement("MoreFilters");
		if (filterValueList.Values[0].TermInfoList.Count == 0)
		{
			return null;
		}
		string text2 = "";
		text2 = ((!(filterId == "Tags")) ? filterValueList.Values[0].TermInfoList[0].ColumnInternalName : "Tags");
		XmlElement newChild = CreateFilterValueElement(filterXml, isAllValue: true, string.Format(StringResourceManager.GetString(LocStringId.RefinementPanel_FilterValue_All_Text), displayName), null, text2);
		xmlElement2.AppendChild(newChild);
		int num = 0;
		for (int i = 0; i < filterValueList.Count; i++)
		{
			if (!filterValueList.Values[i].TermInfoList[0].Persist)
			{
				continue;
			}
			if (!_HasResult)
			{
				text2 = filterValueList.Values[i].TermInfoList[0].ColumnInternalName;
				if (IsAllTagFilter(text2))
				{
					text2 = "Tags";
				}
			}
			newChild = CreateFilterValueElement(filterXml, isAllValue: false, filterValueList.Values[i].Name, filterValueList.Values[i], text2);
			if (newChild != null)
			{
				xmlElement2.AppendChild(newChild);
				num++;
			}
		}
		int num2 = 0;
		for (int j = 0; j < filterValueList.Count; j++)
		{
			if (filterValueList.Values[j].TermInfoList[0].Persist)
			{
				continue;
			}
			newChild = CreateFilterValueElement(filterXml, isAllValue: false, filterValueList.Values[j].Name, filterValueList.Values[j], text2);
			if (newChild == null)
			{
				continue;
			}
			if (num2 < filterCategory.NumberOfFiltersToDisplay - num)
			{
				xmlElement2.AppendChild(newChild);
			}
			else
			{
				if (num2 >= filterCategory.MaxNumberOfFilters)
				{
					_ShowTaggingControl = true;
					break;
				}
				xmlElement3.AppendChild(newChild);
			}
			num2++;
		}
		if (IsFastSearch)
		{
			xmlElement.SetAttribute("ShowTaggingControl", "false");
		}
		else
		{
			xmlElement.SetAttribute("ShowTaggingControl", _ShowTaggingControl.ToString().ToLowerInvariant());
		}
		if (xmlElement2.ChildNodes.Count > 1)
		{
			xmlElement.AppendChild(xmlElement2);
		}
		if (xmlElement3.ChildNodes.Count >= 1)
		{
			xmlElement.AppendChild(xmlElement3);
		}
		XmlElement xmlElement4 = filterXml.CreateElement("CustomData");
		XmlElement xmlElement5 = filterXml.CreateElement("AssociateTermSets");
		xmlElement5.InnerXml = associateTermSets;
		xmlElement4.AppendChild(xmlElement5);
		XmlElement xmlElement6 = filterXml.CreateElement("EscapedDisplayName");
		xmlElement6.InnerText = (string.IsNullOrEmpty(displayName) ? "" : Regex.Escape(displayName));
		xmlElement4.AppendChild(xmlElement6);
		xmlElement.AppendChild(xmlElement4);
		return xmlElement;
	}

	private XmlElement CreateFilterValueElement(XmlDocument filterXml, bool isAllValue, string value, MetadataFilterValue filterValue, string filterInternalName)
	{
		XmlElement xmlElement = filterXml.CreateElement("Filter");
		XmlElement xmlElement2 = filterXml.CreateElement("Value");
		if (value.Length <= base.NumberOfCharsToDisplay)
		{
			xmlElement2.InnerText = value;
			xmlElement.AppendChild(xmlElement2);
		}
		else
		{
			xmlElement2.InnerText = string.Format(StringResourceManager.GetString(LocStringId.RefinementPanel_TruncatedFilterValue_StringFormat), value.Substring(0, base.NumberOfCharsToDisplay));
			xmlElement.AppendChild(xmlElement2);
			xmlElement2 = filterXml.CreateElement("Tooltip");
			xmlElement2.InnerText = value;
			xmlElement.AppendChild(xmlElement2);
		}
		if (xmlElement2.InnerText.Length <= 0)
		{
			return null;
		}
		string text = null;
		text = ((!isAllValue) ? GetUrl(filterInternalName, filterValue, out var url) : GetUrl(filterInternalName, null, out url));
		if (string.IsNullOrEmpty(url))
		{
			return null;
		}
		xmlElement2 = filterXml.CreateElement("Url");
		xmlElement2.InnerText = url;
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = filterXml.CreateElement("Selection");
		xmlElement2.InnerText = text;
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = filterXml.CreateElement("Count");
		xmlElement2.InnerText = (isAllValue ? string.Empty : filterValue.Count.ToString(CultureInfo.InvariantCulture));
		xmlElement.AppendChild(xmlElement2);
		return xmlElement;
	}

	private Dictionary<string, Dictionary<Guid, MetadataInfo>> MergeMetadataInfo(List<MetadataInfo> metadataInfoList, out long totalHits)
	{
		totalHits = 0L;
		if (metadataInfoList == null)
		{
			ULS.SendTraceTag(1684943732u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "TaxonomyFilterGenerator does not find any eligible filter results.");
			return null;
		}
		Dictionary<string, Dictionary<Guid, MetadataInfo>> dictionary = new Dictionary<string, Dictionary<Guid, MetadataInfo>>();
		Dictionary<string, Dictionary<string, long>> dictionary2 = new Dictionary<string, Dictionary<string, long>>();
		List<MetadataInfo> list = new List<MetadataInfo>();
		foreach (MetadataInfo metadataInfo in metadataInfoList)
		{
			string columnInternalName = metadataInfo.ColumnInternalName;
			totalHits += metadataInfo.Count;
			if (dictionary.ContainsKey(columnInternalName))
			{
				if (dictionary[columnInternalName].ContainsKey(metadataInfo.TermId))
				{
					dictionary[columnInternalName][metadataInfo.TermId].Count += metadataInfo.Count;
					if (!metadataInfo.Persist)
					{
						dictionary[columnInternalName][metadataInfo.TermId].CurrentLabel = metadataInfo.CurrentLabel;
					}
					else
					{
						dictionary[columnInternalName][metadataInfo.TermId].Persist = true;
					}
					list.Add(metadataInfo);
				}
				else
				{
					dictionary[columnInternalName].Add(metadataInfo.TermId, metadataInfo);
				}
				if (!string.IsNullOrEmpty(metadataInfo.ColumnDisplayName))
				{
					if (dictionary2[columnInternalName].ContainsKey(metadataInfo.ColumnDisplayName))
					{
						dictionary2[columnInternalName][metadataInfo.ColumnDisplayName] += metadataInfo.Count;
					}
					else
					{
						dictionary2[columnInternalName].Add(metadataInfo.ColumnDisplayName, metadataInfo.Count);
					}
				}
			}
			else
			{
				Dictionary<Guid, MetadataInfo> dictionary3 = new Dictionary<Guid, MetadataInfo>();
				dictionary3.Add(metadataInfo.TermId, metadataInfo);
				dictionary.Add(columnInternalName, dictionary3);
				Dictionary<string, long> dictionary4 = new Dictionary<string, long>();
				if (!string.IsNullOrEmpty(metadataInfo.ColumnDisplayName))
				{
					dictionary4.Add(metadataInfo.ColumnDisplayName, metadataInfo.Count);
				}
				else
				{
					dictionary4.Add(string.Empty, metadataInfo.Count);
				}
				dictionary2.Add(columnInternalName, dictionary4);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			metadataInfoList.Remove(list[i]);
		}
		foreach (string key in dictionary2.Keys)
		{
			int num = 0;
			string text = null;
			foreach (string key2 in dictionary2[key].Keys)
			{
				if (dictionary2[key][key2] > num)
				{
					text = key2;
				}
			}
			foreach (MetadataInfo value in dictionary[key].Values)
			{
				if (value.ColumnDisplayName == null || !value.ColumnDisplayName.Equals(text))
				{
					value.ColumnDisplayName = text;
				}
			}
		}
		return dictionary;
	}

	private List<XmlElement> CreateMetadataColumnFilters(XmlDocument filterXml, List<MetadataInfo> filterValue, int maxFilterCats, FilterCategory fc, bool includeAutoFilters)
	{
		if (filterValue == null)
		{
			ULS.SendTraceTag(1684943733u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "The taxonomy refinement filter value is null.");
			return null;
		}
		int num = 0;
		long totalHits = 0L;
		Dictionary<string, Dictionary<Guid, MetadataInfo>> dictionary = MergeMetadataInfo(filterValue, out totalHits);
		List<string> list = new List<string>();
		SortedList<FilterCountName, string> sortedList = new SortedList<FilterCountName, string>();
		foreach (string key in dictionary.Keys)
		{
			if (num >= maxFilterCats)
			{
				break;
			}
			if (key.Equals("TaxKeyword", StringComparison.InvariantCultureIgnoreCase))
			{
				continue;
			}
			if (IsPreConfiguredFilter(key))
			{
				list.Add(key);
				RemoveMetadataFilter(key);
				num++;
			}
			else if (IsQueryStringFilter(key))
			{
				list.Add(key);
				RemoveMetadataFilter(key);
				num++;
			}
			else
			{
				if (!includeAutoFilters)
				{
					continue;
				}
				GalculateFilterRank(dictionary[key], totalHits, out var rank, out var count);
				if (count >= fc.MetadataThreshold)
				{
					try
					{
						sortedList.Add(new FilterCountName(rank, key), key);
						num++;
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(1684943734u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "There are duplicate filter name when creating metadata column filters.");
					}
					while (sortedList.Count > maxFilterCats - num)
					{
						sortedList.RemoveAt(0);
						num--;
					}
				}
			}
		}
		int count2 = sortedList.Count;
		for (int i = 0; i < count2; i++)
		{
			list.Add(sortedList.Values[i]);
		}
		List<XmlElement> list2 = new List<XmlElement>();
		foreach (string item in list)
		{
			string associateTermSets;
			string displayName;
			SortedList<FilterCountName, MetadataFilterValue> filterValueList = PickFilterDisplayValue(dictionary[item], isTagsFilter: false, out associateTermSets, out displayName);
			XmlElement xmlElement = CreateFilterResultElement(filterXml, item, displayName, fc, TaxonomyFilterConstants.GetMetadataRetrievableProperty(this), filterValueList, associateTermSets);
			if (xmlElement != null && xmlElement.ChildNodes.Count > 0)
			{
				list2.Add(xmlElement);
			}
			RemoveMetadataFilter(item);
		}
		return list2;
	}

	private XmlElement CreateTagsColumnFilters(XmlDocument filterXml, FilterCategory filterCategory)
	{
		Dictionary<Guid, MetadataInfo> dictionary = new Dictionary<Guid, MetadataInfo>();
		foreach (MetadataInfo metadataResult in _MetadataResults)
		{
			if (dictionary.ContainsKey(metadataResult.TermId))
			{
				dictionary[metadataResult.TermId].Count += metadataResult.Count;
				if (!metadataResult.Persist)
				{
					dictionary[metadataResult.TermId].CurrentLabel = metadataResult.CurrentLabel;
				}
				else
				{
					dictionary[metadataResult.TermId].Persist = true;
				}
			}
			else
			{
				dictionary.Add(metadataResult.TermId, metadataResult);
			}
		}
		foreach (MetadataInfo socialTagResult in _SocialTagResults)
		{
			if (dictionary.ContainsKey(socialTagResult.TermId))
			{
				dictionary[socialTagResult.TermId].Count += socialTagResult.Count;
				if (!socialTagResult.Persist)
				{
					dictionary[socialTagResult.TermId].CurrentLabel = socialTagResult.CurrentLabel;
				}
				else
				{
					dictionary[socialTagResult.TermId].Persist = true;
				}
			}
			else
			{
				dictionary.Add(socialTagResult.TermId, socialTagResult);
			}
		}
		string associateTermSets;
		string displayName;
		SortedList<FilterCountName, MetadataFilterValue> filterValueList = PickFilterDisplayValue(dictionary, isTagsFilter: true, out associateTermSets, out displayName);
		return CreateFilterResultElement(filterXml, "Tags", StringResourceManager.GetString(LocStringId.RefinementPanel_OOBConfig_Tags), filterCategory, TaxonomyFilterConstants.GetMetadataRetrievableProperty(this), filterValueList, string.Empty);
	}

	private void RemoveMetadataFilter(string columnInternalName)
	{
		if (_MetadataResults == null)
		{
			ULS.SendTraceTag(1684943735u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "TaxonomyFilterGenerator try to remove metdata filter when there aren't any.");
			return;
		}
		for (int i = 0; i < _MetadataResults.Count; i++)
		{
			if (_MetadataResults[i].ColumnInternalName.Equals(columnInternalName, StringComparison.InvariantCultureIgnoreCase))
			{
				_MetadataResults.RemoveAt(i--);
			}
		}
	}

	private void GalculateFilterRank(Dictionary<Guid, MetadataInfo> filter, long totalRsltCnt, out long rank, out long count)
	{
		rank = totalRsltCnt + 1;
		count = 0L;
		foreach (Guid key in filter.Keys)
		{
			count += filter[key].Count;
			rank *= filter[key].Count + 1;
		}
		rank *= totalRsltCnt - count + 1;
	}

	private SortedList<FilterCountName, MetadataFilterValue> PickFilterDisplayValue(Dictionary<Guid, MetadataInfo> filterList, bool isTagsFilter, out string associateTermSets, out string displayName)
	{
		associateTermSets = string.Empty;
		displayName = string.Empty;
		if (filterList == null)
		{
			ULS.SendTraceTag(1684943736u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "TaxonomyFilterGenerator: There are no value for the filter");
			return null;
		}
		Dictionary<string, MetadataFilterValue> dictionary = new Dictionary<string, MetadataFilterValue>();
		Dictionary<Guid, Guid> dictionary2 = new Dictionary<Guid, Guid>();
		foreach (MetadataInfo value in filterList.Values)
		{
			if (string.IsNullOrEmpty(displayName))
			{
				displayName = value.ColumnDisplayName;
			}
			_ = value.TermSetId;
			if (!dictionary2.ContainsKey(value.TermSetId))
			{
				dictionary2.Add(value.TermSetId, value.TermStoreId);
			}
			string currentLabel = value.CurrentLabel;
			string text = currentLabel.ToUpperInvariant();
			if (IsFastSearch)
			{
				while (dictionary.ContainsKey(text))
				{
					text += " ";
				}
			}
			if (!dictionary.ContainsKey(text))
			{
				dictionary.Add(text, new MetadataFilterValue(currentLabel));
			}
			else if (value.Persist)
			{
				dictionary[text].TermInfoList[0].Persist = true;
			}
			dictionary[text].TermInfoList.Add(value);
		}
		SortedList<FilterCountName, MetadataFilterValue> sortedList = new SortedList<FilterCountName, MetadataFilterValue>(dictionary.Count);
		foreach (string key2 in dictionary.Keys)
		{
			FilterCountName key = new FilterCountName(dictionary[key2].Count, key2);
			try
			{
				sortedList.Add(key, dictionary[key2]);
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1684943737u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "TaxonomyFilterGenerator: there are duplicate value for filter {0}.", displayName);
			}
		}
		if (!isTagsFilter)
		{
			string text2 = string.Empty;
			string text3 = string.Empty;
			foreach (Guid key3 in dictionary2.Keys)
			{
				if (!(key3 == Guid.Empty))
				{
					if (string.IsNullOrEmpty(text2))
					{
						text2 = key3.ToString();
						text3 = dictionary2[key3].ToString();
					}
					else
					{
						text2 = text2 + ';' + key3.ToString();
						text3 = text3 + ';' + dictionary2[key3].ToString();
					}
				}
			}
			associateTermSets = text3 + "|" + text2;
		}
		return sortedList;
	}

	private void ParseRefinementData(Dictionary<string, Dictionary<string, RefinementDataElement>> refinedData)
	{
		foreach (string key in refinedData.Keys)
		{
			if (key.Equals(TaxonomyFilterConstants.GetMetadataRetrievableProperty(this), StringComparison.OrdinalIgnoreCase))
			{
				foreach (RefinementDataElement value in refinedData[key].Values)
				{
					_MetadataResults.AddRange(ParseMetadataProperty(value.FilterDisplayValue, value.FilterValueCount));
				}
			}
			else
			{
				if (!key.Equals("popularsocialtags", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				foreach (RefinementDataElement value2 in refinedData[key].Values)
				{
					_SocialTagResults.AddRange(ParseSocialTagProperty(value2.FilterDisplayValue, value2.FilterValueCount));
				}
			}
		}
	}

	private void ParsePreConfiguredFilters()
	{
		_PreConfiguredFilter = new List<string>();
		foreach (FilterCategory category in _Categories)
		{
			if (!category.Title.Equals("Managed Metadata Columns", StringComparison.InvariantCultureIgnoreCase) && !category.Title.Equals("Tags", StringComparison.InvariantCultureIgnoreCase))
			{
				_PreConfiguredFilter.Add(category.Title);
			}
			if (!_titleToConfigIdMap.ContainsKey(category.Title.ToUpperInvariant()))
			{
				_titleToConfigIdMap.Add(category.Title.ToUpperInvariant(), category.Id);
			}
		}
	}

	private bool ParseQueryStringFilters()
	{
		bool result = false;
		string rawUrl = HttpContext.Current.Request.RawUrl;
		IUrlBuilder urlBuilder = WebPartPlatform.Current.CreateUrlBuilder(rawUrl.Split('?')[0]);
		urlBuilder.CopyAllParams();
		_QueryString = urlBuilder.GetParam("r");
		_QueryString = (string.IsNullOrEmpty(_QueryString) ? string.Empty : _QueryString);
		MatchCollection matchCollection = new Regex("owstaxId\"?(?<filter>[^=\"]+)\"?=#0?(?<guid>[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})(:\"(?<label>[^\"]*)\")?").Matches(_QueryString);
		foreach (Match item in matchCollection)
		{
			GroupCollection groups = item.Groups;
			AddQueryStringFilter(groups["filter"].Value, groups["guid"].Value, groups["label"].Value);
			if (!string.IsNullOrEmpty(groups["label"].Value))
			{
				result = true;
			}
		}
		matchCollection = new Regex("socialtagId=(?<guid>[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})").Matches(_QueryString);
		foreach (Match item2 in matchCollection)
		{
			GroupCollection groups2 = item2.Groups;
			AddQueryStringFilter("socialtagId", groups2["guid"].Value, "");
		}
		return result;
	}

	private void AddQueryStringFilter(string filterName, string guid, string label)
	{
		MetadataInfo metadataInfo = new MetadataInfo();
		metadataInfo.Persist = true;
		try
		{
			metadataInfo.TermId = new Guid(guid);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(1718563632u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "The query string filter {0} contains invalid guid", filterName);
			return;
		}
		metadataInfo.ColumnInternalName = filterName;
		metadataInfo.Count = 0L;
		metadataInfo.CurrentLabel = label;
		if (IsAllTagFilter(filterName))
		{
			_SocialTagResults.Add(metadataInfo);
		}
		else
		{
			_MetadataResults.Add(metadataInfo);
		}
	}

	private bool IsPreConfiguredFilter(string filterName)
	{
		if (_PreConfiguredFilter != null)
		{
			foreach (string item in _PreConfiguredFilter)
			{
				if (filterName.Equals(item, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsQueryStringFilter(string filterName)
	{
		if (_QueryString != null)
		{
			string str = "owstaxId" + filterName;
			try
			{
				if (Regex.IsMatch(_QueryString, Regex.Escape(str) + "\"?[:=]", RegexOptions.IgnoreCase))
				{
					return true;
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(307611u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, ex.GetType().ToString());
			}
		}
		return false;
	}

	private string GetConfigId(string columnInternalName)
	{
		if (_titleToConfigIdMap.ContainsKey(columnInternalName.ToUpperInvariant()))
		{
			return _titleToConfigIdMap[columnInternalName.ToUpperInvariant()];
		}
		if (_titleToConfigIdMap.ContainsKey("Managed Metadata Columns".ToUpperInvariant()))
		{
			return _titleToConfigIdMap["Managed Metadata Columns".ToUpperInvariant()];
		}
		ULS.SendTraceTag(1731291703u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "The column {0} does not have matching category", columnInternalName);
		return null;
	}

	protected string GetUrl(string filterName, MetadataFilterValue filterInfo, out string url)
	{
		url = null;
		if (filterName == null)
		{
			return string.Empty;
		}
		string result = string.Empty;
		string text = ((!(filterName == "Tags")) ? ("\"owstaxId" + filterName + "\"") : "owstaxIdMetadataAllTagsInfo");
		string rawUrl = HttpContext.Current.Request.RawUrl;
		IUrlBuilder urlBuilder = WebPartPlatform.Current.CreateUrlBuilder(rawUrl.Split('?')[0]);
		urlBuilder.CopyAllParams();
		string param = urlBuilder.GetParam("r");
		param = ((param == null) ? string.Empty : param);
		if (filterInfo == null)
		{
			string pattern = (IsFastSearch ? $"{Regex.Escape(text)}[:=][0-9a-zA-Z]+=*" : $"{Regex.Escape(text)}[:=]#?0?[0-9a-fA-F]{{8}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{12}}(:\"[^\"]*\")?");
			int length = param.Length;
			try
			{
				Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
				param = regex.Replace(param, string.Empty);
				if (filterName == "Tags")
				{
					pattern = (IsFastSearch ? string.Format("{0}[:=][0-9a-zA-Z]+=*", "socialtagId") : string.Format("{0}[:=]#?0?[0-9a-fA-F]{{8}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{12}}(:\"[^\"]*\")?", "socialtagId"));
					regex = new Regex(pattern, RegexOptions.IgnoreCase);
					param = regex.Replace(param, string.Empty);
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(307612u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, ex.GetType().ToString());
			}
			result = ((param.Length != length) ? "Deselected" : "Implied");
		}
		else
		{
			LinkedList<string> linkedList = new LinkedList<string>();
			int num = -1;
			string text2 = null;
			string text3 = null;
			string text4 = param;
			foreach (MetadataInfo termInfo in filterInfo.TermInfoList)
			{
				bool flag = termInfo.ColumnInternalName.Equals("socialtagId", StringComparison.OrdinalIgnoreCase);
				bool flag2 = filterName.Equals("Tags", StringComparison.OrdinalIgnoreCase);
				if (IsFastSearch)
				{
					text2 = (text3 = text + "=" + termInfo.GetToken(flag, flag2));
				}
				else if (flag)
				{
					text2 = "socialtagId=" + termInfo.TermId.ToString();
					text3 = text2;
				}
				else if (flag2)
				{
					text3 = "owstaxIdMetadataAllTagsInfo=#0" + termInfo.TermId.ToString();
					text2 = text3 + ":\"" + termInfo.CurrentLabel + "\"";
				}
				else
				{
					text3 = text + "=#" + termInfo.TermId.ToString();
					text2 = text3 + ":\"" + termInfo.CurrentLabel + "\"";
				}
				if (param.Contains(text3))
				{
					num = text4.IndexOf(text2, StringComparison.OrdinalIgnoreCase);
					int num2 = 0;
					if (num >= 0)
					{
						num2 = text2.Length;
					}
					else
					{
						num = text4.IndexOf(text3, StringComparison.OrdinalIgnoreCase);
						num2 = text3.Length;
					}
					text4 = text4.Remove(num, num2);
					result = "Selected";
					linkedList.Clear();
				}
				else
				{
					linkedList.AddFirst(text2);
					result = "Deselected";
				}
			}
			foreach (string item in linkedList)
			{
				text4 = text4 + " " + item;
			}
			param = text4;
		}
		urlBuilder.RemoveParam(SearchWPCommon.m_csQIStartAtArr[0]);
		urlBuilder.RemoveParam("r");
		urlBuilder.SetParam("r", param.Trim());
		url = urlBuilder.URL;
		if (url.Length > 2048)
		{
			url = null;
		}
		return result;
	}
}
