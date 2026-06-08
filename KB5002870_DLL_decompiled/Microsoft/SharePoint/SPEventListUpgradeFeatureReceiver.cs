using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

internal sealed class SPEventListUpgradeFeatureReceiver : SPFeatureReceiver
{
	private class ItemMap
	{
		public int ScheduleItemId;

		public int EventItemId;

		public Guid Uid;

		public string MwsUrl;

		public bool HasAttachments;

		public ItemMap(int scheduleItemId)
		{
			ScheduleItemId = scheduleItemId;
			EventItemId = -1;
			HasAttachments = false;
		}
	}

	private const SPListTemplateType OLD_SCHEDULE_LIST = (SPListTemplateType)400;

	private const string EVENT_LIST_URL = "Lists/GroupCalendar";

	private const string EVENT_LIST_FEATURE_ID = "00BFEA71-EC85-4903-972D-EBE475780106";

	private const int BATCH_UPDATE_UNIT = 100;

	private const string GeolocationFieldSchemaXml = "<Field Type=\"Geolocation\" Name=\"Geolocation\" DisplayName=\"$Resources:core,Geolocation;\" Sealed=\"TRUE\" ID=\"{ea7208d9-8d79-4553-9572-6e83377f523a}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" StaticName=\"Geolocation\"></Field>";

	private static readonly Guid FixGeolocationFieldKillSwitch = new Guid("f10871b2-14ee-4328-8ec0-18b25e4441dd");

	private DateTime? m_CutoffDate;

	private SPLog m_log;

	internal DateTime CutoffDate
	{
		get
		{
			if (!m_CutoffDate.HasValue)
			{
				m_CutoffDate = DateTime.MinValue;
				try
				{
					SPManager instance = SPManager.Instance;
					SPUpgradeSession session = instance.Session;
					string delegateProperty = session.GetDelegateProperty(typeof(SPSiteWssSequence).GUID, "ScheduleListUpgradeCutoffDate");
					if (!string.IsNullOrEmpty(delegateProperty))
					{
						m_CutoffDate = Microsoft.SharePoint.Utilities.SPUtility.CreateDateTimeFromISO8601DateTimeString(delegateProperty);
					}
				}
				catch (Exception)
				{
					Log.InfoTag(2459402u, "Error occurred while reading cutoff date for Schedule and Reservations list upgrade.");
					Log.InfoTag(2459403u, "All items in Schedule and Reservations list will be migrated.");
				}
			}
			return m_CutoffDate.Value;
		}
	}

