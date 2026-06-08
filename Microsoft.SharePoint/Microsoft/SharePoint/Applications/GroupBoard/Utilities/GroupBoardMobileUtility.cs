using System;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.Utilities
{
	// Token: 0x02003510 RID: 13584
	internal static class GroupBoardMobileUtility
	{
		// Token: 0x0601FA18 RID: 129560 RVA: 0x00AF9214 File Offset: 0x00AF7414
		internal static DateTime GetCurrentDate()
		{
			DateTime dateTime = DateTime.MinValue;
			string text = "Date";
			string urlKeyValue = SPMobileUtility.GetUrlKeyValue(HttpContext.Current, text);
			if (!string.IsNullOrEmpty(urlKeyValue))
			{
				long num = Convert.ToInt64(urlKeyValue, CultureInfo.InvariantCulture);
				dateTime = new DateTime(num);
			}
			else if (SPContext.Current != null)
			{
				dateTime = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).Date;
			}
			else
			{
				dateTime = DateTime.Today;
			}
			return dateTime;
		}

		// Token: 0x0601FA19 RID: 129561 RVA: 0x00AF928C File Offset: 0x00AF748C
		internal static int GetCurrentUserId()
		{
			string text = "User";
			string urlKeyValue = SPMobileUtility.GetUrlKeyValue(HttpContext.Current, text);
			if (!string.IsNullOrEmpty(urlKeyValue))
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				NumberStyles numberStyles = NumberStyles.Integer;
				int num = 0;
				bool flag = int.TryParse(urlKeyValue, numberStyles, invariantCulture, out num);
				if (flag)
				{
					return num;
				}
			}
			return GroupBoardUtility.LogonUser.ID;
		}

		// Token: 0x0601FA1A RID: 129562 RVA: 0x00AF92DB File Offset: 0x00AF74DB
		internal static int GetCurrentGroupId()
		{
			return GroupBoardMobileUtility.GetCurrentGroupId(GroupBoardUtility.TopPageWhereaboutsWebPart);
		}

		// Token: 0x0601FA1B RID: 129563 RVA: 0x00AF92E7 File Offset: 0x00AF74E7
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

		// Token: 0x0601FA1C RID: 129564 RVA: 0x00AF9308 File Offset: 0x00AF7508
		internal static string AppendDate(string url, DateTime date)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string text = "Date";
			string text2 = Convert.ToString(date.Ticks, invariantCulture);
			return SPMobileUtility.AppendQueryString(url, text, text2);
		}

		// Token: 0x0601FA1D RID: 129565 RVA: 0x00AF9337 File Offset: 0x00AF7537
		internal static string AppendUserId(string url, string userId)
		{
			return SPMobileUtility.AppendQueryString(url, "User", userId);
		}

		// Token: 0x0601FA1E RID: 129566 RVA: 0x00AF9348 File Offset: 0x00AF7548
		internal static DateTime GetDateTimeFieldValue(SPItem item, string internalName)
		{
			bool flag = SPMobileUtility.IsValidField(item, internalName);
			if (flag)
			{
				object obj = item[internalName];
				if (obj is DateTime)
				{
					return (DateTime)obj;
				}
			}
			return DateTime.MinValue;
		}

		// Token: 0x0601FA1F RID: 129567 RVA: 0x00AF937C File Offset: 0x00AF757C
		internal static string ExtractUserId(string source)
		{
			string text = ";#";
			string[] array = new string[] { text };
			StringSplitOptions stringSplitOptions = StringSplitOptions.RemoveEmptyEntries;
			int num = 2;
			string[] array2 = source.Split(array, num, stringSplitOptions);
			if (array2.Length == num)
			{
				return array2[0];
			}
			return string.Empty;
		}

		// Token: 0x0601FA20 RID: 129568 RVA: 0x00AF93C0 File Offset: 0x00AF75C0
		internal static int ExtractUserIdAsInt(string source)
		{
			string text = GroupBoardMobileUtility.ExtractUserId(source);
			if (!string.IsNullOrEmpty(text))
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				NumberStyles numberStyles = NumberStyles.Integer;
				int num = 0;
				bool flag = int.TryParse(text, numberStyles, invariantCulture, out num);
				if (flag)
				{
					return num;
				}
			}
			return -1;
		}

		// Token: 0x0601FA21 RID: 129569 RVA: 0x00AF93FC File Offset: 0x00AF75FC
		internal static bool IsCurrentUserItem(SPListItem item)
		{
			SPUser logonUser = GroupBoardUtility.LogonUser;
			if (logonUser == null)
			{
				return false;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string text = "Name";
			string text2 = Convert.ToString(item[text], invariantCulture);
			int num = GroupBoardMobileUtility.ExtractUserIdAsInt(text2);
			return logonUser.ID == num;
		}

		// Token: 0x0601FA22 RID: 129570 RVA: 0x00AF9440 File Offset: 0x00AF7640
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
			string loginUserQuery = GroupBoardMobileUtility.GetLoginUserQuery(web);
			if (string.IsNullOrEmpty(loginUserQuery))
			{
				return null;
			}
			SPQuery spquery = new SPQuery
			{
				ViewFields = viewFields,
				Query = loginUserQuery
			};
			SPListItemCollection items = whereaboutList.GetItems(spquery);
			if (items.Count != 1)
			{
				return null;
			}
			return items[0];
		}

		// Token: 0x0601FA23 RID: 129571 RVA: 0x00AF94B0 File Offset: 0x00AF76B0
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

		// Token: 0x04019E2F RID: 106031
		public const int AllUsersIdForGroupPicker = -2;

		// Token: 0x04019E30 RID: 106032
		public const string CurrentDateUrlKey = "Date";

		// Token: 0x04019E31 RID: 106033
		public const string CurrentUserUrlKey = "User";

		// Token: 0x04019E32 RID: 106034
		public const string DailyViewFileName = "viewdaily.aspx";

		// Token: 0x04019E33 RID: 106035
		public const string SRDispFormFileName = "dispsr.aspx";

		// Token: 0x04019E34 RID: 106036
		public const string SREditFormFileName = "editsr.aspx";

		// Token: 0x04019E35 RID: 106037
		public const string SRNewFormFileName = "newsr.aspx";

		// Token: 0x04019E36 RID: 106038
		public const string WAViewFileName = "waview.aspx";

		// Token: 0x04019E37 RID: 106039
		public const string GroupBoardFeatureId = "9C03E124-EEF7-4DC6-B5EB-86CCD207CB87";

		// Token: 0x04019E38 RID: 106040
		internal const string WhereaboutSharedComponentId = "__Whereabout_SharedComponent";
	}
}
