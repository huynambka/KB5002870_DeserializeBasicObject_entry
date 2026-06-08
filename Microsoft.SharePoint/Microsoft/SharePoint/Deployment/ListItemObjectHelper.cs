using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017A4 RID: 6052
	internal sealed class ListItemObjectHelper : ObjectHelper
	{
		// Token: 0x0600FB4D RID: 64333 RVA: 0x0062B94A File Offset: 0x00629B4A
		public ListItemObjectHelper(SPSite site, SqlSession sqlSession, SPDeploymentSettings settings, ObjectManager objManager)
			: base(site, sqlSession, settings)
		{
			this.m_objManager = objManager;
		}

		// Token: 0x0600FB4E RID: 64334 RVA: 0x0062B960 File Offset: 0x00629B60
		public override void RetrieveData(ExportObject exportObject)
		{
			if (exportObject == null)
			{
				throw new ArgumentNullException("exportObject");
			}
			if (!exportObject.IsDeleted)
			{
				this.m_ListId = exportObject.ParentId;
				ExportObjectManager exportObjectManager = this.m_objManager as ExportObjectManager;
				SPWeb web = exportObjectManager.GetWeb(exportObject.ParentWebId);
				exportObjectManager.SetNewList(web, exportObject.ParentId);
				this.RetrieveDataFromDatabase(exportObject);
			}
			exportObject.Type = typeof(SPListItem);
		}

		// Token: 0x0600FB4F RID: 64335 RVA: 0x0062B9D0 File Offset: 0x00629BD0
		protected override void GetNextBatch()
		{
			using (SqlCommand nextBatchQuery = this.GetNextBatchQuery())
			{
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(nextBatchQuery))
				{
					string[] array = new string[] { "ObjectMetaData", "FieldsTable", "MVLFields", "VersionTable", "FieldVersionTable", "MVLFieldVersion", "LinksTable", "Attachments", "EventReceivers", "UserSolutions" };
					this.m_dataCache = new DataSet();
					this.m_dataCache.Locale = CultureInfo.InvariantCulture;
					this.m_dataCache.Load(sqlDataReader, LoadOption.OverwriteChanges, array);
					this.m_dataCache.Relations.Add("ListItemRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[1].Columns[0]);
					this.m_dataCache.Relations.Add("ListItemMvlRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[2].Columns[0]);
					this.m_dataCache.Relations.Add("ListItemVersionRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[3].Columns[0]);
					DataColumn[] array2 = new DataColumn[]
					{
						this.m_dataCache.Tables[3].Columns[0],
						this.m_dataCache.Tables[3].Columns[8]
					};
					DataColumn[] array3 = new DataColumn[]
					{
						this.m_dataCache.Tables[4].Columns[0],
						this.m_dataCache.Tables[4].Columns[3]
					};
					this.m_dataCache.Relations.Add("ListItemVersionFieldVersionRelation", array2, array3);
					array3 = new DataColumn[]
					{
						this.m_dataCache.Tables[5].Columns[0],
						this.m_dataCache.Tables[5].Columns[4]
					};
					this.m_dataCache.Relations.Add("ListItemMvlVersionFieldVersionRelation", array2, array3);
					this.m_dataCache.Relations.Add("LinksRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[6].Columns[0]);
					this.m_dataCache.Relations.Add("AttachmentsRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[7].Columns[0]);
					this.m_dataCache.Relations.Add("EventReceiversRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[8].Columns[18]);
					this.m_dataCache.Relations.Add("UserSolutionRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[9].Columns[0]);
					this.m_currentRowCount = this.m_dataCache.Tables[0].Rows.Count;
					this.m_currentRow = 0;
				}
			}
		}

		// Token: 0x0600FB50 RID: 64336 RVA: 0x0062BE14 File Offset: 0x0062A014
		protected override SqlCommand GetNextBatchQuery()
		{
			ExportObjectManager exportObjectManager = this.m_objManager as ExportObjectManager;
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = (base.UseNewSproc ? "exec proc_DeplGetListItemDataForCopyJob @SiteId, @LastOrdinal, @VersionSetting, @ListId, @Columns, @IsSolutionGallery, @GetAttachments, @GetLinks, @GetEventReceivers " : "exec proc_DeplGetListItemData @SiteId, @LastOrdinal, @VersionSetting, @ListId, @Columns, @IsSolutionGallery");
			sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@SiteId"].Value = base.Site.ID;
			sqlCommand.Parameters.Add(new SqlParameter("@LastOrdinal", SqlDbType.Int));
			sqlCommand.Parameters["@LastOrdinal"].Value = this.m_lastObjectOrdinal;
			sqlCommand.Parameters.Add(new SqlParameter("@VersionSetting", SqlDbType.Int));
			sqlCommand.Parameters["@VersionSetting"].Value = (int)exportObjectManager.GetEffectiveIncludeVersions(this.m_ListId);
			sqlCommand.Parameters.Add(new SqlParameter("@ListId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@ListId"].Value = this.m_ListId;
			sqlCommand.Parameters.Add(new SqlParameter("@Columns", SqlDbType.NVarChar, -1));
			sqlCommand.Parameters["@Columns"].Value = exportObjectManager.ListFieldHelper.GenerateSqlColumnNames();
			bool flag = this.m_ListId.Equals(exportObjectManager.SolutionGalleryId);
			sqlCommand.Parameters.Add(new SqlParameter("@IsSolutionGallery", SqlDbType.Bit));
			sqlCommand.Parameters["@IsSolutionGallery"].Value = flag;
			if (base.UseNewSproc)
			{
				sqlCommand.Parameters.Add(new SqlParameter("@GetAttachments", SqlDbType.Bit));
				sqlCommand.Parameters["@GetAttachments"].Value = false;
				sqlCommand.Parameters.Add(new SqlParameter("@GetLinks", SqlDbType.Bit));
				sqlCommand.Parameters["@GetLinks"].Value = false;
				sqlCommand.Parameters.Add(new SqlParameter("@GetEventReceivers", SqlDbType.Bit));
				sqlCommand.Parameters["@GetEventReceivers"].Value = false;
			}
			return sqlCommand;
		}

		// Token: 0x04009B39 RID: 39737
		private Guid m_ListId;

		// Token: 0x04009B3A RID: 39738
		private ObjectManager m_objManager;
	}
}
