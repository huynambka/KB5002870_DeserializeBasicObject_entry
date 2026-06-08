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

namespace Microsoft.SharePoint
{
	// Token: 0x0200331F RID: 13087
	internal sealed class SPEventListUpgradeFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17009EB9 RID: 40633
		// (get) Token: 0x0601EBA3 RID: 125859 RVA: 0x00A901EC File Offset: 0x00A8E3EC
		internal DateTime CutoffDate
		{
			get
			{
				if (this.m_CutoffDate == null)
				{
					this.m_CutoffDate = new DateTime?(DateTime.MinValue);
					try
					{
						SPManager instance = SPManager.Instance;
						SPUpgradeSession session = instance.Session;
						string delegateProperty = session.GetDelegateProperty(typeof(SPSiteWssSequence).GUID, "ScheduleListUpgradeCutoffDate");
						if (!string.IsNullOrEmpty(delegateProperty))
						{
							this.m_CutoffDate = new DateTime?(Microsoft.SharePoint.Utilities.SPUtility.CreateDateTimeFromISO8601DateTimeString(delegateProperty));
						}
					}
					catch (Exception)
					{
						this.Log.InfoTag(2459402U, "Error occurred while reading cutoff date for Schedule and Reservations list upgrade.");
						this.Log.InfoTag(2459403U, "All items in Schedule and Reservations list will be migrated.");
					}
				}
				return this.m_CutoffDate.Value;
			}
		}

		// Token: 0x17009EBA RID: 40634
		// (get) Token: 0x0601EBA4 RID: 125860 RVA: 0x00A902A4 File Offset: 0x00A8E4A4
		public SPLog Log
		{
			get
			{
				if (this.m_log == null)
				{
					this.m_log = SPLog.GetInstance(base.GetType());
				}
				return this.m_log;
			}
		}

