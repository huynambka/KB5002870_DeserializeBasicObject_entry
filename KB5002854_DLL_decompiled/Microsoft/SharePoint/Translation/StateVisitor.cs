using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Translation;

internal class StateVisitor : RecordVisitor
{
	internal class StateItemData
	{
		internal SPListItem ListItem { get; set; }

		internal SPListItem ExportItem { get; set; }

		internal SPListItem ImportItem { get; set; }

		internal bool ImportShouldUpdateExportItem { get; set; }

		internal Guid BatchId { get; set; }

		internal string ListName { get; set; }

		internal string WebName { get; set; }

		internal string TranslatableListPath { get; set; }

		internal List<string> ProcessedItems { get; set; }

		internal List<string> ProcessedTerms { get; set; }

		internal int NumberOfItems { get; set; }

		internal SPList StateList { get; set; }

		internal StringBuilder ProcessedErrors { get; set; }

		internal int NumberOfSuccesses { get; set; }

		private StateItemData()
		{
			ImportShouldUpdateExportItem = false;
		}

		internal static StateItemData GetStateDataFromListItem(BatchRecord record, SPListItem exportItem, SPListItem importItem)
		{
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Expected O, but got Unknown
			CommonUtilities.ConfirmNotNull((object)record, "record");
			CommonUtilities.ConfirmNotNull((object)exportItem, "exportItem");
			CommonUtilities.ConfirmNotNull((object)importItem, "importItem");
			StateItemData stateItemData = new StateItemData();
			RecordOperation operation = record.Operation;
			stateItemData.BatchId = record.BatchId;
			stateItemData.ExportItem = exportItem;
			stateItemData.ImportItem = importItem;
			if (operation == RecordOperation.Import && importItem.Url != exportItem.Url)
			{
				stateItemData.CopyExportItemData();
			}
			bool flag = true;
			switch (operation)
			{
			case RecordOperation.Import:
			{
				stateItemData.ListItem = stateItemData.ImportItem;
				string text = stateItemData.ListItem[TranslationStateFieldIds.Status] as string;
				uint language = stateItemData.ListItem.ParentList.ParentWeb.Language;
				if (text == SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatestatus_choice_withvendor;", (string)null, language) || text == SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatestatus_choice_inprogress;", (string)null, language))
				{
					flag = false;
				}
				break;
			}
			case RecordOperation.Export:
				stateItemData.ListItem = stateItemData.ExportItem;
				break;
			default:
				throw new ArgumentException("record.Operation");
			}
			stateItemData.ProcessedItems = new List<string>();
			if (flag)
			{
				string text2 = stateItemData.ListItem[TranslationStateFieldIds.ItemInformation] as string;
				if (!string.IsNullOrWhiteSpace(text2))
				{
					string[] array = text2.Split('\n');
					string[] array2 = array;
					foreach (string text3 in array2)
					{
						if (!string.IsNullOrWhiteSpace(text3))
						{
							stateItemData.ProcessedItems.Add(text3);
						}
					}
				}
			}
			stateItemData.ProcessedTerms = new List<string>();
			if (flag)
			{
				string text4 = stateItemData.ListItem[TranslationStateFieldIds.TermInformation] as string;
				if (!string.IsNullOrWhiteSpace(text4))
				{
					string[] array3 = text4.Split('\n');
					string[] array4 = array3;
					foreach (string text5 in array4)
					{
						if (!string.IsNullOrWhiteSpace(text5))
						{
							stateItemData.ProcessedTerms.Add(text5);
						}
					}
				}
			}
			stateItemData.ProcessedErrors = new StringBuilder();
			string value = stateItemData.ListItem[TranslationStateFieldIds.Errors] as string;
			if (!string.IsNullOrWhiteSpace(value))
			{
				stateItemData.ProcessedErrors.Append(value);
			}
			if (flag)
			{
				stateItemData.NumberOfItems = CommonUtilities.GetIntFieldValue(stateItemData.ListItem, TranslationStateFieldIds.NumberOfItems, 0);
			}
			string text6 = stateItemData.ListItem[TranslationStateFieldIds.TranslatedListUrl] as string;
			if (!string.IsNullOrWhiteSpace(text6))
			{
				SPFieldUrlValue val = new SPFieldUrlValue(text6);
				stateItemData.TranslatableListPath = val.Description;
			}
			stateItemData.ListName = stateItemData.ListItem[TranslationStateFieldIds.ListName] as string;
			stateItemData.WebName = stateItemData.ListItem[TranslationStateFieldIds.WebName] as string;
			if (record.Operation == RecordOperation.Export)
			{
				stateItemData.NumberOfSuccesses = checked(stateItemData.ProcessedItems.Count + stateItemData.ProcessedTerms.Count);
			}
			return stateItemData;
		}

