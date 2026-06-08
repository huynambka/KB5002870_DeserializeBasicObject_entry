using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class HtmlEditorInternal
{
	public const string ReusableFragmentCommonToken = "__publishingReusableFragment";

	[Obsolete("Internal use only.")]
	public const string ReusableFragmentStorageIdSectionPrefix = "<div id=\"__publishingReusableFragmentIdSection\">";

	[Obsolete("Internal use only.")]
	public const string ReusableFragmentStorageIdSectionSuffix = "</div>";

	[Obsolete("Internal use only.")]
	public const string ReusableFragmentStorageIdPrefix = "<a href=\"";

	[Obsolete("Internal use only.")]
	public const string ReusableFragmentStorageIdSuffix = "\">a</a>";

	[Obsolete("Internal use only.")]
	public const string ReusableFragmentStoragePlaceholder = "<span id=\"__publishingReusableFragment\"></span>";

	public const string ReusableFragmentViewPrefix = "<span class=\"ms-rtestate-read  ms-reusableTextView\" contentEditable=\"false\" id=\"__publishingReusableFragment\" fragmentid=\"";

	public const string ReusableFragmentViewMidfix = "\" >";

	public const string ReusableFragmentViewSuffix = "</span>";

	private static Regex ReusableFragmentStorageIdSectionPrefixRegexWithoutCultureInvariant = new Regex("<div id=[\\\"']?__publishingReusableFragmentIdSection[\\\"']?>", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static Regex ReusableFragmentStorageIdSectionPrefixRegexWithCultureInvariant = new Regex("<div id=[\\\"']?__publishingReusableFragmentIdSection[\\\"']?>", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	internal static Regex ReusableFragmentStorageIdSectionSuffixRegex = new Regex("</div>", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	internal static Regex ReusableFragmentStorageIdRegex = new Regex("<a href=(?:\\\"([^\\\"]*)\\\"|'([^']*)'|([^\\\"'>]*))>a</a>", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	internal static Regex ReusableFragmentStoragePlaceholderRegex = new Regex("<span id=[\\\"']?__publishingReusableFragment[\\\"']?></span>", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	internal static Regex ReusableFragmentStorageIdSectionPrefixRegex
	{
		get
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CultureInvariantForHtmlEditorRegex))
			{
				return ReusableFragmentStorageIdSectionPrefixRegexWithCultureInvariant;
			}
			return ReusableFragmentStorageIdSectionPrefixRegexWithoutCultureInvariant;
		}
	}

	private HtmlEditorInternal()
	{
	}

	public static SPField GetReusableTextField(SPListItem item)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(item, "item");
		CommonUtilities.ConfirmNotNull(item.ContentType, "item.ContentType");
		SPContentTypeId id = item.ContentType.Id;
		CommonUtilities.ConfirmNotNull(((SPItem)item).Fields, "item.Fields");
		SPContentTypeId reusableText = ContentTypeId.ReusableText;
		if (((SPContentTypeId)(ref reusableText)).IsParentOf(id))
		{
			return ((SPItem)item).Fields.GetField("ReusableText");
		}
		SPContentTypeId reusableHtml = ContentTypeId.ReusableHtml;
		if (((SPContentTypeId)(ref reusableHtml)).IsParentOf(id))
		{
			return ((SPItem)item).Fields.GetField("ReusableHtml");
		}
		return null;
	}

	internal static string GetReusableTextFieldTitle(ICachedListItem cachedItem)
	{
		CommonUtilities.ConfirmNotNull(cachedItem, "cachedItem");
		return cachedItem[SPBuiltInFieldId.Title]?.ToString();
	}

	internal static string GetReusableTextFieldAutomaticUpdate(ICachedListItem cachedItem)
	{
		CommonUtilities.ConfirmNotNull(cachedItem, "cachedItem");
		return cachedItem["AutomaticUpdate"]?.ToString();
	}

	internal static string GetReusableTextFieldValue(ICachedListItem cachedItem)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(cachedItem, "cachedItem");
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(cachedItem["ContentTypeId"].ToString());
		SPContentTypeId reusableText = ContentTypeId.ReusableText;
		if (((SPContentTypeId)(ref reusableText)).IsParentOf(val))
		{
			object obj = cachedItem["ReusableText"];
			if (obj != null)
			{
				return SPEncode.HtmlEncode(obj.ToString());
			}
		}
		SPContentTypeId reusableHtml = ContentTypeId.ReusableHtml;
		if (((SPContentTypeId)(ref reusableHtml)).IsParentOf(val))
		{
			object obj2 = cachedItem["ReusableHtml"];
			if (obj2 != null)
			{
				return obj2.ToString();
			}
		}
		return null;
	}

	public static string GetReusableTextContent(object value)
	{
		SPListItem val = (SPListItem)((value is SPListItem) ? value : null);
		if (val == null)
		{
			SPDataSourceViewResultItem val2 = (SPDataSourceViewResultItem)((value is SPDataSourceViewResultItem) ? value : null);
			if (val2 != null)
			{
				object resultItem = val2.ResultItem;
				val = (SPListItem)((resultItem is SPListItem) ? resultItem : null);
			}
		}
		return GetReusableTextContent(val);
	}

	public static string GetReusableTextContent(SPListItem listItem)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		SPField reusableTextField = GetReusableTextField(listItem);
		if (reusableTextField == null)
		{
			return string.Empty;
		}
		return listItem.GetFormattedValue(reusableTextField.InternalName);
	}

	public static string GetReusableTextContentInViewFormat(object value)
	{
		SPListItem val = (SPListItem)((value is SPListItem) ? value : null);
		if (val == null)
		{
			SPDataSourceViewResultItem val2 = (SPDataSourceViewResultItem)((value is SPDataSourceViewResultItem) ? value : null);
			if (val2 != null)
			{
				object resultItem = val2.ResultItem;
				val = (SPListItem)((resultItem is SPListItem) ? resultItem : null);
			}
		}
		return GetReusableTextContentInViewFormat(val);
	}

	public static string GetReusableTextContentInViewFormat(SPListItem listItem)
	{
		if (listItem == null)
		{
			return string.Empty;
		}
		string text = null;
		try
		{
			bool flag = false;
			object obj = ((SPItem)listItem)["AutomaticUpdate"];
			if (obj != null)
			{
				flag = (bool)obj;
			}
			string reusableTextContent = GetReusableTextContent(listItem);
			if (flag)
			{
				return ConvertFragmentContentsToViewFormat(SPContext.Current.Site.MakeFullUrl(listItem.Url), reusableTextContent);
			}
			return reusableTextContent;
		}
		catch (ArgumentException)
		{
			return string.Empty;
		}
		catch (SPException)
		{
			return string.Empty;
		}
	}

	public static string ConvertFragmentContentsToViewFormat(string fragmentId, string fragmentHtml)
	{
		return "<span class=\"ms-rtestate-read  ms-reusableTextView\" contentEditable=\"false\" id=\"__publishingReusableFragment\" fragmentid=\"" + SPEncode.HtmlEncode(fragmentId) + "\" >" + fragmentHtml + "</span>";
	}

	public static string ConvertStorageFormatToViewFormat(string storageHtml)
	{
		bool canCacheResults = false;
		return ConvertStorageFormatToViewFormat(storageHtml, out canCacheResults);
	}

	public static string ConvertStorageFormatToViewFormat(string storageHtml, out bool canCacheResults)
	{
		return ConvertStorageFormatToViewFormat(storageHtml, out canCacheResults, SPContext.Current.Web);
	}

	public static string ConvertStorageFormatToViewFormat(string storageHtml, out bool canCacheResults, SPWeb currentWeb)
	{
		if (currentWeb == null)
		{
			throw new ArgumentException("CurrentWeb cannot be null - either SPContext.Current is null or currentWeb is an invalid reference");
		}
		canCacheResults = true;
		CommonUtilities.ConfirmNotNull(storageHtml, "storageHtml");
		GetStorageIdSectionIndexes(storageHtml, out var storageIdSectionIndex, out var storageIdSectionSuffixIndex);
		if (storageIdSectionIndex < 0 || storageIdSectionSuffixIndex < 0)
		{
			return storageHtml;
		}
		List<string> list = new List<string>();
		Match match = ReusableFragmentStorageIdRegex.Match(storageHtml, storageIdSectionIndex);
		while (match.Success && match.Index < storageIdSectionSuffixIndex)
		{
			list.Add(match.Groups[1].Value);
			match = match.NextMatch();
		}
		StringBuilder stringBuilder = new StringBuilder(storageHtml.Length);
		int num = storageIdSectionSuffixIndex;
		int num2 = 0;
		Match match2 = ReusableFragmentStoragePlaceholderRegex.Match(storageHtml, storageIdSectionSuffixIndex);
		checked
		{
			while (match2.Success)
			{
				stringBuilder.Append(storageHtml.Substring(num, match2.Index - num));
				if (num2 == list.Count)
				{
					ULSEvent.eventCmsReusableContentMalformedHeader_s.Send(Resources.GetString("ReusableTextExtraPlaceholdersFoundInBody"));
					return storageHtml;
				}
				string text = Uri.UnescapeDataString(list[num2]);
				num2++;
				if (text.IndexOf(':') >= 0)
				{
					text = ServerRelativeUrlFromFullUrl(text);
				}
				string text2 = null;
				ICacheManager manager = CacheManagerFactory.GetManager(currentWeb.Site);
				ICachedListItem cachedListItem = manager.ObjectFactory.CreateListItemFromUrl(text, currentWeb.Site.RootWeb);
				if (cachedListItem != null)
				{
					canCacheResults = !cachedListItem.HasMinorVersion;
					if (cachedListItem.UserHasRights(currentWeb, (SPBasePermissions)1))
					{
						try
						{
							text2 = GetReusableTextFieldValue(cachedListItem);
						}
						catch (KeyNotFoundException)
						{
							text2 = null;
						}
					}
				}
				if (text2 != null)
				{
					stringBuilder.Append(ConvertFragmentContentsToViewFormat(text, text2));
				}
				num = match2.Index + match2.Length;
				match2 = match2.NextMatch();
			}
			stringBuilder.Append(storageHtml.Substring(num));
			if (num2 == list.Count - 1)
			{
				ULSEvent.eventCmsReusableContentMalformedHeader_s.Send(Resources.GetString("ReusableTextNotEnoughPlaceholdersFoundInBody"));
			}
			return stringBuilder.ToString();
		}
	}

	internal static void GetStorageIdSectionIndexes(string storageHtml, out int storageIdSectionIndex, out int storageIdSectionSuffixIndex)
	{
		CommonUtilities.ConfirmNotNull(storageHtml, "storageHtml");
		storageIdSectionSuffixIndex = -1;
		int length = Math.Min(storageHtml.Length, 100);
		Match match = ReusableFragmentStorageIdSectionPrefixRegex.Match(storageHtml, 0, length);
		checked
		{
			storageIdSectionIndex = (match.Success ? (match.Index + match.Length) : (-1));
			if (storageIdSectionIndex >= 0)
			{
				Match match2 = ReusableFragmentStorageIdSectionSuffixRegex.Match(storageHtml, storageIdSectionIndex);
				storageIdSectionSuffixIndex = (match2.Success ? (match2.Index + match2.Length) : (-1));
				if (storageIdSectionSuffixIndex < 0)
				{
					ULSEvent.eventCmsReusableContentMalformedHeader_s.Send(Resources.GetString("ReusableTextIdSectionPrefixWithoutSuffix"));
				}
			}
		}
	}

	private static string ServerRelativeUrlFromFullUrl(string url)
	{
		Uri uri = new Uri(url);
		return Uri.UnescapeDataString(uri.AbsolutePath);
	}
}
