using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001785 RID: 6021
	internal sealed class FileObjectHelper : ObjectHelper
	{
		// Token: 0x0600F9A7 RID: 63911 RVA: 0x0061A6CC File Offset: 0x006188CC
		public FileObjectHelper(SPSite site, SqlSession sqlSession, SPDeploymentSettings settings)
			: base(site, sqlSession, settings)
		{
		}

		// Token: 0x0600F9A8 RID: 63912 RVA: 0x0061A6D7 File Offset: 0x006188D7
		public override void RetrieveData(ExportObject exportObject)
		{
			if (exportObject == null)
			{
				throw new ArgumentNullException("exportObject");
			}
			if (!exportObject.IsDeleted)
			{
				this.RetrieveDataFromDatabase(exportObject);
			}
			exportObject.Type = typeof(SPFile);
		}

		// Token: 0x0600F9A9 RID: 63913 RVA: 0x0061A708 File Offset: 0x00618908
		protected override void GetNextBatch()
		{
			using (SqlCommand nextBatchQuery = this.GetNextBatchQuery())
			{
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(nextBatchQuery))
				{
					string[] array = new string[] { "ObjectMetaData", "DocsTable", "FileVersions", "WebPart", "Personalizations", "LinksTable", "WebPartVersion", "DocVersionEvents" };
					this.m_dataCache = new DataSet();
					this.m_dataCache.Locale = CultureInfo.InvariantCulture;
					this.m_dataCache.Load(sqlDataReader, LoadOption.OverwriteChanges, array);
					this.m_dataCache.Relations.Add("FileDocsRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[1].Columns[0]);
					this.m_dataCache.Relations.Add("FileVersionRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[2].Columns[0]);
					this.m_dataCache.Relations.Add("WebPartRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[3].Columns[35]);
					this.m_dataCache.Relations.Add("PersonalizationsRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[4].Columns[1]);
					this.m_dataCache.Relations.Add("FileLinksRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[5].Columns[0]);
					DataColumn[] array2 = new DataColumn[]
					{
						this.m_dataCache.Tables[2].Columns[0],
						this.m_dataCache.Tables[2].Columns[1]
					};
					DataColumn[] array3 = new DataColumn[]
					{
						this.m_dataCache.Tables[6].Columns[35],
						this.m_dataCache.Tables[6].Columns[37]
					};
					this.m_dataCache.Relations.Add("WebPartVersionRelation", array2, array3);
					if (base.Site.ContentDatabase.SupportsDocVersionEventsImportExport)
					{
						this.m_dataCache.Relations.Add("FileVersionEventsRelation", this.m_dataCache.Tables[0].Columns[0], this.m_dataCache.Tables[7].Columns[0]);
					}
					this.m_currentRowCount = this.m_dataCache.Tables[0].Rows.Count;
					this.m_currentRow = 0;
				}
			}
		}

		// Token: 0x0600F9AA RID: 63914 RVA: 0x0061AA9C File Offset: 0x00618C9C
		protected override SqlCommand GetNextBatchQuery()
		{
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = (base.UseNewSproc ? "exec proc_DeplGetFileDataForCopyJob @SiteId, @LastOrdinal, @VersionSetting, @GetWebParts, @GetLinks, @GetVersionEvents" : "exec proc_DeplGetFileData @SiteId, @LastOrdinal, @VersionSetting");
			sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@SiteId"].Value = base.Site.ID;
			sqlCommand.Parameters.Add(new SqlParameter("@LastOrdinal", SqlDbType.Int));
			sqlCommand.Parameters["@LastOrdinal"].Value = this.m_lastObjectOrdinal;
			sqlCommand.Parameters.Add(new SqlParameter("@VersionSetting", SqlDbType.Int));
			sqlCommand.Parameters["@VersionSetting"].Value = (int)((SPExportSettings)base.Settings).IncludeVersions;
			if (base.UseNewSproc)
			{
				sqlCommand.Parameters.Add(new SqlParameter("@GetWebParts", SqlDbType.Bit));
				sqlCommand.Parameters["@GetWebParts"].Value = false;
				sqlCommand.Parameters.Add(new SqlParameter("@GetLinks", SqlDbType.Bit));
				sqlCommand.Parameters["@GetLinks"].Value = false;
				sqlCommand.Parameters.Add(new SqlParameter("GetVersionEvents", SqlDbType.Bit));
				sqlCommand.Parameters["GetVersionEvents"].Value = false;
			}
			return sqlCommand;
		}
	}
}