	public SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(GetType());
			}
			return m_log;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		SPFeature feature = properties.Feature;
		if (!(feature.Parent is SPWeb sPWeb))
		{
			throw new SPException(SPResource.GetString("FeatureIsNotWebScope"));
		}
		if (upgradeActionName.Equals("V2VUpgrade"))
		{
			Log.InfoTag(2459404u, "Begin DoV2VUpgrade() [SPWeb Url=" + sPWeb.Url + "]");
			DoV2VUpgrade(sPWeb, feature, parameters);
			Log.InfoTag(2459405u, "End DoV2VUpgrade()");
		}
		else if (upgradeActionName.Equals("UpgradeFieldIndices"))
		{
			Log.InfoTag(2459406u, "Begin UpgradeFieldIndices() [SPWeb Url=" + sPWeb.Url + "]");
			UpgradeFieldIndices(sPWeb, feature);
			Log.InfoTag(2459407u, "End UpgradeFieldIndices()");
		}
		else if (upgradeActionName.Equals("FixGeolocationField"))
		{
			if (SPKillSwitch.IsActivated(FixGeolocationFieldKillSwitch, "11/21/2017", "SOX_FixGeolocationField"))
			{
				Log.InfoTag(34481217u, "Skip FixGeolocationField because the kill switch is activated [SPWeb Url=" + sPWeb.Url + "]");
				return;
			}
			Log.InfoTag(34481218u, "Begin FixGeolocationField() [SPWeb Url=" + sPWeb.Url + "]");
			FixGeolocationField(sPWeb);
			Log.InfoTag(34481219u, "End FixGeolocationField()");
		}
		else if (upgradeActionName.Equals("UpgradeDescriptionField"))
		{
			Log.InfoTag(23626311u, "Begin UpgradeDescriptionField() [SPWeb Url=" + sPWeb.Url + "]");
			UpgradeDescriptionField(sPWeb);
			Log.InfoTag(23626312u, "End UpgradeDescriptionField()");
		}
		else if (upgradeActionName.Equals("FixGeolocationInternalName"))
		{
			Log.InfoTag(34481220u, "FixGeolocationInternalName action has been merged to FixGeolocationField upgrade action.");
		}
	}

	private void DoV2VUpgrade(SPWeb web, SPFeature feature, IDictionary<string, string> parameters)
	{
		foreach (SPList list in web.Lists)
		{
			if (list.TemplateFeatureId == feature.DefinitionId && !list.ContentTypesEnabled)
			{
				list.ContentTypesEnabled = true;
				list.Update();
			}
		}
		SPList scheduleList = GroupBoardUtility.GetScheduleList(web);
		if (scheduleList == null || scheduleList.Hidden)
		{
			return;
		}
		Log.InfoTag(2459408u, "Schedule and Reservations list was found.");
		Log.InfoTag(2459409u, "Creating a new Event list...");
		Guid empty = Guid.Empty;
		string title = scheduleList.Title;
		string text = title + "_" + scheduleList.ID.ToString();
		SPList sPList2 = null;
		try
		{
			sPList2 = web.Lists[text];
		}
		catch (ArgumentException)
		{
		}
		if (sPList2 == null)
		{
			empty = web.Lists.Add(text, scheduleList.Description, GetUniqueUrl(web, "Lists/GroupCalendar"), "00BFEA71-EC85-4903-972D-EBE475780106", 106, null, SPListTemplate.QuickLaunchOptions.Off);
			sPList2 = web.Lists[empty];
		}
		else
		{
			web.Lists.Delete(sPList2.ID);
			empty = web.Lists.Add(text, scheduleList.Description, GetUniqueUrl(web, "Lists/GroupCalendar"), "00BFEA71-EC85-4903-972D-EBE475780106", 106, null, SPListTemplate.QuickLaunchOptions.Off);
			sPList2 = web.Lists[empty];
		}
		sPList2.EnablePeopleSelector = true;
		SPList facilitiesList = GroupBoardUtility.GetFacilitiesList(web);
		if (facilitiesList != null)
		{
			sPList2.EnableResourceSelector = true;
			sPList2.ResourceListId = facilitiesList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		}
		sPList2.OnQuickLaunch = true;
		sPList2.Update();
		using (SPSqlCommand sPSqlCommand = new SPSqlCommand())
		{
			sPSqlCommand.SetStoredProcedure("proc_MakeExceptionForThrottle");
			sPSqlCommand.Parameters.AddWithValue("@SiteId", scheduleList.ParentWeb.Site.ID);
			sPSqlCommand.Parameters.AddWithValue("@WebId", scheduleList.ParentWeb.ID);
			sPSqlCommand.Parameters.AddWithValue("@ListId", scheduleList.ID);
			sPSqlCommand.Parameters.AddWithValue("@NoThrottle", true);
			scheduleList.ParentWeb.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		MigrateSRListItemsToEventList(sPList2, scheduleList, sPList2.ContentTypes[sPList2.ContentTypes.BestMatch(SPBuiltInContentTypeId.ScheduleAndResourceReservation)], sPList2.ContentTypes[sPList2.ContentTypes.BestMatch(SPBuiltInContentTypeId.ResourceReservation)]);
		SPFile sPFile = web.RootFolder.Files["default.aspx"];
		if (sPFile != null)
		{
			SPLimitedWebPartManager limitedWebPartManager = sPFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
			if (limitedWebPartManager != null)
			{
				ReplaceGroupCalendarWebParts(limitedWebPartManager, sPList2);
				foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in limitedWebPartManager.WebParts)
				{
					if (webPart is WhereaboutsWebPart)
					{
						WhereaboutsWebPart whereaboutsWebPart = webPart as WhereaboutsWebPart;
						whereaboutsWebPart.EventListId = sPList2.ID;
					}
				}
			}
		}
		SPField fieldByInternalName = sPList2.Fields.GetFieldByInternalName("Modified", bThrowException: false);
		if (fieldByInternalName != null)
		{
			fieldByInternalName.Indexed = true;
			fieldByInternalName.Update();
		}
		using (web.Site.OpenWeb(web.ServerRelativeUrl))
		{
			SPList sPList3 = web.Lists[scheduleList.ID];
			SPList sPList4 = web.Lists[sPList2.ID];
			sPList3.AllowDeletion = true;
			sPList3.Update();
			web.Lists.Delete(sPList3.ID);
			sPList4.Title = title;
			sPList4.Update();
		}
	}

	private static string GetUniqueUrl(SPWeb web, string baseUrl)
	{
		int num = 1;
		string text = string.Empty;
		bool flag;
		do
		{
			flag = true;
			foreach (SPList list in web.Lists)
			{
				if (list.RootFolder.Url.EndsWith(baseUrl + text, StringComparison.OrdinalIgnoreCase))
				{
					flag = false;
					num++;
					text = num.ToString(CultureInfo.InvariantCulture);
					break;
				}
			}
		}
		while (!flag);
		return baseUrl + text;
	}

	private void UpgradeFieldIndices(SPWeb web, SPFeature feature)
	{
		for (int i = 0; i < web.Lists.Count; i++)
		{
			SPList sPList = web.Lists[i];
			if (!(sPList.TemplateFeatureId == feature.DefinitionId))
			{
				continue;
			}
			SPField fieldByInternalName = sPList.Fields.GetFieldByInternalName("EndDate", bThrowException: false);
			if (fieldByInternalName != null)
			{
				if (!fieldByInternalName.FilterableNoRecurrence)
				{
					fieldByInternalName.SetFieldAttributeValue("FilterableNoRecurrence", "TRUE");
					fieldByInternalName.UpdateCore(bToggleSealed: true);
				}
				if (fieldByInternalName.Indexed)
				{
					fieldByInternalName.Indexed = false;
					fieldByInternalName.Update();
				}
				fieldByInternalName.Indexed = true;
				fieldByInternalName.Update();
			}
		}
	}

	private void MigrateSRListItemsToEventList(SPList eventList, SPList scheduleList, SPContentType ctypeSchedule, SPContentType ctypeReservation)
	{
		string[] array = new string[28]
		{
			"ID", "Title", "ParticipantsPicker", "Facilities", "EventDate", "EndDate", "fAllDayEvent", "fRecurrence", "Location", "Category",
			"Description", "EventType", "TimeZone", "XMLTZone", "Duration", "WorkspaceLink", "Workspace", "Attachments", "ContentType", "ContentTypeId",
			"RecurrenceData", "MasterSeriesItemID", "RecurrenceID", "EventCanceled", "Author", "Created", "Editor", "Modified"
		};
		StringBuilder stringBuilder = new StringBuilder();
		string[] array2 = array;
		foreach (string arg in array2)
		{
			stringBuilder.AppendFormat("<FieldRef Name=\"{0}\" />", arg);
		}
		string viewFields = stringBuilder.ToString();
		Log.InfoTag(2459410u, "Migrating single events...");
		MigrateSingleEvents(eventList, scheduleList, viewFields, ctypeSchedule, ctypeReservation);
		Log.InfoTag(2459411u, "Migrating recurring events and their accosiated recurrence exceptions and deleted instances...");
		MigrateRecurringEvents(eventList, scheduleList, viewFields, ctypeSchedule, ctypeReservation);
	}

	private void MigrateSingleEvents(SPList eventList, SPList scheduleList, string viewFields, SPContentType ctypeSchedule, SPContentType ctypeReservation)
	{
		string text = null;
		uint maxItemsPerThrottledOperation = scheduleList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
		SPQuery sPQuery = new SPQuery();
		sPQuery.RowLimit = maxItemsPerThrottledOperation;
		sPQuery.ViewFields = viewFields;
		if (CutoffDate == DateTime.MinValue)
		{
			sPQuery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
		}
		else
		{
			sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "\r\n                <Where>\r\n                    <Gt>\r\n                        <FieldRef Name=\"EndDate\" />\r\n                        <Value Type=\"DateTime\">{0}</Value>\r\n                    </Gt>\r\n                </Where>\r\n                ", new object[1] { Microsoft.SharePoint.Utilities.SPUtility.CreateISO8601DateTimeFromSystemDateTime(CutoffDate) });
		}
		while (true)
		{
			List<int> list = new List<int>();
			try
			{
				sPQuery.ListItemCollectionPosition = ((text == null) ? null : new SPListItemCollectionPosition(text));
				SPListItemCollection items = scheduleList.GetItems(sPQuery);
				for (int i = 0; i < items.Count; i++)
				{
					SPListItem sPListItem = items[i];
					if (sPListItem["fRecurrence"] == null || !(bool)sPListItem["fRecurrence"])
					{
						list.Add(i);
					}
				}
				MigrateSingleEventsCore(eventList, scheduleList, items, list, ctypeSchedule, ctypeReservation);
				if (items.Count < maxItemsPerThrottledOperation)
				{
					break;
				}
				text = items.ListItemCollectionPosition.PagingInfo;
			}
			finally
			{
				list.Clear();
			}
		}
	}

	private void MigrateRecurringEvents(SPList eventList, SPList scheduleList, string viewFields, SPContentType ctypeSchedule, SPContentType ctypeReservation)
	{
		string text = null;
		uint maxItemsPerThrottledOperation = scheduleList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
		SPQuery sPQuery = new SPQuery();
		sPQuery.RowLimit = maxItemsPerThrottledOperation;
		sPQuery.ViewFields = viewFields;
		if (CutoffDate == DateTime.MinValue)
		{
			sPQuery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
		}
		else
		{
			sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "\r\n                <Where>\r\n                    <Gt>\r\n                        <FieldRef Name=\"EndDate\" />\r\n                        <Value Type=\"DateTime\">{0}</Value>\r\n                    </Gt>\r\n                </Where>\r\n                ", new object[1] { Microsoft.SharePoint.Utilities.SPUtility.CreateISO8601DateTimeFromSystemDateTime(CutoffDate) });
		}
		while (true)
		{
			List<int> list = new List<int>();
			try
			{
				sPQuery.ListItemCollectionPosition = ((text == null) ? null : new SPListItemCollectionPosition(text));
				SPListItemCollection items = scheduleList.GetItems(sPQuery);
				for (int i = 0; i < items.Count; i++)
				{
					SPListItem sPListItem = items[i];
					if (sPListItem["fRecurrence"] != null && (bool)sPListItem["fRecurrence"] && (int)sPListItem["EventType"] == 1)
					{
						list.Add(i);
					}
				}
				MigrateRecurringEventsCore(eventList, scheduleList, items, list, ctypeSchedule, ctypeReservation);
				if (items.Count < maxItemsPerThrottledOperation)
				{
					break;
				}
				text = items.ListItemCollectionPosition.PagingInfo;
			}
			finally
			{
				list.Clear();
			}
		}
	}

	private void MigrateSingleEventsCore(SPList eventList, SPList scheduleList, SPListItemCollection items, List<int> singleEventIds, SPContentType ctypeSchedule, SPContentType ctypeReservation)
	{
		Dictionary<string, ItemMap> dictionary = new Dictionary<string, ItemMap>();
		SPBatchXmlWriter sPBatchXmlWriter = null;
		try
		{
			for (int i = 0; i < singleEventIds.Count; i++)
			{
				SPListItem sPListItem = items[singleEventIds[i]];
				if (sPBatchXmlWriter == null)
				{
					sPBatchXmlWriter = new SPBatchXmlWriter();
					sPBatchXmlWriter.StartBatch();
				}
				sPBatchXmlWriter.StartMethod("A" + Convert.ToString(i, CultureInfo.InvariantCulture));
				sPBatchXmlWriter.SetList(eventList.ID);
				sPBatchXmlWriter.SetVar("Cmd", "Save");
				sPBatchXmlWriter.SetVar("ID", "New");
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Title", sPListItem["Title"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#ParticipantsPicker", sPListItem["ParticipantsPicker"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Facilities", sPListItem["Facilities"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EventDate", sPListItem["EventDate"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EndDate", sPListItem["EndDate"]);
				sPBatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fAllDayEvent", sPListItem["fAllDayEvent"]);
				if (sPListItem["fRecurrence"] != null)
				{
					sPBatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fRecurrence", sPListItem["fRecurrence"]);
				}
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Location", sPListItem["Location"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Category", sPListItem["Category"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Description", sPListItem["Description"]);
				sPBatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#EventType", sPListItem["EventType"]);
				sPBatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#TimeZone", sPListItem["TimeZone"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#XMLTZone", sPListItem["XMLTZone"]);
				sPBatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#Duration", sPListItem["Duration"]);
				sPBatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#WorkspaceLink", sPListItem["WorkspaceLink"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Workspace", sPListItem["Workspace"]);
				if (GroupBoardUtility.IsSchedule(sPListItem.ContentType.Id))
				{
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeSchedule.Name);
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeSchedule.Id.ToString());
				}
				else if (GroupBoardUtility.IsReservation(sPListItem.ContentType.Id))
				{
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeReservation.Name);
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeReservation.Id.ToString());
				}
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Author", sPListItem["Author"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Created", sPListItem["Created"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Editor", sPListItem["Editor"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Modified", sPListItem["Modified"]);
				sPBatchXmlWriter.EndMethod();
				ItemMap itemMap = new ItemMap(sPListItem.ID);
				if (sPListItem["WorkspaceLink"] != null && (bool)sPListItem["WorkspaceLink"])
				{
					itemMap.MwsUrl = (string)sPListItem["Workspace"];
				}
				if (sPListItem.Attachments.Count > 0)
				{
					itemMap.HasAttachments = true;
				}
				dictionary.Add("A" + Convert.ToString(i, CultureInfo.InvariantCulture), itemMap);
				if ((i != 0 && i % 100 == 0) || i + 1 == singleEventIds.Count)
				{
					sPBatchXmlWriter.EndBatch();
					string strResults = eventList.ParentWeb.ProcessBatchData(sPBatchXmlWriter.ToString());
					UpdateItemMap(dictionary, strResults);
					UpgradeAttachments(scheduleList, eventList, dictionary);
					UpgradeMWS(scheduleList, eventList, dictionary);
					dictionary.Clear();
					sPBatchXmlWriter.Dispose();
					sPBatchXmlWriter = null;
				}
			}
		}
		finally
		{
			dictionary.Clear();
			sPBatchXmlWriter?.Dispose();
		}
	}

	private void MigrateRecurringEventsCore(SPList eventList, SPList scheduleList, SPListItemCollection items, List<int> recurringEventIds, SPContentType ctypeSchedule, SPContentType ctypeReservation)
	{
		Dictionary<string, ItemMap> dictionary = new Dictionary<string, ItemMap>();
		SPBatchXmlWriter sPBatchXmlWriter = null;
		try
		{
			for (int i = 0; i < recurringEventIds.Count; i++)
			{
				SPListItem sPListItem = items[recurringEventIds[i]];
				Guid guid = Guid.NewGuid();
				if (sPBatchXmlWriter == null)
				{
					sPBatchXmlWriter = new SPBatchXmlWriter();
					sPBatchXmlWriter.StartBatch();
				}
				sPBatchXmlWriter.StartMethod("A" + Convert.ToString(i, CultureInfo.InvariantCulture));
				sPBatchXmlWriter.SetList(eventList.ID);
				sPBatchXmlWriter.SetVar("Cmd", "Save");
				sPBatchXmlWriter.SetVar("ID", "New");
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Title", sPListItem["Title"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#ParticipantsPicker", sPListItem["ParticipantsPicker"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Facilities", sPListItem["Facilities"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EventDate", sPListItem["EventDate"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EndDate", sPListItem["EndDate"]);
				sPBatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fAllDayEvent", sPListItem["fAllDayEvent"]);
				sPBatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fRecurrence", sPListItem["fRecurrence"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Location", sPListItem["Location"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Category", sPListItem["Category"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Description", sPListItem["Description"]);
				sPBatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#EventType", sPListItem["EventType"]);
				sPBatchXmlWriter.SetGuidVar("urn:schemas-microsoft-com:office:office#UID", guid);
				sPBatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#TimeZone", sPListItem["TimeZone"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#XMLTZone", sPListItem["XMLTZone"]);
				sPBatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#Duration", sPListItem["Duration"]);
				sPBatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#WorkspaceLink", sPListItem["WorkspaceLink"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Workspace", sPListItem["Workspace"]);
				if (GroupBoardUtility.IsSchedule(sPListItem.ContentType.Id))
				{
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeSchedule.Name);
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeSchedule.Id.ToString());
				}
				else if (GroupBoardUtility.IsReservation(sPListItem.ContentType.Id))
				{
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeReservation.Name);
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeReservation.Id.ToString());
				}
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Author", sPListItem["Author"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Created", sPListItem["Created"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Editor", sPListItem["Editor"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Modified", sPListItem["Modified"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#RecurrenceData", sPListItem["RecurrenceData"]);
				sPBatchXmlWriter.EndMethod();
				ItemMap itemMap = new ItemMap(sPListItem.ID);
				itemMap.Uid = guid;
				if (sPListItem["WorkspaceLink"] != null && (bool)sPListItem["WorkspaceLink"])
				{
					itemMap.MwsUrl = (string)sPListItem["Workspace"];
				}
				if (sPListItem.Attachments.Count > 0)
				{
					itemMap.HasAttachments = true;
				}
				dictionary.Add("A" + Convert.ToString(i, CultureInfo.InvariantCulture), itemMap);
				if ((i == 0 || i % 100 != 0) && i + 1 != recurringEventIds.Count)
				{
					continue;
				}
				sPBatchXmlWriter.EndBatch();
				string strResults = eventList.ParentWeb.ProcessBatchData(sPBatchXmlWriter.ToString());
				UpdateItemMap(dictionary, strResults);
				UpgradeAttachments(scheduleList, eventList, dictionary);
				UpgradeMWS(scheduleList, eventList, dictionary);
				foreach (KeyValuePair<string, ItemMap> item in dictionary)
				{
					ItemMap value = item.Value;
					if (value.EventItemId > 0)
					{
						MigrateExceptionalItems(eventList, scheduleList, value.ScheduleItemId, value.EventItemId, value.Uid, ctypeSchedule, ctypeReservation);
					}
				}
				dictionary.Clear();
				sPBatchXmlWriter.Dispose();
				sPBatchXmlWriter = null;
			}
		}
		finally
		{
			dictionary.Clear();
			sPBatchXmlWriter?.Dispose();
		}
	}

	private void MigrateExceptionalItems(SPList eventList, SPList scheduleList, int oldRecurringEventId, int newRecurringEventId, Guid uid, SPContentType ctypeSchedule, SPContentType ctypeReservation)
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "\r\n                <Where>\r\n                    <Eq>\r\n                        <FieldRef Name=\"MasterSeriesItemID\" />\r\n                        <Value Type=\"Integer\">{0}</Value>\r\n                    </Eq>\r\n                </Where>\r\n                ", new object[1] { oldRecurringEventId });
		sPQuery.RowLimit = 2147483647u;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		try
		{
			SPListItemCollection items = scheduleList.GetItems(sPQuery);
			for (int i = 0; i < items.Count; i++)
			{
				SPListItem sPListItem = items[i];
				if (sPListItem["fRecurrence"] != null && (bool)sPListItem["fRecurrence"])
				{
					switch ((int)sPListItem["EventType"])
					{
					case 4:
						list.Add(i);
						break;
					case 3:
						list2.Add(i);
						break;
					}
				}
			}
			MigrateRecurrenceExceptions(eventList, scheduleList, items, list, uid, newRecurringEventId, ctypeSchedule, ctypeReservation);
			MigrateDeletedInstances(eventList, scheduleList, items, list2, uid, newRecurringEventId, ctypeSchedule, ctypeReservation);
		}
		finally
		{
			list.Clear();
			list2.Clear();
		}
	}

	private void MigrateRecurrenceExceptions(SPList eventList, SPList scheduleList, SPListItemCollection items, List<int> recurrenceExceptionIds, Guid uid, int newRecurringEventId, SPContentType ctypeSchedule, SPContentType ctypeReservation)
	{
		Dictionary<string, ItemMap> dictionary = new Dictionary<string, ItemMap>();
		SPBatchXmlWriter sPBatchXmlWriter = null;
		try
		{
			for (int i = 0; i < recurrenceExceptionIds.Count; i++)
			{
				SPListItem sPListItem = items[recurrenceExceptionIds[i]];
				if (sPBatchXmlWriter == null)
				{
					sPBatchXmlWriter = new SPBatchXmlWriter();
					sPBatchXmlWriter.StartBatch();
				}
				sPBatchXmlWriter.StartMethod("A" + Convert.ToString(i, CultureInfo.InvariantCulture));
				sPBatchXmlWriter.SetList(eventList.ID);
				sPBatchXmlWriter.SetVar("Cmd", "Save");
				sPBatchXmlWriter.SetVar("ID", "New");
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Title", sPListItem["Title"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#ParticipantsPicker", sPListItem["ParticipantsPicker"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Facilities", sPListItem["Facilities"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EventDate", sPListItem["EventDate"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EndDate", sPListItem["EndDate"]);
				sPBatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fAllDayEvent", sPListItem["fAllDayEvent"]);
				sPBatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fRecurrence", sPListItem["fRecurrence"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Location", sPListItem["Location"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Category", sPListItem["Category"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Description", sPListItem["Description"]);
				sPBatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#EventType", sPListItem["EventType"]);
				sPBatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#TimeZone", sPListItem["TimeZone"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#XMLTZone", sPListItem["XMLTZone"]);
				sPBatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#Duration", sPListItem["Duration"]);
				sPBatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#WorkspaceLink", sPListItem["WorkspaceLink"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Workspace", sPListItem["Workspace"]);
				if (GroupBoardUtility.IsSchedule(sPListItem.ContentType.Id))
				{
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeSchedule.Name);
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeSchedule.Id.ToString());
				}
				else if (GroupBoardUtility.IsReservation(sPListItem.ContentType.Id))
				{
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeReservation.Name);
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeReservation.Id.ToString());
				}
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Author", sPListItem["Author"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Created", sPListItem["Created"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Editor", sPListItem["Editor"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Modified", sPListItem["Modified"]);
				sPBatchXmlWriter.SetGuidVar("urn:schemas-microsoft-com:office:office#UID", uid);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#RecurrenceID", sPListItem["RecurrenceID"]);
				sPBatchXmlWriter.SetIntVar("urn:schemas-microsoft-com:office:office#MasterSeriesItemID", newRecurringEventId);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#RecurrenceData", sPListItem["RecurrenceData"]);
				sPBatchXmlWriter.EndMethod();
				ItemMap itemMap = new ItemMap(sPListItem.ID);
				if (sPListItem["WorkspaceLink"] != null && (bool)sPListItem["WorkspaceLink"])
				{
					itemMap.MwsUrl = (string)sPListItem["Workspace"];
				}
				if (sPListItem.Attachments.Count > 0)
				{
					itemMap.HasAttachments = true;
				}
				dictionary.Add("A" + Convert.ToString(i, CultureInfo.InvariantCulture), itemMap);
				if ((i != 0 && i % 100 == 0) || i + 1 == recurrenceExceptionIds.Count)
				{
					sPBatchXmlWriter.EndBatch();
					string strResults = eventList.ParentWeb.ProcessBatchData(sPBatchXmlWriter.ToString());
					UpdateItemMap(dictionary, strResults);
					UpgradeAttachments(scheduleList, eventList, dictionary);
					UpgradeMWS(scheduleList, eventList, dictionary);
					dictionary.Clear();
					sPBatchXmlWriter.Dispose();
					sPBatchXmlWriter = null;
				}
			}
		}
		finally
		{
			dictionary.Clear();
			sPBatchXmlWriter?.Dispose();
		}
	}

	private void MigrateDeletedInstances(SPList eventList, SPList scheduleList, SPListItemCollection items, List<int> deletedInstanceIds, Guid uid, int newRecurringEventId, SPContentType ctypeSchedule, SPContentType ctypeReservation)
	{
		Dictionary<string, ItemMap> dictionary = new Dictionary<string, ItemMap>();
		SPBatchXmlWriter sPBatchXmlWriter = null;
		try
		{
			for (int i = 0; i < deletedInstanceIds.Count; i++)
			{
				SPListItem sPListItem = items[deletedInstanceIds[i]];
				if (sPBatchXmlWriter == null)
				{
					sPBatchXmlWriter = new SPBatchXmlWriter();
					sPBatchXmlWriter.StartBatch();
				}
				sPBatchXmlWriter.StartMethod("A" + Convert.ToString(i, CultureInfo.InvariantCulture));
				sPBatchXmlWriter.SetList(eventList.ID);
				sPBatchXmlWriter.SetVar("Cmd", "Save");
				sPBatchXmlWriter.SetVar("ID", "New");
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Title", sPListItem["Title"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#ParticipantsPicker", sPListItem["ParticipantsPicker"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Facilities", sPListItem["Facilities"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EventDate", sPListItem["EventDate"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EndDate", sPListItem["EndDate"]);
				sPBatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fAllDayEvent", sPListItem["fAllDayEvent"]);
				sPBatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fRecurrence", sPListItem["fRecurrence"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Location", sPListItem["Location"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Category", sPListItem["Category"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Description", sPListItem["Description"]);
				sPBatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#EventType", sPListItem["EventType"]);
				sPBatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#TimeZone", sPListItem["TimeZone"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#XMLTZone", sPListItem["XMLTZone"]);
				sPBatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#Duration", sPListItem["Duration"]);
				sPBatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#WorkspaceLink", sPListItem["WorkspaceLink"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Workspace", sPListItem["Workspace"]);
				if (GroupBoardUtility.IsSchedule(sPListItem.ContentType.Id))
				{
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeSchedule.Name);
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeSchedule.Id.ToString());
				}
				else if (GroupBoardUtility.IsReservation(sPListItem.ContentType.Id))
				{
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeReservation.Name);
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeReservation.Id.ToString());
				}
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Author", sPListItem["Author"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Created", sPListItem["Created"]);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Editor", sPListItem["Editor"]);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Modified", sPListItem["Modified"]);
				sPBatchXmlWriter.SetGuidVar("urn:schemas-microsoft-com:office:office#UID", uid);
				sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#RecurrenceID", sPListItem["RecurrenceID"]);
				sPBatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#EventCanceled", sPListItem["EventCanceled"]);
				sPBatchXmlWriter.SetIntVar("urn:schemas-microsoft-com:office:office#MasterSeriesItemID", newRecurringEventId);
				sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#RecurrenceData", sPListItem["RecurrenceData"]);
				sPBatchXmlWriter.EndMethod();
				ItemMap itemMap = new ItemMap(sPListItem.ID);
				if (sPListItem["WorkspaceLink"] != null && (bool)sPListItem["WorkspaceLink"])
				{
					itemMap.MwsUrl = (string)sPListItem["Workspace"];
				}
				if (sPListItem.Attachments.Count > 0)
				{
					itemMap.HasAttachments = true;
				}
				dictionary.Add("A" + Convert.ToString(i, CultureInfo.InvariantCulture), itemMap);
				if ((i != 0 && i % 100 == 0) || i + 1 == deletedInstanceIds.Count)
				{
					sPBatchXmlWriter.EndBatch();
					string strResults = eventList.ParentWeb.ProcessBatchData(sPBatchXmlWriter.ToString());
					UpdateItemMap(dictionary, strResults);
					UpgradeAttachments(scheduleList, eventList, dictionary);
					UpgradeMWS(scheduleList, eventList, dictionary);
					dictionary.Clear();
					sPBatchXmlWriter.Dispose();
					sPBatchXmlWriter = null;
				}
			}
		}
		finally
		{
			dictionary.Clear();
			sPBatchXmlWriter?.Dispose();
		}
	}

	private void UpdateItemMap(Dictionary<string, ItemMap> dicItemMap, string strResults)
	{
		bool flag = false;
		using (XmlReader xmlReader = XmlReader.Create(new StringReader(strResults)))
		{
			while (xmlReader.ReadToFollowing("Result"))
			{
				string attribute = xmlReader.GetAttribute("Code");
				if (attribute.Equals("0"))
				{
					string attribute2 = xmlReader.GetAttribute("ID");
					xmlReader.ReadToFollowing("ID");
					string value = xmlReader.ReadString();
					if (dicItemMap.TryGetValue(attribute2, out var value2))
					{
						value2.EventItemId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
					}
				}
				else
				{
					flag = true;
					xmlReader.GetAttribute("ID");
				}
			}
		}
		if (flag)
		{
			Log.ErrorTag(2459412u, "Error occurred during migration. Some of event items might not be migreated properly.");
		}
	}

	private void UpgradeAttachments(SPList scheduleList, SPList newEventList, Dictionary<string, ItemMap> dicItemMap)
	{
		string value = Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(scheduleList.RootFolder.ServerRelativeUrl);
		string value2 = Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(newEventList.RootFolder.ServerRelativeUrl);
		foreach (KeyValuePair<string, ItemMap> item in dicItemMap)
		{
			ItemMap value3 = item.Value;
			if (value3.EventItemId > 0 && value3.HasAttachments)
			{
				using SqlCommand sqlCommand = SPSqlCommandFactory.Make("\r\n                DECLARE @OldParentId uniqueidentifier\r\n                DECLARE @NewParentId uniqueidentifier\r\n\r\n                SELECT TOP 1\r\n                    @OldParentId=Id\r\n                FROM\r\n                    TVF_Docs_Url(@SiteId, @OldDirName, 'Attachments')\r\n\r\n                SELECT TOP 1\r\n                    @NewParentId=Id\r\n                FROM\r\n                    TVF_Docs_Url(@SiteId, @NewDirName, 'Attachments')\r\n\r\n                UPDATE\r\n                    AllUserData\r\n                SET\r\n                    tp_HasAttachment=1\r\n                WHERE\r\n                    tp_ID=@NewItemId\r\n\r\n                UPDATE\r\n\t                Docs\r\n                SET\r\n\t                DirName=@NewDirName+'/Attachments',\r\n\t                LeafName=@NewItemId,\r\n\t                ListId=@NewListId,\r\n\t                ParentId=@NewParentId\r\n                FROM\r\n\t                TVF_Docs_PId(@SiteId, @OldParentId) AS Docs\r\n                WHERE\r\n\t                LeafName=@OldItemId\r\n\r\n                SELECT TOP 1\r\n                    @OldParentId=Id\r\n                FROM\r\n                    TVF_Docs_Url(@SiteId, @NewDirName+'/Attachments', @NewItemId)\r\n\r\n                UPDATE\r\n\t                Docs\r\n                SET\r\n\t                DirName=@NewDirName+'/Attachments/'+@NewItemId,\r\n\t                ListId=@NewListId\r\n                FROM\r\n\t                TVF_Docs_PId(@SiteId, @OldParentId) AS Docs\r\n                ");
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Parameters.AddWithValue("@SiteId", scheduleList.ParentWeb.Site.ID);
				sqlCommand.Parameters.AddWithValue("@OldDirName", value);
				sqlCommand.Parameters.AddWithValue("@NewDirName", value2);
				sqlCommand.Parameters.AddWithValue("@NewListId", newEventList.ID);
				sqlCommand.Parameters.AddWithValue("@OldItemId", Convert.ToString(value3.ScheduleItemId, CultureInfo.InvariantCulture));
				sqlCommand.Parameters.AddWithValue("@NewItemId", Convert.ToString(value3.EventItemId, CultureInfo.InvariantCulture));
				newEventList.ParentWeb.Site.SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}
	}

	private void UpgradeMWS(SPList scheduleList, SPList newEventList, Dictionary<string, ItemMap> dicItemMap)
	{
		string[] array = newEventList.DefaultViewUrl.Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
		string text = string.Empty;
		for (int i = 0; i < array.Length - 1; i++)
		{
			text = text + "/" + array[i];
		}
		string value = array[array.Length - 2];
		foreach (KeyValuePair<string, ItemMap> item in dicItemMap)
		{
			ItemMap value2 = item.Value;
			if (value2.EventItemId <= 0 || string.IsNullOrEmpty(value2.MwsUrl))
			{
				continue;
			}
			Uri uri = new Uri(value2.MwsUrl.Split(',')[0]);
			try
			{
				using SPWeb sPWeb = newEventList.ParentWeb.Site.OpenWeb(uri.LocalPath);
				string value3 = string.Format(CultureInfo.InvariantCulture, "STSTeamCalendarEvent:List:{0}:Item:{1}", new object[2]
				{
					scheduleList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture),
					value2.ScheduleItemId
				});
				string value4 = string.Format(CultureInfo.InvariantCulture, "STSTeamCalendarEvent:List:{0}:Item:{1}", new object[2]
				{
					newEventList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture),
					value2.EventItemId
				});
				using SqlCommand sqlCommand = SPSqlCommandFactory.Make("\r\n                UPDATE\r\n\t                AUD\r\n                SET\r\n\t                AUD.nvarchar4=@EventUrl,\r\n\t                AUD.nvarchar5=@EventUrlDisplay\r\n                FROM\r\n\t                TVF_AllLists_WebId(@SiteId, @WebId) AS AL\r\n                CROSS APPLY\r\n                    TVF_AllUserData_List_Mtg(AL.tp_SiteId, AL.tp_ID) AS AUD\r\n                WHERE\r\n                    AUD.nvarchar1=@OldEventUID OR\r\n                    AUD.uniqueidentifier1 IN (\r\n                    SELECT\r\n                        AUD.uniqueidentifier1\r\n\t                FROM\r\n\t\t                TVF_AllLists_WebId(@SiteId, @WebId) AS AL\r\n\t                CROSS APPLY\r\n\t\t                TVF_AllUserData_List_Mtg(AL.tp_SiteId, AL.tp_ID) AS AUD\r\n                    WHERE\r\n                        nvarchar1=@OldEventUID\r\n                    )\r\n                \t\r\n                UPDATE\r\n\t                AUD\r\n                SET\r\n\t                AUD.nvarchar1=@NewEventUID\r\n                FROM\r\n\t                TVF_AllLists_WebId(@SiteId, @WebId) AS AL\r\n                CROSS APPLY\r\n\t                TVF_AllUserData_List_Mtg(AL.tp_SiteId, AL.tp_ID) AS AUD\r\n                WHERE\r\n                    AUD.nvarchar1=@OldEventUID\r\n                ");
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Parameters.AddWithValue("@SiteId", sPWeb.Site.ID);
				sqlCommand.Parameters.AddWithValue("@WebId", sPWeb.ID);
				sqlCommand.Parameters.AddWithValue("@OldEventUID", value3);
				sqlCommand.Parameters.AddWithValue("@NewEventUID", value4);
				sqlCommand.Parameters.AddWithValue("@EventUrl", text);
				sqlCommand.Parameters.AddWithValue("@EventUrlDisplay", value);
				newEventList.ParentWeb.Site.SqlSession.ExecuteNonQuery(sqlCommand);
			}
			catch (Exception)
			{
				Log.WarningTag(2459413u, "Error occurred while updating Meeting Workspace information of the item : ID = " + value2.EventItemId.ToString(CultureInfo.InvariantCulture));
			}
		}
	}

	private void ReplaceGroupCalendarWebParts(SPLimitedWebPartManager webPartManager, SPList eventList)
	{
		List<Guid> list = new List<Guid>();
		WebPartResultSet webPartResultSet = GetWebPartResultSet(webPartManager);
		if (webPartResultSet != null)
		{
			webPartResultSet.Index = 0;
			while (webPartResultSet.Index < webPartResultSet.Count)
			{
				string listName = webPartResultSet.ListName;
				if (!string.IsNullOrEmpty(listName))
				{
					SPList list2 = eventList.ParentWeb.Lists.GetList(new Guid(listName), fetchMetadata: false);
					if (list2.BaseTemplate == (SPListTemplateType)400)
					{
						list.Add(webPartResultSet.StorageKey);
					}
				}
				webPartResultSet.Index++;
			}
		}
		foreach (Guid item in list)
		{
			System.Web.UI.WebControls.WebParts.WebPart webPart = webPartManager.WebParts[item];
			string zoneID = webPartManager.GetZoneID(webPart);
			int zoneIndex = webPart.ZoneIndex;
			webPartManager.DeleteWebPart(webPart);
			System.Web.UI.WebControls.WebParts.WebPart webPart2 = SPWebPartManager.CreateWebPartFromList(eventList);
			Guid storageKey = webPartManager.AddWebPartInternal(webPart2, zoneID, zoneIndex, throwIfLocked: false);
			webPart2 = webPartManager.WebParts[storageKey];
			SPView sPView = null;
			foreach (SPView view in eventList.Views)
			{
				if (!view.Hidden && view.BaseViewID == "2")
				{
					sPView = view;
					break;
				}
			}
			ListViewWebPart listViewWebPart = webPart2 as ListViewWebPart;
			if (sPView != null && listViewWebPart != null)
			{
				uint flags = 0u;
				uint baseViewId = 0u;
				webPartManager.WebPartManager.SPWebParts.ApplyViewToListWebPart(storageKey.ToString("B").ToUpper(CultureInfo.InvariantCulture), listViewWebPart.ListName, sPView.InternalName, 1u, out flags, out baseViewId);
				IListWebPart listWebPart = webPart2 as IListWebPart;
				listWebPart.ViewFlags = (SPViewFlags)flags;
				listWebPart.ViewId = (int)baseViewId;
			}
		}
	}

	private WebPartResultSet GetWebPartResultSet(SPLimitedWebPartManager limitedWebPartManager)
	{
		SPWebPartManager webPartManager = limitedWebPartManager.WebPartManager;
		SPWebPartCollectionInitialState initialState = webPartManager.m_initialState;
		if (initialState.DataOrigin == WebPartDataOrigin.FromDataBase)
		{
			return new WebPartResultSet(initialState.ResultSet, initialState.Count);
		}
		return null;
	}

	private void FixGeolocationField(SPWeb web)
	{
		try
		{
			RevertGeolocationField(web);
			IEnumerable<SPList> source = (from SPList sPList in web.Lists
				where sPList.BaseTemplate == SPListTemplateType.Events
				select sPList).Where(HasWrongGeolocationField);
			List<Guid> list = source.Select((SPList sPList) => sPList.ID).ToList();
			Log.InfoTag(22836512u, $"Found [{list.Count}] target event lists in web [{web.Url}]");
			foreach (Guid item in list.ToList())
			{
				SPList list2 = web.Lists[item];
				FixGeolocationField(list2);
			}
		}
		catch (Exception ex)
		{
			Log.WarningTag(22836513u, $"Unexpected failure happens during fix geolocation field. Get exception: [{ex.ToString()}]");
			throw ex;
		}
	}

	private void RevertGeolocationField(SPWeb web)
	{
		SPField fieldByInternalName = web.Fields.GetFieldByInternalName("Geolocation", bThrowException: false);
		if (fieldByInternalName == null)
		{
			Log.VerboseTag(34481221u, $"The geolocation field is not found in the web. It is good stage. Web URL = [{web.Url}]");
			return;
		}
		if (fieldByInternalName.Id == SPBuiltInFieldId.Geolocation)
		{
			if (fieldByInternalName.Type == SPFieldType.Geolocation)
			{
				Log.VerboseTag(34481222u, $"The geolocation field is found in good stage. Web URL = [{web.Url}]");
				return;
			}
			if (fieldByInternalName.Type == SPFieldType.Text)
			{
				Log.InfoTag(34481223u, $"The geolocation field is found with expected ID but with wrong type. Revert its customization. Web URL = [{web.Url}]");
				try
				{
					fieldByInternalName.RevertCustomizations();
					return;
				}
				catch (Exception arg)
				{
					Log.WarningTag(34481224u, $"It is throwing exception when revert the geolocation field customizations. Exception = {arg}");
					return;
				}
			}
			Log.InfoTag(34481225u, $"The geolocation field is found with expected ID but with unexpected type. Remove it then re-add the field. Web URL = [{web.Url}], Field Type = [{fieldByInternalName.Type}]");
			try
			{
				web.Fields.Delete(fieldByInternalName.InternalName);
				web.Fields.AddFieldAsXml("<Field Type=\"Geolocation\" Name=\"Geolocation\" DisplayName=\"$Resources:core,Geolocation;\" Sealed=\"TRUE\" ID=\"{ea7208d9-8d79-4553-9572-6e83377f523a}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" StaticName=\"Geolocation\"></Field>", addToDefaultView: false, SPAddFieldOptions.AddFieldInternalNameHint);
				return;
			}
			catch (Exception arg2)
			{
				Log.WarningTag(34481226u, $"It is throwing exception when re-create the geolocation field. Exception = {arg2}");
				return;
			}
		}
		if (fieldByInternalName.Type == SPFieldType.Text && fieldByInternalName.Sealed && fieldByInternalName.SchemaXml.Contains("SourceID=\"http://schemas.microsoft.com/sharepoint/v3\""))
		{
			Log.InfoTag(34481227u, $"The geolocation field is found with unexpected ID and wrong type. However, it looks like it is our target geolocation feild. Remove it then re-add the field. Web URL = [{web.Url}], Field ID = [{fieldByInternalName.Id}]");
			try
			{
				web.Fields.Delete(fieldByInternalName.InternalName);
				web.Fields.AddFieldAsXml("<Field Type=\"Geolocation\" Name=\"Geolocation\" DisplayName=\"$Resources:core,Geolocation;\" Sealed=\"TRUE\" ID=\"{ea7208d9-8d79-4553-9572-6e83377f523a}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" StaticName=\"Geolocation\"></Field>", addToDefaultView: false, SPAddFieldOptions.AddFieldInternalNameHint);
				return;
			}
			catch (Exception arg3)
			{
				Log.WarningTag(34481228u, $"It is throwing exception when re-create the geolocation field. Exception = {arg3}");
				return;
			}
		}
		Log.InfoTag(34481229u, $"The geolocation field is found. It has the same name but different ID. It looks like the field is created by user manually. Web URL = [{web.Url}], Field ID = [{fieldByInternalName.Id}], Field Type = [{fieldByInternalName.Type}]");
	}

	private void FixGeolocationField(SPList list)
	{
		try
		{
			Log.InfoTag(34481230u, $"Start to fix the geolocation field of list [{list.ID}]");
			List<Tuple<int, string>> list2 = new List<Tuple<int, string>>();
			SPQuery sPQuery = new SPQuery();
			sPQuery.ViewAttributes = "Scope=\"Recursive\"";
			sPQuery.ViewFields = "<FieldRef Name=\"ID\" /><FieldRef Name=\"Geolocation\" />";
			sPQuery.Query = "<Where><IsNotNull><FieldRef Name=\"Geolocation\" /></IsNotNull></Where><OrderBy><FieldRef Name=\"ID\" /></OrderBy>";
			sPQuery.RowLimit = 5000u;
			sPQuery.AllowIncrementalResults = true;
			SPQuery sPQuery2 = sPQuery;
			do
			{
				SPListItemCollection items = list.GetItems(sPQuery2);
				foreach (SPListItem item in items)
				{
					SPFieldGeolocationValue sPFieldGeolocationValue = null;
					try
					{
						sPFieldGeolocationValue = item["Geolocation"] as SPFieldGeolocationValue;
					}
					catch (SPFieldValidationException ex)
					{
						Log.InfoTag(34481231u, $"It cannot backup the geolocation value. Skip the value and not block others. Web URL = [{list.ParentWeb.Url}], List ID = [{list.ID}], Item ID = [{item.ID}]. Error = [{ex}]");
					}
					if (sPFieldGeolocationValue != null)
					{
						list2.Add(Tuple.Create(item.ID, sPFieldGeolocationValue.ToString()));
					}
				}
				sPQuery2.ListItemCollectionPosition = items.ListItemCollectionPosition;
			}
			while (sPQuery2.ListItemCollectionPosition != null && list2.Count <= 100000);
			if (sPQuery2.ListItemCollectionPosition != null)
			{
				Log.WarningTag(34481232u, $"Backed up {list2.Count} geolocation data items for the list [{list.ID}] to memory. However, There are more items not backed up. Skip this list.");
				return;
			}
			Log.InfoTag(34481233u, $"Backed up {list2.Count} geolocation data items for the list [{list.ID}] to memory");
			SPFieldCollection fields = list.Fields;
			SPField sPField = fields["Geolocation"];
			sPField.SetFieldBoolValue("Sealed", attrValue: false);
			sPField.UpdateCore(bToggleSealed: true);
			fields.Delete(sPField.InternalName);
			fields.AddFieldAsXml("<Field Type=\"Geolocation\" Name=\"Geolocation\" DisplayName=\"$Resources:core,Geolocation;\" Sealed=\"TRUE\" ID=\"{ea7208d9-8d79-4553-9572-6e83377f523a}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" StaticName=\"Geolocation\"></Field>", addToDefaultView: false, SPAddFieldOptions.AddFieldInternalNameHint);
			Log.InfoTag(34481234u, $"Re-created the geolocation field with correct internal name for list [{list.ID}]");
			foreach (Tuple<int, string> item2 in list2)
			{
				SPListItem itemByIdSelectedFields = list.GetItemByIdSelectedFields(item2.Item1, "Geolocation");
				itemByIdSelectedFields["Geolocation"] = item2.Item2;
				itemByIdSelectedFields.Update();
			}
			Log.InfoTag(34481235u, $"Finish the fix for the geolocation field of list [{list.ID}]");
		}
		catch (Exception ex2)
		{
			Log.WarningTag(34481236u, $"Fail to fix for the list [{list.ID}]. Get exception: [{ex2.ToString()}]");
		}
	}

	private bool HasWrongGeolocationField(SPList list)
	{
		try
		{
			SPField sPField = list.Fields["Geolocation"];
			return sPField.FieldValueType == typeof(SPFieldGeolocationValue) && sPField.ColName.StartsWith("nvarchar");
		}
		catch (ArgumentException)
		{
			Log.WarningTag(22836545u, $"The list [{list.ID}] does not have geolocation field.");
			return false;
		}
	}

	private void UpgradeDescriptionField(SPWeb web)
	{
		try
		{
			IEnumerable<SPList> source = from SPList sPList in web.Lists
				where sPList.BaseTemplate == SPListTemplateType.Events
				select sPList;
			List<Guid> list = source.Select((SPList sPList) => sPList.ID).ToList();
			Log.InfoTag(23626313u, string.Format(CultureInfo.CurrentCulture, "Found [{0}] events lists in web [{1}]", new object[2] { list.Count, web.Url }));
			foreach (Guid item in list.ToList())
			{
				SPList list2 = web.Lists[item];
				UpgradeDescriptionField(list2);
			}
		}
		catch (Exception ex)
		{
			Log.WarningTag(23626314u, string.Format(CultureInfo.CurrentCulture, "Unexpected failure happens during upgrade description field. Get exception: [{0}]", new object[1] { ex.ToString() }));
			throw ex;
		}
	}

	private void UpgradeDescriptionField(SPList list)
	{
		try
		{
			if (!(list.Fields.GetFieldByInternalName("Description") is SPFieldMultiLineText sPFieldMultiLineText))
			{
				Log.WarningTag(23626315u, string.Format(CultureInfo.CurrentCulture, "There is no description field in list [{0}]", new object[1] { list.ID }));
			}
			else if (!sPFieldMultiLineText.RichText)
			{
				Log.WarningTag(23626316u, string.Format(CultureInfo.CurrentCulture, "The description field in list [{0}] is not rich text", new object[1] { list.ID }));
			}
			else if (sPFieldMultiLineText.RichTextMode != SPRichTextMode.Compatible && sPFieldMultiLineText.RichTextMode != SPRichTextMode.FullHtml)
			{
				Log.WarningTag(23626317u, string.Format(CultureInfo.CurrentCulture, "The description field in list [{0}] is neither RichTextMode=Compatible nor RichTextMode=FullHtml, actual is [{1}]", new object[2]
				{
					list.ID,
					sPFieldMultiLineText.RichTextMode.ToString()
				}));
			}
			else if (sPFieldMultiLineText.RichTextMode == SPRichTextMode.FullHtml)
			{
				Log.InfoTag(571875987u, string.Format(CultureInfo.CurrentCulture, "The description field in list [{0}] is already RichTextMode=FullHtml", new object[1] { list.ID }));
			}
			else
			{
				sPFieldMultiLineText.RichTextMode = SPRichTextMode.FullHtml;
				sPFieldMultiLineText.UpdateCore(bToggleSealed: true);
				Log.InfoTag(23626318u, string.Format(CultureInfo.CurrentCulture, "The description field in list [{0}] has upgraded to RichTextMode=FullHtml", new object[1] { list.ID }));
			}
		}
		catch (Exception ex)
		{
			Log.WarningTag(23626319u, string.Format(CultureInfo.CurrentCulture, "Unexpected failure happens during upgrade description field in list [{0}]. Get exception: [{1}]", new object[2]
			{
				list.ID,
				ex.ToString()
			}));
		}
	}
}
