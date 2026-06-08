using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ManagedPropertyFilterGenerator : RefinementFilterGenerator
{
	protected class RefinementFilterCountComparer : IComparer
	{
		int IComparer.Compare(object left, object right)
		{
			if (left == null || right == null)
			{
				throw new InvalidOperationException();
			}
			KeyValuePair<string, RefinementDataElement> keyValuePair = (KeyValuePair<string, RefinementDataElement>)left;
			long num = ((KeyValuePair<string, RefinementDataElement>)right).Value.FilterValueCount - keyValuePair.Value.FilterValueCount;
			if (num <= 0)
			{
				if (num >= 0)
				{
					return 0;
				}
				return 1;
			}
			return -1;
		}
	}

	protected class RefinementFilterCountReverseComparer : IComparer
	{
		int IComparer.Compare(object left, object right)
		{
			if (left == null || right == null)
			{
				throw new InvalidOperationException();
			}
			KeyValuePair<string, RefinementDataElement> keyValuePair = (KeyValuePair<string, RefinementDataElement>)left;
			long num = ((KeyValuePair<string, RefinementDataElement>)right).Value.FilterValueCount - keyValuePair.Value.FilterValueCount;
			if (num <= 0)
			{
				if (num >= 0)
				{
					return 0;
				}
				return -1;
			}
			return 1;
		}
	}

	protected class RefinementFilterStringComparer : IComparer
	{
		int IComparer.Compare(object left, object right)
		{
			if (left == null || right == null)
			{
				throw new InvalidOperationException();
			}
			KeyValuePair<string, RefinementDataElement> keyValuePair = (KeyValuePair<string, RefinementDataElement>)left;
			KeyValuePair<string, RefinementDataElement> keyValuePair2 = (KeyValuePair<string, RefinementDataElement>)right;
			return string.Compare(keyValuePair.Value.FilterDisplayValue, keyValuePair2.Value.FilterDisplayValue);
		}
	}

	protected class RefinementFilterStringReverseComparer : IComparer
	{
		int IComparer.Compare(object left, object right)
		{
			if (left == null || right == null)
			{
				throw new InvalidOperationException();
			}
			KeyValuePair<string, RefinementDataElement> keyValuePair = (KeyValuePair<string, RefinementDataElement>)left;
			return string.Compare(((KeyValuePair<string, RefinementDataElement>)right).Value.FilterDisplayValue, keyValuePair.Value.FilterDisplayValue);
		}
	}

	protected class RefinementFilterNumericComparer : IComparer
	{
		int IComparer.Compare(object left, object right)
		{
			if (left == null || right == null)
			{
				throw new InvalidOperationException();
			}
			KeyValuePair<string, RefinementDataElement> keyValuePair = (KeyValuePair<string, RefinementDataElement>)left;
			KeyValuePair<string, RefinementDataElement> keyValuePair2 = (KeyValuePair<string, RefinementDataElement>)right;
			double num = 0.0;
			double num2 = 0.0;
			try
			{
				num = float.Parse(keyValuePair.Value.FilterDisplayValue);
			}
			catch (Exception)
			{
				num = 0.0;
			}
			try
			{
				num2 = float.Parse(keyValuePair2.Value.FilterDisplayValue);
			}
			catch (Exception)
			{
				num2 = 0.0;
			}
			double num3 = num - num2;
			if (!(num3 > 0.0))
			{
				if (!(num3 < 0.0))
				{
					return 0;
				}
				return 1;
			}
			return -1;
		}
	}

	protected class RefinementFilterNumericReverseComparer : IComparer
	{
		int IComparer.Compare(object left, object right)
		{
			if (left == null || right == null)
			{
				throw new InvalidOperationException();
			}
			KeyValuePair<string, RefinementDataElement> keyValuePair = (KeyValuePair<string, RefinementDataElement>)left;
			KeyValuePair<string, RefinementDataElement> keyValuePair2 = (KeyValuePair<string, RefinementDataElement>)right;
			double num = 0.0;
			double num2 = 0.0;
			try
			{
				num = float.Parse(keyValuePair.Value.FilterDisplayValue);
			}
			catch (Exception)
			{
				num = 0.0;
			}
			try
			{
				num2 = float.Parse(keyValuePair2.Value.FilterDisplayValue);
			}
			catch (Exception)
			{
				num2 = 0.0;
			}
			double num3 = num - num2;
			if (!(num3 > 0.0))
			{
				if (!(num3 < 0.0))
				{
					return 0;
				}
				return -1;
			}
			return 1;
		}
	}

	internal const string FilterCategoryType = "Microsoft.Office.Server.Search.WebControls.ManagedPropertyFilterGenerator";

	internal const string FilterPatternFormat = "({0}(?<Operator>:|>|<|<=|>=|=)\"(?<FilterValue>([^\"]|\"\")*)\"(\\s|$))|({0}(?<Operator>:|>|<|<=|>=|=)(?<FilterValue>[^\\s]*)(\\s|$))";

	internal const string AndedFilterPatternFormat = "(((({0})(:|>|<|<=|>=|=)\"([^\"]|\"\")*\"))|((({0})(:|>|<|<=|>=|=)([^\\s]*))))((\\s+AND\\s+)(((({0})(:|>|<|<=|>=|=)\"([^\"]|\"\")*\"))|((({0})(:|>|<|<=|>=|=)([^\\s]*)))))*";

	internal IUrlBuilder _UrlBuilder;

	internal string _KeywordString;

	internal string _FilterString;

	private Dictionary<string, List<ManagedPropertyCustomFilter>> _CustomFilters = new Dictionary<string, List<ManagedPropertyCustomFilter>>();

	public new static string FilterType => "Microsoft.Office.Server.Search.WebControls.ManagedPropertyFilterGenerator";

	internal IUrlBuilder UrlBuilder
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			if (_UrlBuilder == null)
			{
				string rawUrl = HttpContext.Current.Request.RawUrl;
				_UrlBuilder = WebPartPlatform.Current.CreateUrlBuilder(rawUrl.Split('?')[0]);
				_UrlBuilder.CopyAllParams();
			}
			return _UrlBuilder;
		}
	}

	internal string KeywordString
	{
		get
		{
			if (_KeywordString == null)
			{
				_KeywordString = UrlBuilder.GetParam("k");
				if (string.IsNullOrEmpty(_KeywordString))
				{
					_KeywordString = string.Empty;
				}
				_KeywordString = _KeywordString.Trim();
			}
			return _KeywordString;
		}
	}

	internal string FilterString
	{
		get
		{
			if (_FilterString == null)
			{
				_FilterString = UrlBuilder.GetParam("r");
				if (string.IsNullOrEmpty(_FilterString))
				{
					_FilterString = string.Empty;
				}
				_FilterString = _FilterString.Trim();
			}
			return _FilterString;
		}
	}

	private bool IsFASTSearch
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

	public ManagedPropertyFilterGenerator()
	{
	}

	public ManagedPropertyFilterGenerator(RefinementManager parentRefMngr, List<FilterCategory> filterCategories)
	{
		base.ParentRefinementManager = parentRefMngr;
		SetRelevantFilterCategories(filterCategories, FilterType);
	}

	public List<ManagedPropertyCustomFilter> GetCustomFilters(string propName)
	{
		return GetCustomFilters(GetFilterCategory(propName));
	}

	private List<ManagedPropertyCustomFilter> GetCustomFilters(FilterCategory filterCat)
	{
		if (filterCat != null)
		{
			if (filterCat.CustomFiltersConfiguration != null && !filterCat.CustomFiltersConfiguration.IsEmpty)
			{
				ParseCustomFilterConfiguration(filterCat);
			}
			if (!_CustomFilters.ContainsKey(filterCat.Id))
			{
				return null;
			}
			return _CustomFilters[filterCat.Id];
		}
		return null;
	}

	public override Dictionary<string, string> GetCategoryConstraints(string propName)
	{
		FilterCategory filterCategory = GetFilterCategory(propName);
		if (filterCategory == null)
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(2);
		if (filterCategory.MaxNumberOfFilters > 0)
		{
			dictionary.Add("cutoff", $"{0}/{0}/{filterCategory.MaxNumberOfFilters}");
		}
		if (filterCategory.SortBy != null && filterCategory.SortDirection != null)
		{
			dictionary.Add("sort", $"{filterCategory.SortBy.ToLowerInvariant()}/{filterCategory.SortDirection.ToLowerInvariant()}");
		}
		return dictionary;
	}

	public FilterCategory GetFilterCategory(string propName)
	{
		foreach (FilterCategory category in _Categories)
		{
			if (category.MappedProperty.Equals(propName, StringComparison.OrdinalIgnoreCase))
			{
				return category;
			}
		}
		return null;
	}

	public override List<XmlElement> GetRefinement(Dictionary<string, Dictionary<string, RefinementDataElement>> refinedData, XmlDocument filterXml, int maxFilterCats)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "RefinementManager.GetRefinement(Dictionary<string, Dictionary<string, RefinementDataElement>>, XmlDocument, int)";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (!_IsInitialized)
			{
				ULS.SendTraceTag(1684942966u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "This generator hasn't yet been initialized with filter categories info.");
				return null;
			}
			if (filterXml == null)
			{
				ULS.SendTraceTag(1684942967u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "The refinement filter XML document, which stores the resulting filters, is null.");
				return null;
			}
			if (base.NumberOfCharsToDisplay <= 0)
			{
				ULS.SendTraceTag(1684942968u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "NumberOfCharsToDisplay is less than or equal to 0.");
				return null;
			}
			foreach (FilterCategory category in _Categories)
			{
				if (category.CustomFiltersConfiguration != null && !category.CustomFiltersConfiguration.IsEmpty && !_CustomFilters.ContainsKey(category.Id))
				{
					ParseCustomFilterConfiguration(category);
				}
			}
			if (refinedData == null)
			{
				ULS.SendTraceTag(1684942969u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Trying to get refinement filters while there is no refinement data available yet.");
				return null;
			}
			List<XmlElement> list = new List<XmlElement>();
			int num = 0;
			foreach (FilterCategory category2 in _Categories)
			{
				if (num >= maxFilterCats)
				{
					break;
				}
				Dictionary<string, RefinementDataElement> dictionary = (refinedData.ContainsKey(category2.MappedProperty) ? refinedData[category2.MappedProperty] : new Dictionary<string, RefinementDataElement>());
				if (category2.CustomFiltersConfiguration != null && !category2.CustomFiltersConfiguration.IsEmpty && !IsFastRangeMapping(category2.Id))
				{
					dictionary = CollapseOnCustomFilter(category2, dictionary);
					if (category2.ShowAllInMore.Equals("True", StringComparison.OrdinalIgnoreCase))
					{
						int num2 = -1;
						List<ManagedPropertyCustomFilter> list2 = _CustomFilters[category2.Id];
						foreach (ManagedPropertyCustomFilter item in list2)
						{
							if (!dictionary.ContainsKey(item.CustomValue))
							{
								dictionary.Add(item.CustomValue, new RefinementDataElement(item.CustomValue, num2--, -1f));
							}
						}
					}
				}
				Dictionary<string, RefinementDataElement> appliedFiltersForCategory = GetAppliedFiltersForCategory(category2, refinedData);
				bool flag = false;
				long num3 = 0L;
				foreach (RefinementDataElement value in dictionary.Values)
				{
					num3 += value.FilterValueCount;
					if (num3 >= category2.MetadataThreshold)
					{
						flag = true;
						break;
					}
				}
				if (appliedFiltersForCategory.Count <= 0 && !flag)
				{
					ULS.SendTraceTag(1701917752u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Metadata threshold is not met: category = {0}, threshold = {1}, actual number filters = {2}.", category2.Title, category2.MetadataThreshold, dictionary.Count);
					continue;
				}
				int num4 = dictionary.Count + appliedFiltersForCategory.Count;
				foreach (KeyValuePair<string, RefinementDataElement> item2 in dictionary)
				{
					string key = item2.Key;
					foreach (string key2 in appliedFiltersForCategory.Keys)
					{
						if (!string.IsNullOrEmpty(key) && key.Equals(key2, StringComparison.OrdinalIgnoreCase))
						{
							if (item2.Value.FilterValueCount >= 0)
							{
								appliedFiltersForCategory[key2] = new RefinementDataElement(item2.Value.FilterDisplayValue, item2.Value.FilterValueCount, item2.Value.FilterValuePercentage);
							}
							num4--;
							break;
						}
					}
				}
				ArrayList arrayList = new ArrayList(num4);
				arrayList.AddRange(appliedFiltersForCategory);
				bool flag2 = !string.IsNullOrEmpty(category2.SortByForMoreFilters) && !string.IsNullOrEmpty(category2.SortDirectionForMoreFilters) && (!category2.SortBy.Equals(category2.SortByForMoreFilters) || !category2.SortDirection.Equals(category2.SortDirectionForMoreFilters));
				ArrayList arrayList2 = new ArrayList(dictionary);
				if (IsSiteRefiner(category2.MappedProperty))
				{
					arrayList2 = CollapseSiteUrlToFit(base.NumberOfCharsToDisplay, appliedFiltersForCategory, arrayList2, category2.MappedProperty);
					foreach (RefinementDataElement value2 in appliedFiltersForCategory.Values)
					{
						value2.FilterTooltip = value2.FilterDisplayValue;
						value2.FilterDisplayValue = NormalizeUrl(value2.FilterDisplayValue, base.NumberOfCharsToDisplay);
					}
				}
				arrayList2 = SortFilters(arrayList2, category2, category2.SortBy, category2.SortDirection);
				long num5 = 0L;
				foreach (KeyValuePair<string, RefinementDataElement> item3 in arrayList2)
				{
					if (!appliedFiltersForCategory.ContainsKey(item3.Key) && !appliedFiltersForCategory.ContainsKey(item3.Key.ToLower()))
					{
						arrayList.Add(item3);
					}
					else
					{
						num5++;
					}
				}
				if (arrayList.Count <= 0)
				{
					continue;
				}
				XmlElement xmlElement = filterXml.CreateElement("FilterCategory");
				xmlElement.SetAttribute("Id", category2.Id);
				xmlElement.SetAttribute("ConfigId", category2.Id);
				xmlElement.SetAttribute("Type", category2.FilterType);
				xmlElement.SetAttribute("DisplayName", RefinementFilterGenerator.TruncatedString(category2.Title, base.NumberOfCharsToDisplay));
				xmlElement.SetAttribute("ManagedProperty", category2.MappedProperty);
				xmlElement.SetAttribute("ShowMoreLink", category2.ShowMoreLink);
				xmlElement.SetAttribute("FreeFormFilterHint", category2.FreeFormFilterHint);
				xmlElement.SetAttribute("MoreLinkText", category2.MoreLinkText);
				xmlElement.SetAttribute("LessLinkText", category2.LessLinkText);
				xmlElement.SetAttribute("ShowCounts", category2.ShowCounts);
				XmlElement xmlElement2 = filterXml.CreateElement("Filters");
				long num6 = MakeFiltersXmlElement(filterXml, xmlElement2, category2, arrayList, category2.NumberOfFiltersToDisplay);
				if (flag2)
				{
					arrayList.Clear();
					arrayList.AddRange(appliedFiltersForCategory);
					int num7 = (int)(category2.MaxNumberOfFilters - num5);
					if (category2.MaxNumberOfFilters > 0 && num7 >= 0 && arrayList2.Count > num7)
					{
						arrayList2.RemoveRange(num7, arrayList2.Count - num7);
					}
					arrayList2 = SortFilters(arrayList2, category2, category2.SortByForMoreFilters, category2.SortDirectionForMoreFilters);
					foreach (KeyValuePair<string, RefinementDataElement> item4 in arrayList2)
					{
						if (!appliedFiltersForCategory.ContainsKey(item4.Key) && !appliedFiltersForCategory.ContainsKey(item4.Key.ToLower()))
						{
							arrayList.Add(item4);
						}
					}
				}
				XmlElement xmlElement3 = filterXml.CreateElement("MoreFilters");
				long num8 = MakeFiltersXmlElement(filterXml, xmlElement3, category2, arrayList, category2.MaxNumberOfFilters);
				if (num6 > 1)
				{
					xmlElement.AppendChild(xmlElement2);
				}
				if (num8 > num6)
				{
					xmlElement.AppendChild(xmlElement3);
				}
				if (xmlElement.ChildNodes.Count > 0 && xmlElement.SelectSingleNode("Filters") != null)
				{
					list.Add(xmlElement);
					num++;
				}
			}
			return list;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private long MakeFiltersXmlElement(XmlDocument filterXml, XmlElement containerElmt, FilterCategory fc, ArrayList topFilters, int maxNumFilters)
	{
		long num = 0L;
		long num2 = 0L;
		int num3 = 0;
		for (int i = -1; i < topFilters.Count; i++)
		{
			string text = null;
			string text2 = null;
			string filterValue = null;
			long num4 = 0L;
			float num5 = 0f;
			int num6 = 0;
			if (i == -1)
			{
				text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.RefinementPanel_FilterValue_All_Text), new object[1] { fc.Title });
				text2 = text;
			}
			else
			{
				filterValue = ((KeyValuePair<string, RefinementDataElement>)topFilters[i]).Key;
				RefinementDataElement value = ((KeyValuePair<string, RefinementDataElement>)topFilters[i]).Value;
				text = value.FilterDisplayValue;
				text2 = (string.IsNullOrEmpty(value.FilterTooltip) ? value.FilterDisplayValue : value.FilterTooltip);
				num4 = value.FilterValueCount;
				num5 = value.FilterValuePercentage;
				num6 = value.Indentation;
				if (num4 >= 0)
				{
					num2 += num4;
				}
			}
			string empty = string.Empty;
			empty = ((-1 == i || string.IsNullOrEmpty(fc.MappedProperty) || !IsSiteRefiner(fc.MappedProperty)) ? RefinementFilterGenerator.TruncatedString(text, (IsFASTSearch && i == -1) ? (base.NumberOfCharsToDisplay + 5) : base.NumberOfCharsToDisplay) : text);
			if (string.IsNullOrEmpty(empty))
			{
				continue;
			}
			string url = null;
			StringCollection rawFilterValues = GetRawFilterValues(fc, filterValue);
			bool url2 = GetUrl(fc, rawFilterValues, out url);
			if (!string.IsNullOrEmpty(url))
			{
				string empty2 = string.Empty;
				if (url2)
				{
					num3++;
				}
				empty2 = (url2 ? "Deselected" : ((-1 != i) ? "Selected" : "Implied"));
				XmlElement newChild = MakeFilterXmlElement(filterXml, empty, url, empty2, text2, (i == -1) ? string.Empty : num4.ToString(CultureInfo.InvariantCulture), (i == -1) ? string.Empty : ((num5 < 0f) ? string.Empty : num5.ToString(CultureInfo.InvariantCulture)), (i == -1 || num6 <= 0) ? string.Empty : num6.ToString(CultureInfo.InvariantCulture));
				if (maxNumFilters > 0 && num3 > maxNumFilters)
				{
					break;
				}
				containerElmt.AppendChild(newChild);
				num++;
			}
		}
		return num;
	}

	private static XmlElement MakeFilterXmlElement(XmlDocument filterXml, string truncatedFilterDisplayValue, string url, string selection, string filterTooltip, string count, string percentage, string filterIndentation)
	{
		XmlElement xmlElement = filterXml.CreateElement("Filter");
		XmlElement xmlElement2 = filterXml.CreateElement("Value");
		xmlElement2.InnerText = truncatedFilterDisplayValue;
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = filterXml.CreateElement("Tooltip");
		xmlElement2.InnerText = filterTooltip;
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = filterXml.CreateElement("Url");
		xmlElement2.InnerText = url;
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = filterXml.CreateElement("Selection");
		xmlElement2.InnerText = selection;
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = filterXml.CreateElement("Count");
		xmlElement2.InnerText = count;
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = filterXml.CreateElement("Percentage");
		xmlElement2.InnerText = percentage;
		xmlElement.AppendChild(xmlElement2);
		if (!string.IsNullOrEmpty(filterIndentation))
		{
			xmlElement2 = filterXml.CreateElement("Indentation");
			xmlElement2.InnerText = filterIndentation.ToString();
			xmlElement.AppendChild(xmlElement2);
		}
		return xmlElement;
	}

	private bool IsFastRangeMapping(string catId)
	{
		List<ManagedPropertyCustomFilter> list = _CustomFilters[catId];
		if (IsFASTSearch && list.Count > 0)
		{
			return "rangemapping".Equals(list[0].MappingType, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private string GetFilteringProperty(string retrievingProperty)
	{
		if (IsSiteRefiner(retrievingProperty) && !IsFASTSearch)
		{
			return "site";
		}
		return retrievingProperty;
	}

	private static bool IsSiteRefiner(string propName)
	{
		if (!"site".Equals(propName, StringComparison.OrdinalIgnoreCase))
		{
			return "sitename".Equals(propName, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	protected virtual void ParseCustomFilterConfiguration(FilterCategory fc)
	{
		if (base.ParentRefinementManager == null)
		{
			throw new InvalidOperationException("RefinementManager is null when trying to parse the custom filter config");
		}
		if (fc.CustomFiltersConfiguration == null || fc.CustomFiltersConfiguration.ChildNodes.Count <= 0 || _CustomFilters.ContainsKey(fc.Id))
		{
			return;
		}
		string attribute = fc.CustomFiltersConfiguration.GetAttribute("MappingType");
		if (!ManagedPropertyCustomFilter.IsValidMappingType(attribute))
		{
			return;
		}
		string attribute2 = fc.CustomFiltersConfiguration.GetAttribute("ShowAllInMore");
		if (!string.IsNullOrEmpty(attribute2) && (attribute2.Equals("True", StringComparison.OrdinalIgnoreCase) || attribute2.Equals("False", StringComparison.OrdinalIgnoreCase)))
		{
			fc.ShowAllInMore = attribute2;
		}
		else
		{
			fc.ShowAllInMore = "False";
		}
		fc.CustomFiltersValueType = attribute;
		List<ManagedPropertyCustomFilter> list = new List<ManagedPropertyCustomFilter>();
		foreach (XmlElement childNode in fc.CustomFiltersConfiguration.ChildNodes)
		{
			if (childNode == null || childNode.ChildNodes.Count <= 0 || string.IsNullOrEmpty(childNode.GetAttribute("CustomValue")))
			{
				continue;
			}
			foreach (XmlElement childNode2 in childNode.ChildNodes)
			{
				if (childNode2 != null && !string.IsNullOrEmpty(childNode2.InnerText))
				{
					ManagedPropertyCustomFilter managedPropertyCustomFilter = new ManagedPropertyCustomFilter(fc.CustomFiltersConfiguration.GetAttribute("MappingType"), fc.CustomFiltersConfiguration.GetAttribute("DataType"), fc.CustomFiltersConfiguration.GetAttribute("ValueReference"), childNode.GetAttribute("CustomValue"), childNode2.InnerText, base.ParentRefinementManager.QueryCulture);
					string attribute3 = fc.CustomFiltersConfiguration.GetAttribute("Frequency");
					if (!string.IsNullOrEmpty(attribute3))
					{
						managedPropertyCustomFilter.Frequency = attribute3;
					}
					list.Add(managedPropertyCustomFilter);
				}
			}
		}
		if (list.Count > 0)
		{
			_CustomFilters.Add(fc.Id, list);
		}
	}

	public Dictionary<string, RefinementDataElement> CollapseOnCustomFilter(FilterCategory fc, Dictionary<string, RefinementDataElement> filterValueCounts)
	{
		if (fc == null || !ManagedPropertyCustomFilter.IsValidMappingType(fc.CustomFiltersValueType) || !_CustomFilters.ContainsKey(fc.Id))
		{
			return null;
		}
		List<ManagedPropertyCustomFilter> list = _CustomFilters[fc.Id];
		Dictionary<string, RefinementDataElement> dictionary = new Dictionary<string, RefinementDataElement>();
		foreach (KeyValuePair<string, RefinementDataElement> filterValueCount in filterValueCounts)
		{
			foreach (ManagedPropertyCustomFilter item in list)
			{
				if (item.IsMatching(filterValueCount.Key))
				{
					if (!dictionary.ContainsKey(item.CustomValue))
					{
						dictionary.Add(item.CustomValue, new RefinementDataElement(item.CustomValue, filterValueCount.Value.FilterValueCount, filterValueCount.Value.FilterValuePercentage));
						break;
					}
					RefinementDataElement refinementDataElement = dictionary[item.CustomValue];
					refinementDataElement.FilterValueCount += filterValueCount.Value.FilterValueCount;
					refinementDataElement.FilterValuePercentage += filterValueCount.Value.FilterValuePercentage;
					break;
				}
			}
		}
		return dictionary;
	}

	public StringCollection GetRawFilterValues(FilterCategory fc, string filterValue)
	{
		if (fc == null || string.IsNullOrEmpty(fc.Id))
		{
			ULS.SendTraceTag(1684942970u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Invalid filter category when getting the raw filter values");
			return null;
		}
		if (string.IsNullOrEmpty(filterValue))
		{
			return null;
		}
		StringCollection stringCollection = new StringCollection();
		if (string.IsNullOrEmpty(fc.CustomFiltersValueType) || !_CustomFilters.ContainsKey(fc.Id) || IsFastRangeMapping(fc.Id))
		{
			stringCollection.Add("=\"" + filterValue.Replace("\"", "\"\"") + "\"");
			return stringCollection;
		}
		if (!ManagedPropertyCustomFilter.IsValidMappingType(fc.CustomFiltersValueType))
		{
			ULS.SendTraceTag(1684943152u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Invalid custom filter value type");
			return null;
		}
		foreach (ManagedPropertyCustomFilter item in _CustomFilters[fc.Id])
		{
			if (item.CustomValue.Equals(filterValue, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(item.UrlParameterValue))
			{
				stringCollection.Add(item.UrlParameterValue);
			}
		}
		return stringCollection;
	}

	private ArrayList SortFilters(ArrayList filters, FilterCategory fc, string sortBy, string sortDirection)
	{
		if (IsFASTSearch && (fc.MappedProperty == null || !IsSiteRefiner(fc.MappedProperty)))
		{
			return filters;
		}
		IComparer comparer = null;
		if (sortBy == null || sortBy.Equals("Frequency", StringComparison.OrdinalIgnoreCase))
		{
			if (sortDirection == null || sortDirection.Equals("Descending", StringComparison.OrdinalIgnoreCase))
			{
				comparer = new RefinementFilterCountReverseComparer();
			}
			else
			{
				if (!sortDirection.Equals("Ascending", StringComparison.OrdinalIgnoreCase))
				{
					throw new ArgumentException("Invalid sort direction");
				}
				comparer = new RefinementFilterCountComparer();
			}
		}
		else if (sortBy.Equals("NumericValue", StringComparison.OrdinalIgnoreCase))
		{
			if (sortDirection == null || sortDirection.Equals("Descending", StringComparison.OrdinalIgnoreCase))
			{
				comparer = new RefinementFilterNumericReverseComparer();
			}
			else
			{
				if (!sortDirection.Equals("Ascending", StringComparison.OrdinalIgnoreCase))
				{
					throw new ArgumentException("Invalid sort direction");
				}
				comparer = new RefinementFilterNumericComparer();
			}
		}
		else if (sortBy.Equals("Name", StringComparison.OrdinalIgnoreCase))
		{
			if (sortDirection == null || sortDirection.Equals("Descending", StringComparison.OrdinalIgnoreCase))
			{
				comparer = new RefinementFilterStringReverseComparer();
			}
			else
			{
				if (!sortDirection.Equals("Ascending", StringComparison.OrdinalIgnoreCase))
				{
					throw new ArgumentException("Invalid sort direction");
				}
				comparer = new RefinementFilterStringComparer();
			}
		}
		else if (sortBy.Equals("Custom", StringComparison.OrdinalIgnoreCase))
		{
			ArrayList arrayList = new ArrayList();
			StringCollection stringCollection = new StringCollection();
			{
				foreach (ManagedPropertyCustomFilter item in _CustomFilters[fc.Id])
				{
					if (stringCollection.Contains(item.CustomValue))
					{
						continue;
					}
					stringCollection.Add(item.CustomValue);
					foreach (KeyValuePair<string, RefinementDataElement> filter in filters)
					{
						if (!string.IsNullOrEmpty(filter.Value.FilterDisplayValue) && filter.Value.FilterDisplayValue.Equals(item.CustomValue, StringComparison.OrdinalIgnoreCase))
						{
							arrayList.Add(filter);
						}
					}
				}
				return arrayList;
			}
		}
		filters.Sort(comparer);
		return filters;
	}

	protected bool GetUrl(FilterCategory fc, StringCollection propValues, out string url)
	{
		string filteringProperty = GetFilteringProperty(fc.MappedProperty);
		bool flag = false;
		string filterString = FilterString;
		url = null;
		if (propValues == null)
		{
			string pattern = ((fc.CustomFiltersConfiguration != null) ? string.Format("({0}(?<Operator>:|>|<|<=|>=|=)\"(?<FilterValue>([^\"]|\"\")*)\"(\\s|$))|({0}(?<Operator>:|>|<|<=|>=|=)(?<FilterValue>[^\\s]*)(\\s|$))", filteringProperty) : string.Format("(((({0})(:|>|<|<=|>=|=)\"([^\"]|\"\")*\"))|((({0})(:|>|<|<=|>=|=)([^\\s]*))))((\\s+AND\\s+)(((({0})(:|>|<|<=|>=|=)\"([^\"]|\"\")*\"))|((({0})(:|>|<|<=|>=|=)([^\\s]*)))))*", filteringProperty));
			new Regex(pattern, RegexOptions.IgnoreCase);
			int length = filterString.Length;
			filterString = RemoveCategoryFromUrl(filterString, fc);
			flag = filterString.Length != length;
		}
		else
		{
			flag = false;
			StringCollection stringCollection = new StringCollection();
			StringEnumerator enumerator = propValues.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					string value = filteringProperty.ToLower() + current;
					if (!string.IsNullOrEmpty(value))
					{
						stringCollection.Add(value);
					}
					if (!filterString.Contains(value) || flag)
					{
						flag = true;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			if (flag)
			{
				if (fc.CustomFiltersConfiguration != null || IsSiteRefiner(filteringProperty))
				{
					string pattern2 = string.Format("({0}(?<Operator>:|>|<|<=|>=|=)\"(?<FilterValue>([^\"]|\"\")*)\"(\\s|$))|({0}(?<Operator>:|>|<|<=|>=|=)(?<FilterValue>[^\\s]*)(\\s|$))", filteringProperty);
					Regex regex = new Regex(pattern2, RegexOptions.IgnoreCase);
					filterString = regex.Replace(filterString, string.Empty);
					StringBuilder stringBuilder = new StringBuilder();
					StringEnumerator enumerator2 = propValues.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							string current2 = enumerator2.Current;
							stringBuilder.Append(" ");
							stringBuilder.Append(filteringProperty.ToLower());
							stringBuilder.Append(current2);
						}
					}
					finally
					{
						if (enumerator2 is IDisposable disposable2)
						{
							disposable2.Dispose();
						}
					}
					filterString += stringBuilder.ToString();
				}
				else
				{
					if (propValues.Count != 1)
					{
						throw new InvalidOperationException("There should be only one value for a raw filter");
					}
					string pattern3 = string.Format("(((({0})(:|>|<|<=|>=|=)\"([^\"]|\"\")*\"))|((({0})(:|>|<|<=|>=|=)([^\\s]*))))((\\s+AND\\s+)(((({0})(:|>|<|<=|>=|=)\"([^\"]|\"\")*\"))|((({0})(:|>|<|<=|>=|=)([^\\s]*)))))*", filteringProperty);
					Regex regex2 = new Regex(pattern3, RegexOptions.IgnoreCase);
					MatchCollection matchCollection = regex2.Matches(filterString);
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder2.Append(" " + filteringProperty.ToLower() + propValues[0]);
					foreach (Match item in matchCollection)
					{
						stringBuilder2.Append(" AND ");
						stringBuilder2.Append(item.Value);
					}
					filterString = regex2.Replace(filterString, string.Empty);
					filterString += stringBuilder2.ToString();
				}
			}
			else
			{
				StringBuilder stringBuilder3 = new StringBuilder();
				string pattern4 = string.Format("({0}(?<Operator>:|>|<|<=|>=|=)\"(?<FilterValue>([^\"]|\"\")*)\"(\\s|$))|({0}(?<Operator>:|>|<|<=|>=|=)(?<FilterValue>[^\\s]*)(\\s|$))", filteringProperty);
				Regex regex3 = new Regex(pattern4, RegexOptions.IgnoreCase);
				MatchCollection matchCollection2 = regex3.Matches(FilterString);
				foreach (Match item2 in matchCollection2)
				{
					if (item2 == null || string.IsNullOrEmpty(item2.Value))
					{
						continue;
					}
					string value2 = item2.Value.Trim();
					if (!stringCollection.Contains(value2))
					{
						if (stringBuilder3.Length > 0)
						{
							stringBuilder3.Append(" AND ");
						}
						stringBuilder3.Append(value2);
					}
				}
				filterString = RemoveCategoryFromUrl(filterString, fc);
				if (stringBuilder3.Length > 0)
				{
					filterString = filterString + " " + stringBuilder3.ToString();
				}
			}
		}
		UrlBuilder.RemoveParam(SearchWPCommon.m_csQIStartAtArr[0]);
		UrlBuilder.RemoveParam("r");
		UrlBuilder.SetParam("r", filterString.Trim());
		if (filterString.Length > 255)
		{
			ULS.SendTraceTag(1684943153u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Filter parameter string {0} is longer than safe max value 255.", "<PII filterString>");
		}
		if (UrlBuilder.URL.Length <= 2048)
		{
			url = UrlBuilder.URL;
		}
		else
		{
			ULS.SendTraceTag(1684943154u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "URL {0} length exceeds max allowed length 2048.  This URL won't be used for refinement.", "<PII this.UrlBuilder.URL>");
		}
		return flag;
	}

	public Dictionary<string, RefinementDataElement> GetAppliedFiltersForCategory(FilterCategory fc, Dictionary<string, Dictionary<string, RefinementDataElement>> refinedData)
	{
		Dictionary<string, RefinementDataElement> dictionary = new Dictionary<string, RefinementDataElement>();
		Dictionary<string, RefinementDataElement> dictionary2 = null;
		if (IsFASTSearch && refinedData != null && refinedData.ContainsKey(fc.MappedProperty))
		{
			dictionary2 = refinedData[fc.MappedProperty];
		}
		string filteringProperty = GetFilteringProperty(fc.MappedProperty);
		string pattern = string.Format("({0}(?<Operator>:|>|<|<=|>=|=)\"(?<FilterValue>([^\"]|\"\")*)\"(\\s|$))|({0}(?<Operator>:|>|<|<=|>=|=)(?<FilterValue>[^\\s]*)(\\s|$))", filteringProperty);
		Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
		MatchCollection matchCollection = regex.Matches(FilterString);
		foreach (Match item in matchCollection)
		{
			string text = item.Groups["FilterValue"].Value;
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Replace("\"\"", "\"");
			}
			string value = item.Groups["Operator"].Value;
			if (string.IsNullOrEmpty(text) || dictionary.ContainsKey(text))
			{
				continue;
			}
			if (IsFASTSearch)
			{
				if (dictionary2 != null && dictionary2.ContainsKey(text))
				{
					dictionary.Add(text, dictionary2[text]);
				}
				continue;
			}
			if (fc.CustomFiltersConfiguration != null && !fc.CustomFiltersConfiguration.IsEmpty)
			{
				string value2 = value + "\"" + text + "\"";
				string value3 = value + text;
				List<ManagedPropertyCustomFilter> list = _CustomFilters[fc.Id];
				foreach (ManagedPropertyCustomFilter item2 in list)
				{
					if (item2.UrlParameterValue.Equals(value2, StringComparison.OrdinalIgnoreCase) || item2.UrlParameterValue.Equals(value3, StringComparison.OrdinalIgnoreCase))
					{
						text = item2.CustomValue;
						break;
					}
				}
			}
			if (!dictionary.ContainsKey(text))
			{
				dictionary.Add(text, new RefinementDataElement(text, 0L, -1f));
			}
		}
		return dictionary;
	}

	private string RemoveCategoryFromUrl(string currentUrl, FilterCategory fc)
	{
		string filteringProperty = GetFilteringProperty(fc.MappedProperty);
		string pattern = ((fc.CustomFiltersConfiguration != null) ? string.Format(CultureInfo.InvariantCulture, "({0}(?<Operator>:|>|<|<=|>=|=)\"(?<FilterValue>([^\"]|\"\")*)\"(\\s|$))|({0}(?<Operator>:|>|<|<=|>=|=)(?<FilterValue>[^\\s]*)(\\s|$))", new object[1] { filteringProperty }) : string.Format(CultureInfo.InvariantCulture, "(((({0})(:|>|<|<=|>=|=)\"([^\"]|\"\")*\"))|((({0})(:|>|<|<=|>=|=)([^\\s]*))))((\\s+AND\\s+)(((({0})(:|>|<|<=|>=|=)\"([^\"]|\"\")*\"))|((({0})(:|>|<|<=|>=|=)([^\\s]*)))))*", new object[1] { filteringProperty }));
		Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
		return regex.Replace(currentUrl, string.Empty);
	}

	private ArrayList CollapseSiteUrlToFit(int maxCharacters, Dictionary<string, RefinementDataElement> appliedSites, ArrayList topSites, string property)
	{
		ArrayList arrayList = new ArrayList();
		string text = null;
		if (appliedSites.Count > 0)
		{
			foreach (RefinementDataElement value in appliedSites.Values)
			{
				text = value.FilterDisplayValue;
				if (!string.IsNullOrEmpty(text))
				{
					Uri uri = null;
					try
					{
						uri = new Uri(text);
					}
					catch (UriFormatException ex)
					{
						ULS.SendTraceTag(1701917753u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "SiteName {0} of this result item is not a URI. Refinement will treat it as a string and won't do site URL collapsing. Exception: {1}; Created Uri object null: {2}", "<PII selectedSiteUrlStr>", ex.GetType(), uri == null);
						return topSites;
					}
				}
			}
		}
		ArrayList arrayList2 = new ArrayList();
		if (!string.IsNullOrEmpty(text))
		{
			for (int i = 0; i < topSites.Count; i++)
			{
				KeyValuePair<string, RefinementDataElement> keyValuePair = (KeyValuePair<string, RefinementDataElement>)topSites[i];
				KeyValuePair<string, RefinementDataElement> keyValuePair2 = new KeyValuePair<string, RefinementDataElement>(keyValuePair.Key, keyValuePair.Value);
				string text2 = keyValuePair2.Value.FilterDisplayValue.ToUpperInvariant();
				if (!string.IsNullOrEmpty(text2) && text2.Contains(text.ToUpperInvariant()))
				{
					if (!text2.Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						keyValuePair2.Value.Indentation = 1;
					}
					arrayList2.Add(keyValuePair2);
				}
			}
		}
		else
		{
			arrayList2 = topSites;
		}
		return CollapseSiteUrl(maxCharacters, text, arrayList2, property);
	}

	private ArrayList CollapseSiteUrl(int maxCharacters, string selectedSiteUrlStr, ArrayList topSites, string property)
	{
		ArrayList siteList = new ArrayList();
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < topSites.Count; i++)
		{
			string key = ((KeyValuePair<string, RefinementDataElement>)topSites[i]).Key;
			RefinementDataElement value = ((KeyValuePair<string, RefinementDataElement>)topSites[i]).Value;
			if (IsFASTSearch)
			{
				key = value.FilterDisplayValue;
			}
			KeyValuePair<string, RefinementDataElement> keyValuePair = new KeyValuePair<string, RefinementDataElement>(key, value);
			string filterDisplayValue = keyValuePair.Value.FilterDisplayValue;
			string queryingFilter = string.Empty;
			if (!string.IsNullOrEmpty(selectedSiteUrlStr))
			{
				if (filterDisplayValue.Equals(selectedSiteUrlStr, StringComparison.OrdinalIgnoreCase))
				{
					keyValuePair.Value.FilterTooltip = keyValuePair.Value.FilterDisplayValue;
					keyValuePair.Value.FilterDisplayValue = NormalizeUrl(keyValuePair.Value.FilterDisplayValue, maxCharacters);
				}
				else
				{
					keyValuePair.Value.FilterDisplayValue = ShortSubsiteOfSelectedSite(selectedSiteUrlStr, keyValuePair.Value.FilterDisplayValue, maxCharacters, out queryingFilter);
					keyValuePair.Value.FilterTooltip = queryingFilter;
				}
			}
			else
			{
				keyValuePair.Value.FilterDisplayValue = ShortSubsiteOfSelectedSite(null, keyValuePair.Value.FilterDisplayValue, maxCharacters, out queryingFilter);
				keyValuePair.Value.FilterTooltip = queryingFilter;
			}
			if (!string.IsNullOrEmpty(queryingFilter))
			{
				if (IsFASTSearch)
				{
					queryingFilter = RefinementUtil.GetRefinementToken(queryingFilter, property, '"' + queryingFilter + '"');
				}
				keyValuePair = new KeyValuePair<string, RefinementDataElement>(queryingFilter, keyValuePair.Value);
				topSites[i] = keyValuePair;
				arrayList.Add(keyValuePair);
			}
		}
		arrayList.Sort(new RefinementFilterStringComparer());
		for (int j = 0; j < arrayList.Count; j++)
		{
			KeyValuePair<string, RefinementDataElement> site = (KeyValuePair<string, RefinementDataElement>)arrayList[j];
			InsertOrCollapseSite(ref siteList, ref site, collapseToParent: true);
		}
		return siteList;
	}

	private static string ShortSubsiteOfSelectedSite(string selectedSite, string subSite, int maxCharacters, out string queryingFilter)
	{
		string empty = string.Empty;
		if (!string.IsNullOrEmpty(selectedSite))
		{
			empty = subSite.Substring(selectedSite.Length);
			queryingFilter = selectedSite;
			if (!queryingFilter.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				queryingFilter += "/";
			}
		}
		else
		{
			int num = subSite.IndexOf("://", StringComparison.OrdinalIgnoreCase);
			if (num <= 0)
			{
				queryingFilter = subSite;
				return RefinementFilterGenerator.TruncatedString(subSite, maxCharacters);
			}
			num += 3;
			empty = subSite.Substring(num);
			queryingFilter = subSite.Substring(0, num);
		}
		char c = '/';
		string[] array = empty.Split(c);
		StringBuilder stringBuilder = new StringBuilder();
		int num2 = 0;
		for (int i = 0; i < array.Length && (stringBuilder.Length == 0 || stringBuilder.Length + array[i].Length <= maxCharacters); i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				if (num2++ > 0)
				{
					stringBuilder.Append('/');
				}
				stringBuilder.Append(array[i]);
			}
		}
		if (stringBuilder.Length > 0)
		{
			queryingFilter += stringBuilder.ToString();
		}
		return RefinementFilterGenerator.TruncatedString(stringBuilder.ToString(), maxCharacters);
	}

	private static void InsertOrCollapseSite(ref ArrayList siteList, ref KeyValuePair<string, RefinementDataElement> site, bool collapseToParent)
	{
		string text = site.Value.FilterDisplayValue.ToUpperInvariant();
		bool flag = false;
		for (int i = 0; i < siteList.Count; i++)
		{
			KeyValuePair<string, RefinementDataElement> keyValuePair = (KeyValuePair<string, RefinementDataElement>)siteList[i];
			bool flag2 = false;
			string text2 = keyValuePair.Value.FilterDisplayValue.ToUpperInvariant();
			if (text.Equals(text2, StringComparison.OrdinalIgnoreCase))
			{
				flag2 = true;
			}
			else if (collapseToParent && text.StartsWith(text2) && text[text2.Length] != ':')
			{
				flag2 = true;
			}
			else if (collapseToParent && text2.Contains(text))
			{
				ULS.SendTraceTag(1701917793u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "When InsertOrCollapseSite() is called for a list of site URLs, the 'site' should be given in alphabetic ascending order! Skip this URL: {0}", text);
				continue;
			}
			if (flag2)
			{
				keyValuePair.Value.FilterValueCount += site.Value.FilterValueCount;
				keyValuePair.Value.FilterValuePercentage += site.Value.FilterValuePercentage;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			siteList.Add(site);
		}
	}

	private static string NormalizeUrl(string url, int maxCharacters)
	{
		if (url == null)
		{
			return string.Empty;
		}
		url = url.Trim();
		if (string.IsNullOrEmpty(url))
		{
			return string.Empty;
		}
		Uri uri = null;
		try
		{
			uri = new Uri(url);
		}
		catch (UriFormatException ex)
		{
			ULS.SendTraceTag(1698198137u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SiteName {0} of this result item is not a URI. Refinement will treat it as a string. Exception: {1}", "<PII url>", ex.GetType());
			return RefinementFilterGenerator.TruncatedString(url, maxCharacters);
		}
		string text = string.Format(StringResourceManager.GetString(LocStringId.RefinementPanel_TruncatedFilterValue_StringFormat), string.Empty);
		string empty = string.Empty;
		string text2 = (uri.IsAbsoluteUri ? (uri.Scheme + "://") : null);
		empty = (uri.IsUnc ? uri.LocalPath : ((string.IsNullOrEmpty(text2) || !url.StartsWith(text2, StringComparison.OrdinalIgnoreCase)) ? url : url.Substring(text2.Length)));
		int num = empty.IndexOf('/');
		if (num + 1 > maxCharacters)
		{
			return RefinementFilterGenerator.TruncatedString(empty, maxCharacters);
		}
		int num2 = empty.LastIndexOf('/');
		if (empty.EndsWith("/"))
		{
			num2 = empty.Substring(0, empty.Length - 1).LastIndexOf('/');
		}
		if (num2 == -1 || num == -1 || num == num2)
		{
			return RefinementFilterGenerator.TruncatedString(empty, maxCharacters);
		}
		string origStr = empty.Substring(0, num + 1) + text + empty.Substring(num2);
		num2 = num2 - (num2 - num - 1) + text.Length;
		if (num2 + 1 < maxCharacters)
		{
			return RefinementFilterGenerator.TruncatedString(origStr, maxCharacters);
		}
		return empty.Substring(0, num + 1) + text;
	}
}
