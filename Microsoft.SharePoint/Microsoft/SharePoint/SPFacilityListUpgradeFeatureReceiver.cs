using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02003322 RID: 13090
	internal sealed class SPFacilityListUpgradeFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17009EBB RID: 40635
		// (get) Token: 0x0601EBC6 RID: 125894 RVA: 0x00A93334 File Offset: 0x00A91534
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

		// Token: 0x0601EBC7 RID: 125895 RVA: 0x00A93358 File Offset: 0x00A91558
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
				this.Log.InfoTag(2459414U, "Begin DoV2VUpgrade() [SPWeb Url=" + spweb.Url + "]");
				this.DoV2VUpgrade(spweb, feature, parameters);
				this.Log.InfoTag(2459415U, "End DoV2VUpgrade()");
				return;
			}
			if (upgradeActionName.Equals("FixupResourceGroupContentType"))
			{
				this.Log.InfoTag(2459416U, "Begin FixupResourceGroupContentType() [SPWeb Url=" + spweb.Url + "]");
				this.FixupResourceGroupContentType(spweb, feature);
				this.Log.InfoTag(2459417U, "End FixupResourceGroupContentType()");
			}
		}

		// Token: 0x0601EBC8 RID: 125896 RVA: 0x00A93434 File Offset: 0x00A91634
		private void DoV2VUpgrade(SPWeb web, SPFeature feature, IDictionary<string, string> parameters)
		{
			SPList splist = null;
			SPContentType spcontentType = null;
			foreach (object obj in web.Lists)
			{
				SPList splist2 = (SPList)obj;
				if (splist2.TemplateFeatureId == feature.DefinitionId)
				{
					spcontentType = splist2.ContentTypes[splist2.ContentTypes.BestMatch(new SPContentTypeId("0x0100f52944aa7e22473886d490a6a15ff59e02"))];
					if (spcontentType == null)
					{
						foreach (object obj2 in splist2.ContentTypes)
						{
							SPContentType spcontentType2 = (SPContentType)obj2;
							if (spcontentType2.Id.Length == 17)
							{
								spcontentType = spcontentType2;
								break;
							}
						}
					}
					if (spcontentType != null)
					{
						splist = splist2;
						break;
					}
				}
			}
			SPList listByBaseType = GroupBoardUtility.GetListByBaseType(web, (SPListTemplateType)401);
			if (splist != null && listByBaseType != null)
			{
				SPContentType spcontentType3 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.Resource)];
				SPContentType spcontentType4 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.ResourceGroup)];
				if (spcontentType3 == null || !spcontentType3.Id.IsChildOf(ContentTypeId.Resource))
				{
					spcontentType3 = Microsoft.SharePoint.Upgrade.SPUtility.AddContentTypeToList(splist, web.Site.RootWeb.ContentTypes[ContentTypeId.Resource]);
					if (spcontentType3 == null)
					{
						spcontentType3 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.Resource)];
					}
				}
				if (spcontentType4 == null || !spcontentType4.Id.IsChildOf(ContentTypeId.ResourceGroup))
				{
					spcontentType4 = Microsoft.SharePoint.Upgrade.SPUtility.AddContentTypeToList(splist, web.Site.RootWeb.ContentTypes[ContentTypeId.ResourceGroup]);
					if (spcontentType4 == null)
					{
						spcontentType4 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.ResourceGroup)];
					}
				}
				Microsoft.SharePoint.Upgrade.SPUtility.UpdateContentTypeOfListItems(splist, spcontentType, spcontentType3);
				splist.ContentTypes.Delete(spcontentType.Id);
				this.MigrateResourceGroupItemsToResourceList(splist, listByBaseType, spcontentType4);
				listByBaseType.AllowDeletion = true;
				listByBaseType.Update();
				web.Lists.Delete(listByBaseType.ID);
			}
		}

		// Token: 0x0601EBC9 RID: 125897 RVA: 0x00A9368C File Offset: 0x00A9188C
		private void FixupResourceGroupContentType(SPWeb web, SPFeature feature)
		{
			string text = "\r\n                UPDATE\r\n                    AUD\r\n                SET\r\n                    AUD.tp_ContentTypeId = @ContentTypeId\r\n                FROM\r\n\t                AllUserData AS AUD\r\n                WHERE\r\n\t                AUD.tp_SiteId = @SiteId AND\r\n\t                AUD.tp_ListId = @ListId AND EXISTS (\r\n\t\t                SELECT\r\n\t\t\t                AUDJ.tp_SiteId\r\n\t\t                FROM\r\n\t\t\t                AllUserDataJunctions AS AUDJ\r\n\t\t                WHERE\r\n\t\t\t                AUDJ.tp_SiteId = AUD.tp_SiteId AND\r\n\t\t\t                AUDJ.tp_SourceListId = AUD.tp_ListId AND\r\n\t\t\t                AUDJ.tp_fieldId = @FieldId AND\r\n\t\t\t                AUDJ.tp_ParentId = AUD.tp_ParentId AND\r\n\t\t\t                AUDJ.tp_DocId = AUD.tp_DocId\r\n\t\t                )\r\n            ";
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					SPContentType spcontentType = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.ResourceGroup)];
					if (spcontentType == null || !spcontentType.Id.IsChildOf(ContentTypeId.ResourceGroup))
					{
						spcontentType = Microsoft.SharePoint.Upgrade.SPUtility.AddContentTypeToList(splist, web.Site.RootWeb.ContentTypes[ContentTypeId.ResourceGroup]);
						if (spcontentType == null)
						{
							spcontentType = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.ResourceGroup)];
						}
					}
					using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text))
					{
						sqlCommand.CommandType = CommandType.Text;
						sqlCommand.Parameters.AddWithValue("@SiteId", web.Site.ID);
						sqlCommand.Parameters.AddWithValue("@ListId", splist.ID);
						sqlCommand.Parameters.AddWithValue("@FieldId", new Guid("A4E7B3E1-1B0A-4FFA-8426-C94D4CB8CC57"));
						sqlCommand.Parameters.AddWithValue("@ContentTypeId", spcontentType.Id.ToByteArray());
						web.Site.SqlSession.ExecuteNonQuery(sqlCommand);
						break;
					}
				}
			}
		}

		// Token: 0x0601EBCA RID: 125898 RVA: 0x00A9384C File Offset: 0x00A91A4C
		private void MigrateResourceGroupItemsToResourceList(SPList resourceList, SPList resourceGroupList, SPContentType ctypeResourceGroup)
		{
			SPBatchXmlWriter spbatchXmlWriter = null;
			string text = null;
			uint maxItemsPerThrottledOperation = resourceGroupList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
			SPQuery spquery = new SPQuery();
			spquery.RowLimit = maxItemsPerThrottledOperation;
			spquery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"Facilities\"/><FieldRef Name=\"Comment\"/><FieldRef Name=\"Author\"/><FieldRef Name=\"Created\"/><FieldRef Name=\"Editor\"/><FieldRef Name=\"Modified\"/>";
			spquery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
			try
			{
				for (;;)
				{
					spquery.ListItemCollectionPosition = ((text == null) ? null : new SPListItemCollectionPosition(text));
					SPListItemCollection items = resourceGroupList.GetItems(spquery);
					for (int i = 0; i < items.Count; i++)
					{
						SPListItem splistItem = items[i];
						if (spbatchXmlWriter == null)
						{
							spbatchXmlWriter = new SPBatchXmlWriter();
							spbatchXmlWriter.StartBatch();
						}
						spbatchXmlWriter.StartMethod("A" + Convert.ToString(i, CultureInfo.InvariantCulture));
						spbatchXmlWriter.SetList(resourceList.ID);
						spbatchXmlWriter.SetVar("Cmd", "Save");
						spbatchXmlWriter.SetVar("ID", "New");
						spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Title", splistItem["Title"]);
						spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Facilities", splistItem["Facilities"]);
						spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Description", splistItem["Comment"]);
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentType", ctypeResourceGroup.Name);
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ContentTypeId", ctypeResourceGroup.Id.ToString());
						spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Author", splistItem["Author"]);
						spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Created", splistItem["Created"]);
						spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Editor", splistItem["Editor"]);
						spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Modified", splistItem["Modified"]);
						spbatchXmlWriter.EndMethod();
						if ((i != 0 && i % 100 == 0) || i + 1 == items.Count)
						{
							spbatchXmlWriter.EndBatch();
							resourceList.ParentWeb.ProcessBatchData(spbatchXmlWriter.ToString());
							spbatchXmlWriter.Dispose();
							spbatchXmlWriter = null;
						}
					}
					if ((long)items.Count < (long)((ulong)maxItemsPerThrottledOperation))
					{
						break;
					}
					text = items.ListItemCollectionPosition.PagingInfo;
				}
			}
			finally
			{
				if (spbatchXmlWriter != null)
				{
					spbatchXmlWriter.Dispose();
				}
			}
		}

		// Token: 0x040193BC RID: 103356
		private const SPListTemplateType OLD_RESOURCE_GROUP = (SPListTemplateType)401;

		// Token: 0x040193BD RID: 103357
		private SPLog m_log;
	}
}
