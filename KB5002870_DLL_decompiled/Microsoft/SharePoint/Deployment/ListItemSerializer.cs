using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Activities.Migration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Comments.Migration;
using Microsoft.SharePoint.Comments.Storage;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Deployment;

internal sealed class ListItemSerializer : DeploymentSerializationSurrogate
{
	private static Guid ListItemSourcePathKillSwtich = new Guid("3ca21a85-b593-42da-ae3b-767ac62e01a7");

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		ExportObject exportObject = obj as ExportObject;
		InitializeExport(info, context.Context as ExportStreamingContext);
		InitializeLoggerObject(SPDeploymentObjectType.ListItem, exportObject);
		SPWeb web = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
		DataRow dataRow = exportObject.DataSet.Tables[0].Rows[exportObject.DataSetRow];
		if (web == null || !SecurityCheck.OnListItemExport(base.ExportContext, dataRow.ItemArray[31]))
		{
			exportObject.IgnoreForExport = true;
			return;
		}
		if (!(dataRow.ItemArray[23] is DBNull))
		{
			SPContentTypeId sPContentTypeId = new SPContentTypeId(dataRow.ItemArray[23] as byte[]);
			if (sPContentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask) || sPContentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowHistory))
			{
				exportObject.IgnoreForExport = true;
				return;
			}
		}
		base.ExportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("ListItemImportExport", SPResource.GetString("Exporting"), (string)dataRow.ItemArray[4] + "?id=" + ((int)dataRow.ItemArray[6]).ToString(CultureInfo.InvariantCulture)));
		string url = exportObject.Url;
		string value = SPUtility.ConvertToServiceRelUrl(url, web.ServerRelativeUrl);
		info.AddValue("FileUrl", value);
		switch (int.Parse(dataRow.ItemArray[27].ToString(), CultureInfo.InvariantCulture))
		{
		case 0:
			info.AddValue("DocType", "File");
			break;
		case 1:
			info.AddValue("DocType", "Folder");
			break;
		default:
			info.AddValue("DocType", "Unknown");
			break;
		}
		info.AddValue("ParentFolderId", dataRow.ItemArray[28]);
		if (!(dataRow.ItemArray[17] is DBNull))
		{
			info.AddValue("Order", dataRow.ItemArray[17]);
		}
		if (!(dataRow.ItemArray[24] is DBNull))
		{
			info.AddValue("ThreadIndex", SPUtility.HexStringFromBytes(dataRow.ItemArray[24] as byte[]));
		}
		string empty = string.Empty;
		int num = 0;
		int num2 = 0;
		DateTime minValue = DateTime.MinValue;
		if (web.Site.ContentDatabase.SupportsFolderComplianceTag)
		{
			object obj2 = dataRow.ItemArray[34];
			object obj3 = dataRow.ItemArray[35];
			object obj4 = dataRow.ItemArray[36];
			object obj5 = dataRow.ItemArray[37];
			if (obj2 != null && obj2 != DBNull.Value)
			{
				empty = obj2.ToString();
				info.AddValue("ComplianceTag", empty);
			}
			if (obj3 != null && obj3 != DBNull.Value)
			{
				num = (int)obj3;
				info.AddValue("ComplianceFlags", num);
			}
			if (obj4 != null && obj4 != DBNull.Value)
			{
				num2 = (int)obj4;
				info.AddValue("ComplianceTagUserId", num2);
			}
			if (obj5 != null && obj5 != DBNull.Value)
			{
				minValue = (DateTime)obj5;
				info.AddValue("ComplianceTagWrittenTime", minValue);
			}
		}
		if (SupportsCommentsImportExport(web))
		{
			object obj6 = dataRow.ItemArray[39];
			if (obj6 != null && obj6 != DBNull.Value)
			{
				int value2 = (int)obj6;
				info.AddValue("CommentFlags", value2);
			}
		}
		ProcessUserSolutions(dataRow, info);
		SaveListItem(dataRow, "ListItemRelation", "ListItemMvlRelation", info, web, base.ExportObjectManager);
		Guid listId = (Guid)dataRow.ItemArray[3];
		if (base.ExportSettings.IncludeVersions > SPIncludeVersions.LastMajor || (base.ExportObjectManager.IsNonDocumentLibraryWithModeration(listId) && base.ExportObjectManager.GetEffectiveIncludeVersions(listId) > SPIncludeVersions.LastMajor))
		{
			GetListItemVersionsFromDataSet(exportObject, dataRow, info);
		}
		DataRow[] childRows = dataRow.GetChildRows("AttachmentsRelation");
		if (childRows.Length > 0)
		{
			info.AddValue("Attachments", childRows, typeof(SPAttachmentCollection));
		}
		if (base.ExportSettings.MigrationType != SPMigrationType.Copy)
		{
			GetLinksFromDataSet(dataRow, info);
			GetEventReceiversFromDataSet(dataRow, info);
		}
		if ((base.ExportSettings.MigrationType != SPMigrationType.Copy || base.ExportSettings.IsMove) && SupportsCommentsImportExport(web))
		{
			GetDocCommentsData(web, dataRow, info);
		}
		if ((base.ExportSettings.MigrationType != SPMigrationType.Copy || base.ExportSettings.IsMove) && SupportsActivitiesImportExport(web))
		{
			GetDocActivitiesData(web, dataRow, info);
		}
	}

	private static bool IsAuthorInfo(string field)
	{
		if (!field.Equals("Modified_x0020_By") && !field.Equals("Last_x0020_Modified") && !field.Equals("Created_x0020_By"))
		{
			return field.Equals("Created_x0020_Date");
		}
		return true;
	}

	private static void SaveLookupMapInfo(ExportObjectManager objectManager, Guid lookupListId, int lookupItemId)
	{
		DeploymentLookupList deploymentLookupList;
		if (!objectManager.LookupListMap.ContainsKey(lookupListId))
		{
			string text = null;
			if (objectManager.ListToRootFolderMap.ContainsKey(lookupListId))
			{
				text = objectManager.ListToRootFolderMap[lookupListId];
			}
			deploymentLookupList = new DeploymentLookupList(lookupListId, text, text != null);
			objectManager.LookupListMap.Add(lookupListId, deploymentLookupList);
		}
		else
		{
			deploymentLookupList = objectManager.LookupListMap[lookupListId];
		}
		if (!deploymentLookupList.Items.ContainsKey(lookupItemId))
		{
			deploymentLookupList.Items.Add(lookupItemId, new DeploymentLookupItem(lookupItemId));
		}
	}

	private static void ProcessUserSolutions(DataRow liData, SerializationInfo info)
	{
		DataRow[] childRows = liData.GetChildRows("UserSolutionRelation");
		if (childRows.Length > 0)
		{
			info.AddValue("UserSolutionActivated", childRows[0].ItemArray[1]);
		}
	}

	internal static void SaveListItem(DataRow liData, string relation, string mvlRelation, SerializationInfo info, SPWeb parentWeb, ExportObjectManager objectManager)
	{
		info.AddValue("Id", liData.ItemArray[0]);
		info.AddValue("ParentWebId", parentWeb.ID);
		Guid guid = (Guid)liData.ItemArray[3];
		info.AddValue("ParentListId", guid);
		string text = (string)liData.ItemArray[5];
		info.AddValue("Name", text);
		string text2 = (string)liData.ItemArray[4];
		info.AddValue("DirName", text2);
		int num = (int)liData.ItemArray[6];
		info.AddValue("IntId", num);
		DataRow[] childRows = liData.GetChildRows(relation);
		DataRow[] childRows2 = liData.GetChildRows(mvlRelation);
		if (!(liData.ItemArray[26] is DBNull))
		{
			Guid guid2 = (Guid)liData.ItemArray[26];
			info.AddValue("DocId", guid2);
			if (objectManager.LookupListMap.ContainsKey(guid) && objectManager.LookupListMap[guid].Items.ContainsKey(num))
			{
				DeploymentLookupItem deploymentLookupItem = objectManager.LookupListMap[guid].Items[num];
				deploymentLookupItem.Url = "/" + text2 + "/" + text;
				deploymentLookupItem.DocId = guid2;
				deploymentLookupItem.IncludedInPackage = true;
			}
			if (objectManager.Settings.IsMove && parentWeb.Site.ContentDatabase.SupportsExportListItemETagVersion && !(liData.ItemArray[38] is DBNull))
			{
				int docVersion = (int)liData.ItemArray[38];
				switch (int.Parse(liData.ItemArray[27].ToString(), CultureInfo.InvariantCulture))
				{
				case 0:
					info.AddValue("ETag", SPFile.BuildETag(guid2, docVersion, (ETagFlags)0));
					break;
				case 1:
					info.AddValue("ETag", SPFolder.BuildETag(guid2, docVersion));
					break;
				default:
					info.AddValue("ETag", "Unknown");
					break;
				}
			}
		}
		if (childRows.Length != 0)
		{
			string value = childRows[0].ItemArray[4].ToString();
			info.AddValue("Version", value);
		}
		info.AddValue("ContentTypeId", new SPContentTypeId(liData.ItemArray[23] as byte[]).ToString());
		ListItemFieldHelper listFieldHelper = objectManager.ListFieldHelper;
		ListItemFieldCollection listItemFieldCollection = new ListItemFieldCollection(listFieldHelper.ListId);
		foreach (ListItemField field in listFieldHelper.Fields)
		{
			ListItemLookupField listItemLookupField = field as ListItemLookupField;
			bool flag = listItemLookupField?.IsMultiValue ?? false;
			bool flag2 = listItemLookupField?.IsUserLookup ?? false;
			if (listItemLookupField != null && listItemLookupField.LookupListId == Guid.Empty)
			{
				listItemLookupField.LookupListId = guid;
			}
			object value2 = DBNull.Value;
			int num2 = -1;
			if (!flag && childRows.Length > field.Row && childRows[field.Row].Table.Columns[field.SqlAlias] != null)
			{
				num2 = childRows[field.Row].Table.Columns[field.SqlAlias].Ordinal;
			}
			if (flag)
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag3 = true;
				bool flag4 = false;
				for (int i = 0; i < childRows2.Length; i++)
				{
					if (!((Guid)childRows2[i].ItemArray[2] == listItemLookupField.Id))
					{
						continue;
					}
					object obj = childRows2[i].ItemArray[3];
					if (obj != null && !(obj is DBNull))
					{
						flag4 = true;
						if (!flag2)
						{
							SaveLookupMapInfo(objectManager, listItemLookupField.LookupListId, (int)obj);
						}
						if (flag3)
						{
							stringBuilder.AppendFormat("{0};# ", (int)obj);
							flag3 = false;
						}
						else
						{
							stringBuilder.AppendFormat(";#{0};# ", (int)obj);
						}
						if (flag2)
						{
							objectManager.AddUserGroupLookup((int)obj);
						}
					}
				}
				value2 = ((!flag4) ? ((IConvertible)DBNull.Value) : ((IConvertible)string.Format(CultureInfo.InvariantCulture, "{0};{1}", new object[2]
				{
					stringBuilder.ToString(),
					flag2 ? "UserInfo" : listItemLookupField.LookupListId.ToString()
				})));
			}
			else if (IsAuthorInfo(field.Name) || num2 == -1)
			{
				value2 = DBNull.Value;
			}
			else if (flag2)
			{
				object obj2 = childRows[field.Row].ItemArray[num2];
				if (obj2 == null || obj2 is DBNull)
				{
					value2 = DBNull.Value;
				}
				else
				{
					objectManager.AddUserGroupLookup((int)obj2);
					value2 = string.Format(CultureInfo.InvariantCulture, "{0};{1}", new object[2]
					{
						(int)obj2,
						"UserInfo"
					});
				}
			}
			else if (listItemLookupField != null && listItemLookupField.LookupListId != Guid.Empty)
			{
				if (!(childRows[field.Row].ItemArray[num2] is DBNull) && childRows[field.Row].ItemArray[num2] is int && (int)childRows[field.Row].ItemArray[num2] != 0)
				{
					int lookupItemId = (int)childRows[field.Row].ItemArray[num2];
					SaveLookupMapInfo(objectManager, listItemLookupField.LookupListId, lookupItemId);
					value2 = string.Format(CultureInfo.InvariantCulture, "{0};{1}", new object[2]
					{
						lookupItemId.ToString(CultureInfo.InvariantCulture),
						listItemLookupField.LookupListId.ToString()
					});
				}
				else
				{
					value2 = DBNull.Value;
				}
			}
			else
			{
				value2 = childRows[field.Row].ItemArray[num2];
				if (field.HasSqlColumnName2)
				{
					object obj3 = DBNull.Value;
					if (childRows.Length > field.Row2 && childRows[field.Row2].Table.Columns[field.SqlColumnName2] != null)
					{
						obj3 = childRows[field.Row2].ItemArray[childRows[field.Row2].Table.Columns[field.SqlColumnName2].Ordinal];
					}
					string value3 = null;
					string value4 = null;
					if (!(value2 is DBNull))
					{
						value3 = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { value2 });
					}
					if (!(obj3 is DBNull))
					{
						value4 = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { obj3 });
					}
					if (!string.IsNullOrEmpty(value3))
					{
						listItemFieldCollection.Add(new ListItemFieldValue(field, value3, value4));
					}
					else
					{
						listItemFieldCollection.Add(new ListItemFieldValue(field, null));
					}
					continue;
				}
			}
			if (value2 is DBNull)
			{
				listItemFieldCollection.Add(new ListItemFieldValue(field, null));
			}
			else if (field.SqlColumnName.StartsWith("geography", StringComparison.OrdinalIgnoreCase))
			{
				if (!SPFieldGeolocation.IsSqlClrTypesAssemblyInstalled())
				{
					throw new SPException(SPResource.GetString("SqlClrTypesAssemblyNotPresentPrime", text2));
				}
				string value5 = SPFieldGeolocation.ConvertHexToWellKnownText(SPUtility.HexStringFromBytes(value2 as byte[]));
				listItemFieldCollection.Add(new ListItemFieldValue(field, value5, null));
			}
			else
			{
				listItemFieldCollection.Add(new ListItemFieldValue(field, string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { value2 })));
			}
		}
		if (!(liData.ItemArray[18] is DBNull))
		{
			ListItemFieldValue listItemFieldValue = new ListItemFieldValue(new ListItemField("InstanceID", string.Empty), string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { liData.ItemArray[18] }));
			listItemFieldValue.Id = SPBuiltInFieldId.InstanceID;
			listItemFieldCollection.Add(listItemFieldValue);
		}
		if (!(liData.ItemArray[9] is DBNull))
		{
			info.AddValue("Author", liData.ItemArray[9]);
			objectManager.AddUserGroupLookup((int)liData.ItemArray[9], bIsGroup: false);
		}
		if (!(liData.ItemArray[10] is DBNull))
		{
			info.AddValue("ModifiedBy", liData.ItemArray[10]);
			objectManager.AddUserGroupLookup((int)liData.ItemArray[10], bIsGroup: false);
		}
		info.AddValue("TimeLastModified", liData.ItemArray[11]);
		info.AddValue("TimeCreated", liData.ItemArray[12]);
		if (!(liData.ItemArray[32] is DBNull))
		{
			info.AddValue("UserLoginName", liData.ItemArray[32]);
		}
		if (!(liData.ItemArray[33] is DBNull))
		{
			info.AddValue("GroupName", liData.ItemArray[33]);
		}
		int num3 = (int)liData.ItemArray[15];
		info.AddValue("ModerationStatus", Enum.Parse(typeof(SPModerationStatusType), num3.ToString(CultureInfo.InvariantCulture)));
		info.AddValue("Fields", listItemFieldCollection, typeof(ListItemFieldCollection));
	}

	private void GetListItemVersionsFromDataSet(ExportObject exportObject, DataRow listItemMetaData, SerializationInfo info)
	{
		DataRow[] childRows = listItemMetaData.GetChildRows("ListItemVersionRelation");
		Guid listId = (Guid)listItemMetaData.ItemArray[3];
		int num = (int)listItemMetaData.ItemArray[8];
		if (childRows.Length <= 1)
		{
			return;
		}
		ArrayList arrayList = new ArrayList();
		if (base.ExportObjectManager.IsNonDocumentLibraryWithModeration(listId) && base.ExportObjectManager.GetEffectiveIncludeVersions(listId) != base.ExportSettings.IncludeVersions)
		{
			ExportObject exportObject2 = null;
			for (int num2 = childRows.Length - 1; num2 >= 0; num2--)
			{
				DataRow dataRow = childRows[num2];
				ExportObject exportObject3 = new ExportObject();
				exportObject3.ParentWebId = exportObject.ParentWebId;
				exportObject3.SPObject = dataRow;
				byte b = (byte)dataRow.ItemArray[dataRow.ItemArray.Length - 1];
				if (exportObject2 == null && b == 2 && base.ExportSettings.IncludeVersions == SPIncludeVersions.LastMajorAndMinor)
				{
					exportObject2 = exportObject3;
				}
				else if (b == 1)
				{
					arrayList.Add(exportObject3);
					break;
				}
			}
			if (exportObject2 != null)
			{
				arrayList.Add(exportObject2);
			}
		}
		else
		{
			DataRow[] array = childRows;
			foreach (DataRow dataRow2 in array)
			{
				ExportObject exportObject4 = new ExportObject();
				exportObject4.ParentWebId = exportObject.ParentWebId;
				exportObject4.SPObject = dataRow2;
				if (base.ExportSettings.IncludeVersions == SPIncludeVersions.LastMajorAndMinor)
				{
					int num3 = (int)dataRow2.ItemArray[8];
					if (num >= num3)
					{
						arrayList.Add(exportObject4);
						break;
					}
				}
				else if (base.ExportSettings.IncludeVersions != SPIncludeVersions.CurrentVersion)
				{
					arrayList.Add(exportObject4);
				}
			}
			if (base.ExportSettings.IncludeVersions == SPIncludeVersions.LastMajorAndMinor || base.ExportSettings.IncludeVersions == SPIncludeVersions.CurrentVersion)
			{
				int num4 = (int)childRows[childRows.Length - 1].ItemArray[8];
				if (num4 > num)
				{
					ExportObject exportObject5 = new ExportObject();
					exportObject5.ParentWebId = exportObject.ParentWebId;
					exportObject5.SPObject = childRows[childRows.Length - 1];
					arrayList.Add(exportObject5);
				}
			}
		}
		if (arrayList.Count > 0)
		{
			info.AddValue("Versions", arrayList, typeof(SPListItemVersionCollection));
		}
	}

	private static void GetLinksFromDataSet(DataRow liData, SerializationInfo info)
	{
		DataRow[] childRows = liData.GetChildRows("LinksRelation");
		ArrayList arrayList = null;
		if (childRows.Length > 0)
		{
			arrayList = new ArrayList();
			DataRow[] array = childRows;
			foreach (DataRow value in array)
			{
				arrayList.Add(value);
			}
			if (arrayList.Count > 0)
			{
				info.AddValue("Links", arrayList, typeof(SPLinkCollection));
			}
		}
	}

	private static void GetEventReceiversFromDataSet(DataRow liData, SerializationInfo info)
	{
		DataRow[] childRows = liData.GetChildRows("EventReceiversRelation");
		if (childRows.Length > 0)
		{
			info.AddValue("EventReceivers", childRows, typeof(SPEventReceiverDefinitionCollection));
		}
	}

	private static void GetDocCommentsData(SPWeb web, DataRow liData, SerializationInfo info)
	{
		Guid guid = Guid.Empty;
		if (!(liData.ItemArray[26] is DBNull))
		{
			guid = (Guid)liData.ItemArray[26];
		}
		if (guid == Guid.Empty)
		{
			ULS.SendTraceTag(34669896u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Couldn't get the doc Id.");
			return;
		}
		int num = 0;
		if (!(liData.ItemArray[40] is DBNull))
		{
			num = (int)liData.ItemArray[40];
		}
		if (num <= 0)
		{
			ULS.SendTraceTag(34669897u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "No comments to export.");
			return;
		}
		ULS.SendTraceTag(34669898u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "GetDocComments: Exporting comments, total count = {0}.", num);
		List<CommentExportData> list = new List<CommentExportData>();
		CommentExportQuery commentExportQuery = new CommentExportQuery();
		commentExportQuery.DocId = guid;
		CommentExportQuery commentExportQuery2 = commentExportQuery;
		CommentExportQueryResult commentExportQueryResult = null;
		do
		{
			commentExportQueryResult = SPCommentStorage.ExportComments(web, commentExportQuery2);
			commentExportQuery2.SkipToken = commentExportQueryResult.SkipToken;
			list.AddRange(commentExportQueryResult.Comments);
		}
		while (!string.IsNullOrWhiteSpace(commentExportQuery2.SkipToken));
		if (list.Count > 0)
		{
			info.AddValue("Comments", list, typeof(SPCommentCollection));
		}
	}

	internal static void GetDocActivitiesData(SPWeb web, DataRow liData, SerializationInfo info)
	{
		Guid guid = Guid.Empty;
		if (!(liData.ItemArray[26] is DBNull))
		{
			guid = (Guid)liData.ItemArray[26];
		}
		if (guid == Guid.Empty)
		{
			ULS.SendTraceTag(34964258u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "GetDocActivitiesData: Couldn't get the doc Id.");
			return;
		}
		ULS.SendTraceTag(34964259u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "GetDocActivitiesData: Attempt Exporting Activities");
		List<ActivityExportImportData> list = new List<ActivityExportImportData>();
		ActivityExportQuery activityExportQuery = new ActivityExportQuery();
		activityExportQuery.DocId = guid;
		ActivityExportQuery activityExportQuery2 = activityExportQuery;
		ActivityExportQueryResult activityExportQueryResult = null;
		do
		{
			activityExportQueryResult = SPActivityAccessor.ExportActivities(web, activityExportQuery2);
			activityExportQuery2.SkipToken = activityExportQueryResult.SkipToken;
			list.AddRange(activityExportQueryResult.Activities);
		}
		while (!string.IsNullOrWhiteSpace(activityExportQuery2.SkipToken));
		if (list.Count > 0)
		{
			ULS.SendTraceTag(34964288u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "GetDocActivitiesData: Exporting activities, total count = {0}.", list.Count);
			info.AddValue("Activities", list, typeof(SPActivityCollection));
		}
	}

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		InitializeImport(info, context.Context as ImportStreamingContext);
		using SPReliabilityMonitor sPReliabilityMonitor = (base.ImportSettings.IsMigrationJob ? new SPReliabilityMonitor("ListItemSerializer_SetObjectData", TaggingUtilities.ReserveTag(9192291u), TaggingUtilities.ReserveTag(9192320u), TaggingUtilities.ReserveTag(9192321u), base.ImportSettings.JobId.ToString(), base.ImportSettings.SubscriptionId, null, null, SPLogType.Diagnostic) : null);
		bool flag = base.ImportSettings.MigrationType == SPMigrationType.Copy;
		if (flag && !SPKillSwitch.IsActivated(new Guid("7ad461c8-33dd-49ed-9bdb-190b2329681a"), "01/23/2018", "DisableIsCopyFlag"))
		{
			flag = !base.ImportSettings.IsMove && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct);
		}
		if (HandleDelete(obj as DeploymentObject))
		{
			sPReliabilityMonitor?.Success();
			return null;
		}
		Guid guid = new Guid(base.InfoHelper.Info.GetString("DocId"));
		if (base.ImportObjectManager.FileInfoCache.ContainsKey(guid))
		{
			SerializationInfoHelper serializationInfoHelper = base.ImportObjectManager.FileInfoCache[guid];
			InitializeLoggerObject(SPDeploymentObjectType.ListItem, guid, serializationInfoHelper.Info.GetString("Url"));
			if (serializationInfoHelper.Contains("FailureMessage"))
			{
				string message = SPResource.GetString("ImportedItemFailedOnExport", serializationInfoHelper.Info.GetString("FailureMessage"));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, message);
				sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(16868875u), message);
				return null;
			}
		}
		SPListItem sPListItem = null;
		try
		{
			if (base.LoggerObject == null)
			{
				InitializeLoggerObject(SPDeploymentObjectType.ListItem, guid, info.GetString("FileUrl"));
			}
			int key = int.Parse(info.GetString("IntId"), CultureInfo.InvariantCulture);
			SPImportObject deploymentObject = base.LoggerObject.DeploymentObject;
			if (deploymentObject != null)
			{
				deploymentObject.ListItemSourceIntId = key.ToString(CultureInfo.InvariantCulture);
			}
			bool flag2 = base.InfoHelper.Contains("EventReceivers");
			bool flag3 = base.InfoHelper.Contains("Attachments");
			bool flag4 = base.InfoHelper.Contains("Links");
			bool flag5 = base.InfoHelper.Contains("SharedWithEvents");
			if (base.ImportSettings.TotalJobRetryCount > 0 && (flag2 || flag3 || flag4 || flag5))
			{
				ULS.SendTraceTag(20807896u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Job retried but one of these flags may not have been handled if the crash point is right after this listitem got committed. hasEventReceivers: {0}; hasAttachments: {1}; hasLinks: {2}; hasSharedWithData: {3}", flag2, flag3, flag4, flag5);
			}
			if (base.ImportSettings.InRetryMode)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("IgnoringItem"));
				ULS.SendTraceTag(20063750u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Fast skip item as we're in resume mode.");
				sPReliabilityMonitor?.Success();
				return null;
			}
			Guid guidWeb = Guid.Empty;
			Guid guidList = Guid.Empty;
			SPWeb sPWeb = null;
			SPFileSystemObjectType fileSystemObjectType = GetFileSystemObjectType(base.InfoHelper);
			sPWeb = GetParentWeb(ref guidWeb, ref guidList);
			ULS.SendTraceTag(36795403u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "ListItemSerializer.SetObjectData: guidWeb: {0}, guidList: {1}", guidWeb, guidList);
			SPList list = GetList(sPWeb, guidList);
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, "List URL: " + list.RootFolderUrl);
			if (list.BaseType == SPBaseType.DocumentLibrary && fileSystemObjectType != SPFileSystemObjectType.Folder && !base.ImportObjectManager.FileInfoCache.ContainsKey(guid))
			{
				string message2 = string.Format(CultureInfo.InvariantCulture, "Missing file info for list item with id {0}", new object[1] { guid });
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, message2);
				sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(16868876u), message2);
				return null;
			}
			bool bUserInfoList = false;
			bool isDeleted = false;
			SPResourcePath listItemPath = null;
			sPListItem = GetListItem(base.InfoHelper, list, out var destDocId, out isDeleted, out var isIdTaken, out bUserInfoList, out listItemPath, out var listItemId);
			bool flag6 = sPListItem != null;
			if (!ShouldImportListItem(flag6, bUserInfoList, list, fileSystemObjectType, sPListItem))
			{
				sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(16868877u), "Should not import ListItem");
				return isDeleted ? sPListItem : null;
			}
			if (!SecurityCheck.OnListItemImport(base.ImportContext, list, sPListItem))
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("AccessDenied"));
				sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(16868878u), SPResource.GetString("AccessDenied"));
				return null;
			}
			if (sPListItem == null)
			{
				listItemPath = null;
				sPListItem = CreateListItem(base.InfoHelper, listItemId, sPWeb, list, isIdTaken, ref listItemPath);
				if (sPListItem == null)
				{
					SPException ex = new SPException(SPResource.GetString("ListItemNotFound"));
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
					if (base.ImportSettings.HaltOnNonfatalError)
					{
						throw ex;
					}
					return null;
				}
			}
			if (deploymentObject != null)
			{
				deploymentObject.ListItemTargetIntId = sPListItem.ID.ToString(CultureInfo.InvariantCulture);
			}
			bool flag7 = base.InfoHelper.Contains("Versions");
			bool bIsPublish = false;
			SPModerationStatusType sPModerationStatusType = SPModerationStatusType.Draft;
			string text = null;
			if (base.InfoHelper.Contains("ModerationStatus"))
			{
				text = info.GetString("ModerationStatus");
				sPModerationStatusType = (SPModerationStatusType)Enum.Parse(typeof(SPModerationStatusType), text);
				if (sPModerationStatusType == SPModerationStatusType.Approved)
				{
					bIsPublish = true;
				}
			}
			if (flag6 && fileSystemObjectType != SPFileSystemObjectType.Folder && list.BaseType == SPBaseType.DocumentLibrary && sPListItem.File != null)
			{
				if (!FileSerializer.CheckInFile(sPListItem.File, base.LoggerObject, 0, base.ImportSettings))
				{
					sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(16868879u), "Cannot Check out the File!");
					return null;
				}
				if (!flag7 && !UnPublishDocument(list, sPListItem))
				{
					sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(16868880u), "No Version Information!");
					return null;
				}
			}
			FixBrokenLookups(sPListItem, base.InfoHelper);
			if (!flag7)
			{
				SPContentTypeId sPContentTypeId = default(SPContentTypeId);
				if (base.InfoHelper.Contains("ContentTypeId"))
				{
					sPContentTypeId = new SPContentTypeId(info.GetString("ContentTypeId"));
					sPListItem["ContentTypeId"] = sPContentTypeId;
				}
				UpdateFieldData(sPListItem, base.LoggerObject, destDocId, out var bCreated, sPContentTypeId, base.ImportObjectManager, info.GetValue("Fields", typeof(string)));
				if (!flag6 && bCreated)
				{
					flag6 = true;
				}
				if (base.InfoHelper.Contains("ThreadIndex"))
				{
					sPListItem["ThreadIndex"] = info.GetString("ThreadIndex");
				}
				if (base.InfoHelper.Contains("Order"))
				{
					sPListItem["Order"] = info.GetString("Order");
				}
				SetAuthorEditorInfo(sPWeb, sPListItem);
				bool flag8 = false;
				sPListItem.UnrestrictedUpdate = base.ImportSettings.IsTrusted;
				if (list != null && list.EnableModeration && sPListItem.ModerationInformation != null)
				{
					SPModerationInformation moderationInformation = sPListItem.ModerationInformation;
					bool flag9 = list.BaseType == SPBaseType.DocumentLibrary;
					if (!flag9 && flag6 && list.EnableModeration)
					{
						flag8 = !string.IsNullOrEmpty(text);
					}
					else if (base.InfoHelper.Contains("ModerationStatus") && (base.ImportSettings.MigrationType == SPMigrationType.None || base.ImportSettings.IsMove || SPKillSwitch.IsActivated(new Guid("36700141-c681-4f51-9b9f-0c271a3353c7"), "01/19/2018", "SkipModerationForCopy")))
					{
						if (flag9 || moderationInformation.Status != sPModerationStatusType)
						{
							moderationInformation.Status = sPModerationStatusType;
						}
					}
					else if (flag6 && flag9)
					{
						moderationInformation.Status = moderationInformation.Status;
					}
					else if (list.EnableVersioning && list.EnableMinorVersions)
					{
						moderationInformation.Status = SPModerationStatusType.Draft;
					}
					else
					{
						moderationInformation.Status = SPModerationStatusType.Pending;
					}
				}
				if (list.BaseType == SPBaseType.DocumentLibrary && fileSystemObjectType != SPFileSystemObjectType.Folder)
				{
					bool flag10 = list.BaseTemplate == SPListTemplateType.SolutionCatalog && (list.Flags & 0x10) != 0;
					if (flag10 && DoesActiveSolutionExist(base.InfoHelper, context, sPWeb.Site, SPResourcePath.GetDecodedUrlOrDefault(listItemPath)))
					{
						return null;
					}
					try
					{
						AddOrUpdateDoclibItem(base.InfoHelper, ref sPListItem, base.LoggerObject, sPWeb, destDocId, ref listItemPath, bIsPublish, flag6, context, selector, base.ImportSettings.Logger.Statistics);
					}
					catch (Exception ex2)
					{
						if (sPReliabilityMonitor != null)
						{
							if (DeploymentLogger.IsExpectedFailure(ex2))
							{
								sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9192322u), ex2);
							}
							else
							{
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9192323u), ex2);
							}
						}
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex2, throwNewException: false);
						if (base.ImportSettings.HaltOnNonfatalError || DeploymentLogger.IsCatastrophicSystemError(ex2))
						{
							throw;
						}
					}
					if (base.ImportSettings.ActivateSolutions && base.InfoHelper.Contains("UserSolutionActivated") && flag10)
					{
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ActivatingUserSolution", sPListItem.ID));
						try
						{
							sPWeb.Site.Solutions.Add(sPListItem.ID);
						}
						catch (Exception exception)
						{
							base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception, throwNewException: true);
						}
					}
				}
				else if (!flag6)
				{
					bool flag11 = SetSurveyMultipleResponses(list, enable: true);
					sPListItem.MigrationAddOrUpdate(bAddNew: true, bIsPublish, destDocId, bNoVersion: false, base.ImportSettings.SuppressAfterEvents, flag);
					if (flag11)
					{
						SetSurveyMultipleResponses(list, enable: false);
					}
				}
				else
				{
					sPListItem.MigrationAddOrUpdate(bAddNew: false, bIsPublish, Guid.Empty, bNoVersion: false, base.ImportSettings.SuppressAfterEvents, flag);
					if (flag8)
					{
						SetAuthorEditorInfo(sPWeb, sPListItem);
						SetModerationStatus(sPListItem, text, out bIsPublish);
						sPListItem.MigrationAddOrUpdate(bAddNew: false, bIsPublish, Guid.Empty, bNoVersion: false, base.ImportSettings.SuppressAfterEvents, flag);
					}
				}
				if (SPKillSwitch.IsActivated(new Guid("8a6e8a9b-cf62-40ca-b678-86998ab5345b"), "03/30/2018", "SetComplianceOnRootListItemMigration") && base.InfoHelper.Contains("ComplianceTag") && (base.ImportSettings.IsMove || base.ImportSettings.MigrationType == SPMigrationType.None) && !SPKillSwitch.IsActivated(new Guid("59810d81-cb2e-4809-8659-2bc4c5ec5814"), "01/16/2018", "SkipLabelForCopyJob"))
				{
					string text2 = info.GetString("ComplianceTag");
					int result = 0;
					int result2 = 0;
					DateTime complianceTagWrittenTime = DateTime.MinValue;
					if (!string.IsNullOrEmpty(text2))
					{
						if (!int.TryParse(info.GetString("ComplianceFlags"), out result))
						{
							result = 0;
						}
						if (!int.TryParse(info.GetString("ComplianceTagUserId"), out result2))
						{
							result2 = 0;
						}
						if (base.InfoHelper.Contains("ComplianceTagWrittenTime"))
						{
							complianceTagWrittenTime = info.GetDateTime("ComplianceTagWrittenTime");
						}
						int complianceFlagsToClear = ~result;
						try
						{
							sPListItem.SetListItemComplianceTagInternal(text2, result, result2, complianceTagWrittenTime, complianceFlagsToClear);
						}
						catch (Exception exception2)
						{
							base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception2, throwNewException: false);
							if (base.ImportSettings.HaltOnNonfatalError)
							{
								throw;
							}
						}
					}
				}
				if (SupportsCommentsImportExport(sPWeb) && base.InfoHelper.Contains("CommentFlags"))
				{
					string text3 = info.GetString("CommentFlags");
					int result3 = 0;
					if (!string.IsNullOrEmpty(text3) && int.TryParse(info.GetString("CommentFlags"), out result3))
					{
						ULS.SendTraceTag(34669899u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "ListItemSerializer: Setting comment flags. Value = {0}", text3);
						try
						{
							sPListItem.SetCommentFlags(result3);
						}
						catch (Exception exception3)
						{
							base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception3, throwNewException: false);
							if (base.ImportSettings.HaltOnWarning)
							{
								throw;
							}
						}
					}
				}
			}
			else
			{
				UpdateListItemVersionData(base.InfoHelper, sPWeb, ref sPListItem, destDocId, flag6, list.BaseType == SPBaseType.DocumentLibrary, ref listItemPath, context, selector);
				if (sPListItem == null)
				{
					return null;
				}
			}
			if (!flag6 && list.BaseType == SPBaseType.DocumentLibrary && fileSystemObjectType != SPFileSystemObjectType.Folder)
			{
				try
				{
					if (sPListItem.File == null || !sPListItem.File.Exists)
					{
						sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(16868881u), " Failed to Upload the File!");
						return null;
					}
				}
				catch (SPException)
				{
					return null;
				}
				catch (NullReferenceException)
				{
					return null;
				}
			}
			if (!SPKillSwitch.IsActivated(new Guid("8a6e8a9b-cf62-40ca-b678-86998ab5345b"), "03/30/2018", "SetComplianceOnRootListItemMigration") && base.InfoHelper.Contains("ComplianceTag") && (base.ImportSettings.IsMove || base.ImportSettings.MigrationType == SPMigrationType.None) && !SPKillSwitch.IsActivated(new Guid("59810d81-cb2e-4809-8659-2bc4c5ec5814"), "01/16/2018", "SkipLabelForCopyJob"))
			{
				string text4 = info.GetString("ComplianceTag");
				int result4 = 0;
				int result5 = 0;
				DateTime complianceTagWrittenTime2 = DateTime.MinValue;
				if (!string.IsNullOrEmpty(text4))
				{
					if (!int.TryParse(info.GetString("ComplianceFlags"), out result4))
					{
						result4 = 0;
					}
					if (!int.TryParse(info.GetString("ComplianceTagUserId"), out result5))
					{
						result5 = 0;
					}
					if (base.InfoHelper.Contains("ComplianceTagWrittenTime"))
					{
						complianceTagWrittenTime2 = info.GetDateTime("ComplianceTagWrittenTime");
					}
					int complianceFlagsToClear2 = ~result4;
					try
					{
						sPListItem.SetListItemComplianceTagInternal(text4, result4, result5, complianceTagWrittenTime2, complianceFlagsToClear2);
					}
					catch (Exception exception4)
					{
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception4, throwNewException: false);
						if (base.ImportSettings.HaltOnNonfatalError)
						{
							throw;
						}
					}
				}
			}
			if (flag3)
			{
				UpdateAttachmentsData(sPListItem, info.GetString("Attachments"), context, selector);
			}
			if (flag2)
			{
				UpdateEventReceivers(sPListItem, base.InfoHelper, context, selector);
			}
			if (listItemPath == null)
			{
				listItemPath = base.ImportObjectManager.CombineUrl(sPWeb.ServerRelativePath, sPListItem.Path);
			}
			if (base.InfoHelper.Contains("Links"))
			{
				UpdateLinks(listItemPath, sPWeb, fileSystemObjectType, info.GetString("Links"), context, selector);
			}
			if (flag5)
			{
				ArrayList sharedWithEvents = (ArrayList)info.GetValue("SharedWithEvents", typeof(ArrayList));
				SharedWithObjectSerializer.ProcessSharedWithData(sPWeb, sPListItem, sharedWithEvents, context, selector, base.ImportSettings, base.ImportObjectManager, base.LoggerObject);
			}
			if (SupportsCommentsImportExport(sPWeb) && base.InfoHelper.Contains("Comments"))
			{
				UpdateCommentsData(context, selector, sPListItem);
			}
			if (SupportsActivitiesImportExport(sPWeb) && base.InfoHelper.Contains("Activities"))
			{
				UpdateActivitiesData(context, selector, sPListItem);
			}
			Guid guid2 = new Guid(base.InfoHelper.Info.GetString("DocId"));
			base.ImportObjectManager.MapObjectUrl(guid2, listItemPath);
			base.ImportObjectManager.FixBrokenLinksForFile(guid2, SPResourcePath.GetDecodedUrlOrDefault(sPWeb.GetWebRelativeUrlFromUrl(listItemPath, includeQueryString: true, canonicalizeUrl: false)));
			if (list.BaseType == SPBaseType.DocumentLibrary && fileSystemObjectType != SPFileSystemObjectType.Folder && !base.ImportObjectManager.ShouldRetry())
			{
				DeleteFileInfoFromCache(base.InfoHelper);
			}
			if (isIdTaken)
			{
				Dictionary<Guid, Dictionary<int, int>> listItemIdMap = base.ImportObjectManager.ListItemIdMap;
				if (!listItemIdMap.TryGetValue(sPListItem.ParentList.ID, out var value))
				{
					value = new Dictionary<int, int>();
					listItemIdMap[sPListItem.ParentList.ID] = value;
				}
				value[key] = sPListItem.ID;
			}
			if (!base.ImportSettings.RetainObjectIdentity && sPListItem.Fields.Contains(SPBuiltInFieldId.RelatedItems) && sPListItem[SPBuiltInFieldId.RelatedItems] != null)
			{
				base.ImportObjectManager.ItemsWithRelatedItems.Add(new ImportObjectManager.RelatedItemsItemInfo
				{
					ItemId = sPListItem.ID,
					ListId = sPListItem.ParentList.ID,
					WebId = sPListItem.Web.ID
				});
			}
			sPReliabilityMonitor?.Success();
		}
		catch (UnauthorizedAccessException innerEx)
		{
			SPException ex5 = new SPException(SPResource.GetString("AccessDenied"), innerEx);
			if (sPReliabilityMonitor != null)
			{
				if (DeploymentLogger.IsExpectedFailure(ex5))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9192324u), ex5);
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9192325u), ex5);
				}
			}
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex5, throwNewException: false);
			if (base.ImportSettings.HaltOnWarning)
			{
				throw ex5;
			}
			sPListItem = null;
		}
		catch (Exception ex6)
		{
			sPReliabilityMonitor?.UnexpectedFailure(TaggingUtilities.ReserveTag(17916110u), ex6);
			throw;
		}
		if (base.ImportSettings.IsMove && sPListItem != null && sPListItem.File != null && sPListItem.File.Exists && !CheckETagAndDeleteSourceFile(sPListItem.File, info.GetString("ETag"), base.ImportSettings.IsCrossGeoMove))
		{
			return null;
		}
		return sPListItem;
	}

	private bool CheckETagAndDeleteSourceFile(SPFile targetFile, string previousETag, bool isCrossGeoMove)
	{
		string text = string.Empty;
		bool flag = true;
		try
		{
			text = targetFile.FullUrl.Replace(Uri.UnescapeDataString(base.ImportSettings.DestinationUri.AbsoluteUri).TrimEnd('/'), base.ImportObjectManager.ExportObjectRootLevelUrl.TrimEnd('/'));
			if (!isCrossGeoMove)
			{
				SPListItem sPListItem = (SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob") ? base.ImportObjectManager.ExportObjectWeb.GetListItem(text) : base.ImportObjectManager.ExportObjectWeb.GetListItem(SPResourcePath.FromDecodedUrl(text)));
				if (sPListItem.ComplianceInfo.TagPolicyHold && !SPKillSwitch.IsActivated(new Guid("13c05cb8-1ec9-4432-a7bb-e0dac80c954a"), "01/16/2018", "RecyclebyRetentionDuringMove"))
				{
					sPListItem.File.RecyclebyRetention(previousETag);
				}
				else
				{
					sPListItem.File.Recycle(previousETag);
				}
			}
			else
			{
				MultiGeoCopyRestApiClient multiGeoCopyRestApiClient = new MultiGeoCopyRestApiClient(new Uri(base.ImportObjectManager.ExportObjectRootLevelUrl), new Uri(targetFile.FullUrl));
				multiGeoCopyRestApiClient.targetWebUrl = base.ImportObjectManager.exportObjectWebUrl;
				multiGeoCopyRestApiClient.SendRESTResquestRecycleFileWithEtag(new Uri(text), previousETag);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24699471u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "ListItemSerializer: Failed to check ETag or delete source file [{0}]. Error: {1}", text, ex);
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, new SPException(ex.Message, -2147213290), throwNewException: false);
			flag = false;
		}
		finally
		{
			if (!flag)
			{
				try
				{
					targetFile.Delete();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(25264729u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "ListItemSerializer: Failed to cleanup target file [{0}] . Error: {1}", targetFile.Url, ex2);
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, new SPException(ex2.Message, -2147024710), throwNewException: false);
				}
			}
		}
		return flag;
	}

	private bool SetSurveyMultipleResponses(SPList list, bool enable)
	{
		try
		{
			if (list != null && list.BaseType == SPBaseType.Survey && ((!list.AllowMultiResponses && enable) || (list.AllowMultiResponses && !enable)))
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Turning {0} allowing multiple responses on the list.", new object[1] { enable ? "on" : "off" }));
				list.AllowMultiResponses = enable;
				list.Update(bFromMigration: true);
				return true;
			}
		}
		catch
		{
			if (!enable)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("ListItemImporErrorUpdatingSurvey"));
			}
		}
		return false;
	}

	private bool DoesActiveSolutionExist(SerializationInfoHelper infoHelper, StreamingContext context, SPSite site, string listItemServerRelativeUrl)
	{
		ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
		ImportObjectManager objectManager = importStreamingContext.ObjectManager;
		Guid key = new Guid(infoHelper.Info.GetString("DocId"));
		SerializationInfoHelper serializationInfoHelper = objectManager.FileInfoCache[key];
		SPUserSolution sPUserSolution = null;
		string fileName = Path.GetFileName(listItemServerRelativeUrl);
		foreach (SPUserSolution solution in site.Solutions)
		{
			if (string.Compare(fileName, solution.Name, StringComparison.OrdinalIgnoreCase) == 0)
			{
				sPUserSolution = solution;
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("FoundActivatedUserSolution", fileName));
				break;
			}
		}
		if (sPUserSolution == null)
		{
			return false;
		}
		string text = serializationInfoHelper.Info.GetString("FileValue");
		FileInfo fileInfo = FileSerializer.GetFileInfo(importStreamingContext, text);
		byte[] array;
		using (SPFileStream sPFileStream = FileSerializer.GetTargetFileStream(base.ImportSettings, fileInfo, text, site.RootWeb, base.LoggerObject, serializationInfoHelper))
		{
			array = new byte[sPFileStream.Length];
			sPFileStream.Read(array, 0, array.Length);
		}
		string solutionSignatureFromFile = SPUserCodeService.GetSolutionSignatureFromFile(array);
		if (string.CompareOrdinal(solutionSignatureFromFile, sPUserSolution.Signature) != 0)
		{
			SPException ex = new SPException(SPResource.GetString("SolutionAlreadyExists", sPUserSolution.Name, sPUserSolution.SolutionId.ToString()));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
			if (base.ImportSettings.HaltOnNonfatalError)
			{
				throw ex;
			}
		}
		return true;
	}

	private void SetAuthorEditorInfo(SPWeb web, SPListItem listItem)
	{
		if (!base.ImportObjectManager.ShouldImportAuthorEditorInfo())
		{
			return;
		}
		listItem.ListItems.QueryInternal.DatesInUtc = true;
		bool useSecurityMappingDirectly = base.ImportObjectManager.ImportSettings.UseSecurityMappingDirectly;
		bool preserveDeletedUserMetadataReferences = base.ImportObjectManager.ImportSettings.PreserveDeletedUserMetadataReferences;
		try
		{
			if (preserveDeletedUserMetadataReferences)
			{
				ImportObjectManager.ImportUser importUser = null;
				importUser = base.ImportObjectManager.GetImportUser(base.InfoHelper, web, "Author");
				if (importUser != null)
				{
					listItem["Author"] = new SPFieldUserValue(web, importUser.DestId, null);
				}
			}
			else
			{
				SPUser sPUser = null;
				sPUser = base.ImportObjectManager.GetUser(base.InfoHelper, web, "Author");
				if (sPUser != null)
				{
					listItem["Author"] = sPUser;
				}
			}
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(2885659u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Exception getting user for Author field. UseSecurityMappingDirectly = {0}. {1}", useSecurityMappingDirectly.ToString(), ex.ToString());
			if (!useSecurityMappingDirectly)
			{
				throw;
			}
			string value = base.InfoHelper.Info.GetString("Author");
			int lookupId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			listItem["Author"] = new SPFieldUserValue(web, lookupId, null);
		}
		try
		{
			if (preserveDeletedUserMetadataReferences)
			{
				ImportObjectManager.ImportUser importUser2 = null;
				importUser2 = base.ImportObjectManager.GetImportUser(base.InfoHelper, web, "ModifiedBy");
				if (importUser2 != null)
				{
					listItem["Editor"] = new SPFieldUserValue(web, importUser2.DestId, null);
				}
			}
			else
			{
				SPUser sPUser2 = null;
				sPUser2 = base.ImportObjectManager.GetUser(base.InfoHelper, web, "ModifiedBy");
				if (sPUser2 != null)
				{
					listItem["Editor"] = sPUser2;
				}
			}
		}
		catch (SPException ex2)
		{
			ULS.SendTraceTag(2885660u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Exception getting user for Editor field. UseSecurityMappingDirectly = {0}. {1}", useSecurityMappingDirectly.ToString(), ex2.ToString());
			if (!useSecurityMappingDirectly)
			{
				throw;
			}
			string value2 = base.InfoHelper.Info.GetString("ModifiedBy");
			int lookupId2 = Convert.ToInt32(value2, CultureInfo.InvariantCulture);
			listItem["Editor"] = new SPFieldUserValue(web, lookupId2, null);
		}
		if (base.InfoHelper.Contains("TimeLastModified"))
		{
			listItem["Modified"] = base.InfoHelper.Info.GetDateTime("TimeLastModified");
		}
		if (base.InfoHelper.Contains("TimeCreated"))
		{
			listItem["Created"] = base.InfoHelper.Info.GetDateTime("TimeCreated");
		}
	}

	internal static void SetModerationStatus(SPListItem listItem, string strModStatus, out bool bIsPublish)
	{
		SPModerationStatusType sPModerationStatusType = (SPModerationStatusType)Enum.Parse(typeof(SPModerationStatusType), strModStatus);
		SPModerationInformation moderationInformation = listItem.ModerationInformation;
		if (moderationInformation != null)
		{
			moderationInformation.Status = sPModerationStatusType;
			bIsPublish = sPModerationStatusType == SPModerationStatusType.Approved;
		}
		else
		{
			bIsPublish = false;
		}
	}

	internal static void AddOrUpdateDoclibItem(SerializationInfoHelper infoHelper, ref SPListItem listItem, SPLoggerObject loggerObject, SPWeb web, Guid newId, ref SPResourcePath listItemServerRelativePath, bool bIsPublish, bool exists, StreamingContext context, ISurrogateSelector selector, LoggerStatistics stats)
	{
		ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
		ImportObjectManager objectManager = importStreamingContext.ObjectManager;
		Guid guid = new Guid(infoHelper.Info.GetString("DocId"));
		SerializationInfoHelper infoHelper2 = objectManager.FileInfoCache[guid];
		object objAttachmentNames = null;
		object objAttachmentContents = null;
		objectManager.MapObjectId(guid, newId);
		listItem.PrepareItemForUpdate(web, bMigration: true, out var _, ref bIsPublish, ref objAttachmentNames, ref objAttachmentContents);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		SPFile sPFile = FileSerializer.CreateOrUpdateFileAndAssocData(listItem, loggerObject, web, newId, ref listItemServerRelativePath, exists, infoHelper2, infoHelper, context, selector);
		stopwatch.Stop();
		stats.IncrementObjectStats(typeof(SPListItem).Name, -stopwatch.ElapsedMilliseconds, incrementObjectCount: false);
		stats.IncrementObjectStats(typeof(SPFile).Name, stopwatch.ElapsedMilliseconds, incrementObjectCount: false);
		if (sPFile != null && listItem != null && (listItem.ID == 0 || importStreamingContext.Settings.MigrationType == SPMigrationType.Copy))
		{
			listItem = sPFile.Item;
		}
		else
		{
			ULS.SendTraceTag(24699472u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "ListItemSerializer: not updating listitem. file {0}, listitem {1}, listitem.ID {2}", sPFile == null, listItem == null, listItem.ID);
		}
		listItem.DirtyListItemAfterUpdate(failed: false, !exists, bMigration: true, listItem.ID);
	}

	internal static void AddOrUpdateDoclibItemVersion(SerializationInfoHelper infoHelper, ref SPListItem listItem, SPLoggerObject loggerObject, SPWeb web, Guid newId, ref SPResourcePath listItemServerRelativePath, bool bIsPublish, bool exists, string version, bool isFirstVersion, bool isLastVersion, StreamingContext context, ISurrogateSelector selector, LoggerStatistics stats)
	{
		ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
		ImportObjectManager objectManager = importStreamingContext.ObjectManager;
		Guid guid = new Guid(infoHelper.Info.GetString("DocId"));
		SerializationInfoHelper infoHelper2 = objectManager.FileInfoCache[guid];
		object objAttachmentNames = null;
		object objAttachmentContents = null;
		if (isFirstVersion)
		{
			objectManager.MapObjectId(guid, newId);
		}
		try
		{
			listItem.PrepareItemForUpdate(web, bMigration: true, out var _, ref bIsPublish, ref objAttachmentNames, ref objAttachmentContents);
		}
		catch (Exception ex)
		{
			if ((ex is NullReferenceException || ex is ArgumentOutOfRangeException) && listItem != null && web != null)
			{
				Func<SPFieldCollection, List<string>> func = delegate(SPFieldCollection fields)
				{
					List<string> list5 = new List<string>();
					foreach (SPField field in fields)
					{
						string item = $"{field.InternalName}[{field.Id}]";
						list5.Add(item);
					}
					list5.Sort();
					return list5;
				};
				List<string> list = func(listItem.Fields);
				SPList sPList = web.Lists[listItem.ParentList.ID];
				List<string> list2 = func(sPList.Fields);
				List<string> list3 = list.Except(list2).ToList();
				List<string> list4 = list2.Except(list).ToList();
				if (list3.Count != 0 || list4.Count != 0)
				{
					string text = SPResource.GetString("ListItemFieldMismatchOnSave", string.Join(",", list3), string.Join(",", list4));
					ULS.SendTraceTag(24436806u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, text);
					throw new SPException(text, -2147213296);
				}
			}
			throw;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		SPFile sPFile = FileSerializer.CreateOrUpdateFileVersion(listItem, loggerObject, web, newId, ref listItemServerRelativePath, exists, version, isFirstVersion, infoHelper2, infoHelper, context, selector);
		stopwatch.Stop();
		stats.IncrementObjectStats(typeof(SPListItem).Name, -stopwatch.ElapsedMilliseconds, incrementObjectCount: false);
		stats.IncrementObjectStats(typeof(SPFile).Name, stopwatch.ElapsedMilliseconds, incrementObjectCount: false);
		if (sPFile != null && listItem != null && (listItem.ID == 0 || importStreamingContext.Settings.MigrationType == SPMigrationType.Copy))
		{
			listItem = sPFile.Item;
		}
		if (isLastVersion)
		{
			if (sPFile == null)
			{
				sPFile = new SPFile(web, web.GetWebRelativeUrlFromUrl(listItemServerRelativePath, includeQueryString: true, canonicalizeUrl: false));
			}
			FileSerializer.UpdateFileAssocData(sPFile, loggerObject, web, newId, listItemServerRelativePath, infoHelper2, context, selector);
		}
		listItem.DirtyListItemAfterUpdate(failed: false, !exists, bMigration: true, listItem.ID);
	}

	private bool ShouldImportListItem(bool exists, bool bUserInfoList, SPList list, SPFileSystemObjectType listItemType, SPListItem listItem)
	{
		bool flag = true;
		if (bUserInfoList && !exists)
		{
			ULS.SendTraceTag(17916111u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Can't import user info list content without having the user exist in the first place.");
			flag = false;
		}
		if (exists && base.ImportSettings.UpdateVersions == SPUpdateVersions.Ignore)
		{
			if (base.ImportSettings.MigrationType == SPMigrationType.Copy && listItemType != SPFileSystemObjectType.Folder && (SPKillSwitch.IsActivated(new Guid("386ba888-df4c-45d1-ba80-bf70cb70344b"), "03/15/2018", "HandleNamingConflictMigration") || base.ImportSettings.NameConflictBehavior != SPMigrationNameConflictBehavior.Replace))
			{
				if (!IsListItemCreatedByPreviousJobRun(listItem))
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, new SPException(SPResource.GetString("IgnoringItem"), -2147024816), throwNewException: false);
					ULS.SendTraceTag(21858496u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Skip copying this object as item exists at destination.");
					flag = false;
				}
				else if (!base.ImportSettings.InRetryMode)
				{
					ULS.SendTraceTag(21858497u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Overwriting existing item that was created by the previous run before restart.");
				}
			}
			else if (!SPKillSwitch.IsActivated(new Guid("5005cddc-01bd-4d58-b42e-d7bdf1db8c84"), "01/22/2018", "ShouldImportListItemForFolderDuringMove") && (base.ImportSettings.IsMove || (base.ImportSettings.MigrationType == SPMigrationType.Copy && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct))) && listItemType == SPFileSystemObjectType.Folder)
			{
				flag = true;
			}
			else
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("IgnoringItem"));
				ULS.SendTraceTag(21858498u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Item exists at destination.");
				flag = false;
			}
		}
		if (flag && list.AllowContentTypes && base.InfoHelper.Contains("ContentTypeId"))
		{
			SPContentTypeId sPContentTypeId = new SPContentTypeId(base.InfoHelper.Info.GetString("ContentTypeId"));
			bool flag2 = !sPContentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask) && !sPContentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowHistory);
			flag = flag2;
			if (!flag2)
			{
				ULS.SendTraceTag(17916113u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Skip importing workflow tasks since we deploy neither workflow associations for lists nor running workflows");
			}
		}
		if (flag && list.RestrictUserUpdates && !base.ImportSettings.IsTrusted && !list.UnrestrictedUpdate)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, string.Format(CultureInfo.CurrentCulture, SPResource.GetString("IgnoringItemInRestrictedList"), new object[1] { list.ID }));
			ULS.SendTraceTag(17916114u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Importing data for a restricted list is only allowed when running as a system account");
			flag = false;
		}
		return flag;
	}

	private bool IsListItemCreatedByPreviousJobRun(SPListItem listItem)
	{
		if (listItem == null || base.ImportSettings.TotalJobRetryCount == 0)
		{
			return false;
		}
		try
		{
			DateTime value = (DateTime)listItem["Modified"];
			if (DateTime.Parse(base.InfoHelper.Info.GetString("TimeLastModified")).Equals(value))
			{
				return true;
			}
			ULS.SendTraceTag(20807897u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Found an existing file but with different modified time.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20807898u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Failed to get listitem modified date. Error: {0}", ex.ToString());
		}
		return false;
	}

	private bool UnPublishDocument(SPList list, SPListItem listItem)
	{
		if (base.ExportSettings.IncludeVersions != SPIncludeVersions.LastMajorAndMinor || base.ExportSettings.ExportMethod != SPExportMethodType.ExportChanges)
		{
			return true;
		}
		new Guid(base.InfoHelper.Info.GetString("DocId"));
		int versionFromVersionString = FileSerializer.GetVersionFromVersionString(base.InfoHelper.Info.GetString("Version"));
		if (versionFromVersionString % SPFile.MAX_MINORVERSION == 0)
		{
			return true;
		}
		if (list.EnableMinorVersions)
		{
			try
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("UnPublish"));
				listItem.File.TakeOffline();
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode == -2130245370 || -2147024893 == ex.ErrorCode)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Document already unpublished."));
					return true;
				}
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
				if (base.ImportSettings.HaltOnNonfatalError)
				{
					throw;
				}
				return false;
			}
			catch (DirectoryNotFoundException)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Document already unpublished."));
				return true;
			}
			catch (Exception exception)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, exception, throwNewException: false);
				if (base.ImportSettings.HaltOnNonfatalError)
				{
					throw;
				}
				return false;
			}
		}
		return true;
	}

	private SPResourcePath GetFileUrl(SerializationInfoHelper infoHelper, SPWeb web)
	{
		Guid guid = new Guid(infoHelper.Info.GetString("DocId"));
		SerializationInfoHelper serializationInfoHelper = null;
		try
		{
			serializationInfoHelper = base.ImportObjectManager.FileInfoCache[guid];
		}
		catch (KeyNotFoundException innerEx)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Failed to lookup file info of object with id {0}", new object[1] { guid });
			ULS.SendTraceTag(17916115u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text);
			throw new SPException(text, innerEx);
		}
		Guid listItemGuid = new Guid(infoHelper.Info.GetString("Id"));
		return FileSerializer.GetFilePath(serializationInfoHelper, listItemGuid, web, base.ImportObjectManager);
	}

	private void DeleteFileInfoFromCache(SerializationInfoHelper infoHelper)
	{
		Guid key = new Guid(infoHelper.Info.GetString("DocId"));
		if (base.ImportObjectManager.FileInfoCache.ContainsKey(key))
		{
			base.ImportObjectManager.FileInfoCache.Remove(key);
		}
	}

	private SPListItem CreateListItem(SerializationInfoHelper infoHelper, int listItemId, SPWeb web, SPList list, bool isIdTaken, ref SPResourcePath listItemServerRelativePath)
	{
		SPListItem sPListItem = null;
		SPFileSystemObjectType fileSystemObjectType = GetFileSystemObjectType(infoHelper);
		if (list.BaseType == SPBaseType.DocumentLibrary)
		{
			if (string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(listItemServerRelativePath)))
			{
				listItemServerRelativePath = GetFileUrl(infoHelper, web);
			}
			SPResourcePath dirName = null;
			SPResourcePath leafName = null;
			Utility.SplitUrl(listItemServerRelativePath, out dirName, out leafName);
			sPListItem = new SPListItem(list.GetItems(SPQuery.TrivialQuery), dirName, fileSystemObjectType, leafName);
			if (!isIdTaken)
			{
				sPListItem.SetIDForMigration(listItemId);
			}
		}
		else
		{
			SPResourcePath sPResourcePath = null;
			SPResourcePath sPResourcePath2 = null;
			sPResourcePath = GenerateFullUrl(infoHelper, web);
			if (fileSystemObjectType == SPFileSystemObjectType.Folder)
			{
				SPResourcePath sPResourcePath3 = (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ListItemSourcePathKillSwtich, "12/12/2016", "ListItemSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(infoHelper.Info.GetString("Name")) : SPResourcePath.FromLegacyUrl(infoHelper.Info.GetString("Name")));
				sPListItem = list.GetItems(SPQuery.TrivialQuery).Add(sPResourcePath, fileSystemObjectType, sPResourcePath3);
				sPResourcePath2 = sPResourcePath3;
			}
			else
			{
				sPListItem = list.GetItems(SPQuery.TrivialQuery).Add(sPResourcePath, fileSystemObjectType, null);
				sPListItem.SetIDForMigration(listItemId);
				sPResourcePath2 = SPResourcePath.FromDecodedUrl(string.Format(CultureInfo.InvariantCulture, "{0}_.000", new object[1] { listItemId.ToString(CultureInfo.InvariantCulture) }));
			}
			if (!SPResourcePath.IsNullOrEmpty(sPResourcePath2))
			{
				listItemServerRelativePath = base.ImportObjectManager.CombineUrl(sPResourcePath, sPResourcePath2);
			}
		}
		return sPListItem;
	}

	private static SPFileSystemObjectType GetFileSystemObjectType(SerializationInfoHelper infoHelper)
	{
		SPFileSystemObjectType result = SPFileSystemObjectType.Invalid;
		if (infoHelper.Contains("DocType"))
		{
			string text = infoHelper.Info.GetString("DocType");
			if (text == "Folder")
			{
				result = SPFileSystemObjectType.Folder;
			}
			else if (text == "File")
			{
				result = SPFileSystemObjectType.File;
			}
		}
		return result;
	}

	private SPResourcePath GenerateFullUrl(SerializationInfoHelper infoHelper, SPWeb web)
	{
		if (!infoHelper.Contains("ParentFolderId"))
		{
			SPException ex = new SPException(SPResource.GetString("ListItemNeedsParentFolderId"));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
			throw ex;
		}
		Guid guid = new Guid(infoHelper.Info.GetString("ParentFolderId"));
		Guid objectId = new Guid(infoHelper.Info.GetString("Id"));
		string text = base.ImportObjectManager.GetTargetParentUrl(objectId, guid);
		if (text == null)
		{
			if (!base.ImportObjectManager.IsSystemObject(guid, SPObjectType.Folder) && base.ImportSettings.RetainObjectIdentity)
			{
				SPFolder folder = web.GetFolder(guid);
				text = folder.ServerRelativeUrl;
			}
			else
			{
				text = infoHelper.Info.GetString("DirName");
				if (!text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					text = "/" + text;
				}
				text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(text);
			}
		}
		if (!text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			text = "/" + text;
		}
		if (!text.StartsWith(web.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
		{
			text = web.ServerRelativeUrl + text;
		}
		if (text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(0, text.Length - 1);
		}
		if (!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ListItemSourcePathKillSwtich, "12/12/2016", "ListItemSourcePathKillSwtich"))
		{
			return SPResourcePath.FromLegacyUrl(text);
		}
		return SPResourcePath.FromDecodedUrl(text);
	}

	private void UpdateLinks(SPResourcePath filePath, SPWeb parentWeb, SPFileSystemObjectType listItemType, string linksXml, StreamingContext context, ISurrogateSelector selector)
	{
		if (linksXml != null)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(linksXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			LinkSerializer linkSerializer = new LinkSerializer();
			SerializationInfo serializationInfo = new SerializationInfo(typeof(SPLinkCollection), new FormatterConverter());
			serializationInfo.AddValue("Links", xmlDocument);
			serializationInfo.AddValue("SPLoggerObject", base.LoggerObject);
			object obj = null;
			obj = ((listItemType != SPFileSystemObjectType.Folder) ? ((object)parentWeb.GetFile(filePath)) : ((object)parentWeb.GetFolder(filePath)));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
			{
				SPResource.GetString("Importing"),
				SPResource.GetString("ListItemTypeLinks")
			}));
			linkSerializer.SetObjectData(obj, serializationInfo, context, selector);
			base.LoggerObject.Indention--;
		}
	}

	private void UpdateAttachmentsData(SPListItem listItem, string attachmentXml, StreamingContext context, ISurrogateSelector selector)
	{
		bool flag = false;
		if (attachmentXml == null || listItem == null)
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(attachmentXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		AttachmentsSerializer attachmentsSerializer = new AttachmentsSerializer();
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("ImportingAttachments"));
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			XmlElement value = (XmlElement)childNode;
			SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
			serializationInfo.AddValue("Attachment", value);
			serializationInfo.AddValue("SPLoggerObject", base.LoggerObject);
			attachmentsSerializer.SetObjectData(listItem, serializationInfo, context, selector);
			flag = true;
		}
		stopwatch.Stop();
		base.ImportSettings.Logger.Statistics.IncrementObjectStats(typeof(SPListItem).Name, -stopwatch.ElapsedMilliseconds, incrementObjectCount: false);
		base.ImportSettings.Logger.Statistics.IncrementObjectStats(typeof(SPFile).Name, stopwatch.ElapsedMilliseconds, incrementObjectCount: false);
		if (flag)
		{
			try
			{
				listItem.SystemUpdate();
			}
			catch (Exception ex)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Cannot add attachments because: {0}", new object[1] { ex.Message }));
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
		}
		base.LoggerObject.Indention--;
	}

	private void UpdateEventReceivers(SPListItem listItem, SerializationInfoHelper infoHelper, StreamingContext context, ISurrogateSelector selector)
	{
		if (listItem == null || infoHelper == null || !infoHelper.Contains("EventReceivers"))
		{
			return;
		}
		string s = infoHelper.Info.GetString("EventReceivers");
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		EventReceiverSerializer eventReceiverSerializer = new EventReceiverSerializer();
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			XmlElement value = (XmlElement)childNode;
			SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
			serializationInfo.AddValue("EventReceiver", value);
			try
			{
				eventReceiverSerializer.SetObjectData(listItem, serializationInfo, context, selector);
			}
			catch (Exception ex)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Cannot update event receiver because: {0}", new object[1] { ex.Message }));
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
		}
	}

	private void UpdateListItemVersionData(SerializationInfoHelper infoHelper, SPWeb web, ref SPListItem listItem, Guid newId, bool existsInDb, bool isDocLib, ref SPResourcePath listItemServerRelativePath, StreamingContext context, ISurrogateSelector selector)
	{
		string text = infoHelper.Info.GetString("Versions");
		if (text == null || listItem == null)
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		bool isFirstVersion = true;
		bool isLast = false;
		bool flag = false;
		if (!isDocLib)
		{
			FileSerializer.CheckUpdateVersion(base.ImportSettings, isSystemObject: false, ref existsInDb, ref isFirstVersion, out var delete);
			if (!flag && delete)
			{
				int iD = listItem.ID;
				SPList parentList = listItem.ParentList;
				listItem.Delete();
				listItem = CreateListItem(infoHelper, iD, web, parentList, isIdTaken: true, ref listItemServerRelativePath);
				if (listItem == null)
				{
					SPException ex = new SPException(SPResource.GetString("ListItemNotFound"));
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
					if (base.ImportSettings.HaltOnNonfatalError)
					{
						throw ex;
					}
					return;
				}
			}
		}
		int num = 0;
		foreach (XmlNode childNode in xmlDocument.FirstChild.ChildNodes)
		{
			if (xmlDocument.FirstChild.ChildNodes.Count - 1 == num)
			{
				isLast = true;
			}
			XmlElement listItemData = (XmlElement)childNode;
			try
			{
				listItem = ListItemVersionSerializer.AddListItemVersion(web, listItem, base.LoggerObject, newId, flag, existsInDb, isFirstVersion, isLast, isDocLib, context, listItemData, infoHelper, ref listItemServerRelativePath, selector, base.ImportSettings.Logger.Statistics);
			}
			catch (Exception ex2)
			{
				if (ex2.HResult == -2147213296)
				{
					ULS.SendTraceTag(25215010u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, ex2.Message);
					base.ImportObjectManager.SetRetryState(-2147213296);
					listItem = null;
					return;
				}
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex2, throwNewException: false);
				if (base.ImportSettings.HaltOnNonfatalError)
				{
					throw;
				}
			}
			existsInDb = true;
			isFirstVersion = false;
			num++;
		}
		base.ImportSettings.Logger.Statistics.IncrementObjectAccumulatedVersions(typeof(SPListItem).Name, num);
		ULS.SendTraceTag(17092754u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Added {0} versions of list item {1}", num, newId);
	}

	private void UpdateCommentsData(StreamingContext context, ISurrogateSelector selector, SPListItem listItem)
	{
		try
		{
			ListItemCommentSerializer listItemCommentSerializer = new ListItemCommentSerializer();
			listItemCommentSerializer.SetObjectData(listItem, base.InfoHelper.Info, context, selector);
		}
		catch (Exception exception)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception, throwNewException: false);
			if (base.ImportSettings.HaltOnWarning)
			{
				throw;
			}
		}
	}

	private void UpdateActivitiesData(StreamingContext context, ISurrogateSelector selector, SPListItem listItem)
	{
		try
		{
			ListItemActivitySerializer listItemActivitySerializer = new ListItemActivitySerializer();
			listItemActivitySerializer.SetObjectData(listItem, base.InfoHelper.Info, context, selector);
		}
		catch (Exception exception)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception, throwNewException: false);
			if (base.ImportSettings.HaltOnWarning)
			{
				throw;
			}
		}
	}

	internal static bool UpdateFieldData(SPListItem listItem, SPLoggerObject loggerObject, ImportObjectManager objectManager, Guid docId, string fieldName, string value, string value2, Guid gFieldId, out bool bCreated, Dictionary<string, DeploymentLookupField> brokenFields)
	{
		bool result = false;
		bCreated = false;
		if (IsAuthorInfo(fieldName))
		{
			return false;
		}
		listItem.ListItems.QueryInternal.DatesInUtc = true;
		if (brokenFields != null && brokenFields.TryGetValue(fieldName, out var value3) && !value3.IsFixed && value != null)
		{
			int lookupItemId = 0;
			Guid lookupListId = Guid.Empty;
			bool isUserLookup = false;
			string userLogin = null;
			string mvlVal = null;
			if (GetLookupInfoFromFieldData(value, out lookupListId, out lookupItemId, out isUserLookup, out userLogin, out mvlVal))
			{
				if (isUserLookup)
				{
					return false;
				}
				if (mvlVal != null)
				{
					objectManager.AddBrokenMvl(listItem, fieldName, value3.LookupListId, docId, isUserLookup, userLogin, mvlVal);
				}
				else
				{
					objectManager.AddBrokenLookup(docId, fieldName, new ListItemLookup(listItem.ParentList.ParentWeb.ID, listItem.ParentList.ID, listItem.ID, fieldName, value3.LookupListId, lookupItemId, isUserLookup, userLogin));
				}
			}
		}
		else
		{
			SPField sPField = null;
			if (gFieldId != Guid.Empty && objectManager.ImportSettings.RetainObjectIdentity)
			{
				sPField = listItem.ParentList.Fields.GetFieldById(gFieldId, bThrowException: false);
			}
			if (sPField == null)
			{
				sPField = listItem.ParentList.Fields.GetFieldByInternalName(fieldName, bThrowException: false);
			}
			if (sPField == null)
			{
				if (!string.IsNullOrEmpty(value))
				{
					objectManager.Settings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, SPResource.GetString("ImportFieldNotFound", fieldName));
				}
				return false;
			}
			SPFieldLookup sPFieldLookup = sPField as SPFieldLookup;
			if (value == null)
			{
				try
				{
					listItem[sPField.Id] = null;
					result = true;
				}
				catch (ArgumentException)
				{
				}
			}
			else if (ImportObjectManager.IsLookupField(sPField) || sPField.Type == SPFieldType.User)
			{
				bool flag = sPFieldLookup.AllowMultipleValues;
				int lookupItemId2 = 0;
				Guid lookupListId2 = Guid.Empty;
				bool isUserLookup2 = false;
				string userLogin2 = null;
				string mvlVal2 = null;
				if (GetLookupInfoFromFieldData(value, out lookupListId2, out lookupItemId2, out isUserLookup2, out userLogin2, out mvlVal2))
				{
					int targetItemId = 0;
					bool flag2 = false;
					string text = null;
					if (!flag && mvlVal2 != null)
					{
						flag = true;
					}
					if (isUserLookup2)
					{
						text = (flag ? objectManager.ResolveMultipleUserId(mvlVal2) : objectManager.ResolveSingleUserId(userLogin2));
						try
						{
							result = true;
							if (!string.IsNullOrEmpty(text))
							{
								listItem[fieldName] = text;
							}
							else
							{
								listItem[fieldName] = listItem.GetValue(fieldName, bThrowException: false);
							}
						}
						catch (SPFieldValidationException exception)
						{
							objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, exception, throwNewException: false);
							if (objectManager.ImportSettings.HaltOnWarning)
							{
								throw;
							}
						}
					}
					else if ((!flag) ? objectManager.CheckLookupItemExists(lookupItemId2, lookupListId2, isUserLookup2, userLogin2, new Guid(sPFieldLookup.LookupList), ref targetItemId) : objectManager.CheckLookupItemsExist(targetLookupListId: new Guid(sPFieldLookup.LookupList), lookupListId: lookupListId2, isUserLookup: isUserLookup2, userLogin: userLogin2, mvlVal: ref mvlVal2))
					{
						try
						{
							if (!flag)
							{
								listItem[fieldName] = targetItemId;
								result = true;
							}
							else
							{
								listItem[fieldName] = mvlVal2;
								result = true;
							}
						}
						catch (SPFieldValidationException exception2)
						{
							objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, exception2, throwNewException: false);
							if (objectManager.ImportSettings.HaltOnWarning)
							{
								throw;
							}
						}
					}
					else if (flag)
					{
						objectManager.AddBrokenMvl(listItem, fieldName, lookupListId2, docId, isUserLookup2, userLogin2, mvlVal2);
					}
					else
					{
						objectManager.AddBrokenLookup(docId, fieldName, new ListItemLookup(listItem.ParentList.ParentWeb.ID, listItem.ParentList.ID, listItem.ID, fieldName, lookupListId2, lookupItemId2, isUserLookup2, userLogin2));
					}
				}
			}
			else if (sPField.Type != SPFieldType.Computed)
			{
				string value4 = (string.IsNullOrEmpty(value2) ? value : (value.Replace(",", ",,") + ", " + value2));
				try
				{
					if (sPField is SPFieldMultiLineText { WikiLinking: not false })
					{
						SPField sPField2 = listItem.Fields[sPField.Id];
						if (sPField2 == null)
						{
							throw new ArgumentException();
						}
						listItem.SetValue(null, value4, sPField2, protectFields: true, skipValidation: true);
					}
					else
					{
						listItem[sPField.Id] = value4;
					}
					result = true;
				}
				catch (ArgumentException)
				{
				}
				catch (SPFieldValidationException exception3)
				{
					objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, exception3, throwNewException: false);
					if (objectManager.ImportSettings.HaltOnWarning)
					{
						throw;
					}
				}
			}
		}
		return result;
	}

	internal static bool UpdateFieldData(SPListItem listItem, SPLoggerObject loggerObject, Guid docId, out bool bCreated, SPContentTypeId contentTypeId, ImportObjectManager objectManager, object data)
	{
		bool result = false;
		bCreated = false;
		if (data == null)
		{
			return result;
		}
		if (!objectManager.BrokenLookupMap.TryGetValue(listItem.ParentList.ID, out var value))
		{
			objectManager.BrokenLookupMap.TryGetValue(contentTypeId, out value);
		}
		XmlTextReader xmlTextReader = null;
		XmlParserContext context = new XmlParserContext(null, null, null, XmlSpace.None);
		listItem.ListItems.QueryInternal.DatesInUtc = true;
		try
		{
			xmlTextReader = new XmlTextReader(data.ToString(), XmlNodeType.Element, context);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				if (!xmlTextReader.IsStartElement("Field"))
				{
					continue;
				}
				string value2 = null;
				string value3 = null;
				string text = null;
				xmlTextReader.MoveToAttribute("Name");
				string value4 = xmlTextReader.Value;
				if (xmlTextReader.MoveToAttribute("Value"))
				{
					value2 = xmlTextReader.Value;
				}
				if (xmlTextReader.MoveToAttribute("Value2"))
				{
					value3 = xmlTextReader.Value;
				}
				if (xmlTextReader.MoveToAttribute("FieldId"))
				{
					text = xmlTextReader.Value;
				}
				Guid gFieldId = Guid.Empty;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						gFieldId = new Guid(text);
					}
					catch
					{
					}
				}
				if (UpdateFieldData(listItem, loggerObject, objectManager, docId, value4, value2, value3, gFieldId, out bCreated, value))
				{
					result = true;
				}
			}
			return result;
		}
		finally
		{
			xmlTextReader?.Close();
		}
	}

	private static bool GetLookupInfoFromFieldData(object value, out Guid lookupListId, out int lookupItemId, out bool isUserLookup, out string userLogin, out string mvlVal)
	{
		string text = (string)value;
		int num = text.LastIndexOf(';');
		mvlVal = null;
		lookupItemId = 0;
		string text2 = null;
		string text3 = null;
		if (num >= 0)
		{
			text2 = text.Substring(num + 1);
			text3 = text.Substring(0, num);
		}
		else if (num < 0)
		{
			lookupListId = Guid.Empty;
			isUserLookup = false;
			userLogin = null;
			return false;
		}
		if (text2 == "UserInfo")
		{
			isUserLookup = true;
			userLogin = text3;
			lookupListId = Guid.Empty;
		}
		else if (!ContentTypeSerializer.IsPossibleListGuidLookup(text2))
		{
			isUserLookup = false;
			userLogin = null;
			lookupListId = Guid.Empty;
		}
		else
		{
			isUserLookup = false;
			userLogin = null;
			lookupListId = new Guid(text2);
		}
		if (string.IsNullOrEmpty(text3))
		{
			return false;
		}
		if (!isUserLookup)
		{
			if (text3.IndexOf(";", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				mvlVal = text3;
			}
			else
			{
				lookupItemId = int.Parse(text3, CultureInfo.InvariantCulture);
			}
		}
		else if (text3.IndexOf(";", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			mvlVal = text3;
		}
		else
		{
			userLogin = text3;
		}
		return true;
	}

	private SPWeb GetParentWeb(ref Guid guidWeb, ref Guid guidList)
	{
		SerializationInfo info = base.InfoHelper.Info;
		Guid targetId = base.ImportObjectManager.GetTargetId(new Guid(info.GetString("ParentWebId")));
		Guid listItemId = new Guid(info.GetString("Id"));
		Guid parentId = Guid.Empty;
		if (base.InfoHelper.Contains("ParentFolderId"))
		{
			parentId = new Guid(base.InfoHelper.Info.GetString("ParentFolderId"));
		}
		string path = null;
		if (base.InfoHelper.Contains("DirName"))
		{
			path = info.GetString("DirName");
		}
		string text = null;
		text = info.GetString("Name");
		return GetParentWeb(targetId, listItemId, parentId, SPResourcePath.FromDecodedUrl(path), SPResourcePath.FromDecodedUrl(text), ref guidWeb, ref guidList);
	}

	private SPWeb GetParentWeb(Guid parentWebId, Guid listItemId, Guid parentId, SPResourcePath dirName, SPResourcePath fileName, ref Guid guidWeb, ref Guid guidList)
	{
		SPWeb sPWeb = null;
		SPResourcePath sPResourcePath = null;
		if ((!base.ImportObjectManager.IsSystemObject(parentWebId, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity) || base.ImportSettings.MigrationType == SPMigrationType.Copy)
		{
			ULS.SendTraceTag(23117824u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Get the parent web by id '{0}'", new object[1] { parentWebId }));
			sPWeb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(parentWebId));
		}
		else
		{
			sPResourcePath = base.ImportObjectManager.GetTargetParentPath(listItemId, parentId);
			if (sPResourcePath != null)
			{
				ULS.SendTraceTag(23117825u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Get the parent web from the parent URL '{0}' from list item id '{1}' and parent id '{2}'", new object[3] { sPResourcePath, listItemId, parentId }));
				sPWeb = base.ImportObjectManager.GetParentWeb(sPResourcePath, typeof(SPList));
			}
			else
			{
				ULS.SendTraceTag(23117826u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Get the parent web by its source id '{0}'", new object[1] { parentWebId }));
				sPWeb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(parentWebId));
				if (sPWeb == null && dirName != null)
				{
					sPResourcePath = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(dirName);
					base.ImportObjectManager.GetParentWebIdAndListId(sPResourcePath, typeof(SPListItem), ref guidWeb, ref guidList);
					ULS.SendTraceTag(23117827u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Get the parent web with id '{0}' using the parent path '{1}'", new object[2] { guidWeb, sPResourcePath }));
					sPWeb = base.ImportObjectManager.GetWeb(guidWeb);
					if (sPWeb != null && base.ImportObjectManager.GetTargetId(parentWebId) == parentWebId && parentWebId != sPWeb.ID)
					{
						base.ImportObjectManager.MapObjectId(parentWebId, sPWeb.ID);
					}
				}
			}
		}
		if (sPWeb == null)
		{
			ULS.SendTraceTag(23117828u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to get parentWeb from passed in parent web id {0}; from list item {1} and its parent {2}; or from dir name {3} and file name {4}", parentWebId.ToString(), listItemId.ToString(), parentId.ToString(), dirName.ToString(), fileName.ToString()));
			throw new SPException(SPResource.GetString("ParentWebNotFound", SPResource.GetString("ListItemObject"), SPResourcePath.ToDecodedUrl(SPResourcePath.Concat(sPResourcePath, fileName)), parentWebId));
		}
		return sPWeb;
	}

	private SPList GetList(SPWeb parentWeb, Guid guidList)
	{
		Guid origListId = new Guid(base.InfoHelper.Info.GetString("ParentListId"));
		Guid listItemId = new Guid(base.InfoHelper.Info.GetString("Id"));
		Guid origFolderId = Guid.Empty;
		if (base.InfoHelper.Contains("ParentFolderId"))
		{
			origFolderId = new Guid(base.InfoHelper.Info.GetString("ParentFolderId"));
		}
		return GetList(origListId, origFolderId, listItemId, parentWeb, guidList);
	}

	private SPList GetList(Guid origListId, Guid origFolderId, Guid listItemId, SPWeb parentWeb, Guid guidList)
	{
		SPList sPList = null;
		if ((!base.ImportObjectManager.IsSystemObject(origListId, SPObjectType.List) && base.ImportSettings.RetainObjectIdentity) || base.ImportSettings.MigrationType == SPMigrationType.Copy)
		{
			sPList = base.ImportObjectManager.GetList(parentWeb, origListId);
		}
		else if (!guidList.Equals(Guid.Empty))
		{
			sPList = parentWeb.Lists.GetList(guidList, fetchMetadata: false);
		}
		else
		{
			string text = base.ImportObjectManager.GetTargetParentUrl(listItemId, origFolderId);
			if (text == null && base.ImportObjectManager.IsSystemObject(origListId, SPObjectType.List))
			{
				text = base.ImportObjectManager.SystemObjectMap[origListId].Url;
				try
				{
					string text2 = null;
					string text3 = base.InfoHelper.Info.GetString("FileUrl").Trim('/');
					string text4 = base.InfoHelper.Info.GetString("DirName").Trim('/');
					string value = base.InfoHelper.Info.GetString("Name").Trim('/');
					string empty = string.Empty;
					empty = (SPKillSwitch.IsActivated(new Guid("1f04028b-bc9e-4e0e-ba60-deae7a6eca58"), "04/10/2018", "UseLastIndexOfToGetWebRelUrl") ? text3.Substring(0, text3.IndexOf(value)).Trim('/') : text3.Substring(0, text3.LastIndexOf(value)).Trim('/'));
					text2 = text4.Substring(0, text4.IndexOf(empty)).Trim('/');
					if (!text2.StartsWith("/"))
					{
						text2 = "/" + text2;
					}
					text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(text, parentWeb, text2);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24933472u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to get the destination server relative url using the source web relative url. Reverting to the previously used method. Exception: {0}", ex);
					text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(text);
				}
			}
			ULS.SendTraceTag(36795404u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "ListItemSerializer.GetList: parentUrl: {0}", text);
			SPFolder sPFolder = null;
			Guid guid;
			if (text != null)
			{
				if (!text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					text = "/" + text;
				}
				string text5 = SPUtility.ConvertToServiceRelUrl(text, parentWeb.ServerRelativeUrl);
				ULS.SendTraceTag(36795405u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "ListItemSerializer.GetList: webRelativeUrl: {0}", text5);
				sPFolder = parentWeb.GetFolder(text5);
				guid = sPFolder.ParentListId;
			}
			else
			{
				guid = base.ImportObjectManager.GetTargetId(origListId);
			}
			if (guid != Guid.Empty)
			{
				sPList = base.ImportObjectManager.GetList(parentWeb, guid);
			}
		}
		if (sPList != null)
		{
			sPList.Items.AvoidUserLookupForSelect = true;
		}
		return sPList;
	}

	private static bool IsUserInfoList(SerializationInfoHelper infoHelper, out string strName)
	{
		bool result = false;
		string text = infoHelper.Info.GetString("DirName");
		if (text.EndsWith("_catalogs/users", StringComparison.OrdinalIgnoreCase))
		{
			result = true;
		}
		strName = string.Empty;
		if (infoHelper.Contains("UserLoginName"))
		{
			strName = infoHelper.Info.GetString("UserLoginName");
		}
		else if (infoHelper.Contains("GroupName"))
		{
			strName = infoHelper.Info.GetString("GroupName");
		}
		return result;
	}

	private SPListItem GetListItem(SerializationInfoHelper infoHelper, SPList list, out Guid destDocId, out bool isDeleted, out bool isIdTaken, out bool bUserInfoList, out SPResourcePath listItemPath, out int listItemId)
	{
		SPListItem sPListItem = null;
		destDocId = Guid.Empty;
		bool flag = false;
		isIdTaken = false;
		bUserInfoList = false;
		isDeleted = false;
		listItemId = 0;
		int num = int.Parse(infoHelper.Info.GetString("IntId"), CultureInfo.InvariantCulture);
		Guid objectId = new Guid(infoHelper.Info.GetString("DocId"));
		objectId = base.ImportObjectManager.GetTargetId(objectId);
		SPFileSystemObjectType fileSystemObjectType = GetFileSystemObjectType(infoHelper);
		string strName = null;
		listItemPath = null;
		bUserInfoList = infoHelper != null && IsUserInfoList(infoHelper, out strName);
		bool isListItem = true;
		if (!bUserInfoList)
		{
			if ((base.ImportObjectManager.IsSystemObject(objectId, SPObjectType.DocLibFile) || base.ImportObjectManager.IsSystemObject(objectId, SPObjectType.File) || !base.ImportSettings.RetainObjectIdentity) && list.BaseType == SPBaseType.DocumentLibrary && fileSystemObjectType != SPFileSystemObjectType.Folder)
			{
				listItemPath = GetFileUrl(infoHelper, list.ParentWeb);
			}
			if (list.BaseType == SPBaseType.DocumentLibrary || fileSystemObjectType == SPFileSystemObjectType.Folder || fileSystemObjectType == SPFileSystemObjectType.Web)
			{
				isListItem = false;
				if (base.ImportSettings.MigrationType == SPMigrationType.Copy && fileSystemObjectType == SPFileSystemObjectType.Folder)
				{
					string text = base.ImportObjectManager.SourceIdToDestUrlMap[new Guid(infoHelper.Info.GetString("DocId"))];
					listItemPath = (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ListItemSourcePathKillSwtich, "12/12/2016", "ListItemSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(text) : SPResourcePath.FromLegacyUrl(text));
				}
			}
			bool flag2 = !base.ImportObjectManager.IsSystemObject(objectId, SPObjectType.DocLibFile) && !base.ImportObjectManager.IsSystemObject(objectId, SPObjectType.File) && base.ImportSettings.RetainObjectIdentity;
			flag = base.ImportObjectManager.FindListItemAndReserveId(list.ID, objectId, list.ParentWeb.ID, num, isListItem, flag2, ref listItemPath, out destDocId, out isDeleted, out listItemId, out isIdTaken);
			if (isDeleted && !flag2)
			{
				isIdTaken = true;
			}
			if (!flag && !isIdTaken && listItemId == 0)
			{
				listItemId = num;
			}
		}
		else
		{
			listItemId = num;
			destDocId = objectId;
		}
		if (!flag && infoHelper == null)
		{
			return null;
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.DatesInUtc = true;
		if (bUserInfoList)
		{
			if (listItemId == 1073741823 || listItemId == 1073741822)
			{
				return null;
			}
			if (string.IsNullOrEmpty(strName) || listItemId > 1073741823)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Skipping list item from user info list during import. ListItemId = [{0}], Name=[{1}]. This looks like data corruption.", new object[2] { listItemId, strName }));
				return null;
			}
			sPQuery.Query = "<Where><Eq><FieldRef Name=\"Name\" /><Value Type=\"Text\">" + strName + "</Value></Eq></Where>";
		}
		else
		{
			sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"";
			sPQuery.Query = "<Where><Eq><FieldRef Name=\"ID\" /><Value Type=\"Integer\">" + listItemId.ToString(CultureInfo.InvariantCulture) + "</Value></Eq></Where>";
			sPQuery.MeetingInstanceId = -1;
		}
		sPQuery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"PermMask\"/>";
		if (list.EnableAttachments)
		{
			sPQuery.ViewFields += "<FieldRef Name=\"Attachments\"/>";
		}
		if ((list.BaseTemplate == SPListTemplateType.DocumentLibrary || list.BaseTemplate == SPListTemplateType.PictureLibrary) && fileSystemObjectType == SPFileSystemObjectType.File)
		{
			sPQuery.ViewFields += "<FieldRef Name=\"ImageHeight\"/><FieldRef Name=\"ImageWidth\"/>";
		}
		sPQuery.RowLimit = 1u;
		sPQuery.IncludeAllUserPermissions = false;
		sPQuery.IncludeMandatoryColumns = false;
		sPQuery.IndividualProperties = false;
		sPQuery.RecurrenceOrderBy = false;
		SPListItemCollection sPListItemCollection = new SPListItemCollection(list, sPQuery);
		sPListItemCollection.AvoidUserLookupForSelect = true;
		if (bUserInfoList)
		{
			if (sPListItemCollection.Count == 1)
			{
				sPListItem = new SPListItem(sPListItemCollection, 0);
				isIdTaken = false;
			}
			if (!isIdTaken && !isDeleted)
			{
				ReserveId(list.ParentWeb.Site.ID, list.ParentWeb.ID, list.ID, listItemId);
			}
		}
		else if (flag)
		{
			sPListItem = new SPListItem(sPListItemCollection, 0, listItemId);
		}
		if (sPListItem == null)
		{
			destDocId = (base.ImportSettings.RetainObjectIdentity ? objectId : Guid.NewGuid());
		}
		if (destDocId != objectId)
		{
			base.ImportObjectManager.MapObjectId(objectId, destDocId);
		}
		return sPListItem;
	}

	private SPListItem GetListItemForDelete(DeploymentObject deployObject, SPList list, out bool isDeleted, out bool bUserInfoList)
	{
		SPListItem result = null;
		bool flag = false;
		int listItemId = 0;
		isDeleted = false;
		bUserInfoList = false;
		if (!deployObject.Id.Equals(Guid.Empty) && base.ImportSettings.RetainObjectIdentity && !base.ImportObjectManager.IsSystemObject(deployObject.Id, SPObjectType.ListItem))
		{
			flag = base.ImportObjectManager.FindListItemInDatabase(list.ID, deployObject.Id, out isDeleted, out listItemId);
		}
		else
		{
			string text = null;
			string targetParentUrl = base.ImportObjectManager.GetTargetParentUrl(deployObject.Id, deployObject.ParentId);
			text = ((targetParentUrl == null) ? base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(deployObject.Url) : (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(new Guid("36787029-b759-434d-abfd-e430d1245107"), "12/09/2016", "ListItemCombinePathKillSwtich") ? SPUrlUtility.CombineUrl(targetParentUrl, Path.GetFileName(deployObject.Url)) : Path.Combine(targetParentUrl, Path.GetFileName(deployObject.Url))));
			flag = base.ImportObjectManager.FindListItemInDatabase(list.ID, text, out isDeleted, out listItemId);
		}
		if (flag)
		{
			SPQuery sPQuery = new SPQuery();
			string text2 = listItemId.ToString(CultureInfo.InvariantCulture);
			sPQuery.Query = "<Where><Eq><FieldRef Name=\"ID\" /><Value Type=\"Integer\">" + text2 + "</Value></Eq></Where>";
			sPQuery.DatesInUtc = true;
			sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"";
			sPQuery.MeetingInstanceId = -1;
			sPQuery.RowLimit = 1u;
			sPQuery.IncludeAllUserPermissions = false;
			sPQuery.IncludeMandatoryColumns = false;
			sPQuery.IndividualProperties = false;
			sPQuery.RecurrenceOrderBy = false;
			SPListItemCollection sPListItemCollection = new SPListItemCollection(list, sPQuery);
			sPListItemCollection.AvoidUserLookupForSelect = true;
			result = new SPListItem(sPListItemCollection, 0, listItemId);
		}
		return result;
	}

	protected override void DeleteObject(DeploymentObject deployObject)
	{
		Guid guidWeb = Guid.Empty;
		Guid guidList = Guid.Empty;
		SPListItem sPListItem = null;
		bool bUserInfoList = false;
		bool isDeleted = false;
		Utility.SplitUrl(deployObject.Path, out var dirName, out var leafName);
		base.ImportObjectManager.EnsureParentWebIdAndListId(deployObject);
		if (deployObject.ParentWebId != Guid.Empty)
		{
			SPWeb parentWeb = GetParentWeb(deployObject.ParentWebId, deployObject.Id, deployObject.ParentId, dirName, leafName, ref guidWeb, ref guidList);
			SPList list = GetList(deployObject.ParentId, Guid.Empty, deployObject.Id, parentWeb, guidList);
			sPListItem = GetListItemForDelete(deployObject, list, out isDeleted, out bUserInfoList);
		}
		if (sPListItem != null && !bUserInfoList && !isDeleted)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("DeletingItem"));
			sPListItem.UnrestrictedUpdate = base.ImportSettings.IsTrusted;
			try
			{
				sPListItem.Delete();
				return;
			}
			catch (SPException ex)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex.Message);
				if (base.ImportSettings.HaltOnNonfatalError)
				{
					throw;
				}
				return;
			}
		}
		if (!bUserInfoList)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", SPResource.GetString("ListItemObject"), deployObject.Id.ToString()));
		}
	}

	private void FixBrokenLookups(SPListItem listItem, SerializationInfoHelper infoHelper)
	{
		Guid key = new Guid(infoHelper.Info.GetString("ParentListId"));
		int @int = infoHelper.Info.GetInt32("IntId");
		DeploymentLookupList value = null;
		if (base.ImportObjectManager.LookupListMap.TryGetValue(key, out value))
		{
			DeploymentLookupItem value2 = null;
			if (value.Items.TryGetValue(@int, out value2))
			{
				base.ImportObjectManager.SourceIdToLookupItemMap.Add(value2.DocId, new DeploymentLookupItem(listItem.ID, listItem.ParentList.ID));
				base.ImportObjectManager.FixBrokenLookupsForListItem(value2.DocId);
			}
		}
	}

	private static bool SupportsCommentsImportExport(SPWeb web)
	{
		return web.Site.ContentDatabase.SupportsCommentsImportExport;
	}

	internal static bool SupportsActivitiesImportExport(SPWeb web)
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ActivitiesImportExport))
		{
			return web.Site.ContentDatabase.SupportsActivitiesImportExport;
		}
		return false;
	}

	private void ReserveId(Guid siteId, Guid webId, Guid listId, int itemId)
	{
		SqlSession sqlSession = base.ImportObjectManager.SqlSession;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "proc_DeplReserveNextAvailableId ";
		sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@WebId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@ListId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@ListItemId", SqlDbType.Int));
		sqlCommand.Parameters["@SiteId"].Value = siteId;
		sqlCommand.Parameters["@WebId"].Value = webId;
		sqlCommand.Parameters["@ListId"].Value = listId;
		sqlCommand.Parameters["@ListItemId"].Value = itemId;
		sqlSession.ExecuteNonQuery(sqlCommand);
	}
}
