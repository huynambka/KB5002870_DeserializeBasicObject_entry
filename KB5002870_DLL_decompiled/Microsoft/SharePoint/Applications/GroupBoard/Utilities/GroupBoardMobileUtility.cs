using System;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.Utilities;

internal static class GroupBoardMobileUtility
{
	public const int AllUsersIdForGroupPicker = -2;

	public const string CurrentDateUrlKey = "Date";

	public const string CurrentUserUrlKey = "User";

	public const string DailyViewFileName = "viewdaily.aspx";

	public const string SRDispFormFileName = "dispsr.aspx";

	public const string SREditFormFileName = "editsr.aspx";

	public const string SRNewFormFileName = "newsr.aspx";

	public const string WAViewFileName = "waview.aspx";

	public const string GroupBoardFeatureId = "9C03E124-EEF7-4DC6-B5EB-86CCD207CB87";

	internal const string WhereaboutSharedComponentId = "__Whereabout_SharedComponent";

	internal static DateTime GetCurrentDate()
	{
		DateTime minValue = DateTime.MinValue;
		string urlKey = "Date";
		string urlKeyValue = SPMobileUtility.GetUrlKeyValue(HttpContext.Current, urlKey);
		if (string.IsNullOrEmpty(urlKeyValue))
		{
			minValue = ((SPContext.Current == null) ? DateTime.Today : SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).Date);
		}
		else
		{
			long ticks = Convert.ToInt64(urlKeyValue, CultureInfo.InvariantCulture);
			minValue = new DateTime(ticks);
		}
		return minValue;
	}

	internal static int GetCurrentUserId()
	{
		string urlKey = "User";
		string urlKeyValue = SPMobileUtility.GetUrlKeyValue(HttpContext.Current, urlKey);
		if (!string.IsNullOrEmpty(urlKeyValue))
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			NumberStyles style = NumberStyles.Integer;
			int result = 0;
			if (int.TryParse(urlKeyValue, style, invariantCulture, out result))
			{
				return result;
			}
		}
		return GroupBoardUtility.LogonUser.ID;
	}

	internal static int GetCurrentGroupId()
	{
		return GetCurrentGroupId(GroupBoardUtility.TopPageWhereaboutsWebPart);
	}

	internal static int GetCurrentGroupId(WhereaboutsWebPart webPart)
	{
		if (webPart != null)
		{
			return webPart.SelectedEntityId;
		}
		if (GroupBoardUtility.LogonUser != null)
		{
			return GroupBoardUtility.LogonUser.ID;
		}
		return -1;
	}

	internal static string AppendDate(string url, DateTime date)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string key = "Date";
		string keyValue = Convert.ToString(date.Ticks, invariantCulture);
		return SPMobileUtility.AppendQueryString(url, key, keyValue);
	}

	internal static string AppendUserId(string url, string userId)
	{
		return SPMobileUtility.AppendQueryString(url, "User", userId);
	}

	internal static DateTime GetDateTimeFieldValue(SPItem item, string internalName)
	{
		if (SPMobileUtility.IsValidField(item, internalName))
		{
			object obj = item[internalName];
			if (obj is DateTime)
			{
				return (DateTime)obj;
			}
		}
		return DateTime.MinValue;
	}

	internal static string ExtractUserId(string source)
	{
		string text = ";#";
		string[] separator = new string[1] { text };
		StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries;
		int num = 2;
		string[] array = source.Split(separator, num, options);
		if (array.Length == num)
		{
			return array[0];
		}
		return string.Empty;
	}

	internal static int ExtractUserIdAsInt(string source)
	{
		string text = ExtractUserId(source);
		if (!string.IsNullOrEmpty(text))
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			NumberStyles style = NumberStyles.Integer;
			int result = 0;
			if (int.TryParse(text, style, invariantCulture, out result))
			{
				return result;
			}
		}
		return -1;
	}

	internal static bool IsCurrentUserItem(SPListItem item)
	{
		SPUser logonUser = GroupBoardUtility.LogonUser;
		if (logonUser == null)
		{
			return false;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string fieldName = "Name";
		string source = Convert.ToString(item[fieldName], invariantCulture);
		int num = ExtractUserIdAsInt(source);
		return logonUser.ID == num;
	}

	internal static SPListItem GetLoginUserItem(SPList whereaboutList, string viewFields, SPWeb web)
	{
		if (whereaboutList == null)
		{
			throw new ArgumentNullException("whereaboutList");
		}
		if (string.IsNullOrEmpty(viewFields))
		{
			throw new ArgumentNullException("viewFields");
		}
		string loginUserQuery = GetLoginUserQuery(web);
		if (string.IsNullOrEmpty(loginUserQuery))
		{
			return null;
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewFields = viewFields;
		sPQuery.Query = loginUserQuery;
		SPQuery query = sPQuery;
		SPListItemCollection items = whereaboutList.GetItems(query);
		if (items.Count != 1)
		{
			return null;
		}
		return items[0];
	}

	private static string GetLoginUserQuery(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPUser currentUser = web.CurrentUser;
		if (currentUser == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where>");
		stringBuilder.Append("<In>");
		stringBuilder.Append("<FieldRef Name=\"Name\" LookupId=\"TRUE\"/>");
		stringBuilder.Append("<Values>");
		stringBuilder.Append("<Value Type=\"Integer\">" + currentUser.ID.ToString(CultureInfo.InvariantCulture) + "</Value>");
		stringBuilder.Append("</Values>");
		stringBuilder.Append("</In>");
		stringBuilder.Append("</Where>");
		return stringBuilder.ToString();
	}
}
