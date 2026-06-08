using System;
using System.Data;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Deployment;

internal sealed class ListItemVersionSerializer : DeploymentSerializationSurrogate
{
	private const string DefaultVersion = "1.0";

	private ExportStreamingContext m_ExportContext;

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
		m_ExportContext = (ExportStreamingContext)context.Context;
		GetDataFromDataSet(obj, info, context);
	}

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		throw new NotImplementedException();
	}

	internal static SPListItem AddListItemVersion(SPWeb web, SPListItem listItem, SPLoggerObject loggerObject, Guid newId, bool editHistory, bool existsInDb, bool isFirst, bool isLast, bool isDocLib, StreamingContext context, XmlElement listItemData, SerializationInfoHelper listItemInfoHelper, ref SPResourcePath listItemServerRelativeUrl, ISurrogateSelector selector, LoggerStatistics stats)
	{
		ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
		ImportObjectManager objectManager = importStreamingContext.ObjectManager;
		SPImportSettings settings = importStreamingContext.Settings;
		SPContentTypeId sPContentTypeId = default(SPContentTypeId);
		string namedStringItem = SPGlobal.GetNamedStringItem(listItemData, "ContentTypeId");
		if (namedStringItem != null)
		{
			sPContentTypeId = new SPContentTypeId(namedStringItem);
			listItem["ContentTypeId"] = sPContentTypeId;
		}
		ListItemSerializer.UpdateFieldData(listItem, loggerObject, newId, out var bCreated, sPContentTypeId, objectManager, listItemData.InnerXml);
		if (!existsInDb && bCreated)
		{
			existsInDb = true;
		}
		SetAuthorEditorInfo(objectManager, web, listItem, listItemData);
		bool bIsPublish = false;
		string text = null;
		bool flag = false;
		if (listItemData.HasAttribute("ModerationStatus"))
		{
			text = listItemData.GetAttribute("ModerationStatus");
			SPModerationStatusType sPModerationStatusType = (SPModerationStatusType)Enum.Parse(typeof(SPModerationStatusType), text);
			SPModerationInformation moderationInformation = listItem.ModerationInformation;
			if (moderationInformation != null)
			{
				if (!isDocLib && existsInDb && listItem.ParentList.EnableModeration)
				{
					flag = true;
				}
				if (!flag)
				{
					moderationInformation.Status = sPModerationStatusType;
					if (sPModerationStatusType == SPModerationStatusType.Approved)
					{
						bIsPublish = true;
					}
				}
			}
		}
		bool isCopy = settings.MigrationType == SPMigrationType.Copy;
		if (isDocLib && listItem.FileSystemObjectType != SPFileSystemObjectType.Folder)
		{
			string text2 = listItemData.GetAttribute("Version");
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "1.0";
			}
			ListItemSerializer.AddOrUpdateDoclibItemVersion(listItemInfoHelper, ref listItem, loggerObject, web, newId, ref listItemServerRelativeUrl, bIsPublish, existsInDb, text2, isFirst, isLast, context, selector, stats);
		}
		else if (!existsInDb)
		{
			listItem.MigrationAddOrUpdate(bAddNew: true, bIsPublish: false, newId, bNoVersion: false, settings.SuppressAfterEvents, isCopy);
		}
		else
		{
			listItem.MigrationAddOrUpdate(bAddNew: false, !flag && bIsPublish, Guid.Empty, editHistory, settings.SuppressAfterEvents, isCopy);
			if (flag)
			{
				if (namedStringItem != null)
				{
					sPContentTypeId = new SPContentTypeId(namedStringItem);
					listItem["ContentTypeId"] = sPContentTypeId;
				}
				SetAuthorEditorInfo(objectManager, web, listItem, listItemData);
				ListItemSerializer.SetModerationStatus(listItem, text, out bIsPublish);
				listItem.MigrationAddOrUpdate(bAddNew: false, bIsPublish, Guid.Empty, bNoVersion: false, settings.SuppressAfterEvents, isCopy);
			}
		}
		return listItem;
	}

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
			ULS.SendTraceTag(2885661u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception getting user for Author field for ListItemVersion. UseSecurityMappingDirectly = {0}. {1}", useSecurityMappingDirectly.ToString(), ex.ToString());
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
			ULS.SendTraceTag(2885662u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception getting user for Editor field for ListItemVersion. UseSecurityMappingDirectly = {0}. {1}", useSecurityMappingDirectly.ToString(), ex2.ToString());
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

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		ExportObject exportObject = (ExportObject)obj;
		DataRow liData = (DataRow)exportObject.SPObject;
		ExportStreamingContext exportStreamingContext = (ExportStreamingContext)context.Context;
		ExportObjectManager objectManager = ((ExportStreamingContext)context.Context).ObjectManager;
		_ = exportStreamingContext.Settings;
		SPWeb web = objectManager.GetWeb(exportObject.ParentWebId);
		ListItemSerializer.SaveListItem(liData, "ListItemVersionFieldVersionRelation", "ListItemMvlVersionFieldVersionRelation", info, web, objectManager);
	}
}