		// Token: 0x0601EBA5 RID: 125861 RVA: 0x00A902C8 File Offset: 0x00A8E4C8
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPFeature feature = properties.Feature;
			SPWeb spweb = feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString("FeatureIsNotWebScope", new object[0]));
			}
			if (upgradeActionName.Equals("V2VUpgrade"))
			{
				this.Log.InfoTag(2459404U, "Begin DoV2VUpgrade() [SPWeb Url=" + spweb.Url + "]");
				this.DoV2VUpgrade(spweb, feature, parameters);
				this.Log.InfoTag(2459405U, "End DoV2VUpgrade()");
				return;
			}
			if (upgradeActionName.Equals("UpgradeFieldIndices"))
			{
				this.Log.InfoTag(2459406U, "Begin UpgradeFieldIndices() [SPWeb Url=" + spweb.Url + "]");
				this.UpgradeFieldIndices(spweb, feature);
				this.Log.InfoTag(2459407U, "End UpgradeFieldIndices()");
				return;
			}
			if (upgradeActionName.Equals("FixGeolocationField"))
			{
				if (SPKillSwitch.IsActivated(SPEventListUpgradeFeatureReceiver.FixGeolocationFieldKillSwitch, "11/21/2017", "SOX_FixGeolocationField"))
				{
					this.Log.InfoTag(34481217U, "Skip FixGeolocationField because the kill switch is activated [SPWeb Url=" + spweb.Url + "]");
					return;
				}
				this.Log.InfoTag(34481218U, "Begin FixGeolocationField() [SPWeb Url=" + spweb.Url + "]");
				this.FixGeolocationField(spweb);
				this.Log.InfoTag(34481219U, "End FixGeolocationField()");
				return;
			}
			else
			{
				if (upgradeActionName.Equals("UpgradeDescriptionField"))
				{
					this.Log.InfoTag(23626311U, "Begin UpgradeDescriptionField() [SPWeb Url=" + spweb.Url + "]");
					this.UpgradeDescriptionField(spweb);
					this.Log.InfoTag(23626312U, "End UpgradeDescriptionField()");
					return;
				}
				if (upgradeActionName.Equals("FixGeolocationInternalName"))
				{
					this.Log.InfoTag(34481220U, "FixGeolocationInternalName action has been merged to FixGeolocationField upgrade action.");
				}
				return;
			}
		}

		// Token: 0x0601EBA6 RID: 125862 RVA: 0x00A904A0 File Offset: 0x00A8E6A0
		private void DoV2VUpgrade(SPWeb web, SPFeature feature, IDictionary<string, string> parameters)
		{
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId && !splist.ContentTypesEnabled)
				{
					splist.ContentTypesEnabled = true;
					splist.Update();
				}
			}
			SPList scheduleList = GroupBoardUtility.GetScheduleList(web);
			if (scheduleList != null && !scheduleList.Hidden)
			{
				this.Log.InfoTag(2459408U, "Schedule and Reservations list was found.");
				this.Log.InfoTag(2459409U, "Creating a new Event list...");
				Guid guid = Guid.Empty;
				string title = scheduleList.Title;
				string text = title + "_" + scheduleList.ID.ToString();
				SPList splist2 = null;
				try
				{
					splist2 = web.Lists[text];
				}
				catch (ArgumentException)
				{
				}
				if (splist2 == null)
				{
					guid = web.Lists.Add(text, scheduleList.Description, SPEventListUpgradeFeatureReceiver.GetUniqueUrl(web, "Lists/GroupCalendar"), "00BFEA71-EC85-4903-972D-EBE475780106", 106, null, SPListTemplate.QuickLaunchOptions.Off);
					splist2 = web.Lists[guid];
				}
				else
				{
					web.Lists.Delete(splist2.ID);
					guid = web.Lists.Add(text, scheduleList.Description, SPEventListUpgradeFeatureReceiver.GetUniqueUrl(web, "Lists/GroupCalendar"), "00BFEA71-EC85-4903-972D-EBE475780106", 106, null, SPListTemplate.QuickLaunchOptions.Off);
					splist2 = web.Lists[guid];
				}
				splist2.EnablePeopleSelector = true;
				SPList facilitiesList = GroupBoardUtility.GetFacilitiesList(web);
				if (facilitiesList != null)
				{
					splist2.EnableResourceSelector = true;
					splist2.ResourceListId = facilitiesList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				}
				splist2.OnQuickLaunch = true;
				splist2.Update();
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetStoredProcedure("proc_MakeExceptionForThrottle");
					spsqlCommand.Parameters.AddWithValue("@SiteId", scheduleList.ParentWeb.Site.ID);
					spsqlCommand.Parameters.AddWithValue("@WebId", scheduleList.ParentWeb.ID);
					spsqlCommand.Parameters.AddWithValue("@ListId", scheduleList.ID);
					spsqlCommand.Parameters.AddWithValue("@NoThrottle", true);
					scheduleList.ParentWeb.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				this.MigrateSRListItemsToEventList(splist2, scheduleList, splist2.ContentTypes[splist2.ContentTypes.BestMatch(SPBuiltInContentTypeId.ScheduleAndResourceReservation)], splist2.ContentTypes[splist2.ContentTypes.BestMatch(SPBuiltInContentTypeId.ResourceReservation)]);
				SPFile spfile = web.RootFolder.Files["default.aspx"];
				if (spfile != null)
				{
					SPLimitedWebPartManager limitedWebPartManager = spfile.GetLimitedWebPartManager(PersonalizationScope.Shared);
					if (limitedWebPartManager != null)
					{
						this.ReplaceGroupCalendarWebParts(limitedWebPartManager, splist2);
						foreach (object obj2 in limitedWebPartManager.WebParts)
						{
							global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj2;
							if (webPart is WhereaboutsWebPart)
							{
								WhereaboutsWebPart whereaboutsWebPart = webPart as WhereaboutsWebPart;
								whereaboutsWebPart.EventListId = splist2.ID;
							}
						}
					}
				}
				SPField fieldByInternalName = splist2.Fields.GetFieldByInternalName("Modified", false);
				if (fieldByInternalName != null)
				{
					fieldByInternalName.Indexed = true;
					fieldByInternalName.Update();
				}
				using (web.Site.OpenWeb(web.ServerRelativeUrl))
				{
					SPList splist3 = web.Lists[scheduleList.ID];
					SPList splist4 = web.Lists[splist2.ID];
					splist3.AllowDeletion = true;
					splist3.Update();
					web.Lists.Delete(splist3.ID);
					splist4.Title = title;
					splist4.Update();
				}
			}
		}

		// Token: 0x0601EBA7 RID: 125863 RVA: 0x00A908E0 File Offset: 0x00A8EAE0
		private static string GetUniqueUrl(SPWeb web, string baseUrl)
		{
			int num = 1;
			string text = string.Empty;
			bool flag;
			do
			{
				flag = true;
				foreach (object obj in web.Lists)
				{
					SPList splist = (SPList)obj;
					if (splist.RootFolder.Url.EndsWith(baseUrl + text, StringComparison.OrdinalIgnoreCase))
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

		// Token: 0x0601EBA8 RID: 125864 RVA: 0x00A9097C File Offset: 0x00A8EB7C
		private void UpgradeFieldIndices(SPWeb web, SPFeature feature)
		{
			for (int i = 0; i < web.Lists.Count; i++)
			{
				SPList splist = web.Lists[i];
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					SPField fieldByInternalName = splist.Fields.GetFieldByInternalName("EndDate", false);
					if (fieldByInternalName != null)
					{
						if (!fieldByInternalName.FilterableNoRecurrence)
						{
							fieldByInternalName.SetFieldAttributeValue("FilterableNoRecurrence", "TRUE");
							fieldByInternalName.UpdateCore(true);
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
		}

		// Token: 0x0601EBA9 RID: 125865 RVA: 0x00A90A1C File Offset: 0x00A8EC1C
		private void MigrateSRListItemsToEventList(SPList eventList, SPList scheduleList, SPContentType ctypeSchedule, SPContentType ctypeReservation)
		{
			string[] array = new string[]
			{
				"ID", "Title", "ParticipantsPicker", "Facilities", "EventDate", "EndDate", "fAllDayEvent", "fRecurrence", "Location", "Category",
				"Description", "EventType", "TimeZone", "XMLTZone", "Duration", "WorkspaceLink", "Workspace", "Attachments", "ContentType", "ContentTypeId",
				"RecurrenceData", "MasterSeriesItemID", "RecurrenceID", "EventCanceled", "Author", "Created", "Editor", "Modified"
			};
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in array)
			{
				stringBuilder.AppendFormat("<FieldRef Name=\"{0}\" />", text);
			}
			string text2 = stringBuilder.ToString();
			this.Log.InfoTag(2459410U, "Migrating single events...");
			this.MigrateSingleEvents(eventList, scheduleList, text2, ctypeSchedule, ctypeReservation);
			this.Log.InfoTag(2459411U, "Migrating recurring events and their accosiated recurrence exceptions and deleted instances...");
			this.MigrateRecurringEvents(eventList, scheduleList, text2, ctypeSchedule, ctypeReservation);
		}

		// Token: 0x0601EBAA RID: 125866 RVA: 0x00A90BBC File Offset: 0x00A8EDBC
		private void MigrateSingleEvents(SPList eventList, SPList scheduleList, string viewFields, SPContentType ctypeSchedule, SPContentType ctypeReservation)
		{
			string text = null;
			uint maxItemsPerThrottledOperation = scheduleList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
			SPQuery spquery = new SPQuery();
			spquery.RowLimit = maxItemsPerThrottledOperation;
			spquery.ViewFields = viewFields;
			if (this.CutoffDate == DateTime.MinValue)
			{
				spquery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
			}
			else
			{
				spquery.Query = string.Format(CultureInfo.InvariantCulture, "\r\n                <Where>\r\n                    <Gt>\r\n                        <FieldRef Name=\"EndDate\" />\r\n                        <Value Type=\"DateTime\">{0}</Value>\r\n                    </Gt>\r\n                </Where>\r\n                ", new object[] { Microsoft.SharePoint.Utilities.SPUtility.CreateISO8601DateTimeFromSystemDateTime(this.CutoffDate) });
			}
			for (;;)
			{
				List<int> list = new List<int>();
				try
				{
					spquery.ListItemCollectionPosition = ((text == null) ? null : new SPListItemCollectionPosition(text));
					SPListItemCollection items = scheduleList.GetItems(spquery);
					for (int i = 0; i < items.Count; i++)
					{
						SPListItem splistItem = items[i];
						if (splistItem["fRecurrence"] == null || !(bool)splistItem["fRecurrence"])
						{
							list.Add(i);
						}
					}
					this.MigrateSingleEventsCore(eventList, scheduleList, items, list, ctypeSchedule, ctypeReservation);
					if ((long)items.Count >= (long)((ulong)maxItemsPerThrottledOperation))
					{
						text = items.ListItemCollectionPosition.PagingInfo;
						continue;
					}
				}
				finally
				{
					list.Clear();
				}
				break;
			}
		}

		// Token: 0x0601EBAB RID: 125867 RVA: 0x00A90CF4 File Offset: 0x00A8EEF4
		private void MigrateRecurringEvents(SPList eventList, SPList scheduleList, string viewFields, SPContentType ctypeSchedule, SPContentType ctypeReservation)
		{
			string text = null;
			uint maxItemsPerThrottledOperation = scheduleList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
			SPQuery spquery = new SPQuery();
			spquery.RowLimit = maxItemsPerThrottledOperation;
			spquery.ViewFields = viewFields;
			if (this.CutoffDate == DateTime.MinValue)
			{
				spquery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
			}
			else
			{
				spquery.Query = string.Format(CultureInfo.InvariantCulture, "\r\n                <Where>\r\n                    <Gt>\r\n                        <FieldRef Name=\"EndDate\" />\r\n                        <Value Type=\"DateTime\">{0}</Value>\r\n                    </Gt>\r\n                </Where>\r\n                ", new object[] { Microsoft.SharePoint.Utilities.SPUtility.CreateISO8601DateTimeFromSystemDateTime(this.CutoffDate) });
			}
			for (;;)
			{
				List<int> list = new List<int>();
				try
				{
					spquery.ListItemCollectionPosition = ((text == null) ? null : new SPListItemCollectionPosition(text));
					SPListItemCollection items = scheduleList.GetItems(spquery);
					for (int i = 0; i < items.Count; i++)
					{
						SPListItem splistItem = items[i];
						if (splistItem["fRecurrence"] != null && (bool)splistItem["fRecurrence"] && (int)splistItem["EventType"] == 1)
						{
							list.Add(i);
						}
					}
					this.MigrateRecurringEventsCore(eventList, scheduleList, items, list, ctypeSchedule, ctypeReservation);
					if ((long)items.Count >= (long)((ulong)maxItemsPerThrottledOperation))
					{
						text = items.ListItemCollectionPosition.PagingInfo;
						continue;
					}
				}
				finally
				{
					list.Clear();
				}
				break;
			}
		}

		// Token: 0x0601EBAC RID: 125868 RVA: 0x00A90E40 File Offset: 0x00A8F040
		private void MigrateSingleEventsCore(SPList eventList, SPList scheduleList, SPListItemCollection items, List<int> singleEventIds, SPContentType ctypeSchedule, SPContentType ctypeReservation)
		{
			Dictionary<string, SPEventListUpgradeFeatureReceiver.ItemMap> dictionary = new Dictionary<string, SPEventListUpgradeFeatureReceiver.ItemMap>();
			SPBatchXmlWriter spbatchXmlWriter = null;
			try
			{
				for (int i = 0; i < singleEventIds.Count; i++)
				{
					SPListItem splistItem = items[singleEventIds[i]];
					if (spbatchXmlWriter == null)
					{
						spbatchXmlWriter = new SPBatchXmlWriter();
						spbatchXmlWriter.StartBatch();
					}
					spbatchXmlWriter.StartMethod("A" + Convert.ToString(i, CultureInfo.InvariantCulture));
					spbatchXmlWriter.SetList(eventList.ID);
					spbatchXmlWriter.SetVar("Cmd", "Save");
					spbatchXmlWriter.SetVar("ID", "New");
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Title", splistItem["Title"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#ParticipantsPicker", splistItem["ParticipantsPicker"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Facilities", splistItem["Facilities"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EventDate", splistItem["EventDate"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EndDate", splistItem["EndDate"]);
					spbatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fAllDayEvent", splistItem["fAllDayEvent"]);
					if (splistItem["fRecurrence"] != null)
					{
						spbatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fRecurrence", splistItem["fRecurrence"]);
					}
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Location", splistItem["Location"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Category", splistItem["Category"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Description", splistItem["Description"]);
					spbatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#EventType", splistItem["EventType"]);
					spbatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#TimeZone", splistItem["TimeZone"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#XMLTZone", splistItem["XMLTZone"]);
					spbatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#Duration", splistItem["Duration"]);
					spbatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#WorkspaceLink", splistItem["WorkspaceLink"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Workspace", splistItem["Workspace"]);
					if (GroupBoardUtility.IsSchedule(splistItem.ContentType.Id))
					{
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeSchedule.Name);
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeSchedule.Id.ToString());
					}
					else if (GroupBoardUtility.IsReservation(splistItem.ContentType.Id))
					{
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeReservation.Name);
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeReservation.Id.ToString());
					}
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Author", splistItem["Author"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Created", splistItem["Created"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Editor", splistItem["Editor"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Modified", splistItem["Modified"]);
					spbatchXmlWriter.EndMethod();
					SPEventListUpgradeFeatureReceiver.ItemMap itemMap = new SPEventListUpgradeFeatureReceiver.ItemMap(splistItem.ID);
					if (splistItem["WorkspaceLink"] != null && (bool)splistItem["WorkspaceLink"])
					{
						itemMap.MwsUrl = (string)splistItem["Workspace"];
					}
					if (splistItem.Attachments.Count > 0)
					{
						itemMap.HasAttachments = true;
					}
					dictionary.Add("A" + Convert.ToString(i, CultureInfo.InvariantCulture), itemMap);
					if ((i != 0 && i % 100 == 0) || i + 1 == singleEventIds.Count)
					{
						spbatchXmlWriter.EndBatch();
						string text = eventList.ParentWeb.ProcessBatchData(spbatchXmlWriter.ToString());
						this.UpdateItemMap(dictionary, text);
						this.UpgradeAttachments(scheduleList, eventList, dictionary);
						this.UpgradeMWS(scheduleList, eventList, dictionary);
						dictionary.Clear();
						spbatchXmlWriter.Dispose();
						spbatchXmlWriter = null;
					}
				}
			}
			finally
			{
				dictionary.Clear();
				if (spbatchXmlWriter != null)
				{
					spbatchXmlWriter.Dispose();
				}
			}
		}

		// Token: 0x0601EBAD RID: 125869 RVA: 0x00A91224 File Offset: 0x00A8F424
		private void MigrateRecurringEventsCore(SPList eventList, SPList scheduleList, SPListItemCollection items, List<int> recurringEventIds, SPContentType ctypeSchedule, SPContentType ctypeReservation)
		{
			Dictionary<string, SPEventListUpgradeFeatureReceiver.ItemMap> dictionary = new Dictionary<string, SPEventListUpgradeFeatureReceiver.ItemMap>();
			SPBatchXmlWriter spbatchXmlWriter = null;
			try
			{
				for (int i = 0; i < recurringEventIds.Count; i++)
				{
					SPListItem splistItem = items[recurringEventIds[i]];
					Guid guid = Guid.NewGuid();
					if (spbatchXmlWriter == null)
					{
						spbatchXmlWriter = new SPBatchXmlWriter();
						spbatchXmlWriter.StartBatch();
					}
					spbatchXmlWriter.StartMethod("A" + Convert.ToString(i, CultureInfo.InvariantCulture));
					spbatchXmlWriter.SetList(eventList.ID);
					spbatchXmlWriter.SetVar("Cmd", "Save");
					spbatchXmlWriter.SetVar("ID", "New");
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Title", splistItem["Title"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#ParticipantsPicker", splistItem["ParticipantsPicker"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Facilities", splistItem["Facilities"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EventDate", splistItem["EventDate"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EndDate", splistItem["EndDate"]);
					spbatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fAllDayEvent", splistItem["fAllDayEvent"]);
					spbatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fRecurrence", splistItem["fRecurrence"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Location", splistItem["Location"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Category", splistItem["Category"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Description", splistItem["Description"]);
					spbatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#EventType", splistItem["EventType"]);
					spbatchXmlWriter.SetGuidVar("urn:schemas-microsoft-com:office:office#UID", guid);
					spbatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#TimeZone", splistItem["TimeZone"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#XMLTZone", splistItem["XMLTZone"]);
					spbatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#Duration", splistItem["Duration"]);
					spbatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#WorkspaceLink", splistItem["WorkspaceLink"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Workspace", splistItem["Workspace"]);
					if (GroupBoardUtility.IsSchedule(splistItem.ContentType.Id))
					{
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeSchedule.Name);
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeSchedule.Id.ToString());
					}
					else if (GroupBoardUtility.IsReservation(splistItem.ContentType.Id))
					{
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeReservation.Name);
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeReservation.Id.ToString());
					}
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Author", splistItem["Author"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Created", splistItem["Created"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Editor", splistItem["Editor"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Modified", splistItem["Modified"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#RecurrenceData", splistItem["RecurrenceData"]);
					spbatchXmlWriter.EndMethod();
					SPEventListUpgradeFeatureReceiver.ItemMap itemMap = new SPEventListUpgradeFeatureReceiver.ItemMap(splistItem.ID);
					itemMap.Uid = guid;
					if (splistItem["WorkspaceLink"] != null && (bool)splistItem["WorkspaceLink"])
					{
						itemMap.MwsUrl = (string)splistItem["Workspace"];
					}
					if (splistItem.Attachments.Count > 0)
					{
						itemMap.HasAttachments = true;
					}
					dictionary.Add("A" + Convert.ToString(i, CultureInfo.InvariantCulture), itemMap);
					if ((i != 0 && i % 100 == 0) || i + 1 == recurringEventIds.Count)
					{
						spbatchXmlWriter.EndBatch();
						string text = eventList.ParentWeb.ProcessBatchData(spbatchXmlWriter.ToString());
						this.UpdateItemMap(dictionary, text);
						this.UpgradeAttachments(scheduleList, eventList, dictionary);
						this.UpgradeMWS(scheduleList, eventList, dictionary);
						foreach (KeyValuePair<string, SPEventListUpgradeFeatureReceiver.ItemMap> keyValuePair in dictionary)
						{
							SPEventListUpgradeFeatureReceiver.ItemMap value = keyValuePair.Value;
							if (value.EventItemId > 0)
							{
								this.MigrateExceptionalItems(eventList, scheduleList, value.ScheduleItemId, value.EventItemId, value.Uid, ctypeSchedule, ctypeReservation);
							}
						}
						dictionary.Clear();
						spbatchXmlWriter.Dispose();
						spbatchXmlWriter = null;
					}
				}
			}
			finally
			{
				dictionary.Clear();
				if (spbatchXmlWriter != null)
				{
					spbatchXmlWriter.Dispose();
				}
			}
		}

		// Token: 0x0601EBAE RID: 125870 RVA: 0x00A916AC File Offset: 0x00A8F8AC
		private void MigrateExceptionalItems(SPList eventList, SPList scheduleList, int oldRecurringEventId, int newRecurringEventId, Guid uid, SPContentType ctypeSchedule, SPContentType ctypeReservation)
		{
			SPQuery spquery = new SPQuery();
			spquery.Query = string.Format(CultureInfo.InvariantCulture, "\r\n                <Where>\r\n                    <Eq>\r\n                        <FieldRef Name=\"MasterSeriesItemID\" />\r\n                        <Value Type=\"Integer\">{0}</Value>\r\n                    </Eq>\r\n                </Where>\r\n                ", new object[] { oldRecurringEventId });
			spquery.RowLimit = 2147483647U;
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			try
			{
				SPListItemCollection items = scheduleList.GetItems(spquery);
				for (int i = 0; i < items.Count; i++)
				{
					SPListItem splistItem = items[i];
					if (splistItem["fRecurrence"] != null && (bool)splistItem["fRecurrence"])
					{
						int num = (int)splistItem["EventType"];
						if (num == 4)
						{
							list.Add(i);
						}
						else if (num == 3)
						{
							list2.Add(i);
						}
					}
				}
				this.MigrateRecurrenceExceptions(eventList, scheduleList, items, list, uid, newRecurringEventId, ctypeSchedule, ctypeReservation);
				this.MigrateDeletedInstances(eventList, scheduleList, items, list2, uid, newRecurringEventId, ctypeSchedule, ctypeReservation);
			}
			finally
			{
				list.Clear();
				list2.Clear();
			}
		}

		// Token: 0x0601EBAF RID: 125871 RVA: 0x00A917BC File Offset: 0x00A8F9BC
		private void MigrateRecurrenceExceptions(SPList eventList, SPList scheduleList, SPListItemCollection items, List<int> recurrenceExceptionIds, Guid uid, int newRecurringEventId, SPContentType ctypeSchedule, SPContentType ctypeReservation)
		{
			Dictionary<string, SPEventListUpgradeFeatureReceiver.ItemMap> dictionary = new Dictionary<string, SPEventListUpgradeFeatureReceiver.ItemMap>();
			SPBatchXmlWriter spbatchXmlWriter = null;
			try
			{
				for (int i = 0; i < recurrenceExceptionIds.Count; i++)
				{
					SPListItem splistItem = items[recurrenceExceptionIds[i]];
					if (spbatchXmlWriter == null)
					{
						spbatchXmlWriter = new SPBatchXmlWriter();
						spbatchXmlWriter.StartBatch();
					}
					spbatchXmlWriter.StartMethod("A" + Convert.ToString(i, CultureInfo.InvariantCulture));
					spbatchXmlWriter.SetList(eventList.ID);
					spbatchXmlWriter.SetVar("Cmd", "Save");
					spbatchXmlWriter.SetVar("ID", "New");
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Title", splistItem["Title"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#ParticipantsPicker", splistItem["ParticipantsPicker"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Facilities", splistItem["Facilities"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EventDate", splistItem["EventDate"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EndDate", splistItem["EndDate"]);
					spbatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fAllDayEvent", splistItem["fAllDayEvent"]);
					spbatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fRecurrence", splistItem["fRecurrence"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Location", splistItem["Location"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Category", splistItem["Category"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Description", splistItem["Description"]);
					spbatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#EventType", splistItem["EventType"]);
					spbatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#TimeZone", splistItem["TimeZone"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#XMLTZone", splistItem["XMLTZone"]);
					spbatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#Duration", splistItem["Duration"]);
					spbatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#WorkspaceLink", splistItem["WorkspaceLink"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Workspace", splistItem["Workspace"]);
					if (GroupBoardUtility.IsSchedule(splistItem.ContentType.Id))
					{
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeSchedule.Name);
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeSchedule.Id.ToString());
					}
					else if (GroupBoardUtility.IsReservation(splistItem.ContentType.Id))
					{
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeReservation.Name);
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeReservation.Id.ToString());
					}
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Author", splistItem["Author"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Created", splistItem["Created"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Editor", splistItem["Editor"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Modified", splistItem["Modified"]);
					spbatchXmlWriter.SetGuidVar("urn:schemas-microsoft-com:office:office#UID", uid);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#RecurrenceID", splistItem["RecurrenceID"]);
					spbatchXmlWriter.SetIntVar("urn:schemas-microsoft-com:office:office#MasterSeriesItemID", newRecurringEventId);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#RecurrenceData", splistItem["RecurrenceData"]);
					spbatchXmlWriter.EndMethod();
					SPEventListUpgradeFeatureReceiver.ItemMap itemMap = new SPEventListUpgradeFeatureReceiver.ItemMap(splistItem.ID);
					if (splistItem["WorkspaceLink"] != null && (bool)splistItem["WorkspaceLink"])
					{
						itemMap.MwsUrl = (string)splistItem["Workspace"];
					}
					if (splistItem.Attachments.Count > 0)
					{
						itemMap.HasAttachments = true;
					}
					dictionary.Add("A" + Convert.ToString(i, CultureInfo.InvariantCulture), itemMap);
					if ((i != 0 && i % 100 == 0) || i + 1 == recurrenceExceptionIds.Count)
					{
						spbatchXmlWriter.EndBatch();
						string text = eventList.ParentWeb.ProcessBatchData(spbatchXmlWriter.ToString());
						this.UpdateItemMap(dictionary, text);
						this.UpgradeAttachments(scheduleList, eventList, dictionary);
						this.UpgradeMWS(scheduleList, eventList, dictionary);
						dictionary.Clear();
						spbatchXmlWriter.Dispose();
						spbatchXmlWriter = null;
					}
				}
			}
			finally
			{
				dictionary.Clear();
				if (spbatchXmlWriter != null)
				{
					spbatchXmlWriter.Dispose();
				}
			}
		}

		// Token: 0x0601EBB0 RID: 125872 RVA: 0x00A91BDC File Offset: 0x00A8FDDC
		private void MigrateDeletedInstances(SPList eventList, SPList scheduleList, SPListItemCollection items, List<int> deletedInstanceIds, Guid uid, int newRecurringEventId, SPContentType ctypeSchedule, SPContentType ctypeReservation)
		{
			Dictionary<string, SPEventListUpgradeFeatureReceiver.ItemMap> dictionary = new Dictionary<string, SPEventListUpgradeFeatureReceiver.ItemMap>();
			SPBatchXmlWriter spbatchXmlWriter = null;
			try
			{
				for (int i = 0; i < deletedInstanceIds.Count; i++)
				{
					SPListItem splistItem = items[deletedInstanceIds[i]];
					if (spbatchXmlWriter == null)
					{
						spbatchXmlWriter = new SPBatchXmlWriter();
						spbatchXmlWriter.StartBatch();
					}
					spbatchXmlWriter.StartMethod("A" + Convert.ToString(i, CultureInfo.InvariantCulture));
					spbatchXmlWriter.SetList(eventList.ID);
					spbatchXmlWriter.SetVar("Cmd", "Save");
					spbatchXmlWriter.SetVar("ID", "New");
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Title", splistItem["Title"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#ParticipantsPicker", splistItem["ParticipantsPicker"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Facilities", splistItem["Facilities"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EventDate", splistItem["EventDate"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#EndDate", splistItem["EndDate"]);
					spbatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fAllDayEvent", splistItem["fAllDayEvent"]);
					spbatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#fRecurrence", splistItem["fRecurrence"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Location", splistItem["Location"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Category", splistItem["Category"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Description", splistItem["Description"]);
					spbatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#EventType", splistItem["EventType"]);
					spbatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#TimeZone", splistItem["TimeZone"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#XMLTZone", splistItem["XMLTZone"]);
					spbatchXmlWriter.SetIntObjVar("urn:schemas-microsoft-com:office:office#Duration", splistItem["Duration"]);
					spbatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#WorkspaceLink", splistItem["WorkspaceLink"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Workspace", splistItem["Workspace"]);
					if (GroupBoardUtility.IsSchedule(splistItem.ContentType.Id))
					{
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeSchedule.Name);
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeSchedule.Id.ToString());
					}
					else if (GroupBoardUtility.IsReservation(splistItem.ContentType.Id))
					{
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeReservation.Name);
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeReservation.Id.ToString());
					}
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Author", splistItem["Author"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Created", splistItem["Created"]);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Editor", splistItem["Editor"]);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Modified", splistItem["Modified"]);
					spbatchXmlWriter.SetGuidVar("urn:schemas-microsoft-com:office:office#UID", uid);
					spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#RecurrenceID", splistItem["RecurrenceID"]);
					spbatchXmlWriter.SetBoolObjVar("urn:schemas-microsoft-com:office:office#EventCanceled", splistItem["EventCanceled"]);
					spbatchXmlWriter.SetIntVar("urn:schemas-microsoft-com:office:office#MasterSeriesItemID", newRecurringEventId);
					spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#RecurrenceData", splistItem["RecurrenceData"]);
					spbatchXmlWriter.EndMethod();
					SPEventListUpgradeFeatureReceiver.ItemMap itemMap = new SPEventListUpgradeFeatureReceiver.ItemMap(splistItem.ID);
					if (splistItem["WorkspaceLink"] != null && (bool)splistItem["WorkspaceLink"])
					{
						itemMap.MwsUrl = (string)splistItem["Workspace"];
					}
					if (splistItem.Attachments.Count > 0)
					{
						itemMap.HasAttachments = true;
					}
					dictionary.Add("A" + Convert.ToString(i, CultureInfo.InvariantCulture), itemMap);
					if ((i != 0 && i % 100 == 0) || i + 1 == deletedInstanceIds.Count)
					{
						spbatchXmlWriter.EndBatch();
						string text = eventList.ParentWeb.ProcessBatchData(spbatchXmlWriter.ToString());
						this.UpdateItemMap(dictionary, text);
						this.UpgradeAttachments(scheduleList, eventList, dictionary);
						this.UpgradeMWS(scheduleList, eventList, dictionary);
						dictionary.Clear();
						spbatchXmlWriter.Dispose();
						spbatchXmlWriter = null;
					}
				}
			}
			finally
			{
				dictionary.Clear();
				if (spbatchXmlWriter != null)
				{
					spbatchXmlWriter.Dispose();
				}
			}
		}

		// Token: 0x0601EBB1 RID: 125873 RVA: 0x00A92010 File Offset: 0x00A90210
		private void UpdateItemMap(Dictionary<string, SPEventListUpgradeFeatureReceiver.ItemMap> dicItemMap, string strResults)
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
						string text = xmlReader.ReadString();
						SPEventListUpgradeFeatureReceiver.ItemMap itemMap;
						if (dicItemMap.TryGetValue(attribute2, out itemMap))
						{
							itemMap.EventItemId = Convert.ToInt32(text, CultureInfo.InvariantCulture);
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
				this.Log.ErrorTag(2459412U, "Error occurred during migration. Some of event items might not be migreated properly.");
			}
		}

		// Token: 0x0601EBB2 RID: 125874 RVA: 0x00A920D8 File Offset: 0x00A902D8
		private void UpgradeAttachments(SPList scheduleList, SPList newEventList, Dictionary<string, SPEventListUpgradeFeatureReceiver.ItemMap> dicItemMap)
		{
			string text = Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(scheduleList.RootFolder.ServerRelativeUrl);
			string text2 = Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(newEventList.RootFolder.ServerRelativeUrl);
			foreach (KeyValuePair<string, SPEventListUpgradeFeatureReceiver.ItemMap> keyValuePair in dicItemMap)
			{
				SPEventListUpgradeFeatureReceiver.ItemMap value = keyValuePair.Value;
				if (value.EventItemId > 0 && value.HasAttachments)
				{
					using (SqlCommand sqlCommand = SPSqlCommandFactory.Make("\r\n                DECLARE @OldParentId uniqueidentifier\r\n                DECLARE @NewParentId uniqueidentifier\r\n\r\n                SELECT TOP 1\r\n                    @OldParentId=Id\r\n                FROM\r\n                    TVF_Docs_Url(@SiteId, @OldDirName, 'Attachments')\r\n\r\n                SELECT TOP 1\r\n                    @NewParentId=Id\r\n                FROM\r\n                    TVF_Docs_Url(@SiteId, @NewDirName, 'Attachments')\r\n\r\n                UPDATE\r\n                    AllUserData\r\n                SET\r\n                    tp_HasAttachment=1\r\n                WHERE\r\n                    tp_ID=@NewItemId\r\n\r\n                UPDATE\r\n\t                Docs\r\n                SET\r\n\t                DirName=@NewDirName+'/Attachments',\r\n\t                LeafName=@NewItemId,\r\n\t                ListId=@NewListId,\r\n\t                ParentId=@NewParentId\r\n                FROM\r\n\t                TVF_Docs_PId(@SiteId, @OldParentId) AS Docs\r\n                WHERE\r\n\t                LeafName=@OldItemId\r\n\r\n                SELECT TOP 1\r\n                    @OldParentId=Id\r\n                FROM\r\n                    TVF_Docs_Url(@SiteId, @NewDirName+'/Attachments', @NewItemId)\r\n\r\n                UPDATE\r\n\t                Docs\r\n                SET\r\n\t                DirName=@NewDirName+'/Attachments/'+@NewItemId,\r\n\t                ListId=@NewListId\r\n                FROM\r\n\t                TVF_Docs_PId(@SiteId, @OldParentId) AS Docs\r\n                "))
					{
						sqlCommand.CommandType = CommandType.Text;
						sqlCommand.Parameters.AddWithValue("@SiteId", scheduleList.ParentWeb.Site.ID);
						sqlCommand.Parameters.AddWithValue("@OldDirName", text);
						sqlCommand.Parameters.AddWithValue("@NewDirName", text2);
						sqlCommand.Parameters.AddWithValue("@NewListId", newEventList.ID);
						sqlCommand.Parameters.AddWithValue("@OldItemId", Convert.ToString(value.ScheduleItemId, CultureInfo.InvariantCulture));
						sqlCommand.Parameters.AddWithValue("@NewItemId", Convert.ToString(value.EventItemId, CultureInfo.InvariantCulture));
						newEventList.ParentWeb.Site.SqlSession.ExecuteNonQuery(sqlCommand);
					}
				}
			}
		}

		// Token: 0x0601EBB3 RID: 125875 RVA: 0x00A92274 File Offset: 0x00A90474
		private void UpgradeMWS(SPList scheduleList, SPList newEventList, Dictionary<string, SPEventListUpgradeFeatureReceiver.ItemMap> dicItemMap)
		{
			string[] array = newEventList.DefaultViewUrl.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
			string text = string.Empty;
			for (int i = 0; i < array.Length - 1; i++)
			{
				text = text + "/" + array[i];
			}
			string text2 = array[array.Length - 2];
			foreach (KeyValuePair<string, SPEventListUpgradeFeatureReceiver.ItemMap> keyValuePair in dicItemMap)
			{
				SPEventListUpgradeFeatureReceiver.ItemMap value = keyValuePair.Value;
				if (value.EventItemId > 0 && !string.IsNullOrEmpty(value.MwsUrl))
				{
					Uri uri = new Uri(value.MwsUrl.Split(new char[] { ',' })[0]);
					try
					{
						using (SPWeb spweb = newEventList.ParentWeb.Site.OpenWeb(uri.LocalPath))
						{
							string text3 = string.Format(CultureInfo.InvariantCulture, "STSTeamCalendarEvent:List:{0}:Item:{1}", new object[]
							{
								scheduleList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture),
								value.ScheduleItemId
							});
							string text4 = string.Format(CultureInfo.InvariantCulture, "STSTeamCalendarEvent:List:{0}:Item:{1}", new object[]
							{
								newEventList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture),
								value.EventItemId
							});
							using (SqlCommand sqlCommand = SPSqlCommandFactory.Make("\r\n                UPDATE\r\n\t                AUD\r\n                SET\r\n\t                AUD.nvarchar4=@EventUrl,\r\n\t                AUD.nvarchar5=@EventUrlDisplay\r\n                FROM\r\n\t                TVF_AllLists_WebId(@SiteId, @WebId) AS AL\r\n                CROSS APPLY\r\n                    TVF_AllUserData_List_Mtg(AL.tp_SiteId, AL.tp_ID) AS AUD\r\n                WHERE\r\n                    AUD.nvarchar1=@OldEventUID OR\r\n                    AUD.uniqueidentifier1 IN (\r\n                    SELECT\r\n                        AUD.uniqueidentifier1\r\n\t                FROM\r\n\t\t                TVF_AllLists_WebId(@SiteId, @WebId) AS AL\r\n\t                CROSS APPLY\r\n\t\t                TVF_AllUserData_List_Mtg(AL.tp_SiteId, AL.tp_ID) AS AUD\r\n                    WHERE\r\n                        nvarchar1=@OldEventUID\r\n                    )\r\n                \t\r\n                UPDATE\r\n\t                AUD\r\n                SET\r\n\t                AUD.nvarchar1=@NewEventUID\r\n                FROM\r\n\t                TVF_AllLists_WebId(@SiteId, @WebId) AS AL\r\n                CROSS APPLY\r\n\t                TVF_AllUserData_List_Mtg(AL.tp_SiteId, AL.tp_ID) AS AUD\r\n                WHERE\r\n                    AUD.nvarchar1=@OldEventUID\r\n                "))
							{
								sqlCommand.CommandType = CommandType.Text;
								sqlCommand.Parameters.AddWithValue("@SiteId", spweb.Site.ID);
								sqlCommand.Parameters.AddWithValue("@WebId", spweb.ID);
								sqlCommand.Parameters.AddWithValue("@OldEventUID", text3);
								sqlCommand.Parameters.AddWithValue("@NewEventUID", text4);
								sqlCommand.Parameters.AddWithValue("@EventUrl", text);
								sqlCommand.Parameters.AddWithValue("@EventUrlDisplay", text2);
								newEventList.ParentWeb.Site.SqlSession.ExecuteNonQuery(sqlCommand);
							}
						}
					}
					catch (Exception)
					{
						this.Log.WarningTag(2459413U, "Error occurred while updating Meeting Workspace information of the item : ID = " + value.EventItemId.ToString(CultureInfo.InvariantCulture));
					}
				}
			}
		}

		// Token: 0x0601EBB4 RID: 125876 RVA: 0x00A92568 File Offset: 0x00A90768
		private void ReplaceGroupCalendarWebParts(SPLimitedWebPartManager webPartManager, SPList eventList)
		{
			List<Guid> list = new List<Guid>();
			WebPartResultSet webPartResultSet = this.GetWebPartResultSet(webPartManager);
			if (webPartResultSet != null)
			{
				webPartResultSet.Index = 0;
				while (webPartResultSet.Index < webPartResultSet.Count)
				{
					string listName = webPartResultSet.ListName;
					if (!string.IsNullOrEmpty(listName))
					{
						SPList list2 = eventList.ParentWeb.Lists.GetList(new Guid(listName), false);
						if (list2.BaseTemplate == (SPListTemplateType)400)
						{
							list.Add(webPartResultSet.StorageKey);
						}
					}
					webPartResultSet.Index++;
				}
			}
			foreach (Guid guid in list)
			{
				global::System.Web.UI.WebControls.WebParts.WebPart webPart = webPartManager.WebParts[guid];
				string zoneID = webPartManager.GetZoneID(webPart);
				int zoneIndex = webPart.ZoneIndex;
				webPartManager.DeleteWebPart(webPart);
				global::System.Web.UI.WebControls.WebParts.WebPart webPart2 = SPWebPartManager.CreateWebPartFromList(eventList);
				Guid guid2 = webPartManager.AddWebPartInternal(webPart2, zoneID, zoneIndex, false);
				webPart2 = webPartManager.WebParts[guid2];
				SPView spview = null;
				foreach (object obj in eventList.Views)
				{
					SPView spview2 = (SPView)obj;
					if (!spview2.Hidden && spview2.BaseViewID == "2")
					{
						spview = spview2;
						break;
					}
				}
				ListViewWebPart listViewWebPart = webPart2 as ListViewWebPart;
				if (spview != null && listViewWebPart != null)
				{
					uint num = 0U;
					uint num2 = 0U;
					webPartManager.WebPartManager.SPWebParts.ApplyViewToListWebPart(guid2.ToString("B").ToUpper(CultureInfo.InvariantCulture), listViewWebPart.ListName, spview.InternalName, 1U, out num, out num2);
					IListWebPart listWebPart = webPart2 as IListWebPart;
					listWebPart.ViewFlags = (SPViewFlags)((ulong)num);
					listWebPart.ViewId = (int)num2;
				}
			}
		}

		// Token: 0x0601EBB5 RID: 125877 RVA: 0x00A92770 File Offset: 0x00A90970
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

		// Token: 0x0601EBB6 RID: 125878 RVA: 0x00A927BC File Offset: 0x00A909BC
		private void FixGeolocationField(SPWeb web)
		{
			try
			{
				this.RevertGeolocationField(web);
				IEnumerable<SPList> enumerable = (from SPList list in web.Lists
					where list.BaseTemplate == SPListTemplateType.Events
					select list).Where<SPList>(new Func<SPList, bool>(this.HasWrongGeolocationField));
				List<Guid> list2 = enumerable.Select<SPList, Guid>((SPList list) => list.ID).ToList<Guid>();
				this.Log.InfoTag(22836512U, string.Format("Found [{0}] target event lists in web [{1}]", list2.Count, web.Url));
				foreach (Guid guid in list2.ToList<Guid>())
				{
					SPList splist = web.Lists[guid];
					this.FixGeolocationField(splist);
				}
			}
			catch (Exception ex)
			{
				this.Log.WarningTag(22836513U, string.Format("Unexpected failure happens during fix geolocation field. Get exception: [{0}]", ex.ToString()));
				throw ex;
			}
		}

		// Token: 0x0601EBB7 RID: 125879 RVA: 0x00A928EC File Offset: 0x00A90AEC
		private void RevertGeolocationField(SPWeb web)
		{
			SPField fieldByInternalName = web.Fields.GetFieldByInternalName("Geolocation", false);
			if (fieldByInternalName == null)
			{
				this.Log.VerboseTag(34481221U, string.Format("The geolocation field is not found in the web. It is good stage. Web URL = [{0}]", web.Url));
				return;
			}
			if (fieldByInternalName.Id == SPBuiltInFieldId.Geolocation)
			{
				if (fieldByInternalName.Type == SPFieldType.Geolocation)
				{
					this.Log.VerboseTag(34481222U, string.Format("The geolocation field is found in good stage. Web URL = [{0}]", web.Url));
					return;
				}
				if (fieldByInternalName.Type == SPFieldType.Text)
				{
					this.Log.InfoTag(34481223U, string.Format("The geolocation field is found with expected ID but with wrong type. Revert its customization. Web URL = [{0}]", web.Url));
					try
					{
						fieldByInternalName.RevertCustomizations();
						return;
					}
					catch (Exception ex)
					{
						this.Log.WarningTag(34481224U, string.Format("It is throwing exception when revert the geolocation field customizations. Exception = {0}", ex));
						return;
					}
				}
				this.Log.InfoTag(34481225U, string.Format("The geolocation field is found with expected ID but with unexpected type. Remove it then re-add the field. Web URL = [{0}], Field Type = [{1}]", web.Url, fieldByInternalName.Type));
				try
				{
					web.Fields.Delete(fieldByInternalName.InternalName);
					web.Fields.AddFieldAsXml("<Field Type=\"Geolocation\" Name=\"Geolocation\" DisplayName=\"$Resources:core,Geolocation;\" Sealed=\"TRUE\" ID=\"{ea7208d9-8d79-4553-9572-6e83377f523a}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" StaticName=\"Geolocation\"></Field>", false, SPAddFieldOptions.AddFieldInternalNameHint);
					return;
				}
				catch (Exception ex2)
				{
					this.Log.WarningTag(34481226U, string.Format("It is throwing exception when re-create the geolocation field. Exception = {0}", ex2));
					return;
				}
			}
			if (fieldByInternalName.Type == SPFieldType.Text && fieldByInternalName.Sealed && fieldByInternalName.SchemaXml.Contains("SourceID=\"http://schemas.microsoft.com/sharepoint/v3\""))
			{
				this.Log.InfoTag(34481227U, string.Format("The geolocation field is found with unexpected ID and wrong type. However, it looks like it is our target geolocation feild. Remove it then re-add the field. Web URL = [{0}], Field ID = [{1}]", web.Url, fieldByInternalName.Id));
				try
				{
					web.Fields.Delete(fieldByInternalName.InternalName);
					web.Fields.AddFieldAsXml("<Field Type=\"Geolocation\" Name=\"Geolocation\" DisplayName=\"$Resources:core,Geolocation;\" Sealed=\"TRUE\" ID=\"{ea7208d9-8d79-4553-9572-6e83377f523a}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" StaticName=\"Geolocation\"></Field>", false, SPAddFieldOptions.AddFieldInternalNameHint);
					return;
				}
				catch (Exception ex3)
				{
					this.Log.WarningTag(34481228U, string.Format("It is throwing exception when re-create the geolocation field. Exception = {0}", ex3));
					return;
				}
			}
			this.Log.InfoTag(34481229U, string.Format("The geolocation field is found. It has the same name but different ID. It looks like the field is created by user manually. Web URL = [{0}], Field ID = [{1}], Field Type = [{2}]", web.Url, fieldByInternalName.Id, fieldByInternalName.Type));
		}

		// Token: 0x0601EBB8 RID: 125880 RVA: 0x00A92B30 File Offset: 0x00A90D30
		private void FixGeolocationField(SPList list)
		{
			try
			{
				this.Log.InfoTag(34481230U, string.Format("Start to fix the geolocation field of list [{0}]", list.ID));
				List<Tuple<int, string>> list2 = new List<Tuple<int, string>>();
				SPQuery spquery = new SPQuery
				{
					ViewAttributes = "Scope=\"Recursive\"",
					ViewFields = "<FieldRef Name=\"ID\" /><FieldRef Name=\"Geolocation\" />",
					Query = "<Where><IsNotNull><FieldRef Name=\"Geolocation\" /></IsNotNull></Where><OrderBy><FieldRef Name=\"ID\" /></OrderBy>",
					RowLimit = 5000U,
					AllowIncrementalResults = true
				};
				do
				{
					SPListItemCollection items = list.GetItems(spquery);
					foreach (object obj in items)
					{
						SPListItem splistItem = (SPListItem)obj;
						SPFieldGeolocationValue spfieldGeolocationValue = null;
						try
						{
							spfieldGeolocationValue = splistItem["Geolocation"] as SPFieldGeolocationValue;
						}
						catch (SPFieldValidationException ex)
						{
							this.Log.InfoTag(34481231U, string.Format("It cannot backup the geolocation value. Skip the value and not block others. Web URL = [{0}], List ID = [{1}], Item ID = [{2}]. Error = [{3}]", new object[]
							{
								list.ParentWeb.Url,
								list.ID,
								splistItem.ID,
								ex
							}));
						}
						if (spfieldGeolocationValue != null)
						{
							list2.Add(Tuple.Create<int, string>(splistItem.ID, spfieldGeolocationValue.ToString()));
						}
					}
					spquery.ListItemCollectionPosition = items.ListItemCollectionPosition;
				}
				while (spquery.ListItemCollectionPosition != null && list2.Count <= 100000);
				if (spquery.ListItemCollectionPosition != null)
				{
					this.Log.WarningTag(34481232U, string.Format("Backed up {0} geolocation data items for the list [{1}] to memory. However, There are more items not backed up. Skip this list.", list2.Count, list.ID));
				}
				else
				{
					this.Log.InfoTag(34481233U, string.Format("Backed up {0} geolocation data items for the list [{1}] to memory", list2.Count, list.ID));
					SPFieldCollection fields = list.Fields;
					SPField spfield = fields["Geolocation"];
					spfield.SetFieldBoolValue("Sealed", false);
					spfield.UpdateCore(true);
					fields.Delete(spfield.InternalName);
					fields.AddFieldAsXml("<Field Type=\"Geolocation\" Name=\"Geolocation\" DisplayName=\"$Resources:core,Geolocation;\" Sealed=\"TRUE\" ID=\"{ea7208d9-8d79-4553-9572-6e83377f523a}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" StaticName=\"Geolocation\"></Field>", false, SPAddFieldOptions.AddFieldInternalNameHint);
					this.Log.InfoTag(34481234U, string.Format("Re-created the geolocation field with correct internal name for list [{0}]", list.ID));
					foreach (Tuple<int, string> tuple in list2)
					{
						SPListItem itemByIdSelectedFields = list.GetItemByIdSelectedFields(tuple.Item1, new string[] { "Geolocation" });
						itemByIdSelectedFields["Geolocation"] = tuple.Item2;
						itemByIdSelectedFields.Update();
					}
					this.Log.InfoTag(34481235U, string.Format("Finish the fix for the geolocation field of list [{0}]", list.ID));
				}
			}
			catch (Exception ex2)
			{
				this.Log.WarningTag(34481236U, string.Format("Fail to fix for the list [{0}]. Get exception: [{1}]", list.ID, ex2.ToString()));
			}
		}

		// Token: 0x0601EBB9 RID: 125881 RVA: 0x00A92EA0 File Offset: 0x00A910A0
		private bool HasWrongGeolocationField(SPList list)
		{
			bool flag;
			try
			{
				SPField spfield = list.Fields["Geolocation"];
				flag = spfield.FieldValueType == typeof(SPFieldGeolocationValue) && spfield.ColName.StartsWith("nvarchar");
			}
			catch (ArgumentException)
			{
				this.Log.WarningTag(22836545U, string.Format("The list [{0}] does not have geolocation field.", list.ID));
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601EBBA RID: 125882 RVA: 0x00A92F3C File Offset: 0x00A9113C
		private void UpgradeDescriptionField(SPWeb web)
		{
			try
			{
				IEnumerable<SPList> enumerable = from SPList list in web.Lists
					where list.BaseTemplate == SPListTemplateType.Events
					select list;
				List<Guid> list2 = enumerable.Select<SPList, Guid>((SPList list) => list.ID).ToList<Guid>();
				this.Log.InfoTag(23626313U, string.Format(CultureInfo.CurrentCulture, "Found [{0}] events lists in web [{1}]", new object[] { list2.Count, web.Url }));
				foreach (Guid guid in list2.ToList<Guid>())
				{
					SPList splist = web.Lists[guid];
					this.UpgradeDescriptionField(splist);
				}
			}
			catch (Exception ex)
			{
				this.Log.WarningTag(23626314U, string.Format(CultureInfo.CurrentCulture, "Unexpected failure happens during upgrade description field. Get exception: [{0}]", new object[] { ex.ToString() }));
				throw ex;
			}
		}

		// Token: 0x0601EBBB RID: 125883 RVA: 0x00A93080 File Offset: 0x00A91280
		private void UpgradeDescriptionField(SPList list)
		{
			try
			{
				SPFieldMultiLineText spfieldMultiLineText = list.Fields.GetFieldByInternalName("Description") as SPFieldMultiLineText;
				if (spfieldMultiLineText == null)
				{
					this.Log.WarningTag(23626315U, string.Format(CultureInfo.CurrentCulture, "There is no description field in list [{0}]", new object[] { list.ID }));
				}
				else if (!spfieldMultiLineText.RichText)
				{
					this.Log.WarningTag(23626316U, string.Format(CultureInfo.CurrentCulture, "The description field in list [{0}] is not rich text", new object[] { list.ID }));
				}
				else if (spfieldMultiLineText.RichTextMode != SPRichTextMode.Compatible && spfieldMultiLineText.RichTextMode != SPRichTextMode.FullHtml)
				{
					this.Log.WarningTag(23626317U, string.Format(CultureInfo.CurrentCulture, "The description field in list [{0}] is neither RichTextMode=Compatible nor RichTextMode=FullHtml, actual is [{1}]", new object[]
					{
						list.ID,
						spfieldMultiLineText.RichTextMode.ToString()
					}));
				}
				else if (spfieldMultiLineText.RichTextMode == SPRichTextMode.FullHtml)
				{
					this.Log.InfoTag(571875987U, string.Format(CultureInfo.CurrentCulture, "The description field in list [{0}] is already RichTextMode=FullHtml", new object[] { list.ID }));
				}
				else
				{
					spfieldMultiLineText.RichTextMode = SPRichTextMode.FullHtml;
					spfieldMultiLineText.UpdateCore(true);
					this.Log.InfoTag(23626318U, string.Format(CultureInfo.CurrentCulture, "The description field in list [{0}] has upgraded to RichTextMode=FullHtml", new object[] { list.ID }));
				}
			}
			catch (Exception ex)
			{
				this.Log.WarningTag(23626319U, string.Format(CultureInfo.CurrentCulture, "Unexpected failure happens during upgrade description field in list [{0}]. Get exception: [{1}]", new object[]
				{
					list.ID,
					ex.ToString()
				}));
			}
		}

		// Token: 0x040193AB RID: 103339
		private const SPListTemplateType OLD_SCHEDULE_LIST = (SPListTemplateType)400;

		// Token: 0x040193AC RID: 103340
		private const string EVENT_LIST_URL = "Lists/GroupCalendar";

		// Token: 0x040193AD RID: 103341
		private const string EVENT_LIST_FEATURE_ID = "00BFEA71-EC85-4903-972D-EBE475780106";

		// Token: 0x040193AE RID: 103342
		private const int BATCH_UPDATE_UNIT = 100;

		// Token: 0x040193AF RID: 103343
		private const string GeolocationFieldSchemaXml = "<Field Type=\"Geolocation\" Name=\"Geolocation\" DisplayName=\"$Resources:core,Geolocation;\" Sealed=\"TRUE\" ID=\"{ea7208d9-8d79-4553-9572-6e83377f523a}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" StaticName=\"Geolocation\"></Field>";

		// Token: 0x040193B0 RID: 103344
		private static readonly Guid FixGeolocationFieldKillSwitch = new Guid("f10871b2-14ee-4328-8ec0-18b25e4441dd");

		// Token: 0x040193B1 RID: 103345
		private DateTime? m_CutoffDate;

		// Token: 0x040193B2 RID: 103346
		private SPLog m_log;

		// Token: 0x02003320 RID: 13088
		private class ItemMap
		{
			// Token: 0x0601EBC2 RID: 125890 RVA: 0x00A93289 File Offset: 0x00A91489
			public ItemMap(int scheduleItemId)
			{
				this.ScheduleItemId = scheduleItemId;
				this.EventItemId = -1;
				this.HasAttachments = false;
			}

			// Token: 0x040193B7 RID: 103351
			public int ScheduleItemId;

			// Token: 0x040193B8 RID: 103352
			public int EventItemId;

			// Token: 0x040193B9 RID: 103353
			public Guid Uid;

			// Token: 0x040193BA RID: 103354
			public string MwsUrl;

			// Token: 0x040193BB RID: 103355
			public bool HasAttachments;
		}
	}
}
