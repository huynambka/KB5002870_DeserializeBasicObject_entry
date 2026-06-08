using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "E4353749-4AA8-438c-8A8D-AC8052B60449", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ScheduledItem
{
	private bool isUtcListItem;

	private SPListItem listItem;

	internal static readonly DateTime NeverEndDate = new DateTime(2050, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	internal static readonly DateTime ImmediateDate = new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public DateTime EndDate
	{
		get
		{
			if (ListItem[FieldId.ExpiryDate] != null)
			{
				return GetUtcDate(ListItem, FieldId.ExpiryDate);
			}
			return NeverEndDate;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "value");
			if (IsNeverEndDate(value))
			{
				ListItem[FieldId.ExpiryDate] = null;
			}
			else
			{
				ListItem[FieldId.ExpiryDate] = SetUtcDate(ListItem, value);
			}
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public SPListItem ListItem => listItem;

	public PublishingWeb PublishingWeb => PublishingWeb.GetPublishingWeb(ListItem.ParentList.ParentWeb);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public DateTime StartDate
	{
		get
		{
			if (ListItem[FieldId.StartDate] != null)
			{
				return GetUtcDate(ListItem, FieldId.StartDate);
			}
			return ImmediateDate;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "value");
			if (IsImmediateStartDate(value))
			{
				ListItem[FieldId.StartDate] = null;
			}
			else
			{
				ListItem[FieldId.StartDate] = SetUtcDate(ListItem, value);
			}
		}
	}

	internal bool IsUtcListItem => isUtcListItem;

	private ScheduledItem()
	{
	}

	internal ScheduledItem(SPListItem listItem, bool usedUtcQuery)
	{
		CommonUtilities.ConfirmNotNull(listItem, "listItem");
		this.listItem = listItem;
		isUtcListItem = usedUtcQuery;
	}

	public static ScheduledItem GetScheduledItem(SPListItem sourceListItem)
	{
		CommonUtilities.ConfirmNotNull(sourceListItem, "sourceListItem");
		ScheduledItem scheduledItemNoThrow = GetScheduledItemNoThrow(sourceListItem);
		if (scheduledItemNoThrow == null)
		{
			throw new ArgumentException(Resources.GetString("ErrorInvalidListItemForScheduling"));
		}
		return scheduledItemNoThrow;
	}

	internal static ScheduledItem GetScheduledItemNoThrow(SPListItem sourceListItem)
	{
		ScheduledItem result = null;
		if (sourceListItem != null && IsScheduledItem(sourceListItem))
		{
			result = new ScheduledItem(sourceListItem, usedUtcQuery: false);
		}
		return result;
	}

	public static bool IsScheduledItem(SPListItem sourceListItem)
	{
		CommonUtilities.ConfirmNotNull(sourceListItem, "sourceListItem");
		CommonUtilities.ConfirmNotNull(sourceListItem.ParentList, "sourceListItem.ParentList");
		CommonUtilities.ConfirmNotNull(((SPItem)sourceListItem).Fields, "sourceListItem.Fields");
		SPField val = null;
		SPField val2 = null;
		try
		{
			val = ((SPItem)sourceListItem).Fields[FieldId.StartDate];
			val2 = ((SPItem)sourceListItem).Fields[FieldId.ExpiryDate];
		}
		catch (ArgumentException)
		{
		}
		if (val != null && val2 != null)
		{
			return GetIsSchedulingEnabledOnList(sourceListItem.ParentList);
		}
		return false;
	}

	public void Schedule()
	{
		Schedule(string.Empty);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void Schedule(string approvalComment)
	{
		bool autoApproved = false;
		Schedule(setModerationStatus: true, allowApprove: true, approvalComment, out autoApproved);
	}

	internal void ApproveAndScheduleUnpublish(string approvalComment)
	{
		ApproveAndScheduleUnpublish(allowApprove: true, approvalComment);
	}

	internal static void DisableSchedulingOnList(SPList list)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		if (GetIsSchedulingEnabledOnList(list))
		{
			((SPSecurableObject)list).CheckPermissions((SPBasePermissions)2053);
			Guid siteID = list.ParentWeb.Site.ID;
			Guid webID = list.ParentWeb.ID;
			Guid listID = list.ID;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SPSite val = new SPSite(siteID);
				try
				{
					SPWeb elevatedWeb = val.OpenWeb(webID);
					try
					{
						CmsSecurityUtilities.RunWithAllowUnsafeUpdates(elevatedWeb, delegate
						{
							SPList list2 = elevatedWeb.Lists[listID];
							RemoveAllEndDateTimerJobs(list2);
							ApproveAllScheduledItems(list2);
						});
					}
					finally
					{
						if (elevatedWeb != null)
						{
							((IDisposable)elevatedWeb).Dispose();
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
		}
		UnregisterSchedulingEventOnList(list);
	}

	private static void AddItemToListHash(Hashtable listHash, Guid listId, Guid itemId)
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(itemId);
		listHash.Add(listId, arrayList);
	}

	private static void ScheduleDeployedItem(SPListItem listItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if ((int)listItem.ModerationInformation.Status == 4)
		{
			ScheduledItem scheduledItem = GetScheduledItem(listItem);
			scheduledItem.Schedule();
		}
		else if ((int)listItem.ModerationInformation.Status == 0)
		{
			ScheduledItem scheduledItem2 = GetScheduledItem(listItem);
			scheduledItem2.ScheduleUnpublish();
		}
	}

	public static void EnableSchedulingOnDeployedItems(SPSite deployedSite, SPChangeToken startChangeToken, SPChangeToken endChangeToken, string jobStatus)
	{
		EnableSchedulingOnDeployedItems(deployedSite, startChangeToken, endChangeToken, jobStatus, null);
	}

	internal static void EnableSchedulingOnDeployedItems(SPSite deployedSite, SPChangeToken startChangeToken, SPChangeToken endChangeToken, string jobStatus, JobReportBase jobReport)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		ULS.SendTraceTag(943154226u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Start: ScheduledItem.EnableSchedulingOnDeployedItems start token: '{0}' end token: '{1}'", (startChangeToken != (SPChangeToken)null) ? ((object)startChangeToken).ToString() : "NULL", (endChangeToken != (SPChangeToken)null) ? ((object)endChangeToken).ToString() : "NULL");
		SPChangeQuery val = new SPChangeQuery(false, false);
		val.ChangeTokenEnd = endChangeToken;
		val.Item = true;
		val.Restore = true;
		val.Add = true;
		val.Delete = true;
		val.SystemUpdate = true;
		val.Move = true;
		val.Rename = true;
		val.Update = true;
		Hashtable hashtable = new Hashtable();
		bool jobReportNeedsUpdate = false;
		SPChangeToken changeTokenStart = startChangeToken;
		int num = 0;
		int num2 = 0;
		checked
		{
			do
			{
				num = 0;
				val.ChangeTokenStart = changeTokenStart;
				SPChangeCollection changes = deployedSite.GetChanges(val);
				foreach (SPChangeItem item in (SPBaseCollection)changes)
				{
					SPChangeItem val2 = item;
					num++;
					changeTokenStart = ((SPChange)val2).ChangeToken;
					Guid guid = Guid.Empty;
					Guid guid2 = Guid.Empty;
					Guid guid3 = Guid.Empty;
					try
					{
						guid = val2.WebId;
						guid2 = val2.ListId;
						guid3 = val2.UniqueId;
					}
					catch (NotSupportedException ex)
					{
						ULS.SendTraceTag(2394133u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ScheduledItem.EnableSchedulingOnDeployedItems(): Ignoring ChangeItem due to null values. WebId : {0} ListId : {1} ItemId : {2}. Exception : {3}", guid, guid2, guid3, ex);
						continue;
					}
					if (hashtable.Contains(guid))
					{
						Hashtable hashtable2 = (Hashtable)hashtable[guid];
						if (hashtable2.Contains(guid2))
						{
							((ArrayList)hashtable2[guid2]).Add(guid3);
						}
						else
						{
							AddItemToListHash(hashtable2, guid2, guid3);
						}
					}
					else
					{
						Hashtable hashtable3 = new Hashtable();
						AddItemToListHash(hashtable3, guid2, guid3);
						hashtable.Add(guid, hashtable3);
					}
				}
				num2 += num;
			}
			while (num > 0);
			ULS.SendTraceTag(1684092015u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ScheduledItem.EnableSchedulingOnDeployedItems(): Total item count: {0}", num2.ToString(CultureInfo.InvariantCulture));
		}
		foreach (DictionaryEntry item2 in hashtable)
		{
			Guid webId = (Guid)item2.Key;
			Hashtable listHash = (Hashtable)item2.Value;
			ULS.SendWatsonOnExceptionTag(946305634u, ULSCat.msoulscat_CMS_ContentPropagation, "ScheduledItem.EnableSchedulingOnDeployedItems() error occurred while scheduling deployed items of a web", fRethrowException: false, delegate
			{
				SPWeb web = deployedSite.OpenWeb(webId);
				try
				{
					foreach (DictionaryEntry listKeyValuePair in listHash)
					{
						ULSCat msoulscat_CMS_ContentPropagation = ULSCat.msoulscat_CMS_ContentPropagation;
						TryBlock tryBlock = delegate
						{
							DictionaryEntry dictionaryEntry2 = listKeyValuePair;
							Guid guid4 = (Guid)dictionaryEntry2.Key;
							DictionaryEntry dictionaryEntry3 = listKeyValuePair;
							ArrayList arrayList = (ArrayList)dictionaryEntry3.Value;
							SPList list = web.Lists[guid4];
							if (GetIsSchedulingEnabledOnList(list))
							{
								foreach (Guid itemId in arrayList)
								{
									ULSCat msoulscat_CMS_ContentPropagation2 = ULSCat.msoulscat_CMS_ContentPropagation;
									TryBlock tryBlock2 = delegate
									{
										//IL_0018: Unknown result type (might be due to invalid IL or missing references)
										SPListItem itemByUniqueId = list.GetItemByUniqueId(itemId);
										if ((int)itemByUniqueId.FileSystemObjectType == 0)
										{
											ULS.SendTraceTag(1684092016u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ScheduledItem.EnableSchedulingOnDeployedItems(): Schedule deployed item '{0}' in web '{1}'", itemByUniqueId.Url, web.ServerRelativeUrl);
											ScheduleDeployedItem(itemByUniqueId);
										}
									};
									ULS.SendWatsonOnExceptionTag(946305635u, msoulscat_CMS_ContentPropagation2, "ScheduledItem.EnableSchedulingOnDeployedItems() error occurred while scheduling a deployed item", fRethrowException: false, tryBlock2, delegate(Exception ex2)
									{
										if (ex2 is ArgumentException)
										{
											ULS.SendTraceTag(947288628u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Scheduling is skipped for folder '{0}' from list '{1}' in web '{2}'. ", itemId, list.Title, web.ServerRelativeUrl);
										}
										else
										{
											ULS.SendTraceTag(946305636u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "An unexpected exception occurred while retrieving item '{0}' from list '{1}' in web '{2}'.  Scheduling of this deployed item has been skipped. Exception {3}", itemId, list.Title, web.ServerRelativeUrl, ex2.Message);
											if (jobReport != null)
											{
												string formattedString = Resources.GetFormattedString("CDErrorGenericExceptionMessage", ex2.GetType().FullName, ex2.Message);
												string formattedString2 = Resources.GetFormattedString("ErrorSchedulingDeployedItem", itemId, list.Title, web.ServerRelativeUrl);
												string recommendation = Resources.GetString("ErrorSchedulingDeployedItemRecommendation");
												jobReport.AddReportMessage(MessageSeverity.Error, DateTime.UtcNow, jobStatus, formattedString2, formattedString, null, recommendation);
												jobReportNeedsUpdate = true;
											}
										}
									}, null);
								}
								return;
							}
							ULS.SendTraceTag(1684092017u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ScheduledItem.EnableSchedulingOnDeployedItems(): Skipping scheduling on non-scheduling list '{0}' in web '{1}'", list.Title, web.ServerRelativeUrl);
						};
						ULS.SendWatsonOnExceptionTag(946484090u, msoulscat_CMS_ContentPropagation, "ScheduledItem.EnableSchedulingOnDeployedItems() error occurred while scheduling deployed items of a list", fRethrowException: false, tryBlock, delegate(Exception ex2)
						{
							ULSCat msoulscat_CMS_ContentPropagation2 = ULSCat.msoulscat_CMS_ContentPropagation;
							object[] array = new object[3] { web.ServerRelativeUrl, null, null };
							DictionaryEntry dictionaryEntry2 = listKeyValuePair;
							array[1] = dictionaryEntry2.Key.ToString();
							array[2] = ex2.Message;
							ULS.SendTraceTag(946305637u, msoulscat_CMS_ContentPropagation2, ULSTraceLevel.Unexpected, "An unexpected exception occurred while retrieving a list in Web '{0}' with Guid '{1}'.  Scheduling of deployed items in that list has been skipped.  Exception {2}", array);
							if (jobReport != null)
							{
								string formattedString = Resources.GetFormattedString("CDErrorGenericExceptionMessage", ex2.GetType().FullName, ex2.Message);
								object[] array2 = new object[2] { web.ServerRelativeUrl, null };
								DictionaryEntry dictionaryEntry3 = listKeyValuePair;
								array2[1] = dictionaryEntry3.Key.ToString();
								string formattedString2 = Resources.GetFormattedString("ErrorSchedulingItemsInDeployedList", array2);
								string recommendation = Resources.GetString("ErrorSchedulingDeployedItemRecommendation");
								jobReport.AddReportMessage(MessageSeverity.Error, DateTime.UtcNow, jobStatus, formattedString2, formattedString, null, recommendation);
								jobReportNeedsUpdate = true;
							}
						}, null);
					}
				}
				finally
				{
					if (web != null)
					{
						((IDisposable)web).Dispose();
					}
				}
			}, delegate(Exception ex2)
			{
				ULS.SendTraceTag(946305638u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "An unexpected exception occurred while retrieving a web with Guid '{0}'.  Scheduling of deployed items in that web has been skipped. Exception {1}", webId, ex2.Message);
				if (jobReport != null)
				{
					string formattedString = Resources.GetFormattedString("CDErrorGenericExceptionMessage", ex2.GetType().FullName, ex2.Message);
					string formattedString2 = Resources.GetFormattedString("ErrorSchedulingItemsInDeployedWeb", webId);
					string recommendation = Resources.GetString("ErrorSchedulingDeployedItemRecommendation");
					jobReport.AddReportMessage(MessageSeverity.Error, DateTime.UtcNow, jobStatus, formattedString2, formattedString, null, recommendation);
					jobReportNeedsUpdate = true;
				}
			}, null);
		}
		if (jobReport != null && jobReportNeedsUpdate)
		{
			jobReport.Update();
		}
		ULS.SendTraceTag(943154230u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "End: ScheduledItem.EnableSchedulingOnDeployedItems");
	}

	internal static bool GetCanListPropertiesSupportScheduling(SPList list)
	{
		if (list.EnableMinorVersions)
		{
			return list.EnableModeration;
		}
		return false;
	}

	internal static bool GetIsSchedulingEnabledOnList(SPList list)
	{
		if (GetCanListPropertiesSupportScheduling(list))
		{
			return GetIsSchedulingEventRegisteredOnList(list);
		}
		return false;
	}

	internal static bool GetIsSchedulingEventRegisteredOnList(SPList list)
	{
		SPEventReceiverDefinition itemUpdateEventReceiver;
		SPEventReceiverDefinition itemAddedEventReceiver;
		return GetSchedulingEventReceiversOnList(list, out itemUpdateEventReceiver, out itemAddedEventReceiver);
	}

	internal virtual void HandleScheduling()
	{
	}

	internal static bool IsImmediateStartDate(DateTime date)
	{
		return date == ImmediateDate;
	}

	internal static bool IsNeverEndDate(DateTime date)
	{
		return date == NeverEndDate;
	}

	internal static void RegisterSchedulingEventOnList(SPList list)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		string title = list.Title;
		string serverRelativeUrl = list.ParentWeb.ServerRelativeUrl;
		if (!GetIsSchedulingEventRegisteredOnList(list))
		{
			Type typeFromHandle = typeof(ScheduledItemEventReceiver);
			string assembly = typeFromHandle.Assembly.FullName.ToString();
			string fullName = typeFromHandle.FullName;
			SPEventReceiverType type = (SPEventReceiverType)2;
			SPEventReceiverType type2 = (SPEventReceiverType)10001;
			SPEventReceiverDefinitionCollection eventReceivers = list.EventReceivers;
			SPEventReceiverDefinition val = eventReceivers.Add();
			val.Name = "Item Updating Event Handler For Scheduling";
			val.Type = type;
			val.Assembly = assembly;
			val.Class = fullName;
			val.Update();
			ULS.SendTraceTag(930046326u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Added ItemUpdating event handler for scheduling on list '{0}' in web '{1}'", title, serverRelativeUrl);
			SPEventReceiverDefinition val2 = eventReceivers.Add();
			val2.Name = "Item Added Event Handler For Scheduling";
			val2.Type = type2;
			val2.Assembly = assembly;
			val2.Class = fullName;
			val2.Update();
			ULS.SendTraceTag(930046327u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Added ItemAdded event handler for scheduling on list '{0}' in web '{1}'", title, serverRelativeUrl);
		}
		UpdateHiddenStateOfDateFields(list, hiddenValue: false);
	}

	internal void ResetWrappedListItem(SPListItem listItem, bool usedUtcQuery)
	{
		CommonUtilities.ConfirmNotNull(listItem, "listItem");
		this.listItem = listItem;
		isUtcListItem = usedUtcQuery;
	}

	internal void Schedule(bool setModerationStatus, bool allowApprove, string approvalComment, out bool autoApproved)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		CmsSecurityUtilities.EnsureEvaluationNotExpired();
		autoApproved = false;
		DateTime startDate = StartDate;
		SPFile file = ListItem.File;
		if ((int)file.Level == 255)
		{
			file.CheckIn("", (SPCheckinType)0);
		}
		if (startDate.CompareTo(DateTime.UtcNow) <= 0)
		{
			autoApproved = true;
			ApproveAndScheduleUnpublish(allowApprove, approvalComment);
			ULS.SendTraceTag(913322806u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ScheduledItem '{0}' approved immediately.", file.ServerRelativeUrl);
		}
		else
		{
			autoApproved = false;
			file.ScheduleStart(startDate, setModerationStatus, approvalComment);
			ULS.SendTraceTag(913322807u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ScheduledItem '{0}' scheduled for future start date: {1} (UTC)", file.ServerRelativeUrl, startDate.ToShortDateString() + " " + startDate.ToShortTimeString());
		}
		HandleScheduling();
	}

	private void ApproveAndScheduleUnpublish(bool allowApprove, string approvalComment)
	{
		CmsSecurityUtilities.EnsureEvaluationNotExpired();
		SPFile file = ListItem.File;
		if (EndDate.CompareTo(DateTime.UtcNow) > 0)
		{
			ScheduleUnpublish();
			if (allowApprove)
			{
				file.Approve(approvalComment);
				ULS.SendTraceTag(913322809u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Scheduled approval completed for file: {0}", file.ServerRelativeUrl);
			}
		}
		else
		{
			ULSEvent.eventCmsSchedulingApprovalSkippedHistoricalEndDate_s.Send(file.ServerRelativeUrl);
			ULS.SendTraceTag(926443108u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Scheduled approval skipped for file: '{0}' because the end date is in the past.", file.ServerRelativeUrl);
		}
	}

	private static void ApproveAllScheduledItems(SPList list)
	{
		CmsSecurityUtilities.EnsureEvaluationNotExpired();
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(list, delegate(SPListItem item)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			if ((int)item.ModerationInformation.Status == 4)
			{
				item.File.Approve(string.Empty);
			}
		}, (SPListItem item, Exception e) => true);
	}

	private DateTime SetUtcDate(SPListItem listItem, DateTime date)
	{
		return ConvertDateToLocalTime(date, listItem.Web, isUtcListItem);
	}

	internal static DateTime ConvertDateToLocalTime(DateTime date, SPWeb contextWeb, bool isUtcListItem)
	{
		if (date.Kind != DateTimeKind.Local && date.Kind == DateTimeKind.Utc && !isUtcListItem)
		{
			date = CommonUtilities.GetContextRegionalSettings(contextWeb).TimeZone.UTCToLocalTime(date);
			date = DateTime.SpecifyKind(date, DateTimeKind.Local);
		}
		return date;
	}

	private DateTime GetUtcDate(SPListItem listItem, Guid fieldId)
	{
		DateTime date = (DateTime)listItem[fieldId];
		return ConvertDateToUtc(date, listItem.Web, isUtcListItem);
	}

	internal static DateTime ConvertDateToUtc(DateTime date, SPWeb contextWeb, bool isUtcListItem)
	{
		if (date.Kind != DateTimeKind.Utc && (date.Kind == DateTimeKind.Local || !isUtcListItem))
		{
			date = CommonUtilities.GetContextRegionalSettings(contextWeb).TimeZone.LocalTimeToUTC(date);
			date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
		}
		return date;
	}

	private static void RemoveAllEndDateTimerJobs(SPList list)
	{
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(list, delegate(SPListItem item)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Invalid comparison between Unknown and I4
			DateTime date = NeverEndDate;
			SPWeb val = null;
			if ((int)item.Level == 1)
			{
				ScheduledItem scheduledItem = GetScheduledItem(item);
				date = scheduledItem.EndDate;
			}
			else
			{
				val = item.Web;
				ScheduledItemVersion latestMajorVersionScheduledItem = CommonUtilities.GetLatestMajorVersionScheduledItem(GetScheduledItem(item), val);
				if (latestMajorVersionScheduledItem != null)
				{
					date = latestMajorVersionScheduledItem.EndDate;
				}
			}
			if (!IsNeverEndDate(date))
			{
				item.File.ScheduleEnd(DateTime.MaxValue);
			}
		}, (SPListItem item, Exception e) => true);
	}

	private void ScheduleUnpublish()
	{
		SPFile file = ListItem.File;
		DateTime endDate = EndDate;
		if (IsNeverEndDate(endDate))
		{
			file.ScheduleEnd(DateTime.MaxValue);
			return;
		}
		file.ScheduleEnd(endDate);
		ULS.SendTraceTag(913322808u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ScheduledItem '{0}' scheduled for future end date: {1} (UTC)", file.ServerRelativeUrl, endDate.ToShortDateString() + " " + endDate.ToShortTimeString());
	}

	private static bool GetSchedulingEventReceiversOnList(SPList list, out SPEventReceiverDefinition itemUpdateEventReceiver, out SPEventReceiverDefinition itemAddedEventReceiver)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		Type typeFromHandle = typeof(ScheduledItemEventReceiver);
		string[] array = typeFromHandle.Assembly.FullName.Split(',');
		string fullName = typeFromHandle.FullName;
		SPEventReceiverType val = (SPEventReceiverType)2;
		SPEventReceiverType val2 = (SPEventReceiverType)10001;
		SPEventReceiverDefinitionCollection eventReceivers = list.EventReceivers;
		bool flag = false;
		bool flag2 = false;
		itemUpdateEventReceiver = null;
		itemAddedEventReceiver = null;
		foreach (SPEventReceiverDefinition item in (SPBaseCollection)eventReceivers)
		{
			SPEventReceiverDefinition val3 = item;
			if ((array.Length != 4 || (val3.Assembly.StartsWith(array[0] + ",", StringComparison.Ordinal) && val3.Assembly.EndsWith("," + array[3], StringComparison.Ordinal))) && string.Compare(val3.Class, fullName, StringComparison.Ordinal) == 0)
			{
				if (val3.Type == val)
				{
					itemUpdateEventReceiver = val3;
					flag = true;
				}
				else if (val3.Type == val2)
				{
					itemAddedEventReceiver = val3;
					flag2 = true;
				}
				if (flag && flag2)
				{
					break;
				}
			}
		}
		if (flag)
		{
			return flag2;
		}
		return false;
	}

	private static void UnregisterSchedulingEventOnList(SPList list)
	{
		string title = list.Title;
		string serverRelativeUrl = list.ParentWeb.ServerRelativeUrl;
		UpdateHiddenStateOfDateFields(list, hiddenValue: true);
		SPEventReceiverDefinition itemUpdateEventReceiver = null;
		SPEventReceiverDefinition itemAddedEventReceiver = null;
		if (GetSchedulingEventReceiversOnList(list, out itemUpdateEventReceiver, out itemAddedEventReceiver))
		{
			if (itemUpdateEventReceiver != null)
			{
				itemUpdateEventReceiver.Delete();
				ULS.SendTraceTag(930046328u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Removed ItemUpdating event handler for scheduling on list '{0}' in web '{1}'", title, serverRelativeUrl);
			}
			if (itemAddedEventReceiver != null)
			{
				itemAddedEventReceiver.Delete();
				ULS.SendTraceTag(930046329u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Removed ItemAdded event handler for scheduling on list '{0}' in web '{1}'", title, serverRelativeUrl);
			}
		}
	}

	internal static void UpdateHiddenStateOfDateFields(SPList list, bool hiddenValue)
	{
		SPView defaultView = list.DefaultView;
		SPViewFieldCollection viewFields = defaultView.ViewFields;
		bool flag = false;
		flag |= UpdateHiddenStateOfField(list, hiddenValue, FieldId.StartDate, viewFields);
		if (flag | UpdateHiddenStateOfField(list, hiddenValue, FieldId.ExpiryDate, viewFields))
		{
			defaultView.Update();
		}
		ULS.SendTraceTag(930046330u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Updated start and end date SPField.Hidden values to '{0}' on list '{1}'.", hiddenValue.ToString(), list.Title);
	}

	private static bool UpdateHiddenStateOfField(SPList list, bool hiddenValue, Guid fieldId, SPViewFieldCollection defaultViewFields)
	{
		bool result = false;
		try
		{
			SPField val = list.Fields[fieldId];
			if (val.Hidden != hiddenValue)
			{
				val.Hidden = hiddenValue;
				val.Update();
			}
			bool flag = defaultViewFields.Exists(val.InternalName);
			if (hiddenValue && flag)
			{
				defaultViewFields.Delete(val);
				result = true;
			}
			else if (!hiddenValue && !flag)
			{
				defaultViewFields.Add(val);
				result = true;
			}
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(930046512u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Unable to find field with ID '{0}' on list '{1}' for Hidden value update .", fieldId.ToString(), list.Title);
		}
		return result;
	}
}
