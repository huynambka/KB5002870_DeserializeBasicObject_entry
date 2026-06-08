using System;
using System.Data;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017A6 RID: 6054
	internal sealed class ListItemVersionSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FB83 RID: 64387 RVA: 0x00631AA1 File Offset: 0x0062FCA1
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (context.Context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.m_ExportContext = (ExportStreamingContext)context.Context;
			this.GetDataFromDataSet(obj, info, context);
		}

		// Token: 0x0600FB84 RID: 64388 RVA: 0x00631AE0 File Offset: 0x0062FCE0
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600FB85 RID: 64389 RVA: 0x00631AE8 File Offset: 0x0062FCE8
		internal static SPListItem AddListItemVersion(SPWeb web, SPListItem listItem, SPLoggerObject loggerObject, Guid newId, bool editHistory, bool existsInDb, bool isFirst, bool isLast, bool isDocLib, StreamingContext context, XmlElement listItemData, SerializationInfoHelper listItemInfoHelper, ref SPResourcePath listItemServerRelativeUrl, ISurrogateSelector selector, LoggerStatistics stats)
		{
			ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
			ImportObjectManager objectManager = importStreamingContext.ObjectManager;
			SPImportSettings settings = importStreamingContext.Settings;
			SPContentTypeId spcontentTypeId = default(SPContentTypeId);
			string namedStringItem = SPGlobal.GetNamedStringItem(listItemData, "ContentTypeId");
			if (namedStringItem != null)
			{
				spcontentTypeId = new SPContentTypeId(namedStringItem);
				listItem["ContentTypeId"] = spcontentTypeId;
			}
			bool flag;
			ListItemSerializer.UpdateFieldData(listItem, loggerObject, newId, out flag, spcontentTypeId, objectManager, listItemData.InnerXml);
			if (!existsInDb && flag)
			{
				existsInDb = true;
			}
			ListItemVersionSerializer.SetAuthorEditorInfo(objectManager, web, listItem, listItemData);
			bool flag2 = false;
			string text = null;
			bool flag3 = false;
			if (listItemData.HasAttribute("ModerationStatus"))
			{
				text = listItemData.GetAttribute("ModerationStatus");
				SPModerationStatusType spmoderationStatusType = (SPModerationStatusType)Enum.Parse(typeof(SPModerationStatusType), text);
				SPModerationInformation moderationInformation = listItem.ModerationInformation;
				if (moderationInformation != null)
				{
					if (!isDocLib && existsInDb && listItem.ParentList.EnableModeration)
					{
						flag3 = true;
					}
					if (!flag3)
					{
						moderationInformation.Status = spmoderationStatusType;
						if (spmoderationStatusType == SPModerationStatusType.Approved)
						{
							flag2 = true;
						}
					}
				}
			}
			bool flag4 = settings.MigrationType == SPMigrationType.Copy;
			if (isDocLib && listItem.FileSystemObjectType != SPFileSystemObjectType.Folder)
			{
				string text2 = listItemData.GetAttribute("Version");
				if (string.IsNullOrEmpty(text2))
				{
					text2 = "1.0";
				}
				ListItemSerializer.AddOrUpdateDoclibItemVersion(listItemInfoHelper, ref listItem, loggerObject, web, newId, ref listItemServerRelativeUrl, flag2, existsInDb, text2, isFirst, isLast, context, selector, stats);
			}
			else if (!existsInDb)
			{
				listItem.MigrationAddOrUpdate(true, false, newId, false, settings.SuppressAfterEvents, flag4);
			}
			else
			{
				listItem.MigrationAddOrUpdate(false, !flag3 && flag2, Guid.Empty, editHistory, settings.SuppressAfterEvents, flag4);
				if (flag3)
				{
					if (namedStringItem != null)
					{
						spcontentTypeId = new SPContentTypeId(namedStringItem);
						listItem["ContentTypeId"] = spcontentTypeId;
					}
					ListItemVersionSerializer.SetAuthorEditorInfo(objectManager, web, listItem, listItemData);
					ListItemSerializer.SetModerationStatus(listItem, text, out flag2);
					listItem.MigrationAddOrUpdate(false, flag2, Guid.Empty, false, settings.SuppressAfterEvents, flag4);
				}
			}
			return listItem;
		}

		// Token: 0x0600FB86 RID: 64390 RVA: 0x00631CC0 File Offset: 0x0062FEC0
		private static void SetAuthorEditorInfo(ImportObjectManager objectManager, SPWeb web, SPListItem listItem, XmlElement listItemData)
		{
			if (!objectManager.ShouldImportAuthorEditorInfo())
			{
				return;
			}
			listItem.ListItems.QueryInternal.DatesInUtc = true;
			bool useSecurityMappingDirectly = objectManager.ImportSettings.UseSecurityMappingDirectly;
			bool preserveDeletedUserMetadataReferences = objectManager.ImportSettings.PreserveDeletedUserMetadataReferences;
			try
			{
				if (preserveDeletedUserMetadataReferences)
				{
					int userIdFromXml = FileSerializer.GetUserIdFromXml(listItemData, "Author");
					ImportObjectManager.ImportUser importUser = objectManager.GetImportUser(userIdFromXml);
					if (importUser != null)
					{
						listItem["Author"] = new SPFieldUserValue(web, importUser.DestId, null);
					}
				}
				else
				{
					SPUser userFromXml = FileSerializer.GetUserFromXml(listItemData, objectManager.ImportSettings, web, "Author", objectManager);
					if (userFromXml != null)
					{
						listItem["Author"] = userFromXml;
					}
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(2885661U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception getting user for Author field for ListItemVersion. UseSecurityMappingDirectly = {0}. {1}", new object[]
				{
					useSecurityMappingDirectly.ToString(),
					ex.ToString()
				});
				if (!useSecurityMappingDirectly)
				{
					throw;
				}
				int userIdFromXml2 = FileSerializer.GetUserIdFromXml(listItemData, "Author");
				listItem["Author"] = new SPFieldUserValue(web, userIdFromXml2, null);
			}
			try
			{
				if (preserveDeletedUserMetadataReferences)
				{
					int userIdFromXml3 = FileSerializer.GetUserIdFromXml(listItemData, "ModifiedBy");
					ImportObjectManager.ImportUser importUser2 = objectManager.GetImportUser(userIdFromXml3);
					if (importUser2 != null)
					{
						listItem["Editor"] = new SPFieldUserValue(web, importUser2.DestId, null);
					}
				}
				else
				{
					SPUser userFromXml2 = FileSerializer.GetUserFromXml(listItemData, objectManager.ImportSettings, web, "ModifiedBy", objectManager);
					if (userFromXml2 != null)
					{
						listItem["Editor"] = userFromXml2;
					}
				}
			}
			catch (SPException ex2)
			{
				ULS.SendTraceTag(2885662U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception getting user for Editor field for ListItemVersion. UseSecurityMappingDirectly = {0}. {1}", new object[]
				{
					useSecurityMappingDirectly.ToString(),
					ex2.ToString()
				});
				if (!useSecurityMappingDirectly)
				{
					throw;
				}
				int userIdFromXml4 = FileSerializer.GetUserIdFromXml(listItemData, "ModifiedBy");
				listItem["Editor"] = new SPFieldUserValue(web, userIdFromXml4, null);
			}
			if (listItemData.HasAttribute("TimeLastModified"))
			{
				listItem["Modified"] = DateTime.Parse(listItemData.GetAttribute("TimeLastModified"), CultureInfo.InvariantCulture);
			}
			if (listItemData.HasAttribute("TimeCreated"))
			{
				listItem["Created"] = DateTime.Parse(listItemData.GetAttribute("TimeCreated"), CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x0600FB87 RID: 64391 RVA: 0x00631F00 File Offset: 0x00630100
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			ExportObject exportObject = (ExportObject)obj;
			DataRow dataRow = (DataRow)exportObject.SPObject;
			ExportStreamingContext exportStreamingContext = (ExportStreamingContext)context.Context;
			ExportObjectManager objectManager = ((ExportStreamingContext)context.Context).ObjectManager;
			SPExportSettings settings = exportStreamingContext.Settings;
			SPWeb web = objectManager.GetWeb(exportObject.ParentWebId);
			ListItemSerializer.SaveListItem(dataRow, "ListItemVersionFieldVersionRelation", "ListItemMvlVersionFieldVersionRelation", info, web, objectManager);
		}

		// Token: 0x04009B3D RID: 39741
		private const string DefaultVersion = "1.0";

		// Token: 0x04009B3E RID: 39742
		private ExportStreamingContext m_ExportContext;
	}
}
