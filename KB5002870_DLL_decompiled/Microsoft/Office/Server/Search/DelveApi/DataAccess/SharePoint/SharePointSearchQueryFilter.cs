using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.Utils;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal sealed class SharePointSearchQueryFilter
{
	private const string NoResultsFilter = "Size:int(-1)";

	private const bool UseFql = true;

	private readonly IFlightConfiguration flightConfiguration;

	private readonly ClientPlatform platform;

	private static readonly List<ContentItemType> wave1ContentItemTypes = new List<ContentItemType>
	{
		ContentItemType.Excel,
		ContentItemType.Word,
		ContentItemType.PowerPoint,
		ContentItemType.OneNote,
		ContentItemType.Visio,
		ContentItemType.Pdf
	};

	public SharePointSearchQueryFilter(IFlightConfiguration flightConfiguration, ClientPlatform platform)
	{
		this.flightConfiguration = flightConfiguration;
		this.platform = platform;
	}

	public string GetFilter(IList<ContentItemType> excludedItemTypes = null)
	{
		StringBuilder query = new StringBuilder("and(not(HideFromDelve:\"1\"), not(OnHold:\"1\")");
		GetFilterOptions(out var useContentTypeFilter, out var useFallbackCards, out var useVideoCards, out var useStoryCards, out var useExternalContent, out var useContentTypesWave);
		if (useFallbackCards || useContentTypesWave)
		{
			AppendExclusionFilter(ref query, excludedItemTypes, useContentTypeFilter, useVideoCards, useStoryCards, useExternalContent, useContentTypesWave, useFallbackCards);
		}
		else
		{
			AppendInclusionFilter(ref query, useVideoCards, useStoryCards, useExternalContent);
		}
		query.Append(")");
		return query.ToString();
	}

	private void AppendExclusionFilter(ref StringBuilder query, IList<ContentItemType> excludedItemTypes, bool useContentTypeFilter, bool useVideoCards, bool useStoryCards, bool useExternalContent, bool useContentTypesWave1, bool useFallbackCards)
	{
		bool isUsingNoResultsFilter = false;
		if (useContentTypesWave1 && !useFallbackCards)
		{
			if (excludedItemTypes == null)
			{
				excludedItemTypes = new List<ContentItemType>();
			}
			List<ContentItemType> first = ContentItemTypeHelper.GetAllItemTypes().Except(wave1ContentItemTypes).ToList();
			((List<ContentItemType>)excludedItemTypes).AddRange(first.Except(excludedItemTypes));
		}
		if ((useContentTypeFilter || useContentTypesWave1) && excludedItemTypes != null && excludedItemTypes.Any())
		{
			AppendContentTypeFilter(ref query, out isUsingNoResultsFilter, excludedItemTypes);
		}
		if (!isUsingNoResultsFilter)
		{
			query.Append(", not(Title:or(OneNote_DeletedPages, OneNote_RecycleBin)), not(ContentClass:or(STS_ListItem_Categories*, STS_ListItem_852*, STS_List_DocumentLibrary*, STS_ListItem_GenericList*, STS_ListItem_544*, STS_ListItem_Tasks*, STS_Document*, STS_Site*)), not(ContentClass:\"urn:content-class:SPSPeople*\"), not(SecondaryFileExtension:onetoc2), not(IsOneNotePage:\"1\"), not(IsInRecycleBin:\"1\"), not(ContentType:Folder), not(FileExtension:url)");
			if (!useVideoCards)
			{
				query.AppendFormat(CultureInfo.InvariantCulture, ", not(ContentTypeId:{0}*)", new object[1] { "0x010100F3754F12A9B6490D9622A01FE9D8F012" });
			}
			if (!useStoryCards)
			{
				query.AppendFormat(CultureInfo.InvariantCulture, ", not(ContentTypeId:{0}*)", new object[1] { "0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D" });
			}
			if (!useExternalContent)
			{
				query.Append(", not(ContentClass:ExternalLink*)");
			}
		}
	}

	private void AppendContentTypeFilter(ref StringBuilder query, out bool isUsingNoResultsFilter, IList<ContentItemType> excludedItemTypes)
	{
		isUsingNoResultsFilter = false;
		if (excludedItemTypes.Contains(ContentItemType.Unknown))
		{
			string text = CreateItemTypeInclusionFilter(excludedItemTypes);
			query.AppendFormat(", {0}", text);
			isUsingNoResultsFilter = text.Equals("Size:int(-1)");
		}
		if (!isUsingNoResultsFilter)
		{
			string text2 = CreateItemTypeExclusionFilter(excludedItemTypes);
			if (!string.IsNullOrWhiteSpace(text2))
			{
				query.AppendFormat(", not({0})", text2);
			}
		}
	}

	private static void AppendInclusionFilter(ref StringBuilder query, bool useVideoCards, bool useStoryCards, bool useExternalContent)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		if (useStoryCards)
		{
			text = string.Format(CultureInfo.InvariantCulture, ", ContentTypeId:{0}*", new object[1] { "0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D" });
		}
		if (useVideoCards)
		{
			text2 = string.Format(CultureInfo.InvariantCulture, ", ContentTypeId:{0}*", new object[1] { "0x010100F3754F12A9B6490D9622A01FE9D8F012" });
		}
		if (useExternalContent)
		{
			text3 = ", contentclass:ExternalLink*";
		}
		if (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(text2) || !string.IsNullOrEmpty(text3))
		{
			query.AppendFormat(", or({0}{1}{2}{3})", "FileExtension:or(doc, docx, ppt, pptx, xls, xlsx, pdf)", text, text2, text3);
		}
		else
		{
			query.AppendFormat(", {0}", "FileExtension:or(doc, docx, ppt, pptx, xls, xlsx, pdf)");
		}
	}

	private void GetFilterOptions(out bool useContentTypeFilter, out bool useFallbackCards, out bool useVideoCards, out bool useStoryCards, out bool useExternalContent, out bool useContentTypesWave1)
	{
		useContentTypeFilter = false;
		useFallbackCards = false;
		useVideoCards = false;
		useStoryCards = false;
		useExternalContent = false;
		useContentTypesWave1 = false;
		if (!platform.IsWebClient())
		{
			bool flag = flightConfiguration.IsQueryOverrideFlightEnabled("MobileAllContentTypes");
			useContentTypeFilter = flag && flightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebContentTypeFilter);
			useFallbackCards = useContentTypeFilter && flightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebFallbackCards);
			return;
		}
		useContentTypeFilter = flightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebContentTypeFilter);
		useFallbackCards = flightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebFallbackCards);
		useVideoCards = platform != ClientPlatform.DelveWebTNarrow && flightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebVideoCards);
		useStoryCards = flightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebStoryCards);
		useExternalContent = flightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebExternalContent);
		useContentTypesWave1 = flightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebContentTypesWave1);
	}

	private string CreateItemTypeInclusionFilter(IEnumerable<ContentItemType> excludedItemTypes)
	{
		IEnumerable<ContentItemType> enumerable = ContentItemTypeHelper.GetAllItemTypes();
		if (excludedItemTypes != null)
		{
			enumerable = enumerable.Except(excludedItemTypes);
		}
		string text = CreateItemTypeFilter(enumerable.ToList());
		if (string.IsNullOrEmpty(text))
		{
			text = "Size:int(-1)";
		}
		return text;
	}

	private string CreateItemTypeExclusionFilter(IList<ContentItemType> excludedItemTypes)
	{
		return CreateItemTypeFilter(excludedItemTypes);
	}

	private string CreateItemTypeFilter(IList<ContentItemType> itemTypes)
	{
		List<ContentItemType> list = itemTypes.Distinct().ToList();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		foreach (ContentItemType item in list)
		{
			list2.AddRange(ContentItemTypeHelper.GetContentClassesForItemType(item));
			list3.AddRange(ContentItemTypeHelper.GetFileExtensionsForItemType(item));
		}
		IList<string> list4 = new List<string>();
		if (list2.Any())
		{
			string text = SharePointSearchQuery.CreateQueryTextForManagedProperty("ContentClass", list2, "or", useFql: true);
			if (!string.IsNullOrEmpty(text))
			{
				list4.Add(text);
			}
		}
		if (list3.Any())
		{
			string text2 = SharePointSearchQuery.CreateQueryTextForManagedProperty("FileExtension", list3, "or", useFql: true);
			if (!string.IsNullOrEmpty(text2))
			{
				list4.Add(text2);
			}
			text2 = SharePointSearchQuery.CreateQueryTextForManagedProperty("SecondaryFileExtension", list3, "or", useFql: true);
			if (!string.IsNullOrEmpty(text2))
			{
				list4.Add(text2);
			}
			text2 = SharePointSearchQuery.CreateQueryTextForManagedProperty("FileType", list3, "or", useFql: true);
			if (!string.IsNullOrEmpty(text2))
			{
				list4.Add(text2);
			}
		}
		if (flightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebStoryCards) && itemTypes.Contains(ContentItemType.Story))
		{
			list4.Add(string.Format(CultureInfo.InvariantCulture, "ContentTypeId:{0}*", new object[1] { "0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D" }));
		}
		if (platform != ClientPlatform.DelveWebTNarrow && flightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebVideoCards) && itemTypes.Contains(ContentItemType.Video))
		{
			list4.Add(string.Format(CultureInfo.InvariantCulture, "ContentTypeId:{0}*", new object[1] { "0x010100F3754F12A9B6490D9622A01FE9D8F012" }));
		}
		if (flightConfiguration.IsFlightEnabled(ExpFeatureId.PulseWebExternalContent) && itemTypes.Contains(ContentItemType.ExternalContent))
		{
			list4.Add("ContentClass:ExternalLink*");
		}
		if (list4.Count == 0)
		{
			return string.Empty;
		}
		if (list4.Count == 1)
		{
			return list4.First();
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("or(");
		for (int i = 0; i < list4.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(list4[i]);
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}
}
