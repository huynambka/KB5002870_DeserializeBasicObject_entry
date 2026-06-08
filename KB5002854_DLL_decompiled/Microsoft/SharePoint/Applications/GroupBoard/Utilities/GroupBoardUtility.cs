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

namespace Microsoft.SharePoint.Applications.GroupBoard.Utilities;

internal static class GroupBoardUtility
{
	private static List<string> MyWhereaboutsFieldNames = new List<string> { "MyWhereabout1", "MyWhereabout2", "MyWhereabout3", "MyWhereabout4", "MyWhereabout5" };

	private static List<string> MyContactInfoFieldNames = new List<string> { "MyContactInfo1", "MyContactInfo2", "MyContactInfo3", "MyContactInfo4", "MyContactInfo5" };

	internal static int NoOneId => -3;

	internal static int AllUsersId => -2;

	internal static SPContext SharePointContext => SPContext.GetContext(HttpContext.Current);

	internal static SPUser LogonUser
	{
		get
		{
			SPContext sharePointContext = SharePointContext;
			return sharePointContext.Web.CurrentUser;
		}
	}

	internal static SPList TimeCardList => GetListByBaseType(SPListTemplateType.Timecard);

	internal static WhereaboutsWebPart TopPageWhereaboutsWebPart
	{
		get
		{
			SPContext context = SPContext.GetContext(HttpContext.Current);
			if (context != null && context.Web != null)
			{
				Guid guid = new Guid("B7E6AEDD-20D5-4D56-A8F0-3F1D7D83E4ED");
				string fullOrRelativeUrl = context.Web.Url + "/default.aspx";
				SPLimitedWebPartManager limitedWebPartManager = context.Web.GetLimitedWebPartManager(fullOrRelativeUrl, PersonalizationScope.User);
				foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in limitedWebPartManager.WebParts)
				{
					if (webPart != null && guid.Equals(webPart.GetType().GUID))
					{
						return webPart as WhereaboutsWebPart;
					}
				}
			}
			return null;
		}
	}

	internal static void Assert(bool condition)
	{
	}

	internal static SPRegionalSettings ContextRegionalSettings()
	{
		return SharePointContext.RegionalSettings;
	}

	internal static SPWeb GetSharePointWeb()
	{
		return SharePointContext.Web;
	}

	internal static SPView GetDefaultNonWorkingDaysView()
	{
		return GetDefaultNonWorkingDaysView(GetSharePointWeb());
	}

	internal static SPView GetDefaultNonWorkingDaysView(SPWeb web)
	{
		SPList holidaysList = GetHolidaysList(web);
		if (holidaysList == null)
		{
			return null;
		}
		foreach (SPView view in holidaysList.Views)
		{
			if (view.BaseViewID.Equals("3"))
			{
				return view;
			}
		}
		return null;
	}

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
		return SPHttpUtility.UrlPathEncode(stringBuilder.ToString(), allowHashParameter: true, encodeUnicodeCharacters: true);
	}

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
		int id = Convert.ToInt32(text.Substring(0, text.IndexOf(";#", StringComparison.Ordinal)), CultureInfo.InvariantCulture);
		try
		{
			SPWeb sharePointWeb = GetSharePointWeb();
			return sharePointWeb.SiteUsers.GetByID(id);
		}
		catch (SPException)
		{
			return null;
		}
	}

	internal static SPList GetListByBaseType(SPListTemplateType type)
	{
		SPContext sharePointContext = SharePointContext;
		return GetListByBaseType(sharePointContext.Web, type);
	}

	internal static bool IsRecurrence(SPItem item)
	{
		try
		{
			return Convert.ToBoolean(item["fRecurrence"], CultureInfo.InvariantCulture);
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	internal static SPList GetListByBaseType(SPWeb web, SPListTemplateType type)
	{
		if (web == null)
		{
			throw new ArgumentNullException();
		}
		foreach (SPList list in web.Lists)
		{
			if (list.BaseTemplate == type)
			{
				return list;
			}
		}
		return null;
	}

	internal static SPList GetListByInternalName(SPWeb web, string internalName)
	{
		Guid guid = new Guid(internalName);
		return GetListByGuid(web, guid);
	}

	internal static SPList GetListByGuid(SPWeb web, Guid guid)
	{
		if (web == null)
		{
			throw new ArgumentNullException();
		}
		foreach (SPList list in web.Lists)
		{
			if (list.ID == guid)
			{
				return list;
			}
		}
		return null;
	}

	internal static string AppendListId(string url, SPList list)
	{
		if (string.IsNullOrEmpty(url))
		{
			return string.Empty;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string urlAppendSymbol = GetUrlAppendSymbol(url);
		string text = "List";
		string keyOrValueToEncode = Convert.ToString(list.ID, invariantCulture);
		string text2 = SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode);
		return url + urlAppendSymbol + text + "=" + text2;
	}

	internal static string AppendListItemId(string url, SPListItem item)
	{
		if (string.IsNullOrEmpty(url) || item == null)
		{
			return string.Empty;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string urlAppendSymbol = GetUrlAppendSymbol(url);
		string text = "ID";
		string text2 = Convert.ToString(item.ID, invariantCulture);
		if (!string.IsNullOrEmpty(item.RecurrenceID))
		{
			text2 = item.RecurrenceID;
		}
		return url + urlAppendSymbol + text + "=" + text2;
	}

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

	internal static SPList GetScheduleList()
	{
		return GetListByBaseType((SPListTemplateType)400);
	}

	internal static SPList GetScheduleList(SPWeb web)
	{
		return GetListByBaseType(web, (SPListTemplateType)400);
	}

	internal static SPList GetFacilitiesList(SPWeb web)
	{
		return GetListByBaseType(web, SPListTemplateType.Facility);
	}

	internal static SPList GetHolidaysList()
	{
		return GetListByBaseType(SPListTemplateType.Holidays);
	}

	internal static SPList GetHolidaysList(SPWeb web)
	{
		return GetListByBaseType(web, SPListTemplateType.Holidays);
	}

	internal static SPList GetWhereAboutsList()
	{
		return GetListByBaseType(SPListTemplateType.Whereabouts);
	}

	internal static SPList GetWhereAboutsList(SPWeb web)
	{
		return GetListByBaseType(web, SPListTemplateType.Whereabouts);
	}

	internal static SPList GetCallTrackingList()
	{
		return GetListByBaseType(SPListTemplateType.CallTrack);
	}

	internal static SPList GetCallTrackingList(SPWeb web)
	{
		return GetListByBaseType(web, SPListTemplateType.CallTrack);
	}

	internal static SPList GetCirculationsList()
	{
		return GetListByBaseType(SPListTemplateType.Circulation);
	}

	internal static SPList GetCirculationsList(SPWeb web)
	{
		return GetListByBaseType(web, SPListTemplateType.Circulation);
	}

	internal static bool UserIdIsParticipants(SPItem item, int id)
	{
		if (id == NoOneId)
		{
			return false;
		}
		if (IsReservation(item))
		{
			return false;
		}
		string text = Convert.ToString(item["ParticipantsPicker"], CultureInfo.InvariantCulture);
		if (!string.IsNullOrEmpty(text))
		{
			return IsParticipantsInvolveUser(text, id);
		}
		text = Convert.ToString(item["Participants"], CultureInfo.InvariantCulture);
		return IsIdListInvolveId(text, id);
	}

	internal static bool IsSchedule(SPContentTypeId id)
	{
		return id.IsChildOf(ContentTypeId.Schedule);
	}

	internal static bool IsSchedule(SPItem item)
	{
		if (!(item is SPListItem sPListItem))
		{
			return false;
		}
		return IsSchedule(sPListItem.ContentType.Id);
	}

	internal static bool IsReservation(SPContentTypeId id)
	{
		return id.IsChildOf(ContentTypeId.Reservations);
	}

	internal static bool IsReservation(string contentTypeId)
	{
		if (!string.IsNullOrEmpty(contentTypeId))
		{
			SPContentTypeId id = new SPContentTypeId(contentTypeId);
			return IsReservation(id);
		}
		return false;
	}

	internal static bool IsReservation(SPItem item)
	{
		if (!(item is SPListItem { ContentType: not null } sPListItem))
		{
			return false;
		}
		return IsReservation(sPListItem.ContentType.Id);
	}

	internal static bool IsScheduleAndReservation(SPItem item)
	{
		if (!(item is SPListItem { ContentType: not null } sPListItem))
		{
			return false;
		}
		return IsScheduleAndReservation(sPListItem.ContentType.Id);
	}

	internal static bool IsScheduleAndReservation(SPContentTypeId id)
	{
		return id.IsChildOf(ContentTypeId.ScheduleAndReservations);
	}

	internal static bool IsOfficialNotice(SPContentTypeId id)
	{
		return id.IsChildOf(ContentTypeId.OfficialNotice);
	}

	internal static bool IsOfficialNotice(SPListItem listItem)
	{
		if (listItem.ContentType != null)
		{
			return IsOfficialNotice(listItem.ContentType.Id);
		}
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ContentTypeId");
		if (!string.IsNullOrEmpty(value))
		{
			return IsOfficialNotice(new SPContentTypeId(value));
		}
		return false;
	}

	internal static bool IsIdListInvolveId(string idList, int id)
	{
		return idList?.Contains(";#" + id + ";#") ?? false;
	}

	internal static string[] LookupValueIds(string lookupValue)
	{
		List<string> list = new List<string>();
		List<string> list2 = SPUtility.ParseMultiColumnValue(lookupValue);
		for (int i = 0; i < list2.Count; i += 2)
		{
			if (string.IsNullOrEmpty(list2[i]))
			{
				continue;
			}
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
		return list.ToArray();
	}

	internal static string[] SplitIdsString(string ids)
	{
		if (string.IsNullOrEmpty(ids))
		{
			return new string[0];
		}
		List<string> list = new List<string>();
		string[] separator = new string[1] { ";#" };
		string[] array = ids.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(array[i]);
		}
		return list.ToArray();
	}

	internal static string LookupValueToParticipants(string lookupValue)
	{
		string[] ids = LookupValueIds(lookupValue);
		ids = ExpandGroupId(ids);
		return IdsString(ids);
	}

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

	internal static string ParticipantsToLookupValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		string[] array = SplitIdsString(value);
		StringBuilder stringBuilder = new StringBuilder();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append(";#");
			}
			stringBuilder.Append(text + ";#dummy");
		}
		return stringBuilder.ToString();
	}

	internal static string[] ExpandGroupId(string[] ids)
	{
		ConcreteSchedule concreteSchedule = new ConcreteSchedule();
		return concreteSchedule.ExpandGroupId(ids);
	}

	internal static bool IsParticipantsInvolveUser(string participants, int id)
	{
		string[] ids = LookupValueIds(participants);
		string[] array = ExpandGroupId(ids);
		string[] array2 = array;
		foreach (string s in array2)
		{
			int num = int.Parse(s, CultureInfo.InvariantCulture);
			if (num == id)
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsLookupValueInvolveId(string lookupValue, int id)
	{
		string[] array = LookupValueIds(lookupValue);
		string[] array2 = array;
		foreach (string s in array2)
		{
			int num = int.Parse(s, CultureInfo.InvariantCulture);
			if (num == id)
			{
				return true;
			}
		}
		return false;
	}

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

	internal static string GetQueryStringForSRList()
	{
		return "<OrderBy><FieldRef Name='EventDate' Ascending='TRUE' /><FieldRef Name='EndDate' Ascending='TRUE' /></OrderBy><Where><DateRangesOverlap><FieldRef Name='EventDate' /><FieldRef Name='EndDate' /><FieldRef Name='RecurrenceID' /><Value Type='DateTime'><Month /></Value></DateRangesOverlap></Where>";
	}

	internal static SPListItemCollection GetUsersUnreadMemo(SPUser user, SPList list)
	{
		if (user == null || list == null)
		{
			return null;
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><And><Eq><FieldRef LookupId=\"True\" Name=\"ExpandedCallTo\"/><Value Type=\"Integer\">" + user.ID + "</Value></Eq><Eq><FieldRef Name=\"Resolved\"/><Value Type=\"Integer\">0</Value></Eq></And></Where><OrderBy><FieldRef Name=\"CallTime\" Ascending=\"FALSE\"></FieldRef></OrderBy>";
		sPQuery.RowLimit = 3u;
		sPQuery.ViewFields = "<FieldRef Name=\"Title\" /><FieldRef Name=\"CallTime\" />";
		return list.GetItems(sPQuery);
	}

	internal static string QueryStringReplaceKey(NameValueCollection keys, string targetKey, string value)
	{
		string text = string.Empty;
		bool flag = true;
		foreach (string key in keys)
		{
			if (key != targetKey)
			{
				text += (flag ? "" : "&");
				text = text + key + "=" + SPHttpUtility.UrlKeyValueEncode(keys[key]);
				flag = false;
			}
		}
		if (!flag)
		{
			text += "&";
		}
		return text + targetKey + "=" + SPHttpUtility.UrlKeyValueEncode(value);
	}

	internal static string BuildQueryString(NameValueCollection keyVals)
	{
		string text = string.Empty;
		bool flag = true;
		foreach (string keyVal in keyVals)
		{
			text += (flag ? "" : "&");
			text = text + SPHttpUtility.UrlKeyValueEncode(keyVal) + "=" + SPHttpUtility.UrlKeyValueEncode(keyVals[keyVal]);
			flag = false;
		}
		return text;
	}

	internal static string SetQueryString(string qstring, string key, string value)
	{
		NameValueCollection nameValueFromQueryString = GetNameValueFromQueryString(qstring);
		return QueryStringReplaceKey(nameValueFromQueryString, key, value);
	}

	internal static string RemoveQueryString(string qstring, string key)
	{
		NameValueCollection nameValueFromQueryString = GetNameValueFromQueryString(qstring);
		if (nameValueFromQueryString[key] != null)
		{
			nameValueFromQueryString.Remove(key);
		}
		return BuildQueryString(nameValueFromQueryString);
	}

	internal static NameValueCollection GetNameValueFromQueryString(string qstring)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (string.IsNullOrEmpty(qstring))
		{
			return nameValueCollection;
		}
		string[] array = qstring.Split('&');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split('=');
			if (array3.Length > 1)
			{
				nameValueCollection.Add(array3[0], SPHttpUtility.UrlKeyValueDecode(array3[1]));
			}
		}
		return nameValueCollection;
	}

	internal static string GetShortDateFormatString(SPRegionalSettings regionalSettings)
	{
		if (regionalSettings != null)
		{
			bool flag = false;
			string value = SPResource.GetString("MonthFormatString");
			string value2 = SPResource.GetString("ShortDateFormat");
			CultureInfo cultureInfo = new CultureInfo((int)regionalSettings.LocaleId);
			string text = cultureInfo.DateTimeFormat.ShortDatePattern;
			string dateSeparator = cultureInfo.DateTimeFormat.DateSeparator;
			StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries;
			string[] array = text.Split(new string[1] { dateSeparator }, options);
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (text2.Contains(value) || text2.Contains(value2))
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

	internal static TimeSpan GetTimeSpanFromTimeZone(SPTimeZone timeZone)
	{
		DateTime utcNow = DateTime.UtcNow;
		return timeZone.UTCToLocalTime(utcNow).Subtract(utcNow);
	}

	internal static DateOptions CreateDateOptions(SPRegionalSettings region)
	{
		return CreateDateOptions(region, null);
	}

	internal static DateOptions CreateDateOptions(SPRegionalSettings region, string selectedDate)
	{
		return new DateOptions(region.LocaleId.ToString(CultureInfo.InvariantCulture), (SPCalendarType)region.CalendarType, "0111110", (region.FirstDayOfWeek >= 0) ? region.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture) : null, region.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), (region.TimeZone.ID >= 0) ? GetTimeSpanFromTimeZone(region.TimeZone).ToString() : null, selectedDate);
	}

	internal static string FormatedMonthYear(DateTime queryDate, SPRegionalSettings settings)
	{
		ISimpleDateConverter simpleDateConverter = new SimpleDateConverter(settings);
		DateOptions dateOptions = CreateDateOptions(settings);
		return dateOptions.GetMonthYearString(simpleDateConverter.ConvertDateTime(queryDate));
	}

	internal static Collection<int> GetUsersGrantedPermissionsToWeb(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException();
		}
		Collection<int> col = new Collection<int>();
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(web.Site.ID);
			using SPWeb sPWeb = sPSite.OpenWeb(web.ID);
			foreach (SPUser siteAdministrator in sPWeb.SiteAdministrators)
			{
				col.Add(siteAdministrator.ID);
			}
			foreach (SPUser user in sPWeb.Users)
			{
				if (!col.Contains(user.ID))
				{
					col.Add(user.ID);
				}
			}
			foreach (SPGroup group in sPWeb.Groups)
			{
				foreach (SPUser user2 in group.Users)
				{
					if (!col.Contains(user2.ID))
					{
						col.Add(user2.ID);
					}
				}
			}
		});
		return col;
	}

	internal static bool CanEditWAList()
	{
		return GetWhereAboutsList()?.DoesUserHavePermissions(SPBasePermissions.AddListItems) ?? false;
	}

	internal static void GetWAChoices(ref string stIn, ref string stOOF, ref string stHome)
	{
		stIn = SPResource.GetString("WAWhereaboutsFieldIn");
		stOOF = SPResource.GetString("WAWhereaboutsFieldOOF");
		stHome = SPResource.GetString("WAWhereaboutsFieldHome");
		string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\layouts\\" + Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "\\gbw\\gbwwachoices.xml", SPUtility.ContextCompatibilityLevel);
		if (File.Exists(versionedGenericSetupPath))
		{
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
	}

	internal static void AddDefaultChoices(StringCollection choices)
	{
		if (choices == null)
		{
			throw new ArgumentNullException("choices");
		}
		string stIn = string.Empty;
		string stOOF = string.Empty;
		string stHome = string.Empty;
		GetWAChoices(ref stIn, ref stOOF, ref stHome);
		choices.Add(stIn);
		choices.Add(stOOF);
		choices.Add(stHome);
	}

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
		foreach (string myWhereaboutsFieldName in MyWhereaboutsFieldNames)
		{
			object obj = item[myWhereaboutsFieldName];
			string value = Convert.ToString(obj, CultureInfo.InvariantCulture);
			if (!string.IsNullOrEmpty(value))
			{
				choices.Add(value);
			}
		}
	}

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
		foreach (string myContactInfoFieldName in MyContactInfoFieldNames)
		{
			object obj = item[myContactInfoFieldName];
			string value = Convert.ToString(obj, CultureInfo.InvariantCulture);
			if (!string.IsNullOrEmpty(value))
			{
				choices.Add(value);
			}
		}
	}

	internal static void RegisterGroupBoardScript(SPWeb Web, Page page)
	{
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			string url = "/" + SPUtility.GetLayoutsFolder(Web) + "/" + Convert.ToString(Web.Language, CultureInfo.InvariantCulture) + "/groupboard.js";
			ScriptManager.RegisterClientScriptInclude(page, typeof(GroupBoardUtility), "gbw_js", url);
		}
		else
		{
			ScriptLink.RegisterOnDemand(page, "groupboard.js", localizable: false);
		}
	}

	internal static string GetPageReadyScript(string stDtcId, string stChkId)
	{
		string text = "Whereabouts_ToggleDateTimeControl('" + stDtcId + "','" + stChkId + "');";
		string text2 = "EnsureScriptParams('groupboard.js', 'Whereabouts_ToggleDateTimeControl' ,'" + stDtcId + "','" + stChkId + "');";
		string format = "\r\n                    if(document.attachEvent)\r\n                    {{\r\n                        document.attachEvent('onreadystatechange', " + stDtcId + "PageReady);\r\n                    }}\r\n                    function " + stDtcId + "PageReady()\r\n                    {{\r\n                        if (document.readyState == \"complete\")\r\n                        {{\r\n                            {0}\r\n                        }}\r\n                    }}";
		return string.Format(CultureInfo.InvariantCulture, format, new object[1] { SPUtility.IsCompatibilityLevel15Up ? text2 : text });
	}

	internal static string GetContentForCallTracking(SPWeb web, SPListItem sourceItem)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		DateTime date = (DateTime)sourceItem["CallTime"];
		DateTime date2 = web.RegionalSettings.TimeZone.LocalTimeToUTC(date);
		string text = SPUtility.FormatDate(web, date2, SPDateFormat.DateTime);
		string text2 = (string)sourceItem["Title"];
		string format = SPResource.GetString("WNContentFormatStringCT");
		return string.Format(invariantCulture, format, new object[2] { text, text2 });
	}
}
