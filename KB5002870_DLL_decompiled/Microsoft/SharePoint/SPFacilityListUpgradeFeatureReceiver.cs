using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPFacilityListUpgradeFeatureReceiver : SPFeatureReceiver
{
	private const SPListTemplateType OLD_RESOURCE_GROUP = (SPListTemplateType)401;

	private SPLog m_log;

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
			Log.InfoTag(2459414u, "Begin DoV2VUpgrade() [SPWeb Url=" + sPWeb.Url + "]");
			DoV2VUpgrade(sPWeb, feature, parameters);
			Log.InfoTag(2459415u, "End DoV2VUpgrade()");
		}
		else if (upgradeActionName.Equals("FixupResourceGroupContentType"))
		{
			Log.InfoTag(2459416u, "Begin FixupResourceGroupContentType() [SPWeb Url=" + sPWeb.Url + "]");
			FixupResourceGroupContentType(sPWeb, feature);
			Log.InfoTag(2459417u, "End FixupResourceGroupContentType()");
		}
	}

	private void DoV2VUpgrade(SPWeb web, SPFeature feature, IDictionary<string, string> parameters)
	{
		SPList sPList = null;
		SPContentType sPContentType = null;
		foreach (SPList list in web.Lists)
		{
			if (!(list.TemplateFeatureId == feature.DefinitionId))
			{
				continue;
			}
			sPContentType = list.ContentTypes[list.ContentTypes.BestMatch(new SPContentTypeId("0x0100f52944aa7e22473886d490a6a15ff59e02"))];
			if (sPContentType == null)
			{
				foreach (SPContentType contentType in list.ContentTypes)
				{
					if (contentType.Id.Length == 17)
					{
						sPContentType = contentType;
						break;
					}
				}
			}
			if (sPContentType != null)
			{
				sPList = list;
				break;
			}
		}
		SPList listByBaseType = GroupBoardUtility.GetListByBaseType(web, (SPListTemplateType)401);
		if (sPList == null || listByBaseType == null)
		{
			return;
		}
		SPContentType sPContentType3 = sPList.ContentTypes[sPList.ContentTypes.BestMatch(ContentTypeId.Resource)];
		SPContentType sPContentType4 = sPList.ContentTypes[sPList.ContentTypes.BestMatch(ContentTypeId.ResourceGroup)];
		if (sPContentType3 == null || !sPContentType3.Id.IsChildOf(ContentTypeId.Resource))
		{
			sPContentType3 = Microsoft.SharePoint.Upgrade.SPUtility.AddContentTypeToList(sPList, web.Site.RootWeb.ContentTypes[ContentTypeId.Resource]);
			if (sPContentType3 == null)
			{
				sPContentType3 = sPList.ContentTypes[sPList.ContentTypes.BestMatch(ContentTypeId.Resource)];
			}
		}
		if (sPContentType4 == null || !sPContentType4.Id.IsChildOf(ContentTypeId.ResourceGroup))
		{
			sPContentType4 = Microsoft.SharePoint.Upgrade.SPUtility.AddContentTypeToList(sPList, web.Site.RootWeb.ContentTypes[ContentTypeId.ResourceGroup]);
			if (sPContentType4 == null)
			{
				sPContentType4 = sPList.ContentTypes[sPList.ContentTypes.BestMatch(ContentTypeId.ResourceGroup)];
			}
		}
		Microsoft.SharePoint.Upgrade.SPUtility.UpdateContentTypeOfListItems(sPList, sPContentType, sPContentType3);
		sPList.ContentTypes.Delete(sPContentType.Id);
		MigrateResourceGroupItemsToResourceList(sPList, listByBaseType, sPContentType4);
		listByBaseType.AllowDeletion = true;
		listByBaseType.Update();
		web.Lists.Delete(listByBaseType.ID);
	}

	private void FixupResourceGroupContentType(SPWeb web, SPFeature feature)
	{
		string sqlstrCmd = "\r\n                UPDATE\r\n                    AUD\r\n                SET\r\n                    AUD.tp_ContentTypeId = @ContentTypeId\r\n                FROM\r\n\t                AllUserData AS AUD\r\n                WHERE\r\n\t                AUD.tp_SiteId = @SiteId AND\r\n\t                AUD.tp_ListId = @ListId AND EXISTS (\r\n\t\t                SELECT\r\n\t\t\t                AUDJ.tp_SiteId\r\n\t\t                FROM\r\n\t\t\t                AllUserDataJunctions AS AUDJ\r\n\t\t                WHERE\r\n\t\t\t                AUDJ.tp_SiteId = AUD.tp_SiteId AND\r\n\t\t\t                AUDJ.tp_SourceListId = AUD.tp_ListId AND\r\n\t\t\t                AUDJ.tp_fieldId = @FieldId AND\r\n\t\t\t                AUDJ.tp_ParentId = AUD.tp_ParentId AND\r\n\t\t\t                AUDJ.tp_DocId = AUD.tp_DocId\r\n\t\t                )\r\n            ";
		foreach (SPList list in web.Lists)
		{
			if (!(list.TemplateFeatureId == feature.DefinitionId))
			{
				continue;
			}
			SPContentType sPContentType = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.ResourceGroup)];
			if (sPContentType == null || !sPContentType.Id.IsChildOf(ContentTypeId.ResourceGroup))
			{
				sPContentType = Microsoft.SharePoint.Upgrade.SPUtility.AddContentTypeToList(list, web.Site.RootWeb.ContentTypes[ContentTypeId.ResourceGroup]);
				if (sPContentType == null)
				{
					sPContentType = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.ResourceGroup)];
				}
			}
			using SqlCommand sqlCommand = SPSqlCommandFactory.Make(sqlstrCmd);
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.AddWithValue("@SiteId", web.Site.ID);
			sqlCommand.Parameters.AddWithValue("@ListId", list.ID);
			sqlCommand.Parameters.AddWithValue("@FieldId", new Guid("A4E7B3E1-1B0A-4FFA-8426-C94D4CB8CC57"));
			sqlCommand.Parameters.AddWithValue("@ContentTypeId", sPContentType.Id.ToByteArray());
			web.Site.SqlSession.ExecuteNonQuery(sqlCommand);
			break;
		}
	}

	private void MigrateResourceGroupItemsToResourceList(SPList resourceList, SPList resourceGroupList, SPContentType ctypeResourceGroup)
	{
		SPBatchXmlWriter sPBatchXmlWriter = null;
		string text = null;
		uint maxItemsPerThrottledOperation = resourceGroupList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
		SPQuery sPQuery = new SPQuery();
		sPQuery.RowLimit = maxItemsPerThrottledOperation;
		sPQuery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"Facilities\"/><FieldRef Name=\"Comment\"/><FieldRef Name=\"Author\"/><FieldRef Name=\"Created\"/><FieldRef Name=\"Editor\"/><FieldRef Name=\"Modified\"/>";
		sPQuery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
		try
		{
			while (true)
			{
				sPQuery.ListItemCollectionPosition = ((text == null) ? null : new SPListItemCollectionPosition(text));
				SPListItemCollection items = resourceGroupList.GetItems(sPQuery);
				for (int i = 0; i < items.Count; i++)
				{
					SPListItem sPListItem = items[i];
					if (sPBatchXmlWriter == null)
					{
						sPBatchXmlWriter = new SPBatchXmlWriter();
						sPBatchXmlWriter.StartBatch();
					}
					sPBatchXmlWriter.StartMethod("A" + Convert.ToString(i, CultureInfo.InvariantCulture));
					sPBatchXmlWriter.SetList(resourceList.ID);
					sPBatchXmlWriter.SetVar("Cmd", "Save");
					sPBatchXmlWriter.SetVar("ID", "New");
					sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Title", sPListItem["Title"]);
					sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Facilities", sPListItem["Facilities"]);
					sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Description", sPListItem["Comment"]);
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeResourceGroup.Name);
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeResourceGroup.Id.ToString());
					sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Author", sPListItem["Author"]);
					sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Created", sPListItem["Created"]);
					sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Editor", sPListItem["Editor"]);
					sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Modified", sPListItem["Modified"]);
					sPBatchXmlWriter.EndMethod();
					if ((i != 0 && i % 100 == 0) || i + 1 == items.Count)
					{
						sPBatchXmlWriter.EndBatch();
						resourceList.ParentWeb.ProcessBatchData(sPBatchXmlWriter.ToString());
						sPBatchXmlWriter.Dispose();
						sPBatchXmlWriter = null;
					}
				}
				if (items.Count >= maxItemsPerThrottledOperation)
				{
					text = items.ListItemCollectionPosition.PagingInfo;
					continue;
				}
				break;
			}
		}
		finally
		{
			sPBatchXmlWriter?.Dispose();
		}
	}
}
