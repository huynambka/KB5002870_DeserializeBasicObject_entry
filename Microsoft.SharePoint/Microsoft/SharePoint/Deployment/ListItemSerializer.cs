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

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017A5 RID: 6053
	internal sealed class ListItemSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FB51 RID: 64337 RVA: 0x0062C058 File Offset: 0x0062A258
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			ExportObject exportObject = obj as ExportObject;
			base.InitializeExport(info, context.Context as ExportStreamingContext);
			base.InitializeLoggerObject(SPDeploymentObjectType.ListItem, exportObject);
			SPWeb web = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
			DataRow dataRow = exportObject.DataSet.Tables[0].Rows[exportObject.DataSetRow];
			if (web == null || !SecurityCheck.OnListItemExport(base.ExportContext, dataRow.ItemArray[31]))
			{
				exportObject.IgnoreForExport = true;
				return;
			}
			if (!(dataRow.ItemArray[23] is DBNull))
			{
				SPContentTypeId spcontentTypeId = new SPContentTypeId(dataRow.ItemArray[23] as byte[]);
				if (spcontentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask) || spcontentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowHistory))
				{
					exportObject.IgnoreForExport = true;
					return;
				}
			}
			base.ExportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("ListItemImportExport", new object[]
			{
				SPResource.GetString("Exporting", new object[0]),
				(string)dataRow.ItemArray[4] + "?id=" + ((int)dataRow.ItemArray[6]).ToString(CultureInfo.InvariantCulture)
			}));
			string url = exportObject.Url;
			string text = SPUtility.ConvertToServiceRelUrl(url, web.ServerRelativeUrl);
			info.AddValue("FileUrl", text);
			int num = int.Parse(dataRow.ItemArray[27].ToString(), CultureInfo.InvariantCulture);
			if (num == 0)
			{
				info.AddValue("DocType", "File");
			}
			else if (num == 1)
			{
				info.AddValue("DocType", "Folder");
			}
			else
			{
				info.AddValue("DocType", "Unknown");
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
			string text2 = string.Empty;
			DateTime dateTime = DateTime.MinValue;
			if (web.Site.ContentDatabase.SupportsFolderComplianceTag)
			{
				object obj2 = dataRow.ItemArray[34];
				object obj3 = dataRow.ItemArray[35];
				object obj4 = dataRow.ItemArray[36];
				object obj5 = dataRow.ItemArray[37];
				if (obj2 != null && obj2 != DBNull.Value)
				{
					text2 = obj2.ToString();
					info.AddValue("ComplianceTag", text2);
				}
				if (obj3 != null && obj3 != DBNull.Value)
				{
					int num2 = (int)obj3;
					info.AddValue("ComplianceFlags", num2);
				}
				if (obj4 != null && obj4 != DBNull.Value)
				{
					int num3 = (int)obj4;
					info.AddValue("ComplianceTagUserId", num3);
				}
				if (obj5 != null && obj5 != DBNull.Value)
				{
					dateTime = (DateTime)obj5;
					info.AddValue("ComplianceTagWrittenTime", dateTime);
				}
			}
			if (ListItemSerializer.SupportsCommentsImportExport(web))
			{
				object obj6 = dataRow.ItemArray[39];
				if (obj6 != null && obj6 != DBNull.Value)
				{
					int num4 = (int)obj6;
					info.AddValue("CommentFlags", num4);
				}
			}
			ListItemSerializer.ProcessUserSolutions(dataRow, info);
			ListItemSerializer.SaveListItem(dataRow, "ListItemRelation", "ListItemMvlRelation", info, web, base.ExportObjectManager);
			Guid guid = (Guid)dataRow.ItemArray[3];
			if (base.ExportSettings.IncludeVersions > SPIncludeVersions.LastMajor || (base.ExportObjectManager.IsNonDocumentLibraryWithModeration(guid) && base.ExportObjectManager.GetEffectiveIncludeVersions(guid) > SPIncludeVersions.LastMajor))
			{
				this.GetListItemVersionsFromDataSet(exportObject, dataRow, info);
			}
			DataRow[] childRows = dataRow.GetChildRows("AttachmentsRelation");
			if (childRows.Length > 0)
			{
				info.AddValue("Attachments", childRows, typeof(SPAttachmentCollection));
			}
			if (base.ExportSettings.MigrationType != SPMigrationType.Copy)
			{
				ListItemSerializer.GetLinksFromDataSet(dataRow, info);
				ListItemSerializer.GetEventReceiversFromDataSet(dataRow, info);
			}
			if ((base.ExportSettings.MigrationType != SPMigrationType.Copy || base.ExportSettings.IsMove) && ListItemSerializer.SupportsCommentsImportExport(web))
			{
				ListItemSerializer.GetDocCommentsData(web, dataRow, info);
			}
			if ((base.ExportSettings.MigrationType != SPMigrationType.Copy || base.ExportSettings.IsMove) && ListItemSerializer.SupportsActivitiesImportExport(web))
			{
				ListItemSerializer.GetDocActivitiesData(web, dataRow, info);
			}
		}

		// Token: 0x0600FB52 RID: 64338 RVA: 0x0062C494 File Offset: 0x0062A694
		private static bool IsAuthorInfo(string field)
		{
			return field.Equals("Modified_x0020_By") || field.Equals("Last_x0020_Modified") || field.Equals("Created_x0020_By") || field.Equals("Created_x0020_Date");
		}

		// Token: 0x0600FB53 RID: 64339 RVA: 0x0062C4CC File Offset: 0x0062A6CC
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

		// Token: 0x0600FB54 RID: 64340 RVA: 0x0062C550 File Offset: 0x0062A750
		private static void ProcessUserSolutions(DataRow liData, SerializationInfo info)
		{
			DataRow[] childRows = liData.GetChildRows("UserSolutionRelation");
			if (childRows.Length > 0)
			{
				info.AddValue("UserSolutionActivated", childRows[0].ItemArray[1]);
			}
		}

		// Token: 0x0600FB55 RID: 64341 RVA: 0x0062C584 File Offset: 0x0062A784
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
					int num2 = (int)liData.ItemArray[38];
					int num3 = int.Parse(liData.ItemArray[27].ToString(), CultureInfo.InvariantCulture);
					if (num3 == 0)
					{
						info.AddValue("ETag", SPFile.BuildETag(guid2, num2, ETagFlags.fetNone));
					}
					else if (num3 == 1)
					{
						info.AddValue("ETag", SPFolder.BuildETag(guid2, num2));
					}
					else
					{
						info.AddValue("ETag", "Unknown");
					}
				}
			}
			if (childRows.Length != 0)
			{
				string text3 = childRows[0].ItemArray[4].ToString();
				info.AddValue("Version", text3);
			}
			SPContentTypeId spcontentTypeId = new SPContentTypeId(liData.ItemArray[23] as byte[]);
			info.AddValue("ContentTypeId", spcontentTypeId.ToString());
			ListItemFieldHelper listFieldHelper = objectManager.ListFieldHelper;
			ListItemFieldCollection listItemFieldCollection = new ListItemFieldCollection(listFieldHelper.ListId);
			foreach (ListItemField listItemField in listFieldHelper.Fields)
			{
				ListItemLookupField listItemLookupField = listItemField as ListItemLookupField;
				bool flag = listItemLookupField != null && listItemLookupField.IsMultiValue;
				bool flag2 = listItemLookupField != null && listItemLookupField.IsUserLookup;
				if (listItemLookupField != null && listItemLookupField.LookupListId == Guid.Empty)
				{
					listItemLookupField.LookupListId = guid;
				}
				object obj = DBNull.Value;
				int num4 = -1;
				if (!flag && childRows.Length > listItemField.Row && childRows[listItemField.Row].Table.Columns[listItemField.SqlAlias] != null)
				{
					num4 = childRows[listItemField.Row].Table.Columns[listItemField.SqlAlias].Ordinal;
				}
				if (flag)
				{
					StringBuilder stringBuilder = new StringBuilder();
					bool flag3 = true;
					bool flag4 = false;
					for (int i = 0; i < childRows2.Length; i++)
					{
						if ((Guid)childRows2[i].ItemArray[2] == listItemLookupField.Id)
						{
							object obj2 = childRows2[i].ItemArray[3];
							if (obj2 != null && !(obj2 is DBNull))
							{
								flag4 = true;
								if (!flag2)
								{
									ListItemSerializer.SaveLookupMapInfo(objectManager, listItemLookupField.LookupListId, (int)obj2);
								}
								if (flag3)
								{
									stringBuilder.AppendFormat("{0};# ", (int)obj2);
									flag3 = false;
								}
								else
								{
									stringBuilder.AppendFormat(";#{0};# ", (int)obj2);
								}
								if (flag2)
								{
									objectManager.AddUserGroupLookup((int)obj2);
								}
							}
						}
					}
					if (flag4)
					{
						obj = string.Format(CultureInfo.InvariantCulture, "{0};{1}", new object[]
						{
							stringBuilder.ToString(),
							flag2 ? "UserInfo" : listItemLookupField.LookupListId.ToString()
						});
					}
					else
					{
						obj = DBNull.Value;
					}
				}
				else if (ListItemSerializer.IsAuthorInfo(listItemField.Name) || num4 == -1)
				{
					obj = DBNull.Value;
				}
				else if (flag2)
				{
					object obj3 = childRows[listItemField.Row].ItemArray[num4];
					if (obj3 == null || obj3 is DBNull)
					{
						obj = DBNull.Value;
					}
					else
					{
						objectManager.AddUserGroupLookup((int)obj3);
						obj = string.Format(CultureInfo.InvariantCulture, "{0};{1}", new object[]
						{
							(int)obj3,
							"UserInfo"
						});
					}
				}
				else if (listItemLookupField != null && listItemLookupField.LookupListId != Guid.Empty)
				{
					if (!(childRows[listItemField.Row].ItemArray[num4] is DBNull) && childRows[listItemField.Row].ItemArray[num4] is int && (int)childRows[listItemField.Row].ItemArray[num4] != 0)
					{
						int num5 = (int)childRows[listItemField.Row].ItemArray[num4];
						ListItemSerializer.SaveLookupMapInfo(objectManager, listItemLookupField.LookupListId, num5);
						obj = string.Format(CultureInfo.InvariantCulture, "{0};{1}", new object[]
						{
							num5.ToString(CultureInfo.InvariantCulture),
							listItemLookupField.LookupListId.ToString()
						});
					}
					else
					{
						obj = DBNull.Value;
					}
				}
				else
				{
					obj = childRows[listItemField.Row].ItemArray[num4];
					if (listItemField.HasSqlColumnName2)
					{
						object obj4 = DBNull.Value;
						if (childRows.Length > listItemField.Row2 && childRows[listItemField.Row2].Table.Columns[listItemField.SqlColumnName2] != null)
						{
							obj4 = childRows[listItemField.Row2].ItemArray[childRows[listItemField.Row2].Table.Columns[listItemField.SqlColumnName2].Ordinal];
						}
						string text4 = null;
						string text5 = null;
						if (!(obj is DBNull))
						{
							text4 = string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { obj });
						}
						if (!(obj4 is DBNull))
						{
							text5 = string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { obj4 });
						}
						if (!string.IsNullOrEmpty(text4))
						{
							listItemFieldCollection.Add(new ListItemFieldValue(listItemField, text4, text5));
							continue;
						}
						listItemFieldCollection.Add(new ListItemFieldValue(listItemField, null));
						continue;
					}
				}
				if (obj is DBNull)
				{
					listItemFieldCollection.Add(new ListItemFieldValue(listItemField, null));
				}
				else if (listItemField.SqlColumnName.StartsWith("geography", StringComparison.OrdinalIgnoreCase))
				{
					if (!SPFieldGeolocation.IsSqlClrTypesAssemblyInstalled())
					{
						throw new SPException(SPResource.GetString("SqlClrTypesAssemblyNotPresentPrime", new object[] { text2 }));
					}
					string text6 = SPFieldGeolocation.ConvertHexToWellKnownText(SPUtility.HexStringFromBytes(obj as byte[]));
					listItemFieldCollection.Add(new ListItemFieldValue(listItemField, text6, null));
				}
				else
				{
					listItemFieldCollection.Add(new ListItemFieldValue(listItemField, string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { obj })));
				}
			}
			if (!(liData.ItemArray[18] is DBNull))
			{
				listItemFieldCollection.Add(new ListItemFieldValue(new ListItemField("InstanceID", string.Empty), string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { liData.ItemArray[18] }))
				{
					Id = SPBuiltInFieldId.InstanceID
				});
			}
			if (!(liData.ItemArray[9] is DBNull))
			{
				info.AddValue("Author", liData.ItemArray[9]);
				objectManager.AddUserGroupLookup((int)liData.ItemArray[9], false);
			}
			if (!(liData.ItemArray[10] is DBNull))
			{
				info.AddValue("ModifiedBy", liData.ItemArray[10]);
				objectManager.AddUserGroupLookup((int)liData.ItemArray[10], false);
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
			int num6 = (int)liData.ItemArray[15];
			info.AddValue("ModerationStatus", Enum.Parse(typeof(SPModerationStatusType), num6.ToString(CultureInfo.InvariantCulture)));
			info.AddValue("Fields", listItemFieldCollection, typeof(ListItemFieldCollection));
		}

		// Token: 0x0600FB56 RID: 64342 RVA: 0x0062CEFC File Offset: 0x0062B0FC
		private void GetListItemVersionsFromDataSet(ExportObject exportObject, DataRow listItemMetaData, SerializationInfo info)
		{
			DataRow[] childRows = listItemMetaData.GetChildRows("ListItemVersionRelation");
			Guid guid = (Guid)listItemMetaData.ItemArray[3];
			int num = (int)listItemMetaData.ItemArray[8];
			if (childRows.Length <= 1)
			{
				return;
			}
			ArrayList arrayList = new ArrayList();
			if (base.ExportObjectManager.IsNonDocumentLibraryWithModeration(guid) && base.ExportObjectManager.GetEffectiveIncludeVersions(guid) != base.ExportSettings.IncludeVersions)
			{
				ExportObject exportObject2 = null;
				for (int i = childRows.Length - 1; i >= 0; i--)
				{
					DataRow dataRow = childRows[i];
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
				foreach (DataRow dataRow2 in childRows)
				{
					ExportObject exportObject4 = new ExportObject();
					exportObject4.ParentWebId = exportObject.ParentWebId;
					exportObject4.SPObject = dataRow2;
					if (base.ExportSettings.IncludeVersions == SPIncludeVersions.LastMajorAndMinor)
					{
						int num2 = (int)dataRow2.ItemArray[8];
						if (num >= num2)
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
					int num3 = (int)childRows[childRows.Length - 1].ItemArray[8];
					if (num3 > num)
					{
						arrayList.Add(new ExportObject
						{
							ParentWebId = exportObject.ParentWebId,
							SPObject = childRows[childRows.Length - 1]
						});
					}
				}
			}
			if (arrayList.Count > 0)
			{
				info.AddValue("Versions", arrayList, typeof(SPListItemVersionCollection));
			}
		}

		// Token: 0x0600FB57 RID: 64343 RVA: 0x0062D100 File Offset: 0x0062B300
		private static void GetLinksFromDataSet(DataRow liData, SerializationInfo info)
		{
			DataRow[] childRows = liData.GetChildRows("LinksRelation");
			if (childRows.Length > 0)
			{
				ArrayList arrayList = new ArrayList();
				foreach (DataRow dataRow in childRows)
				{
					arrayList.Add(dataRow);
				}
				if (arrayList.Count > 0)
				{
					info.AddValue("Links", arrayList, typeof(SPLinkCollection));
				}
			}
		}

		// Token: 0x0600FB58 RID: 64344 RVA: 0x0062D168 File Offset: 0x0062B368
		private static void GetEventReceiversFromDataSet(DataRow liData, SerializationInfo info)
		{
			DataRow[] childRows = liData.GetChildRows("EventReceiversRelation");
			if (childRows.Length > 0)
			{
				info.AddValue("EventReceivers", childRows, typeof(SPEventReceiverDefinitionCollection));
			}
		}

		// Token: 0x0600FB59 RID: 64345 RVA: 0x0062D1A0 File Offset: 0x0062B3A0
		private static void GetDocCommentsData(SPWeb web, DataRow liData, SerializationInfo info)
		{
			Guid guid = Guid.Empty;
			if (!(liData.ItemArray[26] is DBNull))
			{
				guid = (Guid)liData.ItemArray[26];
			}
			if (guid == Guid.Empty)
			{
				ULS.SendTraceTag(34669896U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Couldn't get the doc Id.");
				return;
			}
			int num = 0;
			if (!(liData.ItemArray[40] is DBNull))
			{
				num = (int)liData.ItemArray[40];
			}
			if (num <= 0)
			{
				ULS.SendTraceTag(34669897U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "No comments to export.");
				return;
			}
			ULS.SendTraceTag(34669898U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "GetDocComments: Exporting comments, total count = {0}.", new object[] { num });
			List<CommentExportData> list = new List<CommentExportData>();
			CommentExportQuery commentExportQuery = new CommentExportQuery
			{
				DocId = guid
			};
			do
			{
				CommentExportQueryResult commentExportQueryResult = SPCommentStorage.ExportComments(web, commentExportQuery);
				commentExportQuery.SkipToken = commentExportQueryResult.SkipToken;
				list.AddRange(commentExportQueryResult.Comments);
			}
			while (!string.IsNullOrWhiteSpace(commentExportQuery.SkipToken));
			if (list.Count > 0)
			{
				info.AddValue("Comments", list, typeof(SPCommentCollection));
			}
		}

		// Token: 0x0600FB5A RID: 64346 RVA: 0x0062D2C8 File Offset: 0x0062B4C8
		internal static void GetDocActivitiesData(SPWeb web, DataRow liData, SerializationInfo info)
		{
			Guid guid = Guid.Empty;
			if (!(liData.ItemArray[26] is DBNull))
			{
				guid = (Guid)liData.ItemArray[26];
			}
			if (guid == Guid.Empty)
			{
				ULS.SendTraceTag(34964258U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "GetDocActivitiesData: Couldn't get the doc Id.");
				return;
			}
			ULS.SendTraceTag(34964259U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "GetDocActivitiesData: Attempt Exporting Activities");
			List<ActivityExportImportData> list = new List<ActivityExportImportData>();
			ActivityExportQuery activityExportQuery = new ActivityExportQuery
			{
				DocId = guid
			};
			do
			{
				ActivityExportQueryResult activityExportQueryResult = SPActivityAccessor.ExportActivities(web, activityExportQuery);
				activityExportQuery.SkipToken = activityExportQueryResult.SkipToken;
				list.AddRange(activityExportQueryResult.Activities);
			}
			while (!string.IsNullOrWhiteSpace(activityExportQuery.SkipToken));
			if (list.Count > 0)
			{
				ULS.SendTraceTag(34964288U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "GetDocActivitiesData: Exporting activities, total count = {0}.", new object[] { list.Count });
				info.AddValue("Activities", list, typeof(SPActivityCollection));
			}
		}

		// Token: 0x0600FB5B RID: 64347 RVA: 0x0062D3CC File Offset: 0x0062B5CC
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			object obj2;
			using (SPReliabilityMonitor spreliabilityMonitor = (base.ImportSettings.IsMigrationJob ? new SPReliabilityMonitor("ListItemSerializer_SetObjectData", TaggingUtilities.ReserveTag(9192291U), TaggingUtilities.ReserveTag(9192320U), TaggingUtilities.ReserveTag(9192321U), base.ImportSettings.JobId.ToString(), base.ImportSettings.SubscriptionId, null, null, SPLogType.Diagnostic, null) : null))
			{
				bool flag = base.ImportSettings.MigrationType == SPMigrationType.Copy;
				if (flag && !SPKillSwitch.IsActivated(new Guid("7ad461c8-33dd-49ed-9bdb-190b2329681a"), "01/23/2018", "DisableIsCopyFlag"))
				{
					flag = !base.ImportSettings.IsMove && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct);
				}
				if (base.HandleDelete(obj as DeploymentObject))
				{
					if (spreliabilityMonitor != null)
					{
						spreliabilityMonitor.Success(null);
					}
					obj2 = null;
				}
				else
				{
					Guid guid = new Guid(base.InfoHelper.Info.GetString("DocId"));
					if (base.ImportObjectManager.FileInfoCache.ContainsKey(guid))
					{
						SerializationInfoHelper serializationInfoHelper = base.ImportObjectManager.FileInfoCache[guid];
						base.InitializeLoggerObject(SPDeploymentObjectType.ListItem, guid, serializationInfoHelper.Info.GetString("Url"));
						if (serializationInfoHelper.Contains("FailureMessage"))
						{
							string @string = SPResource.GetString("ImportedItemFailedOnExport", new object[] { serializationInfoHelper.Info.GetString("FailureMessage") });
							base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, @string);
							if (spreliabilityMonitor != null)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16868875U), @string, null);
							}
							return null;
						}
					}
					SPListItem splistItem = null;
					try
					{
						if (base.LoggerObject == null)
						{
							base.InitializeLoggerObject(SPDeploymentObjectType.ListItem, guid, info.GetString("FileUrl"));
						}
						int num = int.Parse(info.GetString("IntId"), CultureInfo.InvariantCulture);
						SPImportObject deploymentObject = base.LoggerObject.DeploymentObject;
						if (deploymentObject != null)
						{
							deploymentObject.ListItemSourceIntId = num.ToString(CultureInfo.InvariantCulture);
						}
						bool flag2 = base.InfoHelper.Contains("EventReceivers");
						bool flag3 = base.InfoHelper.Contains("Attachments");
						bool flag4 = base.InfoHelper.Contains("Links");
						bool flag5 = base.InfoHelper.Contains("SharedWithEvents");
						if (base.ImportSettings.TotalJobRetryCount > 0 && (flag2 || flag3 || flag4 || flag5))
						{
							ULS.SendTraceTag(20807896U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Job retried but one of these flags may not have been handled if the crash point is right after this listitem got committed. hasEventReceivers: {0}; hasAttachments: {1}; hasLinks: {2}; hasSharedWithData: {3}", new object[] { flag2, flag3, flag4, flag5 });
						}
						if (base.ImportSettings.InRetryMode)
						{
							base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("IgnoringItem", new object[0]));
							ULS.SendTraceTag(20063750U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Fast skip item as we're in resume mode.");
							if (spreliabilityMonitor != null)
							{
								spreliabilityMonitor.Success(null);
							}
							return null;
						}
						Guid empty = Guid.Empty;
						Guid empty2 = Guid.Empty;
						SPWeb spweb = null;
						SPFileSystemObjectType fileSystemObjectType = ListItemSerializer.GetFileSystemObjectType(base.InfoHelper);
						spweb = this.GetParentWeb(ref empty, ref empty2);
						ULS.SendTraceTag(36795403U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "ListItemSerializer.SetObjectData: guidWeb: {0}, guidList: {1}", new object[] { empty, empty2 });
						SPList list = this.GetList(spweb, empty2);
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, "List URL: " + list.RootFolderUrl);
						if (list.BaseType == SPBaseType.DocumentLibrary && fileSystemObjectType != SPFileSystemObjectType.Folder && !base.ImportObjectManager.FileInfoCache.ContainsKey(guid))
						{
							string text = string.Format(CultureInfo.InvariantCulture, "Missing file info for list item with id {0}", new object[] { guid });
							base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, text);
							if (spreliabilityMonitor != null)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16868876U), text, null);
							}
							return null;
						}
						bool flag6 = false;
						bool flag7 = false;
						SPResourcePath spresourcePath = null;
						Guid guid2;
						bool flag8;
						int num2;
						splistItem = this.GetListItem(base.InfoHelper, list, out guid2, out flag7, out flag8, out flag6, out spresourcePath, out num2);
						bool flag9 = splistItem != null;
						if (!this.ShouldImportListItem(flag9, flag6, list, fileSystemObjectType, splistItem))
						{
							if (spreliabilityMonitor != null)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16868877U), "Should not import ListItem", null);
							}
							return flag7 ? splistItem : null;
						}
						if (!SecurityCheck.OnListItemImport(base.ImportContext, list, splistItem))
						{
							base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("AccessDenied", new object[0]));
							if (spreliabilityMonitor != null)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16868878U), SPResource.GetString("AccessDenied", new object[0]), null);
							}
							return null;
						}
						if (splistItem == null)
						{
							spresourcePath = null;
							splistItem = this.CreateListItem(base.InfoHelper, num2, spweb, list, flag8, ref spresourcePath);
							if (splistItem == null)
							{
								SPException ex = new SPException(SPResource.GetString("ListItemNotFound", new object[0]));
								base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
								if (base.ImportSettings.HaltOnNonfatalError)
								{
									throw ex;
								}
								return null;
							}
						}
						if (deploymentObject != null)
						{
							deploymentObject.ListItemTargetIntId = splistItem.ID.ToString(CultureInfo.InvariantCulture);
						}
						bool flag10 = base.InfoHelper.Contains("Versions");
						bool flag11 = false;
						SPModerationStatusType spmoderationStatusType = SPModerationStatusType.Draft;
						string text2 = null;
						if (base.InfoHelper.Contains("ModerationStatus"))
						{
							text2 = info.GetString("ModerationStatus");
							spmoderationStatusType = (SPModerationStatusType)Enum.Parse(typeof(SPModerationStatusType), text2);
							if (spmoderationStatusType == SPModerationStatusType.Approved)
							{
								flag11 = true;
							}
						}
						if (flag9 && fileSystemObjectType != SPFileSystemObjectType.Folder && list.BaseType == SPBaseType.DocumentLibrary && splistItem.File != null)
						{
							if (!FileSerializer.CheckInFile(splistItem.File, base.LoggerObject, 0, base.ImportSettings))
							{
								if (spreliabilityMonitor != null)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16868879U), "Cannot Check out the File!", null);
								}
								return null;
							}
							if (!flag10 && !this.UnPublishDocument(list, splistItem))
							{
								if (spreliabilityMonitor != null)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16868880U), "No Version Information!", null);
								}
								return null;
							}
						}
						this.FixBrokenLookups(splistItem, base.InfoHelper);
						if (!flag10)
						{
							SPContentTypeId spcontentTypeId = default(SPContentTypeId);
							if (base.InfoHelper.Contains("ContentTypeId"))
							{
								spcontentTypeId = new SPContentTypeId(info.GetString("ContentTypeId"));
								splistItem["ContentTypeId"] = spcontentTypeId;
							}
							bool flag12;
							ListItemSerializer.UpdateFieldData(splistItem, base.LoggerObject, guid2, out flag12, spcontentTypeId, base.ImportObjectManager, info.GetValue("Fields", typeof(string)));
							if (!flag9 && flag12)
							{
								flag9 = true;
							}
							if (base.InfoHelper.Contains("ThreadIndex"))
							{
								splistItem["ThreadIndex"] = info.GetString("ThreadIndex");
							}
							if (base.InfoHelper.Contains("Order"))
							{
								splistItem["Order"] = info.GetString("Order");
							}
							this.SetAuthorEditorInfo(spweb, splistItem);
							bool flag13 = false;
							splistItem.UnrestrictedUpdate = base.ImportSettings.IsTrusted;
							if (list != null && list.EnableModeration && splistItem.ModerationInformation != null)
							{
								SPModerationInformation moderationInformation = splistItem.ModerationInformation;
								bool flag14 = list.BaseType == SPBaseType.DocumentLibrary;
								if (!flag14 && flag9 && list.EnableModeration)
								{
									flag13 = !string.IsNullOrEmpty(text2);
								}
								else if (base.InfoHelper.Contains("ModerationStatus") && (base.ImportSettings.MigrationType == SPMigrationType.None || base.ImportSettings.IsMove || SPKillSwitch.IsActivated(new Guid("36700141-c681-4f51-9b9f-0c271a3353c7"), "01/19/2018", "SkipModerationForCopy")))
								{
									if (flag14 || moderationInformation.Status != spmoderationStatusType)
									{
										moderationInformation.Status = spmoderationStatusType;
									}
								}
								else if (flag9 && flag14)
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
								bool flag15 = list.BaseTemplate == SPListTemplateType.SolutionCatalog && (list.Flags & 16UL) != 0UL;
								if (flag15 && this.DoesActiveSolutionExist(base.InfoHelper, context, spweb.Site, SPResourcePath.GetDecodedUrlOrDefault(spresourcePath)))
								{
									return null;
								}
								try
								{
									ListItemSerializer.AddOrUpdateDoclibItem(base.InfoHelper, ref splistItem, base.LoggerObject, spweb, guid2, ref spresourcePath, flag11, flag9, context, selector, base.ImportSettings.Logger.Statistics);
								}
								catch (Exception ex2)
								{
									if (spreliabilityMonitor != null)
									{
										if (DeploymentLogger.IsExpectedFailure(ex2))
										{
											spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9192322U), ex2, null);
										}
										else
										{
											spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9192323U), ex2, null);
										}
									}
									base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex2, false);
									if (base.ImportSettings.HaltOnNonfatalError || DeploymentLogger.IsCatastrophicSystemError(ex2))
									{
										throw;
									}
								}
								if (!base.ImportSettings.ActivateSolutions || !base.InfoHelper.Contains("UserSolutionActivated") || !flag15)
								{
									goto IL_0A82;
								}
								base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ActivatingUserSolution", new object[] { splistItem.ID }));
								try
								{
									spweb.Site.Solutions.Add(splistItem.ID);
									goto IL_0A82;
								}
								catch (Exception ex3)
								{
									base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex3, true);
									goto IL_0A82;
								}
							}
							if (!flag9)
							{
								bool flag16 = this.SetSurveyMultipleResponses(list, true);
								splistItem.MigrationAddOrUpdate(true, flag11, guid2, false, base.ImportSettings.SuppressAfterEvents, flag);
								if (flag16)
								{
									this.SetSurveyMultipleResponses(list, false);
								}
							}
							else
							{
								splistItem.MigrationAddOrUpdate(false, flag11, Guid.Empty, false, base.ImportSettings.SuppressAfterEvents, flag);
								if (flag13)
								{
									this.SetAuthorEditorInfo(spweb, splistItem);
									ListItemSerializer.SetModerationStatus(splistItem, text2, out flag11);
									splistItem.MigrationAddOrUpdate(false, flag11, Guid.Empty, false, base.ImportSettings.SuppressAfterEvents, flag);
								}
							}
							IL_0A82:
							if (SPKillSwitch.IsActivated(new Guid("8a6e8a9b-cf62-40ca-b678-86998ab5345b"), "03/30/2018", "SetComplianceOnRootListItemMigration") && base.InfoHelper.Contains("ComplianceTag") && (base.ImportSettings.IsMove || base.ImportSettings.MigrationType == SPMigrationType.None) && !SPKillSwitch.IsActivated(new Guid("59810d81-cb2e-4809-8659-2bc4c5ec5814"), "01/16/2018", "SkipLabelForCopyJob"))
							{
								string string2 = info.GetString("ComplianceTag");
								int num3 = 0;
								int num4 = 0;
								DateTime dateTime = DateTime.MinValue;
								if (!string.IsNullOrEmpty(string2))
								{
									if (!int.TryParse(info.GetString("ComplianceFlags"), out num3))
									{
										num3 = 0;
									}
									if (!int.TryParse(info.GetString("ComplianceTagUserId"), out num4))
									{
										num4 = 0;
									}
									if (base.InfoHelper.Contains("ComplianceTagWrittenTime"))
									{
										dateTime = info.GetDateTime("ComplianceTagWrittenTime");
									}
									int num5 = ~num3;
									try
									{
										splistItem.SetListItemComplianceTagInternal(string2, num3, num4, dateTime, num5, false, false);
									}
									catch (Exception ex4)
									{
										base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex4, false);
										if (base.ImportSettings.HaltOnNonfatalError)
										{
											throw;
										}
									}
								}
							}
							if (!ListItemSerializer.SupportsCommentsImportExport(spweb) || !base.InfoHelper.Contains("CommentFlags"))
							{
								goto IL_0C8B;
							}
							string string3 = info.GetString("CommentFlags");
							int num6 = 0;
							if (string.IsNullOrEmpty(string3) || !int.TryParse(info.GetString("CommentFlags"), out num6))
							{
								goto IL_0C8B;
							}
							ULS.SendTraceTag(34669899U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "ListItemSerializer: Setting comment flags. Value = {0}", new object[] { string3 });
							try
							{
								splistItem.SetCommentFlags(num6);
								goto IL_0C8B;
							}
							catch (Exception ex5)
							{
								base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex5, false);
								if (base.ImportSettings.HaltOnWarning)
								{
									throw;
								}
								goto IL_0C8B;
							}
						}
						this.UpdateListItemVersionData(base.InfoHelper, spweb, ref splistItem, guid2, flag9, list.BaseType == SPBaseType.DocumentLibrary, ref spresourcePath, context, selector);
						if (splistItem == null)
						{
							return null;
						}
						IL_0C8B:
						if (!flag9 && list.BaseType == SPBaseType.DocumentLibrary && fileSystemObjectType != SPFileSystemObjectType.Folder)
						{
							try
							{
								if (splistItem.File == null || !splistItem.File.Exists)
								{
									if (spreliabilityMonitor != null)
									{
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16868881U), " Failed to Upload the File!", null);
									}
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
							string string4 = info.GetString("ComplianceTag");
							int num7 = 0;
							int num8 = 0;
							DateTime dateTime2 = DateTime.MinValue;
							if (!string.IsNullOrEmpty(string4))
							{
								if (!int.TryParse(info.GetString("ComplianceFlags"), out num7))
								{
									num7 = 0;
								}
								if (!int.TryParse(info.GetString("ComplianceTagUserId"), out num8))
								{
									num8 = 0;
								}
								if (base.InfoHelper.Contains("ComplianceTagWrittenTime"))
								{
									dateTime2 = info.GetDateTime("ComplianceTagWrittenTime");
								}
								int num9 = ~num7;
								try
								{
									splistItem.SetListItemComplianceTagInternal(string4, num7, num8, dateTime2, num9, false, false);
								}
								catch (Exception ex6)
								{
									base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex6, false);
									if (base.ImportSettings.HaltOnNonfatalError)
									{
										throw;
									}
								}
							}
						}
						if (flag3)
						{
							this.UpdateAttachmentsData(splistItem, info.GetString("Attachments"), context, selector);
						}
						if (flag2)
						{
							this.UpdateEventReceivers(splistItem, base.InfoHelper, context, selector);
						}
						if (spresourcePath == null)
						{
							spresourcePath = base.ImportObjectManager.CombineUrl(spweb.ServerRelativePath, splistItem.Path);
						}
						if (base.InfoHelper.Contains("Links"))
						{
							this.UpdateLinks(spresourcePath, spweb, fileSystemObjectType, info.GetString("Links"), context, selector);
						}
						if (flag5)
						{
							ArrayList arrayList = (ArrayList)info.GetValue("SharedWithEvents", typeof(ArrayList));
							SharedWithObjectSerializer.ProcessSharedWithData(spweb, splistItem, arrayList, context, selector, base.ImportSettings, base.ImportObjectManager, base.LoggerObject);
						}
						if (ListItemSerializer.SupportsCommentsImportExport(spweb) && base.InfoHelper.Contains("Comments"))
						{
							this.UpdateCommentsData(context, selector, splistItem);
						}
						if (ListItemSerializer.SupportsActivitiesImportExport(spweb) && base.InfoHelper.Contains("Activities"))
						{
							this.UpdateActivitiesData(context, selector, splistItem);
						}
						Guid guid3 = new Guid(base.InfoHelper.Info.GetString("DocId"));
						base.ImportObjectManager.MapObjectUrl(guid3, spresourcePath);
						base.ImportObjectManager.FixBrokenLinksForFile(guid3, SPResourcePath.GetDecodedUrlOrDefault(spweb.GetWebRelativeUrlFromUrl(spresourcePath, true, false)));
						if (list.BaseType == SPBaseType.DocumentLibrary && fileSystemObjectType != SPFileSystemObjectType.Folder && !base.ImportObjectManager.ShouldRetry())
						{
							this.DeleteFileInfoFromCache(base.InfoHelper);
						}
						if (flag8)
						{
							Dictionary<Guid, Dictionary<int, int>> listItemIdMap = base.ImportObjectManager.ListItemIdMap;
							Dictionary<int, int> dictionary;
							if (!listItemIdMap.TryGetValue(splistItem.ParentList.ID, out dictionary))
							{
								dictionary = new Dictionary<int, int>();
								listItemIdMap[splistItem.ParentList.ID] = dictionary;
							}
							dictionary[num] = splistItem.ID;
						}
						if (!base.ImportSettings.RetainObjectIdentity && splistItem.Fields.Contains(SPBuiltInFieldId.RelatedItems) && splistItem[SPBuiltInFieldId.RelatedItems] != null)
						{
							base.ImportObjectManager.ItemsWithRelatedItems.Add(new ImportObjectManager.RelatedItemsItemInfo
							{
								ItemId = splistItem.ID,
								ListId = splistItem.ParentList.ID,
								WebId = splistItem.Web.ID
							});
						}
						if (spreliabilityMonitor != null)
						{
							spreliabilityMonitor.Success(null);
						}
					}
					catch (UnauthorizedAccessException ex7)
					{
						SPException ex8 = new SPException(SPResource.GetString("AccessDenied", new object[0]), ex7);
						if (spreliabilityMonitor != null)
						{
							if (DeploymentLogger.IsExpectedFailure(ex8))
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9192324U), ex8, null);
							}
							else
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9192325U), ex8, null);
							}
						}
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex8, false);
						if (base.ImportSettings.HaltOnWarning)
						{
							throw ex8;
						}
						splistItem = null;
					}
					catch (Exception ex9)
					{
						if (spreliabilityMonitor != null)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17916110U), ex9, null);
						}
						throw;
					}
					if (base.ImportSettings.IsMove && splistItem != null && splistItem.File != null && splistItem.File.Exists && !this.CheckETagAndDeleteSourceFile(splistItem.File, info.GetString("ETag"), base.ImportSettings.IsCrossGeoMove))
					{
						obj2 = null;
					}
					else
					{
						obj2 = splistItem;
					}
				}
			}
			return obj2;
		}

		// Token: 0x0600FB5C RID: 64348 RVA: 0x0062E638 File Offset: 0x0062C838
		private bool CheckETagAndDeleteSourceFile(SPFile targetFile, string previousETag, bool isCrossGeoMove)
		{
			string text = string.Empty;
			bool flag = true;
			try
			{
				text = targetFile.FullUrl.Replace(Uri.UnescapeDataString(base.ImportSettings.DestinationUri.AbsoluteUri).TrimEnd(new char[] { '/' }), base.ImportObjectManager.ExportObjectRootLevelUrl.TrimEnd(new char[] { '/' }));
				if (!isCrossGeoMove)
				{
					SPListItem splistItem;
					if (!SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob"))
					{
						splistItem = base.ImportObjectManager.ExportObjectWeb.GetListItem(SPResourcePath.FromDecodedUrl(text));
					}
					else
					{
						splistItem = base.ImportObjectManager.ExportObjectWeb.GetListItem(text);
					}
					if (splistItem.ComplianceInfo.TagPolicyHold && !SPKillSwitch.IsActivated(new Guid("13c05cb8-1ec9-4432-a7bb-e0dac80c954a"), "01/16/2018", "RecyclebyRetentionDuringMove"))
					{
						splistItem.File.RecyclebyRetention(previousETag);
					}
					else
					{
						splistItem.File.Recycle(previousETag);
					}
				}
				else
				{
					new MultiGeoCopyRestApiClient(new Uri(base.ImportObjectManager.ExportObjectRootLevelUrl), new Uri(targetFile.FullUrl), null, null)
					{
						targetWebUrl = base.ImportObjectManager.exportObjectWebUrl
					}.SendRESTResquestRecycleFileWithEtag(new Uri(text), previousETag);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24699471U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "ListItemSerializer: Failed to check ETag or delete source file [{0}]. Error: {1}", new object[] { text, ex });
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, new SPException(ex.Message, -2147213290), false);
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
						ULS.SendTraceTag(25264729U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "ListItemSerializer: Failed to cleanup target file [{0}] . Error: {1}", new object[] { targetFile.Url, ex2 });
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, new SPException(ex2.Message, -2147024710), false);
					}
				}
			}
			return flag;
		}

		// Token: 0x0600FB5D RID: 64349 RVA: 0x0062E88C File Offset: 0x0062CA8C
		private bool SetSurveyMultipleResponses(SPList list, bool enable)
		{
			try
			{
				if (list != null && list.BaseType == SPBaseType.Survey && ((!list.AllowMultiResponses && enable) || (list.AllowMultiResponses && !enable)))
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Turning {0} allowing multiple responses on the list.", new object[] { enable ? "on" : "off" }));
					list.AllowMultiResponses = enable;
					list.Update(true);
					return true;
				}
			}
			catch
			{
				if (!enable)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("ListItemImporErrorUpdatingSurvey", new object[0]));
				}
			}
			return false;
		}

		// Token: 0x0600FB5E RID: 64350 RVA: 0x0062E950 File Offset: 0x0062CB50
		private bool DoesActiveSolutionExist(SerializationInfoHelper infoHelper, StreamingContext context, SPSite site, string listItemServerRelativeUrl)
		{
			ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
			ImportObjectManager objectManager = importStreamingContext.ObjectManager;
			Guid guid = new Guid(infoHelper.Info.GetString("DocId"));
			SerializationInfoHelper serializationInfoHelper = objectManager.FileInfoCache[guid];
			SPUserSolution spuserSolution = null;
			string fileName = Path.GetFileName(listItemServerRelativeUrl);
			foreach (object obj in site.Solutions)
			{
				SPUserSolution spuserSolution2 = (SPUserSolution)obj;
				if (string.Compare(fileName, spuserSolution2.Name, StringComparison.OrdinalIgnoreCase) == 0)
				{
					spuserSolution = spuserSolution2;
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("FoundActivatedUserSolution", new object[] { fileName }));
					break;
				}
			}
			if (spuserSolution == null)
			{
				return false;
			}
			string @string = serializationInfoHelper.Info.GetString("FileValue");
			FileInfo fileInfo = FileSerializer.GetFileInfo(importStreamingContext, @string);
			byte[] array;
			using (SPFileStream targetFileStream = FileSerializer.GetTargetFileStream(base.ImportSettings, fileInfo, @string, site.RootWeb, base.LoggerObject, serializationInfoHelper))
			{
				array = new byte[targetFileStream.Length];
				targetFileStream.Read(array, 0, array.Length);
			}
			string solutionSignatureFromFile = SPUserCodeService.GetSolutionSignatureFromFile(array);
			if (string.CompareOrdinal(solutionSignatureFromFile, spuserSolution.Signature) != 0)
			{
				SPException ex = new SPException(SPResource.GetString("SolutionAlreadyExists", new object[]
				{
					spuserSolution.Name,
					spuserSolution.SolutionId.ToString()
				}));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
				if (base.ImportSettings.HaltOnNonfatalError)
				{
					throw ex;
				}
			}
			return true;
		}

		// Token: 0x0600FB5F RID: 64351 RVA: 0x0062EB34 File Offset: 0x0062CD34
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
					ImportObjectManager.ImportUser importUser = base.ImportObjectManager.GetImportUser(base.InfoHelper, web, "Author");
					if (importUser != null)
					{
						listItem["Author"] = new SPFieldUserValue(web, importUser.DestId, null);
					}
				}
				else
				{
					SPUser user = base.ImportObjectManager.GetUser(base.InfoHelper, web, "Author");
					if (user != null)
					{
						listItem["Author"] = user;
					}
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(2885659U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Exception getting user for Author field. UseSecurityMappingDirectly = {0}. {1}", new object[]
				{
					useSecurityMappingDirectly.ToString(),
					ex.ToString()
				});
				if (!useSecurityMappingDirectly)
				{
					throw;
				}
				string @string = base.InfoHelper.Info.GetString("Author");
				int num = Convert.ToInt32(@string, CultureInfo.InvariantCulture);
				listItem["Author"] = new SPFieldUserValue(web, num, null);
			}
			try
			{
				if (preserveDeletedUserMetadataReferences)
				{
					ImportObjectManager.ImportUser importUser2 = base.ImportObjectManager.GetImportUser(base.InfoHelper, web, "ModifiedBy");
					if (importUser2 != null)
					{
						listItem["Editor"] = new SPFieldUserValue(web, importUser2.DestId, null);
					}
				}
				else
				{
					SPUser user2 = base.ImportObjectManager.GetUser(base.InfoHelper, web, "ModifiedBy");
					if (user2 != null)
					{
						listItem["Editor"] = user2;
					}
				}
			}
			catch (SPException ex2)
			{
				ULS.SendTraceTag(2885660U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Exception getting user for Editor field. UseSecurityMappingDirectly = {0}. {1}", new object[]
				{
					useSecurityMappingDirectly.ToString(),
					ex2.ToString()
				});
				if (!useSecurityMappingDirectly)
				{
					throw;
				}
				string string2 = base.InfoHelper.Info.GetString("ModifiedBy");
				int num2 = Convert.ToInt32(string2, CultureInfo.InvariantCulture);
				listItem["Editor"] = new SPFieldUserValue(web, num2, null);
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

		// Token: 0x0600FB60 RID: 64352 RVA: 0x0062EDD4 File Offset: 0x0062CFD4
		internal static void SetModerationStatus(SPListItem listItem, string strModStatus, out bool bIsPublish)
		{
			SPModerationStatusType spmoderationStatusType = (SPModerationStatusType)Enum.Parse(typeof(SPModerationStatusType), strModStatus);
			SPModerationInformation moderationInformation = listItem.ModerationInformation;
			if (moderationInformation != null)
			{
				moderationInformation.Status = spmoderationStatusType;
				bIsPublish = spmoderationStatusType == SPModerationStatusType.Approved;
				return;
			}
			bIsPublish = false;
		}

		// Token: 0x0600FB61 RID: 64353 RVA: 0x0062EE14 File Offset: 0x0062D014
		internal static void AddOrUpdateDoclibItem(SerializationInfoHelper infoHelper, ref SPListItem listItem, SPLoggerObject loggerObject, SPWeb web, Guid newId, ref SPResourcePath listItemServerRelativePath, bool bIsPublish, bool exists, StreamingContext context, ISurrogateSelector selector, LoggerStatistics stats)
		{
			ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
			ImportObjectManager objectManager = importStreamingContext.ObjectManager;
			Guid guid = new Guid(infoHelper.Info.GetString("DocId"));
			SerializationInfoHelper serializationInfoHelper = objectManager.FileInfoCache[guid];
			object obj = null;
			object obj2 = null;
			objectManager.MapObjectId(guid, newId);
			bool flag;
			listItem.PrepareItemForUpdate(web, true, out flag, ref bIsPublish, ref obj, ref obj2);
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			SPFile spfile = FileSerializer.CreateOrUpdateFileAndAssocData(listItem, loggerObject, web, newId, ref listItemServerRelativePath, exists, serializationInfoHelper, infoHelper, context, selector);
			stopwatch.Stop();
			stats.IncrementObjectStats(typeof(SPListItem).Name, -stopwatch.ElapsedMilliseconds, false);
			stats.IncrementObjectStats(typeof(SPFile).Name, stopwatch.ElapsedMilliseconds, false);
			if (spfile != null && listItem != null && (listItem.ID == 0 || importStreamingContext.Settings.MigrationType == SPMigrationType.Copy))
			{
				listItem = spfile.Item;
			}
			else
			{
				ULS.SendTraceTag(24699472U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "ListItemSerializer: not updating listitem. file {0}, listitem {1}, listitem.ID {2}", new object[]
				{
					spfile == null,
					listItem == null,
					listItem.ID
				});
			}
			listItem.DirtyListItemAfterUpdate(false, !exists, true, listItem.ID);
		}

		// Token: 0x0600FB62 RID: 64354 RVA: 0x0062EFF0 File Offset: 0x0062D1F0
		internal static void AddOrUpdateDoclibItemVersion(SerializationInfoHelper infoHelper, ref SPListItem listItem, SPLoggerObject loggerObject, SPWeb web, Guid newId, ref SPResourcePath listItemServerRelativePath, bool bIsPublish, bool exists, string version, bool isFirstVersion, bool isLastVersion, StreamingContext context, ISurrogateSelector selector, LoggerStatistics stats)
		{
			ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
			ImportObjectManager objectManager = importStreamingContext.ObjectManager;
			Guid guid = new Guid(infoHelper.Info.GetString("DocId"));
			SerializationInfoHelper serializationInfoHelper = objectManager.FileInfoCache[guid];
			object obj = null;
			object obj2 = null;
			if (isFirstVersion)
			{
				objectManager.MapObjectId(guid, newId);
			}
			try
			{
				bool flag;
				listItem.PrepareItemForUpdate(web, true, out flag, ref bIsPublish, ref obj, ref obj2);
			}
			catch (Exception ex)
			{
				if ((ex is NullReferenceException || ex is ArgumentOutOfRangeException) && listItem != null && web != null)
				{
					Func<SPFieldCollection, List<string>> func = delegate(SPFieldCollection fields)
					{
						List<string> list5 = new List<string>();
						foreach (object obj3 in fields)
						{
							SPField spfield = (SPField)obj3;
							string text = string.Format("{0}[{1}]", spfield.InternalName, spfield.Id);
							list5.Add(text);
						}
						list5.Sort();
						return list5;
					};
					List<string> list = func(listItem.Fields);
					SPList splist = web.Lists[listItem.ParentList.ID];
					List<string> list2 = func(splist.Fields);
					List<string> list3 = list.Except<string>(list2).ToList<string>();
					List<string> list4 = list2.Except<string>(list).ToList<string>();
					if (list3.Count != 0 || list4.Count != 0)
					{
						string @string = SPResource.GetString("ListItemFieldMismatchOnSave", new object[]
						{
							string.Join(",", list3),
							string.Join(",", list4)
						});
						ULS.SendTraceTag(24436806U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, @string);
						throw new SPException(@string, -2147213296);
					}
				}
				throw;
			}
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			SPFile spfile = FileSerializer.CreateOrUpdateFileVersion(listItem, loggerObject, web, newId, ref listItemServerRelativePath, exists, version, isFirstVersion, serializationInfoHelper, infoHelper, context, selector);
			stopwatch.Stop();
			stats.IncrementObjectStats(typeof(SPListItem).Name, -stopwatch.ElapsedMilliseconds, false);
			stats.IncrementObjectStats(typeof(SPFile).Name, stopwatch.ElapsedMilliseconds, false);
			if (spfile != null && listItem != null && (listItem.ID == 0 || importStreamingContext.Settings.MigrationType == SPMigrationType.Copy))
			{
				listItem = spfile.Item;
			}
			if (isLastVersion)
			{
				if (spfile == null)
				{
					spfile = new SPFile(web, web.GetWebRelativeUrlFromUrl(listItemServerRelativePath, true, false));
				}
				FileSerializer.UpdateFileAssocData(spfile, loggerObject, web, newId, listItemServerRelativePath, serializationInfoHelper, context, selector);
			}
			listItem.DirtyListItemAfterUpdate(false, !exists, true, listItem.ID);
		}

		// Token: 0x0600FB63 RID: 64355 RVA: 0x0062F258 File Offset: 0x0062D458
		private bool ShouldImportListItem(bool exists, bool bUserInfoList, SPList list, SPFileSystemObjectType listItemType, SPListItem listItem)
		{
			bool flag = true;
			if (bUserInfoList && !exists)
			{
				ULS.SendTraceTag(17916111U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Can't import user info list content without having the user exist in the first place.");
				flag = false;
			}
			if (exists && base.ImportSettings.UpdateVersions == SPUpdateVersions.Ignore)
			{
				if (base.ImportSettings.MigrationType == SPMigrationType.Copy && listItemType != SPFileSystemObjectType.Folder && (SPKillSwitch.IsActivated(new Guid("386ba888-df4c-45d1-ba80-bf70cb70344b"), "03/15/2018", "HandleNamingConflictMigration") || base.ImportSettings.NameConflictBehavior != SPMigrationNameConflictBehavior.Replace))
				{
					if (!this.IsListItemCreatedByPreviousJobRun(listItem))
					{
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, new SPException(SPResource.GetString("IgnoringItem", new object[0]), -2147024816), false);
						ULS.SendTraceTag(21858496U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Skip copying this object as item exists at destination.");
						flag = false;
					}
					else if (!base.ImportSettings.InRetryMode)
					{
						ULS.SendTraceTag(21858497U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Overwriting existing item that was created by the previous run before restart.");
					}
				}
				else if (!SPKillSwitch.IsActivated(new Guid("5005cddc-01bd-4d58-b42e-d7bdf1db8c84"), "01/22/2018", "ShouldImportListItemForFolderDuringMove") && (base.ImportSettings.IsMove || (base.ImportSettings.MigrationType == SPMigrationType.Copy && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct))) && listItemType == SPFileSystemObjectType.Folder)
				{
					flag = true;
				}
				else
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("IgnoringItem", new object[0]));
					ULS.SendTraceTag(21858498U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Item exists at destination.");
					flag = false;
				}
			}
			if (flag && list.AllowContentTypes && base.InfoHelper.Contains("ContentTypeId"))
			{
				SPContentTypeId spcontentTypeId = new SPContentTypeId(base.InfoHelper.Info.GetString("ContentTypeId"));
				bool flag2 = !spcontentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask) && !spcontentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowHistory);
				flag = flag2;
				if (!flag2)
				{
					ULS.SendTraceTag(17916113U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Skip importing workflow tasks since we deploy neither workflow associations for lists nor running workflows");
				}
			}
			if (flag && list.RestrictUserUpdates && !base.ImportSettings.IsTrusted && !list.UnrestrictedUpdate)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, string.Format(CultureInfo.CurrentCulture, SPResource.GetString("IgnoringItemInRestrictedList", new object[0]), new object[] { list.ID }));
				ULS.SendTraceTag(17916114U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Importing data for a restricted list is only allowed when running as a system account");
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600FB64 RID: 64356 RVA: 0x0062F4E4 File Offset: 0x0062D6E4
		private bool IsListItemCreatedByPreviousJobRun(SPListItem listItem)
		{
			if (listItem == null || base.ImportSettings.TotalJobRetryCount == 0)
			{
				return false;
			}
			try
			{
				DateTime dateTime = (DateTime)listItem["Modified"];
				if (DateTime.Parse(base.InfoHelper.Info.GetString("TimeLastModified")).Equals(dateTime))
				{
					return true;
				}
				ULS.SendTraceTag(20807897U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Found an existing file but with different modified time.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20807898U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Failed to get listitem modified date. Error: {0}", new object[] { ex.ToString() });
			}
			return false;
		}

		// Token: 0x0600FB65 RID: 64357 RVA: 0x0062F598 File Offset: 0x0062D798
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
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("UnPublish", new object[0]));
					listItem.File.TakeOffline();
				}
				catch (SPException ex)
				{
					if (ex.ErrorCode == -2130245370 || -2147024893 == ex.ErrorCode)
					{
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Document already unpublished.", new object[0]));
						return true;
					}
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
					if (base.ImportSettings.HaltOnNonfatalError)
					{
						throw;
					}
					return false;
				}
				catch (DirectoryNotFoundException)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Document already unpublished.", new object[0]));
					return true;
				}
				catch (Exception ex2)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex2, false);
					if (base.ImportSettings.HaltOnNonfatalError)
					{
						throw;
					}
					return false;
				}
				return true;
			}
			return true;
		}

		// Token: 0x0600FB66 RID: 64358 RVA: 0x0062F74C File Offset: 0x0062D94C
		private SPResourcePath GetFileUrl(SerializationInfoHelper infoHelper, SPWeb web)
		{
			Guid guid = new Guid(infoHelper.Info.GetString("DocId"));
			SerializationInfoHelper serializationInfoHelper = null;
			try
			{
				serializationInfoHelper = base.ImportObjectManager.FileInfoCache[guid];
			}
			catch (KeyNotFoundException ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Failed to lookup file info of object with id {0}", new object[] { guid });
				ULS.SendTraceTag(17916115U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text);
				throw new SPException(text, ex);
			}
			Guid guid2 = new Guid(infoHelper.Info.GetString("Id"));
			return FileSerializer.GetFilePath(serializationInfoHelper, guid2, web, base.ImportObjectManager);
		}

		// Token: 0x0600FB67 RID: 64359 RVA: 0x0062F7FC File Offset: 0x0062D9FC
		private void DeleteFileInfoFromCache(SerializationInfoHelper infoHelper)
		{
			Guid guid = new Guid(infoHelper.Info.GetString("DocId"));
			if (base.ImportObjectManager.FileInfoCache.ContainsKey(guid))
			{
				base.ImportObjectManager.FileInfoCache.Remove(guid);
			}
		}

		// Token: 0x0600FB68 RID: 64360 RVA: 0x0062F848 File Offset: 0x0062DA48
		private SPListItem CreateListItem(SerializationInfoHelper infoHelper, int listItemId, SPWeb web, SPList list, bool isIdTaken, ref SPResourcePath listItemServerRelativePath)
		{
			SPFileSystemObjectType fileSystemObjectType = ListItemSerializer.GetFileSystemObjectType(infoHelper);
			SPListItem splistItem;
			if (list.BaseType == SPBaseType.DocumentLibrary)
			{
				if (string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(listItemServerRelativePath)))
				{
					listItemServerRelativePath = this.GetFileUrl(infoHelper, web);
				}
				SPResourcePath spresourcePath = null;
				SPResourcePath spresourcePath2 = null;
				Utility.SplitUrl(listItemServerRelativePath, out spresourcePath, out spresourcePath2);
				splistItem = new SPListItem(list.GetItems(SPQuery.TrivialQuery), spresourcePath, fileSystemObjectType, spresourcePath2);
				if (!isIdTaken)
				{
					splistItem.SetIDForMigration(listItemId);
				}
			}
			else
			{
				SPResourcePath spresourcePath3 = this.GenerateFullUrl(infoHelper, web);
				SPResourcePath spresourcePath5;
				if (fileSystemObjectType == SPFileSystemObjectType.Folder)
				{
					SPResourcePath spresourcePath4 = (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ListItemSerializer.ListItemSourcePathKillSwtich, "12/12/2016", "ListItemSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(infoHelper.Info.GetString("Name")) : SPResourcePath.FromLegacyUrl(infoHelper.Info.GetString("Name")));
					splistItem = list.GetItems(SPQuery.TrivialQuery).Add(spresourcePath3, fileSystemObjectType, spresourcePath4);
					spresourcePath5 = spresourcePath4;
				}
				else
				{
					splistItem = list.GetItems(SPQuery.TrivialQuery).Add(spresourcePath3, fileSystemObjectType, null);
					splistItem.SetIDForMigration(listItemId);
					spresourcePath5 = SPResourcePath.FromDecodedUrl(string.Format(CultureInfo.InvariantCulture, "{0}_.000", new object[] { listItemId.ToString(CultureInfo.InvariantCulture) }));
				}
				if (!SPResourcePath.IsNullOrEmpty(spresourcePath5))
				{
					listItemServerRelativePath = base.ImportObjectManager.CombineUrl(spresourcePath3, spresourcePath5);
				}
			}
			return splistItem;
		}

		// Token: 0x0600FB69 RID: 64361 RVA: 0x0062F998 File Offset: 0x0062DB98
		private static SPFileSystemObjectType GetFileSystemObjectType(SerializationInfoHelper infoHelper)
		{
			SPFileSystemObjectType spfileSystemObjectType = SPFileSystemObjectType.Invalid;
			if (infoHelper.Contains("DocType"))
			{
				string @string = infoHelper.Info.GetString("DocType");
				if (@string == "Folder")
				{
					spfileSystemObjectType = SPFileSystemObjectType.Folder;
				}
				else if (@string == "File")
				{
					spfileSystemObjectType = SPFileSystemObjectType.File;
				}
			}
			return spfileSystemObjectType;
		}

		// Token: 0x0600FB6A RID: 64362 RVA: 0x0062F9E8 File Offset: 0x0062DBE8
		private SPResourcePath GenerateFullUrl(SerializationInfoHelper infoHelper, SPWeb web)
		{
			if (!infoHelper.Contains("ParentFolderId"))
			{
				SPException ex = new SPException(SPResource.GetString("ListItemNeedsParentFolderId", new object[0]));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
				throw ex;
			}
			Guid guid = new Guid(infoHelper.Info.GetString("ParentFolderId"));
			Guid guid2 = new Guid(infoHelper.Info.GetString("Id"));
			string text = base.ImportObjectManager.GetTargetParentUrl(guid2, guid);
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
			if (!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ListItemSerializer.ListItemSourcePathKillSwtich, "12/12/2016", "ListItemSourcePathKillSwtich"))
			{
				return SPResourcePath.FromLegacyUrl(text);
			}
			return SPResourcePath.FromDecodedUrl(text);
		}

		// Token: 0x0600FB6B RID: 64363 RVA: 0x0062FB50 File Offset: 0x0062DD50
		private void UpdateLinks(SPResourcePath filePath, SPWeb parentWeb, SPFileSystemObjectType listItemType, string linksXml, StreamingContext context, ISurrogateSelector selector)
		{
			if (linksXml == null)
			{
				return;
			}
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
			object obj;
			if (listItemType == SPFileSystemObjectType.Folder)
			{
				obj = parentWeb.GetFolder(filePath);
			}
			else
			{
				obj = parentWeb.GetFile(filePath);
			}
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
			{
				SPResource.GetString("Importing", new object[0]),
				SPResource.GetString("ListItemTypeLinks", new object[0])
			}));
			linkSerializer.SetObjectData(obj, serializationInfo, context, selector);
			SPLoggerObject loggerObject = base.LoggerObject;
			loggerObject.Indention -= 1;
		}

		// Token: 0x0600FB6C RID: 64364 RVA: 0x0062FC70 File Offset: 0x0062DE70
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
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("ImportingAttachments", new object[0]));
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement = (XmlElement)xmlNode;
				SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
				serializationInfo.AddValue("Attachment", xmlElement);
				serializationInfo.AddValue("SPLoggerObject", base.LoggerObject);
				attachmentsSerializer.SetObjectData(listItem, serializationInfo, context, selector);
				flag = true;
			}
			stopwatch.Stop();
			base.ImportSettings.Logger.Statistics.IncrementObjectStats(typeof(SPListItem).Name, -stopwatch.ElapsedMilliseconds, false);
			base.ImportSettings.Logger.Statistics.IncrementObjectStats(typeof(SPFile).Name, stopwatch.ElapsedMilliseconds, false);
			if (flag)
			{
				try
				{
					listItem.SystemUpdate();
				}
				catch (Exception ex)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Cannot add attachments because: {0}", new object[] { ex.Message }));
					if (base.ImportSettings.HaltOnWarning)
					{
						throw;
					}
				}
			}
			SPLoggerObject loggerObject = base.LoggerObject;
			loggerObject.Indention -= 1;
		}

		// Token: 0x0600FB6D RID: 64365 RVA: 0x0062FE74 File Offset: 0x0062E074
		private void UpdateEventReceivers(SPListItem listItem, SerializationInfoHelper infoHelper, StreamingContext context, ISurrogateSelector selector)
		{
			if (listItem == null || infoHelper == null)
			{
				return;
			}
			if (!infoHelper.Contains("EventReceivers"))
			{
				return;
			}
			string @string = infoHelper.Info.GetString("EventReceivers");
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(@string)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			EventReceiverSerializer eventReceiverSerializer = new EventReceiverSerializer();
			foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement = (XmlElement)xmlNode;
				SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
				serializationInfo.AddValue("EventReceiver", xmlElement);
				try
				{
					eventReceiverSerializer.SetObjectData(listItem, serializationInfo, context, selector);
				}
				catch (Exception ex)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Cannot update event receiver because: {0}", new object[] { ex.Message }));
					if (base.ImportSettings.HaltOnWarning)
					{
						throw;
					}
				}
			}
		}

		// Token: 0x0600FB6E RID: 64366 RVA: 0x0062FFD4 File Offset: 0x0062E1D4
		private void UpdateListItemVersionData(SerializationInfoHelper infoHelper, SPWeb web, ref SPListItem listItem, Guid newId, bool existsInDb, bool isDocLib, ref SPResourcePath listItemServerRelativePath, StreamingContext context, ISurrogateSelector selector)
		{
			string @string = infoHelper.Info.GetString("Versions");
			if (@string == null || listItem == null)
			{
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(@string)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			bool flag = true;
			bool flag2 = false;
			bool flag3 = false;
			if (!isDocLib)
			{
				bool flag4;
				FileSerializer.CheckUpdateVersion(base.ImportSettings, false, ref existsInDb, ref flag, out flag4);
				if (!flag3 && flag4)
				{
					int id = listItem.ID;
					SPList parentList = listItem.ParentList;
					listItem.Delete();
					listItem = this.CreateListItem(infoHelper, id, web, parentList, true, ref listItemServerRelativePath);
					if (listItem == null)
					{
						SPException ex = new SPException(SPResource.GetString("ListItemNotFound", new object[0]));
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
						if (base.ImportSettings.HaltOnNonfatalError)
						{
							throw ex;
						}
						return;
					}
				}
			}
			int num = 0;
			foreach (object obj in xmlDocument.FirstChild.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlDocument.FirstChild.ChildNodes.Count - 1 == num)
				{
					flag2 = true;
				}
				XmlElement xmlElement = (XmlElement)xmlNode;
				try
				{
					listItem = ListItemVersionSerializer.AddListItemVersion(web, listItem, base.LoggerObject, newId, flag3, existsInDb, flag, flag2, isDocLib, context, xmlElement, infoHelper, ref listItemServerRelativePath, selector, base.ImportSettings.Logger.Statistics);
				}
				catch (Exception ex2)
				{
					if (ex2.HResult == -2147213296)
					{
						ULS.SendTraceTag(25215010U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, ex2.Message);
						base.ImportObjectManager.SetRetryState(-2147213296);
						listItem = null;
						return;
					}
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex2, false);
					if (base.ImportSettings.HaltOnNonfatalError)
					{
						throw;
					}
				}
				existsInDb = true;
				flag = false;
				num++;
			}
			base.ImportSettings.Logger.Statistics.IncrementObjectAccumulatedVersions(typeof(SPListItem).Name, (long)num);
			ULS.SendTraceTag(17092754U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Added {0} versions of list item {1}", new object[] { num, newId });
		}

		// Token: 0x0600FB6F RID: 64367 RVA: 0x00630260 File Offset: 0x0062E460
		private void UpdateCommentsData(StreamingContext context, ISurrogateSelector selector, SPListItem listItem)
		{
			try
			{
				ListItemCommentSerializer listItemCommentSerializer = new ListItemCommentSerializer();
				listItemCommentSerializer.SetObjectData(listItem, base.InfoHelper.Info, context, selector);
			}
			catch (Exception ex)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, false);
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
		}

		// Token: 0x0600FB70 RID: 64368 RVA: 0x006302C8 File Offset: 0x0062E4C8
		private void UpdateActivitiesData(StreamingContext context, ISurrogateSelector selector, SPListItem listItem)
		{
			try
			{
				ListItemActivitySerializer listItemActivitySerializer = new ListItemActivitySerializer();
				listItemActivitySerializer.SetObjectData(listItem, base.InfoHelper.Info, context, selector);
			}
			catch (Exception ex)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, false);
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
		}

		// Token: 0x0600FB71 RID: 64369 RVA: 0x00630330 File Offset: 0x0062E530
		internal static bool UpdateFieldData(SPListItem listItem, SPLoggerObject loggerObject, ImportObjectManager objectManager, Guid docId, string fieldName, string value, string value2, Guid gFieldId, out bool bCreated, Dictionary<string, DeploymentLookupField> brokenFields)
		{
			bool flag = false;
			bCreated = false;
			if (ListItemSerializer.IsAuthorInfo(fieldName))
			{
				return false;
			}
			listItem.ListItems.QueryInternal.DatesInUtc = true;
			DeploymentLookupField deploymentLookupField;
			if (brokenFields != null && brokenFields.TryGetValue(fieldName, out deploymentLookupField) && !deploymentLookupField.IsFixed && value != null)
			{
				int num = 0;
				Guid empty = Guid.Empty;
				bool flag2 = false;
				string text = null;
				string text2 = null;
				if (ListItemSerializer.GetLookupInfoFromFieldData(value, out empty, out num, out flag2, out text, out text2))
				{
					if (flag2)
					{
						return false;
					}
					if (text2 != null)
					{
						objectManager.AddBrokenMvl(listItem, fieldName, deploymentLookupField.LookupListId, docId, flag2, text, text2);
					}
					else
					{
						objectManager.AddBrokenLookup(docId, fieldName, new ListItemLookup(listItem.ParentList.ParentWeb.ID, listItem.ParentList.ID, listItem.ID, fieldName, deploymentLookupField.LookupListId, num, flag2, text));
					}
				}
			}
			else
			{
				SPField spfield = null;
				if (gFieldId != Guid.Empty && objectManager.ImportSettings.RetainObjectIdentity)
				{
					spfield = listItem.ParentList.Fields.GetFieldById(gFieldId, false);
				}
				if (spfield == null)
				{
					spfield = listItem.ParentList.Fields.GetFieldByInternalName(fieldName, false);
				}
				if (spfield == null)
				{
					if (!string.IsNullOrEmpty(value))
					{
						objectManager.Settings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, SPResource.GetString("ImportFieldNotFound", new object[] { fieldName }));
					}
					return false;
				}
				SPFieldLookup spfieldLookup = spfield as SPFieldLookup;
				if (value == null)
				{
					try
					{
						listItem[spfield.Id] = null;
						return true;
					}
					catch (ArgumentException)
					{
						return flag;
					}
				}
				if (ImportObjectManager.IsLookupField(spfield) || spfield.Type == SPFieldType.User)
				{
					bool flag3 = spfieldLookup.AllowMultipleValues;
					int num2 = 0;
					Guid empty2 = Guid.Empty;
					bool flag4 = false;
					string text3 = null;
					string text4 = null;
					if (ListItemSerializer.GetLookupInfoFromFieldData(value, out empty2, out num2, out flag4, out text3, out text4))
					{
						int num3 = 0;
						if (!flag3 && text4 != null)
						{
							flag3 = true;
						}
						if (flag4)
						{
							string text5;
							if (!flag3)
							{
								text5 = objectManager.ResolveSingleUserId(text3);
							}
							else
							{
								text5 = objectManager.ResolveMultipleUserId(text4);
							}
							try
							{
								flag = true;
								if (!string.IsNullOrEmpty(text5))
								{
									listItem[fieldName] = text5;
								}
								else
								{
									listItem[fieldName] = listItem.GetValue(fieldName, false);
								}
								return flag;
							}
							catch (SPFieldValidationException ex)
							{
								objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, ex, false);
								if (objectManager.ImportSettings.HaltOnWarning)
								{
									throw;
								}
								return flag;
							}
						}
						bool flag5;
						if (flag3)
						{
							Guid guid = new Guid(spfieldLookup.LookupList);
							flag5 = objectManager.CheckLookupItemsExist(empty2, flag4, text3, guid, ref text4);
						}
						else
						{
							flag5 = objectManager.CheckLookupItemExists(num2, empty2, flag4, text3, new Guid(spfieldLookup.LookupList), ref num3);
						}
						if (flag5)
						{
							try
							{
								if (!flag3)
								{
									listItem[fieldName] = num3;
									flag = true;
								}
								else
								{
									listItem[fieldName] = text4;
									flag = true;
								}
								return flag;
							}
							catch (SPFieldValidationException ex2)
							{
								objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, ex2, false);
								if (objectManager.ImportSettings.HaltOnWarning)
								{
									throw;
								}
								return flag;
							}
						}
						if (flag3)
						{
							objectManager.AddBrokenMvl(listItem, fieldName, empty2, docId, flag4, text3, text4);
						}
						else
						{
							objectManager.AddBrokenLookup(docId, fieldName, new ListItemLookup(listItem.ParentList.ParentWeb.ID, listItem.ParentList.ID, listItem.ID, fieldName, empty2, num2, flag4, text3));
						}
					}
				}
				else if (spfield.Type != SPFieldType.Computed)
				{
					string text6;
					if (!string.IsNullOrEmpty(value2))
					{
						text6 = value.Replace(",", ",,") + ", " + value2;
					}
					else
					{
						text6 = value;
					}
					try
					{
						SPFieldMultiLineText spfieldMultiLineText = spfield as SPFieldMultiLineText;
						if (spfieldMultiLineText != null && spfieldMultiLineText.WikiLinking)
						{
							SPField spfield2 = listItem.Fields[spfield.Id];
							if (spfield2 == null)
							{
								throw new ArgumentException();
							}
							listItem.SetValue(null, text6, spfield2, true, true);
						}
						else
						{
							listItem[spfield.Id] = text6;
						}
						flag = true;
					}
					catch (ArgumentException)
					{
					}
					catch (SPFieldValidationException ex3)
					{
						objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, ex3, false);
						if (objectManager.ImportSettings.HaltOnWarning)
						{
							throw;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0600FB72 RID: 64370 RVA: 0x00630794 File Offset: 0x0062E994
		internal static bool UpdateFieldData(SPListItem listItem, SPLoggerObject loggerObject, Guid docId, out bool bCreated, SPContentTypeId contentTypeId, ImportObjectManager objectManager, object data)
		{
			bool flag = false;
			bCreated = false;
			if (data == null)
			{
				return flag;
			}
			Dictionary<string, DeploymentLookupField> dictionary;
			if (!objectManager.BrokenLookupMap.TryGetValue(listItem.ParentList.ID, out dictionary))
			{
				objectManager.BrokenLookupMap.TryGetValue(contentTypeId, out dictionary);
			}
			XmlTextReader xmlTextReader = null;
			XmlParserContext xmlParserContext = new XmlParserContext(null, null, null, XmlSpace.None);
			listItem.ListItems.QueryInternal.DatesInUtc = true;
			try
			{
				xmlTextReader = new XmlTextReader(data.ToString(), XmlNodeType.Element, xmlParserContext);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				while (xmlTextReader.Read())
				{
					if (xmlTextReader.IsStartElement("Field"))
					{
						string text = null;
						string text2 = null;
						string text3 = null;
						xmlTextReader.MoveToAttribute("Name");
						string value = xmlTextReader.Value;
						if (xmlTextReader.MoveToAttribute("Value"))
						{
							text = xmlTextReader.Value;
						}
						if (xmlTextReader.MoveToAttribute("Value2"))
						{
							text2 = xmlTextReader.Value;
						}
						if (xmlTextReader.MoveToAttribute("FieldId"))
						{
							text3 = xmlTextReader.Value;
						}
						Guid guid = Guid.Empty;
						if (!string.IsNullOrEmpty(text3))
						{
							try
							{
								guid = new Guid(text3);
							}
							catch
							{
							}
						}
						if (ListItemSerializer.UpdateFieldData(listItem, loggerObject, objectManager, docId, value, text, text2, guid, out bCreated, dictionary))
						{
							flag = true;
						}
					}
				}
			}
			finally
			{
				if (xmlTextReader != null)
				{
					xmlTextReader.Close();
				}
			}
			return flag;
		}

		// Token: 0x0600FB73 RID: 64371 RVA: 0x006308F0 File Offset: 0x0062EAF0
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

		// Token: 0x0600FB74 RID: 64372 RVA: 0x006309E8 File Offset: 0x0062EBE8
		private SPWeb GetParentWeb(ref Guid guidWeb, ref Guid guidList)
		{
			SerializationInfo info = base.InfoHelper.Info;
			Guid targetId = base.ImportObjectManager.GetTargetId(new Guid(info.GetString("ParentWebId")));
			Guid guid = new Guid(info.GetString("Id"));
			Guid empty = Guid.Empty;
			if (base.InfoHelper.Contains("ParentFolderId"))
			{
				empty = new Guid(base.InfoHelper.Info.GetString("ParentFolderId"));
			}
			string text = null;
			if (base.InfoHelper.Contains("DirName"))
			{
				text = info.GetString("DirName");
			}
			string @string = info.GetString("Name");
			return this.GetParentWeb(targetId, guid, empty, SPResourcePath.FromDecodedUrl(text), SPResourcePath.FromDecodedUrl(@string), ref guidWeb, ref guidList);
		}

		// Token: 0x0600FB75 RID: 64373 RVA: 0x00630AB0 File Offset: 0x0062ECB0
		private SPWeb GetParentWeb(Guid parentWebId, Guid listItemId, Guid parentId, SPResourcePath dirName, SPResourcePath fileName, ref Guid guidWeb, ref Guid guidList)
		{
			SPResourcePath spresourcePath = null;
			SPWeb spweb;
			if ((!base.ImportObjectManager.IsSystemObject(parentWebId, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity) || base.ImportSettings.MigrationType == SPMigrationType.Copy)
			{
				ULS.SendTraceTag(23117824U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Get the parent web by id '{0}'", new object[] { parentWebId }));
				spweb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(parentWebId));
			}
			else
			{
				spresourcePath = base.ImportObjectManager.GetTargetParentPath(listItemId, parentId);
				if (spresourcePath != null)
				{
					ULS.SendTraceTag(23117825U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Get the parent web from the parent URL '{0}' from list item id '{1}' and parent id '{2}'", new object[] { spresourcePath, listItemId, parentId }));
					spweb = base.ImportObjectManager.GetParentWeb(spresourcePath, typeof(SPList));
				}
				else
				{
					ULS.SendTraceTag(23117826U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Get the parent web by its source id '{0}'", new object[] { parentWebId }));
					spweb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(parentWebId));
					if (spweb == null && dirName != null)
					{
						spresourcePath = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(dirName);
						base.ImportObjectManager.GetParentWebIdAndListId(spresourcePath, typeof(SPListItem), ref guidWeb, ref guidList);
						ULS.SendTraceTag(23117827U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Get the parent web with id '{0}' using the parent path '{1}'", new object[] { guidWeb, spresourcePath }));
						spweb = base.ImportObjectManager.GetWeb(guidWeb);
						if (spweb != null && base.ImportObjectManager.GetTargetId(parentWebId) == parentWebId && parentWebId != spweb.ID)
						{
							base.ImportObjectManager.MapObjectId(parentWebId, spweb.ID);
						}
					}
				}
			}
			if (spweb == null)
			{
				ULS.SendTraceTag(23117828U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to get parentWeb from passed in parent web id {0}; from list item {1} and its parent {2}; or from dir name {3} and file name {4}", new object[]
				{
					parentWebId.ToString(),
					listItemId.ToString(),
					parentId.ToString(),
					dirName.ToString(),
					fileName.ToString()
				}));
				throw new SPException(SPResource.GetString("ParentWebNotFound", new object[]
				{
					SPResource.GetString("ListItemObject", new object[0]),
					SPResourcePath.ToDecodedUrl(SPResourcePath.Concat(spresourcePath, fileName)),
					parentWebId
				}));
			}
			return spweb;
		}

		// Token: 0x0600FB76 RID: 64374 RVA: 0x00630D80 File Offset: 0x0062EF80
		private SPList GetList(SPWeb parentWeb, Guid guidList)
		{
			Guid guid = new Guid(base.InfoHelper.Info.GetString("ParentListId"));
			Guid guid2 = new Guid(base.InfoHelper.Info.GetString("Id"));
			Guid empty = Guid.Empty;
			if (base.InfoHelper.Contains("ParentFolderId"))
			{
				empty = new Guid(base.InfoHelper.Info.GetString("ParentFolderId"));
			}
			return this.GetList(guid, empty, guid2, parentWeb, guidList);
		}

		// Token: 0x0600FB77 RID: 64375 RVA: 0x00630E04 File Offset: 0x0062F004
		private SPList GetList(Guid origListId, Guid origFolderId, Guid listItemId, SPWeb parentWeb, Guid guidList)
		{
			SPList splist = null;
			if ((!base.ImportObjectManager.IsSystemObject(origListId, SPObjectType.List) && base.ImportSettings.RetainObjectIdentity) || base.ImportSettings.MigrationType == SPMigrationType.Copy)
			{
				splist = base.ImportObjectManager.GetList(parentWeb, origListId);
			}
			else if (!guidList.Equals(Guid.Empty))
			{
				splist = parentWeb.Lists.GetList(guidList, false);
			}
			else
			{
				string text = base.ImportObjectManager.GetTargetParentUrl(listItemId, origFolderId);
				if (text == null && base.ImportObjectManager.IsSystemObject(origListId, SPObjectType.List))
				{
					text = base.ImportObjectManager.SystemObjectMap[origListId].Url;
					try
					{
						string text2 = base.InfoHelper.Info.GetString("FileUrl").Trim(new char[] { '/' });
						string text3 = base.InfoHelper.Info.GetString("DirName").Trim(new char[] { '/' });
						string text4 = base.InfoHelper.Info.GetString("Name").Trim(new char[] { '/' });
						string text5 = string.Empty;
						if (!SPKillSwitch.IsActivated(new Guid("1f04028b-bc9e-4e0e-ba60-deae7a6eca58"), "04/10/2018", "UseLastIndexOfToGetWebRelUrl"))
						{
							text5 = text2.Substring(0, text2.LastIndexOf(text4)).Trim(new char[] { '/' });
						}
						else
						{
							text5 = text2.Substring(0, text2.IndexOf(text4)).Trim(new char[] { '/' });
						}
						string text6 = text3.Substring(0, text3.IndexOf(text5)).Trim(new char[] { '/' });
						if (!text6.StartsWith("/"))
						{
							text6 = "/" + text6;
						}
						text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(text, parentWeb, text6);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(24933472U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to get the destination server relative url using the source web relative url. Reverting to the previously used method. Exception: {0}", new object[] { ex });
						text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(text);
					}
				}
				ULS.SendTraceTag(36795404U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "ListItemSerializer.GetList: parentUrl: {0}", new object[] { text });
				Guid guid;
				if (text != null)
				{
					if (!text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
					{
						text = "/" + text;
					}
					string text7 = SPUtility.ConvertToServiceRelUrl(text, parentWeb.ServerRelativeUrl);
					ULS.SendTraceTag(36795405U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "ListItemSerializer.GetList: webRelativeUrl: {0}", new object[] { text7 });
					SPFolder folder = parentWeb.GetFolder(text7);
					guid = folder.ParentListId;
				}
				else
				{
					guid = base.ImportObjectManager.GetTargetId(origListId);
				}
				if (guid != Guid.Empty)
				{
					splist = base.ImportObjectManager.GetList(parentWeb, guid);
				}
			}
			if (splist != null)
			{
				splist.Items.AvoidUserLookupForSelect = true;
			}
			return splist;
		}

		// Token: 0x0600FB78 RID: 64376 RVA: 0x00631118 File Offset: 0x0062F318
		private static bool IsUserInfoList(SerializationInfoHelper infoHelper, out string strName)
		{
			bool flag = false;
			string @string = infoHelper.Info.GetString("DirName");
			if (@string.EndsWith("_catalogs/users", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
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
			return flag;
		}

		// Token: 0x0600FB79 RID: 64377 RVA: 0x00631190 File Offset: 0x0062F390
		private SPListItem GetListItem(SerializationInfoHelper infoHelper, SPList list, out Guid destDocId, out bool isDeleted, out bool isIdTaken, out bool bUserInfoList, out SPResourcePath listItemPath, out int listItemId)
		{
			SPListItem splistItem = null;
			destDocId = Guid.Empty;
			bool flag = false;
			isIdTaken = false;
			bUserInfoList = false;
			isDeleted = false;
			listItemId = 0;
			int num = int.Parse(infoHelper.Info.GetString("IntId"), CultureInfo.InvariantCulture);
			Guid targetId = new Guid(infoHelper.Info.GetString("DocId"));
			targetId = base.ImportObjectManager.GetTargetId(targetId);
			SPFileSystemObjectType fileSystemObjectType = ListItemSerializer.GetFileSystemObjectType(infoHelper);
			string text = null;
			listItemPath = null;
			bUserInfoList = infoHelper != null && ListItemSerializer.IsUserInfoList(infoHelper, out text);
			bool flag2 = true;
			if (!bUserInfoList)
			{
				if ((base.ImportObjectManager.IsSystemObject(targetId, SPObjectType.DocLibFile) || base.ImportObjectManager.IsSystemObject(targetId, SPObjectType.File) || !base.ImportSettings.RetainObjectIdentity) && list.BaseType == SPBaseType.DocumentLibrary && fileSystemObjectType != SPFileSystemObjectType.Folder)
				{
					listItemPath = this.GetFileUrl(infoHelper, list.ParentWeb);
				}
				if (list.BaseType == SPBaseType.DocumentLibrary || fileSystemObjectType == SPFileSystemObjectType.Folder || fileSystemObjectType == SPFileSystemObjectType.Web)
				{
					flag2 = false;
					if (base.ImportSettings.MigrationType == SPMigrationType.Copy && fileSystemObjectType == SPFileSystemObjectType.Folder)
					{
						string text2 = base.ImportObjectManager.SourceIdToDestUrlMap[new Guid(infoHelper.Info.GetString("DocId"))];
						listItemPath = (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ListItemSerializer.ListItemSourcePathKillSwtich, "12/12/2016", "ListItemSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(text2) : SPResourcePath.FromLegacyUrl(text2));
					}
				}
				bool flag3 = !base.ImportObjectManager.IsSystemObject(targetId, SPObjectType.DocLibFile) && !base.ImportObjectManager.IsSystemObject(targetId, SPObjectType.File) && base.ImportSettings.RetainObjectIdentity;
				flag = base.ImportObjectManager.FindListItemAndReserveId(list.ID, targetId, list.ParentWeb.ID, num, flag2, flag3, ref listItemPath, out destDocId, out isDeleted, out listItemId, out isIdTaken);
				if (isDeleted && !flag3)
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
				destDocId = targetId;
			}
			if (!flag && infoHelper == null)
			{
				return null;
			}
			SPQuery spquery = new SPQuery();
			spquery.DatesInUtc = true;
			if (bUserInfoList)
			{
				if (listItemId == 1073741823 || listItemId == 1073741822)
				{
					return null;
				}
				if (string.IsNullOrEmpty(text) || listItemId > 1073741823)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Skipping list item from user info list during import. ListItemId = [{0}], Name=[{1}]. This looks like data corruption.", new object[] { listItemId, text }));
					return null;
				}
				spquery.Query = "<Where><Eq><FieldRef Name=\"Name\" /><Value Type=\"Text\">" + text + "</Value></Eq></Where>";
			}
			else
			{
				spquery.ViewAttributes = "Scope=\"RecursiveAll\"";
				spquery.Query = "<Where><Eq><FieldRef Name=\"ID\" /><Value Type=\"Integer\">" + listItemId.ToString(CultureInfo.InvariantCulture) + "</Value></Eq></Where>";
				spquery.MeetingInstanceId = -1;
			}
			spquery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"PermMask\"/>";
			if (list.EnableAttachments)
			{
				SPQuery spquery2 = spquery;
				spquery2.ViewFields += "<FieldRef Name=\"Attachments\"/>";
			}
			if ((list.BaseTemplate == SPListTemplateType.DocumentLibrary || list.BaseTemplate == SPListTemplateType.PictureLibrary) && fileSystemObjectType == SPFileSystemObjectType.File)
			{
				SPQuery spquery3 = spquery;
				spquery3.ViewFields += "<FieldRef Name=\"ImageHeight\"/><FieldRef Name=\"ImageWidth\"/>";
			}
			spquery.RowLimit = 1U;
			spquery.IncludeAllUserPermissions = false;
			spquery.IncludeMandatoryColumns = false;
			spquery.IndividualProperties = false;
			spquery.RecurrenceOrderBy = false;
			SPListItemCollection splistItemCollection = new SPListItemCollection(list, spquery);
			splistItemCollection.AvoidUserLookupForSelect = true;
			if (bUserInfoList)
			{
				if (splistItemCollection.Count == 1)
				{
					splistItem = new SPListItem(splistItemCollection, 0);
					isIdTaken = false;
				}
				if (!isIdTaken && !isDeleted)
				{
					this.ReserveId(list.ParentWeb.Site.ID, list.ParentWeb.ID, list.ID, listItemId);
				}
			}
			else if (flag)
			{
				splistItem = new SPListItem(splistItemCollection, 0, listItemId);
			}
			if (splistItem == null)
			{
				destDocId = (base.ImportSettings.RetainObjectIdentity ? targetId : Guid.NewGuid());
			}
			if (destDocId != targetId)
			{
				base.ImportObjectManager.MapObjectId(targetId, destDocId);
			}
			return splistItem;
		}

		// Token: 0x0600FB7A RID: 64378 RVA: 0x00631580 File Offset: 0x0062F780
		private SPListItem GetListItemForDelete(DeploymentObject deployObject, SPList list, out bool isDeleted, out bool bUserInfoList)
		{
			SPListItem splistItem = null;
			int num = 0;
			isDeleted = false;
			bUserInfoList = false;
			bool flag;
			if (!deployObject.Id.Equals(Guid.Empty) && base.ImportSettings.RetainObjectIdentity && !base.ImportObjectManager.IsSystemObject(deployObject.Id, SPObjectType.ListItem))
			{
				flag = base.ImportObjectManager.FindListItemInDatabase(list.ID, deployObject.Id, out isDeleted, out num);
			}
			else
			{
				string targetParentUrl = base.ImportObjectManager.GetTargetParentUrl(deployObject.Id, deployObject.ParentId);
				string text;
				if (targetParentUrl != null)
				{
					text = (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(new Guid("36787029-b759-434d-abfd-e430d1245107"), "12/09/2016", "ListItemCombinePathKillSwtich") ? SPUrlUtility.CombineUrl(targetParentUrl, Path.GetFileName(deployObject.Url)) : Path.Combine(targetParentUrl, Path.GetFileName(deployObject.Url)));
				}
				else
				{
					text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(deployObject.Url);
				}
				flag = base.ImportObjectManager.FindListItemInDatabase(list.ID, text, out isDeleted, out num);
			}
			if (flag)
			{
				SPQuery spquery = new SPQuery();
				string text2 = num.ToString(CultureInfo.InvariantCulture);
				spquery.Query = "<Where><Eq><FieldRef Name=\"ID\" /><Value Type=\"Integer\">" + text2 + "</Value></Eq></Where>";
				spquery.DatesInUtc = true;
				spquery.ViewAttributes = "Scope=\"RecursiveAll\"";
				spquery.MeetingInstanceId = -1;
				spquery.RowLimit = 1U;
				spquery.IncludeAllUserPermissions = false;
				spquery.IncludeMandatoryColumns = false;
				spquery.IndividualProperties = false;
				spquery.RecurrenceOrderBy = false;
				splistItem = new SPListItem(new SPListItemCollection(list, spquery)
				{
					AvoidUserLookupForSelect = true
				}, 0, num);
			}
			return splistItem;
		}

		// Token: 0x0600FB7B RID: 64379 RVA: 0x00631710 File Offset: 0x0062F910
		protected override void DeleteObject(DeploymentObject deployObject)
		{
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			SPListItem splistItem = null;
			bool flag = false;
			bool flag2 = false;
			SPResourcePath spresourcePath;
			SPResourcePath spresourcePath2;
			Utility.SplitUrl(deployObject.Path, out spresourcePath, out spresourcePath2);
			base.ImportObjectManager.EnsureParentWebIdAndListId(deployObject);
			if (deployObject.ParentWebId != Guid.Empty)
			{
				SPWeb parentWeb = this.GetParentWeb(deployObject.ParentWebId, deployObject.Id, deployObject.ParentId, spresourcePath, spresourcePath2, ref empty, ref empty2);
				SPList list = this.GetList(deployObject.ParentId, Guid.Empty, deployObject.Id, parentWeb, empty2);
				splistItem = this.GetListItemForDelete(deployObject, list, out flag2, out flag);
			}
			if (splistItem != null && !flag && !flag2)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("DeletingItem", new object[0]));
				splistItem.UnrestrictedUpdate = base.ImportSettings.IsTrusted;
				try
				{
					splistItem.Delete();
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
			if (!flag)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", new object[]
				{
					SPResource.GetString("ListItemObject", new object[0]),
					deployObject.Id.ToString()
				}));
			}
		}

		// Token: 0x0600FB7C RID: 64380 RVA: 0x00631894 File Offset: 0x0062FA94
		private void FixBrokenLookups(SPListItem listItem, SerializationInfoHelper infoHelper)
		{
			Guid guid = new Guid(infoHelper.Info.GetString("ParentListId"));
			int @int = infoHelper.Info.GetInt32("IntId");
			DeploymentLookupList deploymentLookupList = null;
			if (base.ImportObjectManager.LookupListMap.TryGetValue(guid, out deploymentLookupList))
			{
				DeploymentLookupItem deploymentLookupItem = null;
				if (deploymentLookupList.Items.TryGetValue(@int, out deploymentLookupItem))
				{
					base.ImportObjectManager.SourceIdToLookupItemMap.Add(deploymentLookupItem.DocId, new DeploymentLookupItem(listItem.ID, listItem.ParentList.ID));
					base.ImportObjectManager.FixBrokenLookupsForListItem(deploymentLookupItem.DocId);
				}
			}
		}

		// Token: 0x0600FB7D RID: 64381 RVA: 0x0063192F File Offset: 0x0062FB2F
		private static bool SupportsCommentsImportExport(SPWeb web)
		{
			return web.Site.ContentDatabase.SupportsCommentsImportExport;
		}

		// Token: 0x0600FB7E RID: 64382 RVA: 0x00631941 File Offset: 0x0062FB41
		internal static bool SupportsActivitiesImportExport(SPWeb web)
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ActivitiesImportExport) && web.Site.ContentDatabase.SupportsActivitiesImportExport;
		}

		// Token: 0x0600FB7F RID: 64383 RVA: 0x00631964 File Offset: 0x0062FB64
		private void ReserveId(Guid siteId, Guid webId, Guid listId, int itemId)
		{
			SqlSession sqlSession = base.ImportObjectManager.SqlSession;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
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

		// Token: 0x04009B3B RID: 39739
		private static Guid ListItemSourcePathKillSwtich = new Guid("3ca21a85-b593-42da-ae3b-767ac62e01a7");
	}
}
