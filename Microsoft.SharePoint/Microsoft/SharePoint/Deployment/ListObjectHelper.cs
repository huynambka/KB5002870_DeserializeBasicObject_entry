using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017A7 RID: 6055
	internal sealed class ListObjectHelper : ObjectHelper
	{
		// Token: 0x0600FB89 RID: 64393 RVA: 0x00631F70 File Offset: 0x00630170
		public ListObjectHelper(SPSite site, SqlSession sqlSession, SPDeploymentSettings settings)
			: base(site, sqlSession, settings)
		{
		}

		// Token: 0x0600FB8A RID: 64394 RVA: 0x00631F7C File Offset: 0x0063017C
		public override void RetrieveData(ExportObject exportObject)
		{
			if (exportObject.IsDeleted)
			{
				exportObject.Type = typeof(SPList);
				return;
			}
			if (!this.RetrieveDataFromDatabase(exportObject))
			{
				return;
			}
			DataRow dataRow = exportObject.DataSet.Tables[0].Rows[exportObject.DataSetRow];
			SPBaseType spbaseType = (SPBaseType)dataRow.ItemArray[8];
			SPBaseType spbaseType2 = spbaseType;
			switch (spbaseType2)
			{
			case SPBaseType.GenericList:
				break;
			case SPBaseType.DocumentLibrary:
				exportObject.Type = typeof(SPDocumentLibrary);
				return;
			default:
				if (spbaseType2 != SPBaseType.Issue)
				{
				}
				break;
			}
			exportObject.Type = typeof(SPList);
		}

		// Token: 0x0600FB8B RID: 64395 RVA: 0x00632014 File Offset: 0x00630214
		public override Guid GetParentWebId(Guid objectId)
		{
			Guid guid = Guid.Empty;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandText = "proc_DeplGetParentWebIdForList ";
				sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier)).Value = base.Site.ID;
				sqlCommand.Parameters.Add(new SqlParameter("@ListId", SqlDbType.UniqueIdentifier)).Value = objectId;
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.HasRows)
					{
						sqlDataReader.Read();
						guid = sqlDataReader.GetGuid(0);
					}
				}
			}
			return guid;
		}

		// Token: 0x0600FB8C RID: 64396 RVA: 0x006320E0 File Offset: 0x006302E0
		protected override void GetNextBatch()
		{
			using (SqlCommand nextBatchQuery = this.GetNextBatchQuery())
			{
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(nextBatchQuery))
				{
					string[] array = new string[] { "ObjectMetaData", "WebParts", "EventReceivers", "DeletedFields", "DeletedViews", "DeletedContentTypes", "UserCustomActions", "UniqueResources", "AllResources" };
					this.m_dataCache = new DataSet();
					this.m_dataCache.Locale = CultureInfo.InvariantCulture;
					this.m_dataCache.Load(sqlDataReader, LoadOption.OverwriteChanges, array);
					this.m_dataCache.Relations.Add("WebPartsRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[1].Columns[1]);
					this.m_dataCache.Relations.Add("EventReceiversRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[2].Columns[1]);
					this.m_dataCache.Relations.Add("DeletedFieldsRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[3].Columns[0]);
					this.m_dataCache.Relations.Add("DeletedViewsRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[4].Columns[0]);
					this.m_dataCache.Relations.Add("DeletedContentTypesRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[5].Columns[0]);
					this.m_dataCache.Relations.Add("UserCustomActionRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[6].Columns[1]);
					this.m_dataCache.Relations.Add("ResourcesRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[7].Columns[0]);
					DataColumn[] array2 = new DataColumn[]
					{
						this.m_dataCache.Tables[7].Columns[0],
						this.m_dataCache.Tables[7].Columns[1]
					};
					DataColumn[] array3 = new DataColumn[]
					{
						this.m_dataCache.Tables[8].Columns[0],
						this.m_dataCache.Tables[8].Columns[1]
					};
					this.m_dataCache.Relations.Add("AllResourcesRelation", array2, array3);
					this.m_currentRowCount = this.m_dataCache.Tables[0].Rows.Count;
					this.m_currentRow = 0;
				}
			}
		}

		// Token: 0x0600FB8D RID: 64397 RVA: 0x006324B8 File Offset: 0x006306B8
		protected override SqlCommand GetNextBatchQuery()
		{
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = "proc_DeplGetListData";
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@SiteId"].Value = base.Site.ID;
			sqlCommand.Parameters.Add(new SqlParameter("@LastOrdinal", SqlDbType.Int));
			sqlCommand.Parameters["@LastOrdinal"].Value = this.m_lastObjectOrdinal;
			SPExportSettings spexportSettings = base.Settings as SPExportSettings;
			bool flag = spexportSettings.ExportMethod == SPExportMethodType.ExportChanges;
			if (flag)
			{
				sqlCommand.Parameters.Add(new SqlParameter("@ChangeTimeStart", SqlDbType.DateTime));
				sqlCommand.Parameters.Add(new SqlParameter("@ChangeNumberStart", SqlDbType.Int));
				bool flag2 = spexportSettings.ExportObjects.Count == 0 || spexportSettings.ExportObjects[0].Type == SPDeploymentObjectType.Site;
				SPChangeToken spchangeToken = null;
				if (flag2)
				{
					if (spexportSettings.ExportObjects.Count > 0 && !string.IsNullOrEmpty(spexportSettings.ExportObjects[0].ExportChangeToken))
					{
						spchangeToken = new SPChangeToken(spexportSettings.ExportObjects[0].ExportChangeToken);
					}
					else if (!string.IsNullOrEmpty(spexportSettings.ExportChangeToken))
					{
						spchangeToken = new SPChangeToken(spexportSettings.ExportChangeToken);
					}
					flag = spchangeToken != null;
					sqlCommand.Parameters["@ChangeTimeStart"].Value = ((spchangeToken != null) ? spchangeToken.ChangeTime : DBNull.Value);
					sqlCommand.Parameters["@ChangeNumberStart"].Value = ((spchangeToken != null) ? spchangeToken.ChangeNumber : (spchangeToken != null));
				}
				else
				{
					sqlCommand.Parameters["@ChangeTimeStart"].Value = DBNull.Value;
					sqlCommand.Parameters["@ChangeNumberStart"].Value = DBNull.Value;
				}
				sqlCommand.Parameters.Add(new SqlParameter("@ChangeTimeEnd", SqlDbType.DateTime));
				sqlCommand.Parameters.Add(new SqlParameter("@ChangeNumberEnd", SqlDbType.Int));
				spchangeToken = new SPChangeToken(spexportSettings.CurrentChangeToken);
				sqlCommand.Parameters["@ChangeTimeEnd"].Value = spchangeToken.ChangeTime;
				sqlCommand.Parameters["@ChangeNumberEnd"].Value = spchangeToken.ChangeNumber;
			}
			sqlCommand.Parameters.Add(new SqlParameter("@IsIncremental", SqlDbType.Bit));
			sqlCommand.Parameters["@IsIncremental"].Value = flag;
			return sqlCommand;
		}
	}
}
