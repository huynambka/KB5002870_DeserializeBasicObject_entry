using System;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal static class CachedListItemUtils
{
	internal const string SPListItemUIVersionString = "_UIVersion";

	internal const int SPListItemMaxMinorVersion = 512;

	private static readonly Guid ResourcePathKillSwitch = new Guid("43C4BA34-7092-4B5C-9C22-26DF8F508AB2");

	internal static DateTime GetDateTime(SPListItem item, Guid fieldId)
	{
		DateTime dateTime = DateTime.MinValue;
		object obj = item[fieldId];
		if (obj != null)
		{
			try
			{
				dateTime = (DateTime)obj;
				if (!item.ListItems.SourceQuery.DatesInUtc)
				{
					dateTime = ConsoleUtilities.CorrectDate(dateTime);
				}
			}
			catch (InvalidCastException)
			{
			}
		}
		return dateTime;
	}

	public static string GetItemId(PublishingPage page)
	{
		if (page == null)
		{
			return string.Empty;
		}
		return GetItemId(page.ListItem);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "BAD911C7-F77C-41DF-8092-E2A508EAE89D" })]
	public static string GetItemId(SPListItem item)
	{
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/23/2016", "CachedListItemUtilsResourcePath"))
		{
			return GetItemPath(item).DecodedUrl.ToUpperInvariant();
		}
		return GetItemUrl(item).ToUpperInvariant();
	}

	[PoundPercentUnsafe(Message = "Use GetItemPath(SPListItem) instead.", ID = "BAD911C7-F77C-41DF-8092-E2A508EAE89D")]
	public static string GetItemUrl(SPListItem item)
	{
		CommonUtilities.ConfirmNotNull(item, "item");
		string text = item.ParentList.ParentWeb.ServerRelativeUrl;
		if (!text.EndsWith("/", StringComparison.Ordinal))
		{
			text += "/";
		}
		return text + item.Url;
	}

	public static SPResourcePath GetItemPath(SPListItem item)
	{
		CommonUtilities.ConfirmNotNull(item, "item");
		return SPUrlUtility.CombineUrl(item.ParentList.ParentWeb.ServerRelativePath, item.Path);
	}

	public static object GetValueAsEnum(ICachedListItem cachedListItem, Guid fieldIndex, Type enumType, object defaultValue)
	{
		if (cachedListItem != null)
		{
			return cachedListItem.GetValueAsEnum(fieldIndex, enumType, defaultValue);
		}
		return defaultValue;
	}
}