		internal string GetFileNamesAsString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string processedItem in ProcessedItems)
			{
				stringBuilder.AppendLine(processedItem);
			}
			return stringBuilder.ToString();
		}

		internal string GetTermsAsString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (ProcessedTerms != null)
			{
				foreach (string processedTerm in ProcessedTerms)
				{
					stringBuilder.AppendLine(processedTerm);
				}
			}
			return stringBuilder.ToString();
		}

		private void CopyExportItemData()
		{
			CommonUtilities.ConfirmNotNull((object)ExportItem, "this.ExportItem");
			CommonUtilities.ConfirmNotNull((object)ImportItem, "this.ImportItem");
			ImportItem[TranslationStateFieldIds.TranslatedListUrl] = ExportItem[TranslationStateFieldIds.TranslatedListUrl];
			ImportItem[TranslationStateFieldIds.ListName] = ExportItem[TranslationStateFieldIds.ListName];
			ImportItem[TranslationStateFieldIds.WebName] = ExportItem[TranslationStateFieldIds.WebName];
			ImportItem[TranslationStateFieldIds.ExportingUser] = ExportItem[TranslationStateFieldIds.ExportingUser];
			ImportItem[TranslationStateFieldIds.StartTime] = ExportItem[TranslationStateFieldIds.StartTime];
			ImportItem[TranslationStateFieldIds.ExportTime] = ExportItem[TranslationStateFieldIds.ExportTime];
			ImportItem[TranslationStateFieldIds.ExportJobSize] = ExportItem[TranslationStateFieldIds.ExportJobSize];
			ImportShouldUpdateExportItem = true;
		}
	}

	private const int stateListIndexingThreshold = 20;

	private const string fieldsAreIndexedPropertyKey = "fieldsAreIndexed";

	private static readonly List<Guid> fieldsToIndex = new List<Guid>
	{
		TranslationStateFieldIds.TranslatorName,
		TranslationStateFieldIds.TranslationType,
		TranslationStateFieldIds.ExportingUser,
		TranslationStateFieldIds.ListName,
		TranslationStateFieldIds.WebName,
		TranslationStateFieldIds.Status
	};

	private HashSet<string> SkippedItems { get; set; }

	private CultureInfo RootWebCulture { get; set; }

	private bool OpenBatch { get; set; }

	private SPList StateList { get; set; }

	private SPUser JobUser { get; set; }

	private SPWeb TranslatableWeb { get; set; }

	private DateTime JobStartTime { get; set; }

	private Dictionary<Guid, StateItemData> BatchData { get; set; }

	private StateItemData CurrentBatchData { get; set; }

	internal StateVisitor(SPList stateList, SPWeb translatableWeb, SPUser jobUser, DateTime jobStartTime)
	{
		CommonUtilities.ConfirmNotNull((object)stateList, "stateList");
		CommonUtilities.ConfirmNotNull((object)translatableWeb, "translatableWeb");
		CommonUtilities.ConfirmNotNull((object)jobUser, "jobUser");
		JobStartTime = jobStartTime;
		StateList = stateList;
		TranslatableWeb = translatableWeb;
		JobUser = jobUser;
		OpenBatch = false;
		BatchData = new Dictionary<Guid, StateItemData>();
		RootWebCulture = stateList.ParentWeb.Locale;
		SkippedItems = new HashSet<string>();
	}

	internal StateVisitor(SPWorkItem workItem, SPList stateList, SPWeb translatableWeb, SPUser jobUser)
	{
		CommonUtilities.ConfirmNotNull((object)workItem, "workItem");
		CommonUtilities.ConfirmNotNull((object)stateList, "stateList");
		CommonUtilities.ConfirmNotNull((object)translatableWeb, "translatableWeb");
		CommonUtilities.ConfirmNotNull((object)jobUser, "jobUser");
		EnsureFieldsAreIndexed(stateList);
		JobStartTime = workItem.Created;
		StateList = stateList;
		TranslatableWeb = translatableWeb;
		JobUser = jobUser;
		OpenBatch = false;
		BatchData = new Dictionary<Guid, StateItemData>();
		RootWebCulture = stateList.ParentWeb.Locale;
		SkippedItems = new HashSet<string>();
	}

	internal override void Visit(ListItemRecord record)
	{
		CommonUtilities.ConfirmNotNull((object)record, "record");
		if (record.Operation == RecordOperation.Instantiate)
		{
			return;
		}
		if (string.IsNullOrWhiteSpace(CurrentBatchData.ListName) || string.IsNullOrWhiteSpace(CurrentBatchData.WebName) || string.IsNullOrWhiteSpace(CurrentBatchData.TranslatableListPath))
		{
			SPListItem listItem = TranslatableWeb.GetListItem(record.ServerRelativeUrl);
			SPList parentList = listItem.ParentList;
			CurrentBatchData.ListName = parentList.Title;
			CurrentBatchData.WebName = TranslatableWeb.Name;
			CurrentBatchData.TranslatableListPath = parentList.RootFolder.ServerRelativeUrl;
		}
		if (record.ListItemResult == ListItemRecordResult.ItemAllContentUnchanged && !string.IsNullOrWhiteSpace(record.ServerRelativeUrl))
		{
			SkippedItems.Add(record.ServerRelativeUrl);
		}
		RecordResult recordResult = ListItemRecord.ConvertToRecordResult(record.ListItemResult);
		checked
		{
			if (recordResult == RecordResult.Success)
			{
				if (CurrentBatchData.TranslatableListPath != null)
				{
					int num = record.ServerRelativeUrl.LastIndexOf(CurrentBatchData.TranslatableListPath, StringComparison.Ordinal);
					string empty = string.Empty;
					empty = ((num == -1 || string.IsNullOrWhiteSpace(CurrentBatchData.TranslatableListPath)) ? record.ServerRelativeUrl : record.ServerRelativeUrl.Substring(num + CurrentBatchData.TranslatableListPath.Length));
					if (!CurrentBatchData.ProcessedItems.Contains(empty) && !SkippedItems.Contains(record.ServerRelativeUrl))
					{
						CurrentBatchData.NumberOfItems++;
						CurrentBatchData.ProcessedItems.Add(empty);
					}
				}
				if (!SkippedItems.Contains(record.ServerRelativeUrl))
				{
					CurrentBatchData.NumberOfSuccesses++;
				}
			}
			else
			{
				CurrentBatchData.ProcessedErrors.AppendLine(RecordVisitor.ConvertToLogString(record, RootWebCulture));
			}
		}
	}

	internal override void Visit(WorkItemRecord record)
	{
		CommonUtilities.ConfirmNotNull((object)record, "record");
		if (OpenBatch)
		{
			AddDataToDictionary(CurrentBatchData.BatchId, CurrentBatchData);
		}
		switch (record.WorkItemResult)
		{
		case WorkItemRecordResult.WorkItemThrottled:
			HandleThrottledWorkItemRecord(record);
			break;
		case WorkItemRecordResult.WorkItemCompleted:
			HandleCompletedWorkItemRecord(record);
			break;
		case WorkItemRecordResult.WorkItemFailed:
			HandleErrorWorkItemRecord(record);
			break;
		}
	}

	internal override void Visit(TermSetItemRecord record)
	{
		CommonUtilities.ConfirmNotNull((object)record, "record");
		RecordResult recordResult = TermSetItemRecord.ConvertToRecordResult(record.TermSetItemResult);
		if (record.Operation == RecordOperation.Instantiate)
		{
			return;
		}
		checked
		{
			if (recordResult == RecordResult.Success)
			{
				string item = ((!record.IsTerm) ? TranslationResources.GetFormattedString("TranslationStateTermSetName", record.TermSetName) : TranslationResources.GetFormattedString("TranslationStateTermName", record.TermName));
				if (!CurrentBatchData.ProcessedTerms.Contains(item))
				{
					CurrentBatchData.ProcessedTerms.Add(item);
				}
				CurrentBatchData.NumberOfSuccesses++;
			}
			else
			{
				CurrentBatchData.ProcessedErrors.AppendLine(RecordVisitor.ConvertToLogString(record, RootWebCulture));
			}
		}
	}

	internal override void Visit(BatchRecord record)
	{
		if (record.BatchResult == BatchRecordResult.BatchBegin)
		{
			if (OpenBatch)
			{
				AddDataToDictionary(record.BatchId, CurrentBatchData);
			}
			CurrentBatchData = RetrieveDataFromDictionary(record);
			if (!string.IsNullOrWhiteSpace(record.ErrorMessage))
			{
				CurrentBatchData.ProcessedErrors.Append(record.ErrorMessage);
			}
			OpenBatch = true;
		}
		else if (record.BatchResult == BatchRecordResult.BatchEnd)
		{
			if (!OpenBatch)
			{
				CurrentBatchData = RetrieveDataFromDictionary(record);
			}
			if (!string.IsNullOrWhiteSpace(record.ErrorMessage))
			{
				CurrentBatchData.ProcessedErrors.Append(record.ErrorMessage);
			}
			AddDataToDictionary(record.BatchId, CurrentBatchData);
			OpenBatch = false;
		}
	}

	internal static SPListItem GetListItemForBatchId(SPList stateList, Guid batchId, SPUser user, bool createIfMissing = true, bool recursive = false, SPFolder userFolder = null)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)stateList, "stateList");
		CamlQueryHelper val = new CamlQueryHelper();
		val.AddWhereClause((OperationType)1, "TranslationStateJobId", (SPFieldType)14, batchId.ToString("B"));
		if (userFolder == null)
		{
			userFolder = RetrieveFolder(stateList, user);
		}
		SPQuery val2 = new SPQuery();
		val2.Query = val.QueryAsString;
		val2.RowLimit = 1u;
		if (recursive)
		{
			val2.ViewAttributes = "Scope=\"Recursive\"";
		}
		else
		{
			val2.Folder = userFolder;
		}
		SPListItemCollection items = stateList.GetItems(val2);
		SPListItem val3 = null;
		if (((SPBaseCollection)items).Count > 0)
		{
			{
				IEnumerator enumerator = ((SPBaseCollection)items).GetEnumerator();
				try
				{
					if (enumerator.MoveNext())
					{
						SPListItem val4 = (SPListItem)enumerator.Current;
						val3 = val4;
					}
				}
				finally
				{
					IDisposable disposable = enumerator as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
			}
		}
		else if (createIfMissing)
		{
			val3 = stateList.AddItem(userFolder.ServerRelativeUrl, (SPFileSystemObjectType)0);
			val3[TranslationStateFieldIds.JobId] = batchId.ToString("B");
		}
		return val3;
	}

	internal static SPFolder RetrieveFolder(SPList list, SPUser user)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		SPFolder val = null;
		SPFolderCollection subFolders = list.RootFolder.SubFolders;
		string folderNameForUser = CommonUtilities.GetFolderNameForUser(user);
		try
		{
			val = subFolders[folderNameForUser];
		}
		catch (ArgumentException)
		{
		}
		SPListItem val2;
		if (val == null)
		{
			val2 = list.AddItem(list.RootFolder.ServerRelativeUrl, (SPFileSystemObjectType)1, folderNameForUser);
			val2[SPBuiltInFieldId.Title] = folderNameForUser;
			SPContentType contentType = CommonUtilities.GetContentType(list.ParentWeb, TranslationContentTypeIds.TranslationState);
			contentType = list.ContentTypes[contentType.Name];
			val2[SPBuiltInFieldId.ContentTypeId] = contentType.Id;
			((SPItem)val2).Update();
			val = val2.Folder;
			IList<SPContentType> contentTypeOrder = val.ContentTypeOrder;
			for (int i = 0; i < contentTypeOrder.Count; i = checked(i + 1))
			{
				contentTypeOrder.RemoveAt(i);
			}
			contentTypeOrder.Add(contentType);
			val.UniqueContentTypeOrder = contentTypeOrder;
			val.Update();
		}
		else
		{
			val2 = val.Item;
		}
		EnsureFolderItemPermissions(val2, user);
		return val;
	}

	internal static bool ShouldEnableIndexingOnStateList(SPList stateList)
	{
		CommonUtilities.ConfirmNotNull((object)stateList, "stateList");
		CommonUtilities.ConfirmNotNull((object)stateList.RootFolder, "stateList.RootFolder");
		if (stateList.ItemCount >= 20)
		{
			return !stateList.RootFolder.Properties.ContainsKey("fieldsAreIndexed");
		}
		return false;
	}

	private StateItemData RetrieveDataFromDictionary(BatchRecord record)
	{
		StateItemData stateItemData = null;
		Guid batchId = record.BatchId;
		if (BatchData.ContainsKey(batchId))
		{
			return BatchData[batchId];
		}
		bool flag = record.Operation == RecordOperation.Import;
		SPFolder val = RetrieveFolder(StateList, JobUser);
		SPListItem listItemForBatchId = GetListItemForBatchId(StateList, batchId, JobUser, createIfMissing: true, flag, val);
		SPListItem val2 = null;
		val2 = ((!flag || listItemForBatchId.Url.StartsWith(val.Url, StringComparison.Ordinal)) ? listItemForBatchId : GetListItemForBatchId(StateList, batchId, JobUser, createIfMissing: true, recursive: false, val));
		return StateItemData.GetStateDataFromListItem(record, listItemForBatchId, val2);
	}

	private void AddDataToDictionary(Guid batchId, StateItemData data)
	{
		CommonUtilities.ConfirmNotNull((object)data, "data");
		if (BatchData.ContainsKey(batchId))
		{
			BatchData[batchId] = data;
		}
		else
		{
			BatchData.Add(batchId, data);
		}
	}

	private static void EnsureFieldsAreIndexed(SPList stateList)
	{
		CommonUtilities.ConfirmNotNull((object)stateList, "stateList");
		if (!ShouldEnableIndexingOnStateList(stateList))
		{
			return;
		}
		SPFieldCollection fields = stateList.Fields;
		foreach (Guid item in fieldsToIndex)
		{
			if (fields.Contains(item))
			{
				SPField val = fields[item];
				val.Indexed = true;
				val.Update();
				ULS.SendTraceTag(2099073u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Monitorable, "StateVisitor.EnsureFieldsAreIndexed: Successfully indexed state field. (Site: {0}, Field: {1}).", stateList.ParentWeb.Site, val.Title);
				continue;
			}
			ULS.SendTraceTag(2099074u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "StateVisitor.EnsureFieldsAreIndexed: Translation State List missing required field. Aborting state update. (Site: {0}, Missing Field Id: {1}).", stateList.ParentWeb.Site, item);
			throw new InvalidOperationException();
		}
		SPFolder rootFolder = stateList.RootFolder;
		rootFolder.Properties.Add("fieldsAreIndexed", true);
		rootFolder.Update();
		ULS.SendTraceTag(2099075u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Monitorable, "StateVisitor.EnsureFieldsAreIndexed: Successfully indexed Translation State fields. (Site: {0}).", stateList.ParentWeb.Site);
	}

	private static void EnsureFolderItemPermissions(SPListItem item, SPUser user)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		SPRoleDefinition val = null;
		try
		{
			val = item.ParentList.ParentWeb.RoleDefinitions.GetByType((SPRoleType)2);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(2228707u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "StateVisitor.EnsureFolderItemPermissions: Could not find Reader role definition, skipping. (Web: {0})", item.ParentList.ParentWeb.ServerRelativeUrl);
		}
		if (!item.ParentList.DoesUserHavePermissions(user, val.BasePermissions))
		{
			if (((SPSecurableObject)item.ParentList).HasUniqueRoleAssignments)
			{
				ProvisioningHelper.AddRoleAssignment(((SPSecurableObject)item.ParentList).RoleAssignments, (SPPrincipal)(object)user, val, true);
			}
			else
			{
				ULS.SendTraceTag(2228736u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "StateVisitor.EnsureFolderItemPermissions: Unable to grant user permissions due to list's inherited permissions. (List: {0}, User: {1})", item.ParentList.DefaultViewUrl, ((SPMember)user).ID);
			}
		}
		if (!((SPSecurableObject)item).HasUniqueRoleAssignments)
		{
			((SPSecurableObject)item).BreakRoleInheritance(false);
			if (user != null && val != null)
			{
				ProvisioningHelper.AddRoleAssignment(((SPSecurableObject)item).RoleAssignments, (SPPrincipal)(object)user, val, true);
			}
		}
	}

	private void HandleThrottledWorkItemRecord(WorkItemRecord record)
	{
		string localizedString = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatestatus_choice_throttled;", (string)null, StateList.ParentWeb.Language);
		SPTimeZone timeZone = StateList.ParentWeb.RegionalSettings.TimeZone;
		foreach (StateItemData value in BatchData.Values)
		{
			SPListItem listItem = value.ListItem;
			HandleThrottledWorkItemRecordCore(record, listItem, value, timeZone, localizedString);
			if (value.ImportShouldUpdateExportItem)
			{
				HandleThrottledWorkItemRecordCore(record, value.ExportItem, value, timeZone, localizedString);
			}
		}
	}

	private void HandleThrottledWorkItemRecordCore(WorkItemRecord record, SPListItem item, StateItemData data, SPTimeZone timeZone, string statusThrottled)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		CommonUtilities.ConfirmNotNull((object)data, "data");
		CommonUtilities.ConfirmNotNull((object)timeZone, "timeZone");
		CommonUtilities.ConfirmNotNullOrEmptyString(statusThrottled, "statusThrottled");
		IncrementWorkItemSize(item, record);
		UpdateSharedInformation(record, item, data, timeZone);
		item[TranslationStateFieldIds.Status] = statusThrottled;
		item[TranslationStateFieldIds.ItemInformation] = data.GetFileNamesAsString();
		item[TranslationStateFieldIds.NumberOfItems] = data.NumberOfItems;
		item[TranslationStateFieldIds.TranslatorName] = record.TranslatorName;
		item[TranslationStateFieldIds.TermInformation] = data.GetTermsAsString();
		item[TranslationStateFieldIds.Errors] = data.ProcessedErrors.ToString();
		((SPItem)item).Update();
	}

	private void HandleCompletedWorkItemRecord(WorkItemRecord record)
	{
		string stateChoice = string.Empty;
		if (record.Operation == RecordOperation.Export)
		{
			if (record.TranslationType == TranslationType.Machine)
			{
				stateChoice = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatestatus_choice_inprogress;", (string)null, StateList.ParentWeb.Language);
			}
			else if (record.TranslationType == TranslationType.Vendor)
			{
				stateChoice = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatestatus_choice_withvendor;", (string)null, StateList.ParentWeb.Language);
			}
		}
		else if (record.Operation == RecordOperation.Import)
		{
			stateChoice = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatestatus_choice_completed;", (string)null, StateList.ParentWeb.Language);
		}
		SPRegionalSettings regionalSettings = StateList.ParentWeb.RegionalSettings;
		SPTimeZone timeZone = regionalSettings.TimeZone;
		foreach (StateItemData value in BatchData.Values)
		{
			SPListItem listItem = value.ListItem;
			HandleCompletedWorkItemRecordCore(record, listItem, value, timeZone, stateChoice);
			if (value.ImportShouldUpdateExportItem)
			{
				HandleCompletedWorkItemRecordCore(record, value.ExportItem, value, timeZone, stateChoice);
			}
		}
	}

	private void HandleCompletedWorkItemRecordCore(WorkItemRecord record, SPListItem item, StateItemData data, SPTimeZone timeZone, string stateChoice)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		CommonUtilities.ConfirmNotNull((object)data, "data");
		CommonUtilities.ConfirmNotNull((object)timeZone, "timeZone");
		CommonUtilities.ConfirmNotNullOrEmptyString(stateChoice, "stateChoice");
		IncrementWorkItemSize(item, record);
		UpdateSharedInformation(record, item, data, timeZone);
		string text = stateChoice;
		if (data.NumberOfSuccesses == 0)
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatestatus_choice_error;", (string)null, StateList.ParentWeb.Language);
			text = localizedString;
		}
		DateTime dateTime = timeZone.UTCToLocalTime(DateTime.UtcNow);
		if (record.Operation == RecordOperation.Export)
		{
			item[TranslationStateFieldIds.ExportTime] = dateTime;
			item[TranslationStateFieldIds.ExportingUser] = JobUser;
		}
		else if (record.Operation == RecordOperation.Import)
		{
			item[TranslationStateFieldIds.EndTime] = dateTime;
			item[TranslationStateFieldIds.ImportingUser] = JobUser;
			item[TranslationStateFieldIds.DownloadLink] = string.Empty;
		}
		item[TranslationStateFieldIds.Status] = text;
		item[TranslationStateFieldIds.ItemInformation] = data.GetFileNamesAsString();
		item[TranslationStateFieldIds.NumberOfItems] = data.NumberOfItems;
		item[TranslationStateFieldIds.TranslatorName] = record.TranslatorName;
		item[TranslationStateFieldIds.TermInformation] = data.GetTermsAsString();
		item[TranslationStateFieldIds.Errors] = data.ProcessedErrors.ToString();
		if (record.TranslationType == TranslationType.Vendor && record.Operation == RecordOperation.Export && data.NumberOfSuccesses > 0)
		{
			item[TranslationStateFieldIds.DownloadLink] = record.DownloadPackage;
		}
		((SPItem)item).Update();
	}

	private void HandleErrorWorkItemRecord(WorkItemRecord record)
	{
		string localizedString = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatestatus_choice_error;", (string)null, StateList.ParentWeb.Language);
		SPTimeZone timeZone = StateList.ParentWeb.RegionalSettings.TimeZone;
		foreach (StateItemData value in BatchData.Values)
		{
			SPListItem listItem = value.ListItem;
			HandleErrorWorkItemRecordCore(record, listItem, value, timeZone, localizedString);
			if (value.ImportShouldUpdateExportItem)
			{
				HandleErrorWorkItemRecordCore(record, value.ExportItem, value, timeZone, localizedString);
			}
		}
	}

	private void HandleErrorWorkItemRecordCore(WorkItemRecord record, SPListItem item, StateItemData data, SPTimeZone timeZone, string statusError)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		CommonUtilities.ConfirmNotNull((object)data, "data");
		CommonUtilities.ConfirmNotNull((object)timeZone, "timeZone");
		CommonUtilities.ConfirmNotNullOrEmptyString(statusError, "statusError");
		if (record.Exception != null)
		{
			data.ProcessedErrors.AppendLine(record.Exception.Message);
		}
		UpdateSharedInformation(record, item, data, timeZone);
		item[TranslationStateFieldIds.Status] = statusError;
		item[TranslationStateFieldIds.Errors] = data.ProcessedErrors.ToString();
		item[TranslationStateFieldIds.DownloadLink] = string.Empty;
		((SPItem)item).Update();
	}

	private static void IncrementWorkItemSize(SPListItem item, WorkItemRecord record)
	{
		checked
		{
			if (record.Operation == RecordOperation.Export)
			{
				long num = 0L;
				if (item[TranslationStateFieldIds.ExportJobSize] != null)
				{
					if (item[TranslationStateFieldIds.ExportJobSize] is double)
					{
						double num2 = (double)item[TranslationStateFieldIds.ExportJobSize];
						num = (long)num2;
					}
					else
					{
						num = (long)item[TranslationStateFieldIds.ExportJobSize];
					}
				}
				item[TranslationStateFieldIds.ExportJobSize] = num + record.WorkItemSize;
				return;
			}
			if (record.Operation == RecordOperation.Import)
			{
				long num3 = 0L;
				if (item[TranslationStateFieldIds.ImportJobSize] != null)
				{
					if (item[TranslationStateFieldIds.ImportJobSize] is double)
					{
						double num4 = (double)item[TranslationStateFieldIds.ImportJobSize];
						num3 = (long)num4;
					}
					else
					{
						num3 = (long)item[TranslationStateFieldIds.ImportJobSize];
					}
				}
				item[TranslationStateFieldIds.ImportJobSize] = num3 + record.WorkItemSize;
				return;
			}
			throw new ArgumentOutOfRangeException("record");
		}
	}

	private void UpdateSharedInformation(WorkItemRecord record, SPListItem item, StateItemData data, SPTimeZone timeZone)
	{
		if (record.Operation == RecordOperation.Export)
		{
			item[TranslationStateFieldIds.ExportingUser] = JobUser;
			item[TranslationStateFieldIds.StartTime] = timeZone.UTCToLocalTime(JobStartTime);
		}
		else
		{
			if (record.Operation != RecordOperation.Import)
			{
				throw new ArgumentOutOfRangeException("record");
			}
			item[TranslationStateFieldIds.ImportingUser] = JobUser;
			item[TranslationStateFieldIds.UploadTime] = timeZone.UTCToLocalTime(JobStartTime);
		}
		item[TranslationStateFieldIds.ListName] = data.ListName;
		item[TranslationStateFieldIds.WebName] = data.WebName;
		item[TranslationStateFieldIds.TranslatedListUrl] = data.TranslatableListPath;
		string empty = string.Empty;
		empty = ((record.TranslationType != TranslationType.Machine) ? SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatetranslationtype_choice_vendor;", (string)null, StateList.ParentWeb.Language) : SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatetranslationtype_choice_machine;", (string)null, StateList.ParentWeb.Language));
		item[TranslationStateFieldIds.TranslationType] = empty;
	}
}
