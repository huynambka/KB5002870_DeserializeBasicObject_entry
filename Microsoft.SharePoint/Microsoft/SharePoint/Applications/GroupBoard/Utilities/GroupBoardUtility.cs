using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Applications.GroupBoard.Utilities
{
	// Token: 0x02003513 RID: 13587
	internal static class GroupBoardUtility
	{
		// Token: 0x1700A2DE RID: 41694
		// (get) Token: 0x0601FA2F RID: 129583 RVA: 0x00AF9780 File Offset: 0x00AF7980
		internal static int NoOneId
		{
			get
			{
				return -3;
			}
		}

		// Token: 0x1700A2DF RID: 41695
		// (get) Token: 0x0601FA30 RID: 129584 RVA: 0x00AF9784 File Offset: 0x00AF7984
		internal static int AllUsersId
		{
			get
			{
				return -2;
			}
		}

		// Token: 0x0601FA31 RID: 129585 RVA: 0x00AF9788 File Offset: 0x00AF7988
		internal static void Assert(bool condition)
		{
		}

		// Token: 0x1700A2E0 RID: 41696
		// (get) Token: 0x0601FA32 RID: 129586 RVA: 0x00AF978A File Offset: 0x00AF798A
		internal static SPContext SharePointContext
		{
			get
			{
				return SPContext.GetContext(HttpContext.Current);
			}
		}

		// Token: 0x0601FA33 RID: 129587 RVA: 0x00AF9796 File Offset: 0x00AF7996
		internal static SPRegionalSettings ContextRegionalSettings()
		{
			return GroupBoardUtility.SharePointContext.RegionalSettings;
		}

		// Token: 0x0601FA34 RID: 129588 RVA: 0x00AF97A2 File Offset: 0x00AF79A2
		internal static SPWeb GetSharePointWeb()
		{
			return GroupBoardUtility.SharePointContext.Web;
		}

		// Token: 0x0601FA35 RID: 129589 RVA: 0x00AF97AE File Offset: 0x00AF79AE
		internal static SPView GetDefaultNonWorkingDaysView()
		{
			return GroupBoardUtility.GetDefaultNonWorkingDaysView(GroupBoardUtility.GetSharePointWeb());
		}

		// Token: 0x0601FA36 RID: 129590 RVA: 0x00AF97BC File Offset: 0x00AF79BC
		internal static SPView GetDefaultNonWorkingDaysView(SPWeb web)
		{
			SPList holidaysList = GroupBoardUtility.GetHolidaysList(web);
			if (holidaysList == null)
			{
				return null;
			}
			foreach (object obj in holidaysList.Views)
			{
				SPView spview = (SPView)obj;
				if (spview.BaseViewID.Equals("3"))
				{
					return spview;
				}
			}
			return null;
		}

		// Token: 0x0601FA37 RID: 129591 RVA: 0x00AF9838 File Offset: 0x00AF7A38
		internal static string MakeLayoutsUrl(SPWeb web, string layoutsRelativeUrl, bool relative, bool localizable, bool useThreadCulture)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!relative)
			{
				stringBuilder.Append(SPUtility.GetWebLayoutsFolder(web));
			}
			else
			{
				stringBuilder.Append("/" + SPUtility.GetLayoutsFolder(web) + "/");
			}
			if (localizable)
			{
				stringBuilder.Append(useThreadCulture ? Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) : web.Language.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append("/");
			}
			if (!string.IsNullOrEmpty(layoutsRelativeUrl))
			{
				stringBuilder.Append(layoutsRelativeUrl);
			}
			return SPHttpUtility.UrlPathEncode(stringBuilder.ToString(), true, true);
		}

		// Token: 0x1700A2E1 RID: 41697
		// (get) Token: 0x0601FA38 RID: 129592 RVA: 0x00AF98E4 File Offset: 0x00AF7AE4
		internal static SPUser LogonUser
		{
			get
			{
				SPContext sharePointContext = GroupBoardUtility.SharePointContext;
				return sharePointContext.Web.CurrentUser;
			}
		}

		// Token: 0x0601FA39 RID: 129593 RVA: 0x00AF9904 File Offset: 0x00AF7B04
		internal static SPUser GetAuthor(SPListItem listItem)
		{
			if (listItem == null)
			{
				return null;
			}
			object obj = listItem["Author"];
			if (obj == null)
			{
				return null;
			}
			string text = (string)obj;
			int num = Convert.ToInt32(text.Substring(0, text.IndexOf(";#", StringComparison.Ordinal)), CultureInfo.InvariantCulture);
			SPUser spuser;
			try
			{
				SPWeb sharePointWeb = GroupBoardUtility.GetSharePointWeb();
				spuser = sharePointWeb.SiteUsers.GetByID(num);
			}
			catch (SPException)
			{
				spuser = null;
			}
			return spuser;
		}

		// Token: 0x0601FA3A RID: 129594 RVA: 0x00AF997C File Offset: 0x00AF7B7C
		internal static SPList GetListByBaseType(SPListTemplateType type)
		{
			SPContext sharePointContext = GroupBoardUtility.SharePointContext;
			return GroupBoardUtility.GetListByBaseType(sharePointContext.Web, type);
		}

		// Token: 0x0601FA3B RID: 129595 RVA: 0x00AF999C File Offset: 0x00AF7B9C
		internal static bool IsRecurrence(SPItem item)
		{
			bool flag;
			try
			{
				flag = Convert.ToBoolean(item["fRecurrence"], CultureInfo.InvariantCulture);
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601FA3C RID: 129596 RVA: 0x00AF99D8 File Offset: 0x00AF7BD8
		internal static SPList GetListByBaseType(SPWeb web, SPListTemplateType type)
		{
			if (web == null)
			{
				throw new ArgumentNullException();
			}
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.BaseTemplate == type)
				{
					return splist;
				}
			}
			return null;
		}

		// Token: 0x0601FA3D RID: 129597 RVA: 0x00AF9A44 File Offset: 0x00AF7C44
		internal static SPList GetListByInternalName(SPWeb web, string internalName)
		{
			Guid guid = new Guid(internalName);
			return GroupBoardUtility.GetListByGuid(web, guid);
		}

		// Token: 0x0601FA3E RID: 129598 RVA: 0x00AF9A60 File Offset: 0x00AF7C60
		internal static SPList GetListByGuid(SPWeb web, Guid guid)
		{
			if (web == null)
			{
				throw new ArgumentNullException();
			}
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.ID == guid)
				{
					return splist;
				}
			}
			return null;
		}

		// Token: 0x0601FA3F RID: 129599 RVA: 0x00AF9AD0 File Offset: 0x00AF7CD0
		internal static string AppendListId(string url, SPList list)
		{
			if (string.IsNullOrEmpty(url))
			{
				return string.Empty;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string urlAppendSymbol = GroupBoardUtility.GetUrlAppendSymbol(url);
			string text = "List";
			string text2 = Convert.ToString(list.ID, invariantCulture);
			string text3 = SPHttpUtility.UrlKeyValueEncode(text2);
			return string.Concat(new string[] { url, urlAppendSymbol, text, "=", text3 });
		}

		// Token: 0x0601FA40 RID: 129600 RVA: 0x00AF9B48 File Offset: 0x00AF7D48
		internal static string AppendListItemId(string url, SPListItem item)
		{
			if (string.IsNullOrEmpty(url) || item == null)
			{
				return string.Empty;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string urlAppendSymbol = GroupBoardUtility.GetUrlAppendSymbol(url);
			string text = "ID";
			string text2 = Convert.ToString(item.ID, invariantCulture);
			if (!string.IsNullOrEmpty(item.RecurrenceID))
			{
				text2 = item.RecurrenceID;
			}
			return string.Concat(new string[] { url, urlAppendSymbol, text, "=", text2 });
		}

		// Token: 0x0601FA41 RID: 129601 RVA: 0x00AF9BC8 File Offset: 0x00AF7DC8
		internal static string GetUrlAppendSymbol(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				return string.Empty;
			}
			string text = "?";
			if (url.IndexOf(text, StringComparison.Ordinal) != -1)
			{
				text = "&";
			}
			return text;
		}

		// Token: 0x0601FA42 RID: 129602 RVA: 0x00AF9BFB File Offset: 0x00AF7DFB
		internal static SPList GetScheduleList()
		{
			return GroupBoardUtility.GetListByBaseType((SPListTemplateType)400);
		}

		// Token: 0x0601FA43 RID: 129603 RVA: 0x00AF9C07 File Offset: 0x00AF7E07
		internal static SPList GetScheduleList(SPWeb web)
		{
			return GroupBoardUtility.GetListByBaseType(web, (SPListTemplateType)400);
		}

		// Token: 0x0601FA44 RID: 129604 RVA: 0x00AF9C14 File Offset: 0x00AF7E14
		internal static SPList GetFacilitiesList(SPWeb web)
		{
			return GroupBoardUtility.GetListByBaseType(web, SPListTemplateType.Facility);
		}

		// Token: 0x0601FA45 RID: 129605 RVA: 0x00AF9C21 File Offset: 0x00AF7E21
		internal static SPList GetHolidaysList()
		{
			return GroupBoardUtility.GetListByBaseType(SPListTemplateType.Holidays);
		}

		// Token: 0x0601FA46 RID: 129606 RVA: 0x00AF9C2D File Offset: 0x00AF7E2D
		internal static SPList GetHolidaysList(SPWeb web)
		{
			return GroupBoardUtility.GetListByBaseType(web, SPListTemplateType.Holidays);
		}

		// Token: 0x0601FA47 RID: 129607 RVA: 0x00AF9C3A File Offset: 0x00AF7E3A
		internal static SPList GetWhereAboutsList()
		{
			return GroupBoardUtility.GetListByBaseType(SPListTemplateType.Whereabouts);
		}

		// Token: 0x0601FA48 RID: 129608 RVA: 0x00AF9C46 File Offset: 0x00AF7E46
		internal static SPList GetWhereAboutsList(SPWeb web)
		{
			return GroupBoardUtility.GetListByBaseType(web, SPListTemplateType.Whereabouts);
		}

		// Token: 0x0601FA49 RID: 129609 RVA: 0x00AF9C53 File Offset: 0x00AF7E53
		internal static SPList GetCallTrackingList()
		{
			return GroupBoardUtility.GetListByBaseType(SPListTemplateType.CallTrack);
		}

		// Token: 0x0601FA4A RID: 129610 RVA: 0x00AF9C5F File Offset: 0x00AF7E5F
		internal static SPList GetCallTrackingList(SPWeb web)
		{
			return GroupBoardUtility.GetListByBaseType(web, SPListTemplateType.CallTrack);
		}

		// Token: 0x0601FA4B RID: 129611 RVA: 0x00AF9C6C File Offset: 0x00AF7E6C
		internal static SPList GetCirculationsList()
		{
			return GroupBoardUtility.GetListByBaseType(SPListTemplateType.Circulation);
		}

		// Token: 0x0601FA4C RID: 129612 RVA: 0x00AF9C78 File Offset: 0x00AF7E78
		internal static SPList GetCirculationsList(SPWeb web)
		{
			return GroupBoardUtility.GetListByBaseType(web, SPListTemplateType.Circulation);
		}

		// Token: 0x1700A2E2 RID: 41698
		// (get) Token: 0x0601FA4D RID: 129613 RVA: 0x00AF9C85 File Offset: 0x00AF7E85
		internal static SPList TimeCardList
		{
			get
			{
				return GroupBoardUtility.GetListByBaseType(SPListTemplateType.Timecard);
			}
		}

		// Token: 0x0601FA4E RID: 129614 RVA: 0x00AF9C94 File Offset: 0x00AF7E94
		internal static bool UserIdIsParticipants(SPItem item, int id)
		{
			if (id == GroupBoardUtility.NoOneId)
			{
				return false;
			}
			if (GroupBoardUtility.IsReservation(item))
			{
				return false;
			}
			string text = Convert.ToString(item["ParticipantsPicker"], CultureInfo.InvariantCulture);
			if (!string.IsNullOrEmpty(text))
			{
				return GroupBoardUtility.IsParticipantsInvolveUser(text, id);
			}
			text = Convert.ToString(item["Participants"], CultureInfo.InvariantCulture);
			return GroupBoardUtility.IsIdListInvolveId(text, id);
		}

		// Token: 0x0601FA4F RID: 129615 RVA: 0x00AF9CF8 File Offset: 0x00AF7EF8
		internal static bool IsSchedule(SPContentTypeId id)
		{
			return id.IsChildOf(ContentTypeId.Schedule);
		}

		// Token: 0x0601FA50 RID: 129616 RVA: 0x00AF9D08 File Offset: 0x00AF7F08
		internal static bool IsSchedule(SPItem item)
		{
			SPListItem splistItem = item as SPListItem;
			return splistItem != null && GroupBoardUtility.IsSchedule(splistItem.ContentType.Id);
		}

		// Token: 0x0601FA51 RID: 129617 RVA: 0x00AF9D31 File Offset: 0x00AF7F31
		internal static bool IsReservation(SPContentTypeId id)
		{
			return id.IsChildOf(ContentTypeId.Reservations);
		}

		// Token: 0x0601FA52 RID: 129618 RVA: 0x00AF9D40 File Offset: 0x00AF7F40
		internal static bool IsReservation(string contentTypeId)
		{
			if (!string.IsNullOrEmpty(contentTypeId))
			{
				SPContentTypeId spcontentTypeId = new SPContentTypeId(contentTypeId);
				return GroupBoardUtility.IsReservation(spcontentTypeId);
			}
			return false;
		}

		// Token: 0x0601FA53 RID: 129619 RVA: 0x00AF9D68 File Offset: 0x00AF7F68
		internal static bool IsReservation(SPItem item)
		{
			SPListItem splistItem = item as SPListItem;
			return splistItem != null && splistItem.ContentType != null && GroupBoardUtility.IsReservation(splistItem.ContentType.Id);
		}

		// Token: 0x0601FA54 RID: 129620 RVA: 0x00AF9D9C File Offset: 0x00AF7F9C
		internal static bool IsScheduleAndReservation(SPItem item)
		{
			SPListItem splistItem = item as SPListItem;
			return splistItem != null && splistItem.ContentType != null && GroupBoardUtility.IsScheduleAndReservation(splistItem.ContentType.Id);
		}

		// Token: 0x0601FA55 RID: 129621 RVA: 0x00AF9DCD File Offset: 0x00AF7FCD
		internal static bool IsScheduleAndReservation(SPContentTypeId id)
		{
			return id.IsChildOf(ContentTypeId.ScheduleAndReservations);
		}

		// Token: 0x0601FA56 RID: 129622 RVA: 0x00AF9DDB File Offset: 0x00AF7FDB
		internal static bool IsOfficialNotice(SPContentTypeId id)
		{
			return id.IsChildOf(ContentTypeId.OfficialNotice);
		}

		// Token: 0x0601FA57 RID: 129623 RVA: 0x00AF9DEC File Offset: 0x00AF7FEC
		internal static bool IsOfficialNotice(SPListItem listItem)
		{
			if (listItem.ContentType != null)
			{
				return GroupBoardUtility.IsOfficialNotice(listItem.ContentType.Id);
			}
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ContentTypeId");
			return !string.IsNullOrEmpty(value) && GroupBoardUtility.IsOfficialNotice(new SPContentTypeId(value));
		}

		// Token: 0x0601FA58 RID: 129624 RVA: 0x00AF9E3C File Offset: 0x00AF803C
		internal static bool IsIdListInvolveId(string idList, int id)
		{
			return idList != null && idList.Contains(";#" + id + ";#");
		}

		// Token: 0x0601FA59 RID: 129625 RVA: 0x00AF9E60 File Offset: 0x00AF8060
		internal static string[] LookupValueIds(string lookupValue)
		{
			List<string> list = new List<string>();
			List<string> list2 = SPUtility.ParseMultiColumnValue(lookupValue);
			for (int i = 0; i < list2.Count; i += 2)
			{
				if (!string.IsNullOrEmpty(list2[i]))
				{
					SPWeb web = SPContext.Current.Web;
					if (list2[i].Equals("-1", StringComparison.OrdinalIgnoreCase) && web != null)
					{
						SPUser byLoginNoThrow = web.AllUsers.GetByLoginNoThrow(list2[i + 1]);
						if (byLoginNoThrow != null)
						{
							list.Add(byLoginNoThrow.ID.ToString(CultureInfo.InvariantCulture));
						}
					}
					else
					{
						list.Add(list2[i]);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0601FA5A RID: 129626 RVA: 0x00AF9F08 File Offset: 0x00AF8108
		internal static string[] SplitIdsString(string ids)
		{
			if (string.IsNullOrEmpty(ids))
			{
				return new string[0];
			}
			List<string> list = new List<string>();
			string[] array = new string[] { ";#" };
			string[] array2 = ids.Split(array, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array2.Length; i++)
			{
				list.Add(array2[i]);
			}
			return list.ToArray();
		}

		// Token: 0x0601FA5B RID: 129627 RVA: 0x00AF9F64 File Offset: 0x00AF8164
		internal static string LookupValueToParticipants(string lookupValue)
		{
			string[] array = GroupBoardUtility.LookupValueIds(lookupValue);
			array = GroupBoardUtility.ExpandGroupId(array);
			return GroupBoardUtility.IdsString(array);
		}

		// Token: 0x0601FA5C RID: 129628 RVA: 0x00AF9F88 File Offset: 0x00AF8188
		internal static string IdsString(string[] ids)
		{
			if (ids.Length == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in ids)
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.Append(";#");
				}
				stringBuilder.Append(text + ";#");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601FA5D RID: 129629 RVA: 0x00AF9FE8 File Offset: 0x00AF81E8
		internal static string ParticipantsToLookupValue(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return string.Empty;
			}
			string[] array = GroupBoardUtility.SplitIdsString(value);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in array)
			{
				if (stringBuilder.Length != 0)
				{
					stringBuilder.Append(";#");
				}
				stringBuilder.Append(text + ";#dummy");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601FA5E RID: 129630 RVA: 0x00AFA058 File Offset: 0x00AF8258
		internal static string[] ExpandGroupId(string[] ids)
		{
			ConcreteSchedule concreteSchedule = new ConcreteSchedule();
			return concreteSchedule.ExpandGroupId(ids);
		}

		// Token: 0x0601FA5F RID: 129631 RVA: 0x00AFA074 File Offset: 0x00AF8274
		internal static bool IsParticipantsInvolveUser(string participants, int id)
		{
			string[] array = GroupBoardUtility.LookupValueIds(participants);
			string[] array2 = GroupBoardUtility.ExpandGroupId(array);
			foreach (string text in array2)
			{
				int num = int.Parse(text, CultureInfo.InvariantCulture);
				if (num == id)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601FA60 RID: 129632 RVA: 0x00AFA0C4 File Offset: 0x00AF82C4
		internal static bool IsLookupValueInvolveId(string lookupValue, int id)
		{
			string[] array = GroupBoardUtility.LookupValueIds(lookupValue);
			foreach (string text in array)
			{
				int num = int.Parse(text, CultureInfo.InvariantCulture);
				if (num == id)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601FA61 RID: 129633 RVA: 0x00AFA10C File Offset: 0x00AF830C
		internal static string[] Unique(string[] ids)
		{
			if (ids.Length == 0)
			{
				return new string[0];
			}
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			List<string> list = new List<string>();
			foreach (string text in ids)
			{
				if (!dictionary.ContainsKey(text))
				{
					dictionary[text] = true;
					list.Add(text);
				}
			}
			return list.ToArray();
		}

		// Token: 0x0601FA62 RID: 129634 RVA: 0x00AFA168 File Offset: 0x00AF8368
		internal static string ConvertMultiColumnValueToString(List<string> subColumnValues, bool bAddLeadingTailingDelimiter)
		{
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder(255);
			for (int i = 0; i < subColumnValues.Count; i++)
			{
				string text = subColumnValues[i];
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Replace(";", ";;");
				}
				if (!string.IsNullOrEmpty(text))
				{
					flag = true;
				}
				if (bAddLeadingTailingDelimiter || i != 0)
				{
					stringBuilder.Append(";#");
				}
				stringBuilder.Append(text);
			}
			if (flag)
			{
				if (bAddLeadingTailingDelimiter)
				{
					stringBuilder.Append(";#");
				}
				return stringBuilder.ToString();
			}
			return string.Empty;
		}

		// Token: 0x0601FA63 RID: 129635 RVA: 0x00AFA1F8 File Offset: 0x00AF83F8
		internal static string GetQueryStringForSRList()
		{
			return "<OrderBy><FieldRef Name='EventDate' Ascending='TRUE' /><FieldRef Name='EndDate' Ascending='TRUE' /></OrderBy><Where><DateRangesOverlap><FieldRef Name='EventDate' /><FieldRef Name='EndDate' /><FieldRef Name='RecurrenceID' /><Value Type='DateTime'><Month /></Value></DateRangesOverlap></Where>";
		}

		// Token: 0x0601FA64 RID: 129636 RVA: 0x00AFA20C File Offset: 0x00AF840C
		internal static SPListItemCollection GetUsersUnreadMemo(SPUser user, SPList list)
		{
			if (user == null || list == null)
			{
				return null;
			}
			return list.GetItems(new SPQuery
			{
				Query = "<Where><And><Eq><FieldRef LookupId=\"True\" Name=\"ExpandedCallTo\"/><Value Type=\"Integer\">" + user.ID + "</Value></Eq><Eq><FieldRef Name=\"Resolved\"/><Value Type=\"Integer\">0</Value></Eq></And></Where><OrderBy><FieldRef Name=\"CallTime\" Ascending=\"FALSE\"></FieldRef></OrderBy>",
				RowLimit = 3U,
				ViewFields = "<FieldRef Name=\"Title\" /><FieldRef Name=\"CallTime\" />"
			});
		}

		// Token: 0x0601FA65 RID: 129637 RVA: 0x00AFA260 File Offset: 0x00AF8460
		internal static string QueryStringReplaceKey(NameValueCollection keys, string targetKey, string value)
		{
			string text = string.Empty;
			bool flag = true;
			foreach (object obj in keys)
			{
				string text2 = (string)obj;
				if (text2 != targetKey)
				{
					text += (flag ? "" : "&");
					text = text + text2 + "=" + SPHttpUtility.UrlKeyValueEncode(keys[text2]);
					flag = false;
				}
			}
			if (!flag)
			{
				text += "&";
			}
			text = text + targetKey + "=" + SPHttpUtility.UrlKeyValueEncode(value);
			return text;
		}

		// Token: 0x0601FA66 RID: 129638 RVA: 0x00AFA318 File Offset: 0x00AF8518
		internal static string BuildQueryString(NameValueCollection keyVals)
		{
			string text = string.Empty;
			bool flag = true;
			foreach (object obj in keyVals)
			{
				string text2 = (string)obj;
				text += (flag ? "" : "&");
				text = text + SPHttpUtility.UrlKeyValueEncode(text2) + "=" + SPHttpUtility.UrlKeyValueEncode(keyVals[text2]);
				flag = false;
			}
			return text;
		}

		// Token: 0x0601FA67 RID: 129639 RVA: 0x00AFA3A8 File Offset: 0x00AF85A8
		internal static string SetQueryString(string qstring, string key, string value)
		{
			NameValueCollection nameValueFromQueryString = GroupBoardUtility.GetNameValueFromQueryString(qstring);
			return GroupBoardUtility.QueryStringReplaceKey(nameValueFromQueryString, key, value);
		}

		// Token: 0x0601FA68 RID: 129640 RVA: 0x00AFA3C4 File Offset: 0x00AF85C4
		internal static string RemoveQueryString(string qstring, string key)
		{
			NameValueCollection nameValueFromQueryString = GroupBoardUtility.GetNameValueFromQueryString(qstring);
			if (nameValueFromQueryString[key] != null)
			{
				nameValueFromQueryString.Remove(key);
			}
			return GroupBoardUtility.BuildQueryString(nameValueFromQueryString);
		}

		// Token: 0x0601FA69 RID: 129641 RVA: 0x00AFA3F0 File Offset: 0x00AF85F0
		internal static NameValueCollection GetNameValueFromQueryString(string qstring)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			if (string.IsNullOrEmpty(qstring))
			{
				return nameValueCollection;
			}
			string[] array = qstring.Split(new char[] { '&' });
			foreach (string text in array)
			{
				string[] array3 = text.Split(new char[] { '=' });
				if (array3.Length > 1)
				{
					nameValueCollection.Add(array3[0], SPHttpUtility.UrlKeyValueDecode(array3[1]));
				}
			}
			return nameValueCollection;
		}

		// Token: 0x0601FA6A RID: 129642 RVA: 0x00AFA470 File Offset: 0x00AF8670
		internal static string GetShortDateFormatString(SPRegionalSettings regionalSettings)
		{
			if (regionalSettings != null)
			{
				bool flag = false;
				string @string = SPResource.GetString("MonthFormatString", new object[0]);
				string string2 = SPResource.GetString("ShortDateFormat", new object[0]);
				CultureInfo cultureInfo = new CultureInfo((int)regionalSettings.LocaleId);
				string text = cultureInfo.DateTimeFormat.ShortDatePattern;
				string dateSeparator = cultureInfo.DateTimeFormat.DateSeparator;
				StringSplitOptions stringSplitOptions = StringSplitOptions.RemoveEmptyEntries;
				string[] array = text.Split(new string[] { dateSeparator }, stringSplitOptions);
				foreach (string text2 in array)
				{
					if (text2.Contains(@string) || text2.Contains(string2))
					{
						if (!flag)
						{
							text = text2;
							flag = true;
						}
						else
						{
							text = text + dateSeparator + text2;
						}
					}
				}
				return text;
			}
			return string.Empty;
		}

		// Token: 0x0601FA6B RID: 129643 RVA: 0x00AFA540 File Offset: 0x00AF8740
		internal static TimeSpan GetTimeSpanFromTimeZone(SPTimeZone timeZone)
		{
			DateTime utcNow = DateTime.UtcNow;
			return timeZone.UTCToLocalTime(utcNow).Subtract(utcNow);
		}

		// Token: 0x0601FA6C RID: 129644 RVA: 0x00AFA563 File Offset: 0x00AF8763
		internal static DateOptions CreateDateOptions(SPRegionalSettings region)
		{
			return GroupBoardUtility.CreateDateOptions(region, null);
		}

		// Token: 0x0601FA6D RID: 129645 RVA: 0x00AFA56C File Offset: 0x00AF876C
		internal static DateOptions CreateDateOptions(SPRegionalSettings region, string selectedDate)
		{
			return new DateOptions(region.LocaleId.ToString(CultureInfo.InvariantCulture), (SPCalendarType)region.CalendarType, "0111110", (region.FirstDayOfWeek >= 0U) ? region.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture) : null, region.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), (region.TimeZone.ID >= 0) ? GroupBoardUtility.GetTimeSpanFromTimeZone(region.TimeZone).ToString() : null, selectedDate);
		}

		// Token: 0x0601FA6E RID: 129646 RVA: 0x00AFA5FC File Offset: 0x00AF87FC
		internal static string FormatedMonthYear(DateTime queryDate, SPRegionalSettings settings)
		{
			ISimpleDateConverter simpleDateConverter = new SimpleDateConverter(settings);
			DateOptions dateOptions = GroupBoardUtility.CreateDateOptions(settings);
			return dateOptions.GetMonthYearString(simpleDateConverter.ConvertDateTime(queryDate));
		}

		// Token: 0x0601FA6F RID: 129647 RVA: 0x00AFA85C File Offset: 0x00AF8A5C
		internal static Collection<int> GetUsersGrantedPermissionsToWeb(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException();
			}
			Collection<int> col = new Collection<int>();
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(web.Site.ID))
				{
					using (SPWeb spweb = spsite.OpenWeb(web.ID))
					{
						foreach (object obj in spweb.SiteAdministrators)
						{
							SPUser spuser = (SPUser)obj;
							col.Add(spuser.ID);
						}
						foreach (object obj2 in spweb.Users)
						{
							SPUser spuser2 = (SPUser)obj2;
							if (!col.Contains(spuser2.ID))
							{
								col.Add(spuser2.ID);
							}
						}
						foreach (object obj3 in spweb.Groups)
						{
							SPGroup spgroup = (SPGroup)obj3;
							foreach (object obj4 in spgroup.Users)
							{
								SPUser spuser3 = (SPUser)obj4;
								if (!col.Contains(spuser3.ID))
								{
									col.Add(spuser3.ID);
								}
							}
						}
					}
				}
			});
			return col;
		}

		// Token: 0x1700A2E3 RID: 41699
		// (get) Token: 0x0601FA70 RID: 129648 RVA: 0x00AFA8A8 File Offset: 0x00AF8AA8
		internal static WhereaboutsWebPart TopPageWhereaboutsWebPart
		{
			get
			{
				SPContext context = SPContext.GetContext(HttpContext.Current);
				if (context != null && context.Web != null)
				{
					Guid guid = new Guid("B7E6AEDD-20D5-4D56-A8F0-3F1D7D83E4ED");
					string text = context.Web.Url + "/default.aspx";
					SPLimitedWebPartManager limitedWebPartManager = context.Web.GetLimitedWebPartManager(text, PersonalizationScope.User);
					foreach (object obj in limitedWebPartManager.WebParts)
					{
						global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
						if (webPart != null && guid.Equals(webPart.GetType().GUID))
						{
							return webPart as WhereaboutsWebPart;
						}
					}
				}
				return null;
			}
		}

		// Token: 0x0601FA71 RID: 129649 RVA: 0x00AFA978 File Offset: 0x00AF8B78
		internal static bool CanEditWAList()
		{
			SPList whereAboutsList = GroupBoardUtility.GetWhereAboutsList();
			return whereAboutsList != null && whereAboutsList.DoesUserHavePermissions(SPBasePermissions.AddListItems);
		}

		// Token: 0x0601FA72 RID: 129650 RVA: 0x00AFA998 File Offset: 0x00AF8B98
		internal static void GetWAChoices(ref string stIn, ref string stOOF, ref string stHome)
		{
			stIn = SPResource.GetString("WAWhereaboutsFieldIn", new object[0]);
			stOOF = SPResource.GetString("WAWhereaboutsFieldOOF", new object[0]);
			stHome = SPResource.GetString("WAWhereaboutsFieldHome", new object[0]);
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\layouts\\" + Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "\\gbw\\gbwwachoices.xml", SPUtility.ContextCompatibilityLevel);
			if (!File.Exists(versionedGenericSetupPath))
			{
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				xmlDocument.Load(versionedGenericSetupPath);
			}
			catch (XmlException)
			{
				return;
			}
			XmlNodeList xmlNodeList = xmlDocument.DocumentElement.SelectNodes("//WAChoices/Choice");
			if (xmlNodeList.Count >= 0)
			{
				stIn = xmlNodeList.Item(0).InnerText;
			}
			if (xmlNodeList.Count >= 1)
			{
				stOOF = xmlNodeList.Item(1).InnerText;
			}
			if (xmlNodeList.Count >= 2)
			{
				stHome = xmlNodeList.Item(2).InnerText;
			}
		}

		// Token: 0x0601FA73 RID: 129651 RVA: 0x00AFAA94 File Offset: 0x00AF8C94
		internal static void AddDefaultChoices(StringCollection choices)
		{
			if (choices == null)
			{
				throw new ArgumentNullException("choices");
			}
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			GroupBoardUtility.GetWAChoices(ref empty, ref empty2, ref empty3);
			choices.Add(empty);
			choices.Add(empty2);
			choices.Add(empty3);
		}

		// Token: 0x0601FA74 RID: 129652 RVA: 0x00AFAAE4 File Offset: 0x00AF8CE4
		internal static void AddMyWhereaboutsChoices(SPListItem item, StringCollection choices)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (choices == null)
			{
				throw new ArgumentNullException("choices");
			}
			foreach (string text in GroupBoardUtility.MyWhereaboutsFieldNames)
			{
				object obj = item[text];
				string text2 = Convert.ToString(obj, CultureInfo.InvariantCulture);
				if (!string.IsNullOrEmpty(text2))
				{
					choices.Add(text2);
				}
			}
		}

		// Token: 0x0601FA75 RID: 129653 RVA: 0x00AFAB70 File Offset: 0x00AF8D70
		internal static void AddDefaultContactInfoChoices(SPUser user, StringCollection choices)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (choices == null)
			{
				throw new ArgumentNullException("choices");
			}
			if (!string.IsNullOrEmpty(user.Email))
			{
				choices.Add(user.Email);
			}
		}

		// Token: 0x0601FA76 RID: 129654 RVA: 0x00AFABA8 File Offset: 0x00AF8DA8
		internal static void AddMyContactInfoChoices(SPListItem item, StringCollection choices)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (choices == null)
			{
				throw new ArgumentNullException("choices");
			}
			foreach (string text in GroupBoardUtility.MyContactInfoFieldNames)
			{
				object obj = item[text];
				string text2 = Convert.ToString(obj, CultureInfo.InvariantCulture);
				if (!string.IsNullOrEmpty(text2))
				{
					choices.Add(text2);
				}
			}
		}

		// Token: 0x0601FA77 RID: 129655 RVA: 0x00AFAC34 File Offset: 0x00AF8E34
		internal static void RegisterGroupBoardScript(SPWeb Web, Page page)
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				string text = string.Concat(new string[]
				{
					"/",
					SPUtility.GetLayoutsFolder(Web),
					"/",
					Convert.ToString(Web.Language, CultureInfo.InvariantCulture),
					"/groupboard.js"
				});
				ScriptManager.RegisterClientScriptInclude(page, typeof(GroupBoardUtility), "gbw_js", text);
				return;
			}
			ScriptLink.RegisterOnDemand(page, "groupboard.js", false);
		}

		// Token: 0x0601FA78 RID: 129656 RVA: 0x00AFACB0 File Offset: 0x00AF8EB0
		internal static string GetPageReadyScript(string stDtcId, string stChkId)
		{
			string text = string.Concat(new string[] { "Whereabouts_ToggleDateTimeControl('", stDtcId, "','", stChkId, "');" });
			string text2 = string.Concat(new string[] { "EnsureScriptParams('groupboard.js', 'Whereabouts_ToggleDateTimeControl' ,'", stDtcId, "','", stChkId, "');" });
			string text3 = string.Concat(new string[] { "\r\n                    if(document.attachEvent)\r\n                    {{\r\n                        document.attachEvent('onreadystatechange', ", stDtcId, "PageReady);\r\n                    }}\r\n                    function ", stDtcId, "PageReady()\r\n                    {{\r\n                        if (document.readyState == \"complete\")\r\n                        {{\r\n                            {0}\r\n                        }}\r\n                    }}" });
			return string.Format(CultureInfo.InvariantCulture, text3, new object[] { SPUtility.IsCompatibilityLevel15Up ? text2 : text });
		}

		// Token: 0x0601FA79 RID: 129657 RVA: 0x00AFAD7C File Offset: 0x00AF8F7C
		internal static string GetContentForCallTracking(SPWeb web, SPListItem sourceItem)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			DateTime dateTime = (DateTime)sourceItem["CallTime"];
			DateTime dateTime2 = web.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
			string text = SPUtility.FormatDate(web, dateTime2, SPDateFormat.DateTime);
			string text2 = (string)sourceItem["Title"];
			string @string = SPResource.GetString("WNContentFormatStringCT", new object[0]);
			return string.Format(invariantCulture, @string, new object[] { text, text2 });
		}

		// Token: 0x04019E3F RID: 106047
		private static List<string> MyWhereaboutsFieldNames = new List<string> { "MyWhereabout1", "MyWhereabout2", "MyWhereabout3", "MyWhereabout4", "MyWhereabout5" };

		// Token: 0x04019E40 RID: 106048
		private static List<string> MyContactInfoFieldNames = new List<string> { "MyContactInfo1", "MyContactInfo2", "MyContactInfo3", "MyContactInfo4", "MyContactInfo5" };
	}
}
