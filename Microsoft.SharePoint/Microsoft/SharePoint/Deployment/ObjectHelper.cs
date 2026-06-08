using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001760 RID: 5984
	internal abstract class ObjectHelper
	{
		// Token: 0x0600F7ED RID: 63469 RVA: 0x0060C30B File Offset: 0x0060A50B
		protected ObjectHelper()
		{
		}

		// Token: 0x0600F7EE RID: 63470 RVA: 0x0060C313 File Offset: 0x0060A513
		public ObjectHelper(SPSite site, SqlSession sqlSession)
			: this(site, sqlSession, null)
		{
		}

		// Token: 0x0600F7EF RID: 63471 RVA: 0x0060C31E File Offset: 0x0060A51E
		public ObjectHelper(SPSite site, SqlSession sqlSession, SPDeploymentSettings settings)
		{
			this.m_site = site;
			this.m_sqlSession = sqlSession;
			this.m_Settings = settings;
		}

		// Token: 0x17004C96 RID: 19606
		// (get) Token: 0x0600F7F0 RID: 63472 RVA: 0x0060C33B File Offset: 0x0060A53B
		protected SPSite Site
		{
			get
			{
				return this.m_site;
			}
		}

		// Token: 0x17004C97 RID: 19607
		// (get) Token: 0x0600F7F1 RID: 63473 RVA: 0x0060C343 File Offset: 0x0060A543
		protected SqlSession SqlSession
		{
			get
			{
				if (this.m_sqlSession == null)
				{
					this.m_sqlSession = this.Site.SqlSession;
				}
				return this.m_sqlSession;
			}
		}

		// Token: 0x17004C98 RID: 19608
		// (get) Token: 0x0600F7F2 RID: 63474 RVA: 0x0060C364 File Offset: 0x0060A564
		protected SPDeploymentSettings Settings
		{
			get
			{
				return this.m_Settings;
			}
		}

		// Token: 0x17004C99 RID: 19609
		// (get) Token: 0x0600F7F3 RID: 63475 RVA: 0x0060C36C File Offset: 0x0060A56C
		public bool UseNewSproc
		{
			get
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobSprocPerf) && this.Settings.MigrationType == SPMigrationType.Copy && this.Site.ContentDatabase.SupportsMigrationCopyJobNewSproc;
			}
		}

		// Token: 0x0600F7F4 RID: 63476 RVA: 0x0060C39A File Offset: 0x0060A59A
		public virtual void RetrieveData(ExportObject exportObject)
		{
		}

		// Token: 0x0600F7F5 RID: 63477 RVA: 0x0060C39C File Offset: 0x0060A59C
		public virtual Guid GetParentWebId(string objectUrl)
		{
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			this.GetParentWebIdAndListId(objectUrl, ref empty, ref empty2);
			return empty;
		}

		// Token: 0x0600F7F6 RID: 63478 RVA: 0x0060C3C4 File Offset: 0x0060A5C4
		public virtual void GetParentWebIdAndListId(string objectUrl, ref Guid guidWeb, ref Guid guidList)
		{
			guidWeb = Guid.Empty;
			guidList = Guid.Empty;
			int num = 400;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandText = "exec proc_DeplGetParentWebIdFromDocUrl @SiteId, @DocUrl ";
				sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier)).Value = this.Site.ID;
				sqlCommand.Parameters.Add(new SqlParameter("@DocUrl", SqlDbType.NVarChar, num));
				string text = SPUtility.ServerRelativeUrlForStore(objectUrl);
				if (text.EndsWith("/"))
				{
					text = text.Substring(0, text.Length - 1);
				}
				sqlCommand.Parameters["@DocUrl"].Value = text;
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.HasRows)
					{
						sqlDataReader.Read();
						if (!sqlDataReader.IsDBNull(0))
						{
							guidWeb = sqlDataReader.GetGuid(0);
						}
						if (!sqlDataReader.IsDBNull(1))
						{
							guidList = sqlDataReader.GetGuid(1);
						}
					}
				}
			}
		}

		// Token: 0x0600F7F7 RID: 63479 RVA: 0x0060C4FC File Offset: 0x0060A6FC
		public virtual void GetParentWebIdAndListId(Guid objectId, ref Guid guidWeb, ref Guid guidList)
		{
			guidWeb = Guid.Empty;
			guidList = Guid.Empty;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandText = "proc_DeplGetParentWebIdFromDocId ";
				sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier)).Value = this.Site.ID;
				sqlCommand.Parameters.Add(new SqlParameter("@DocId", SqlDbType.UniqueIdentifier));
				sqlCommand.Parameters["@DocId"].Value = objectId;
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.HasRows)
					{
						sqlDataReader.Read();
						if (!sqlDataReader.IsDBNull(0))
						{
							guidWeb = sqlDataReader.GetGuid(0);
						}
						if (!sqlDataReader.IsDBNull(1))
						{
							guidList = sqlDataReader.GetGuid(1);
						}
					}
				}
			}
		}

		// Token: 0x0600F7F8 RID: 63480 RVA: 0x0060C60C File Offset: 0x0060A80C
		public virtual Guid GetParentWebId(Guid objectId)
		{
			Guid guid = Guid.Empty;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandText = "proc_DeplGetFolderById ";
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
				sqlCommand.Parameters["@SiteId"].Value = this.Site.ID;
				sqlCommand.Parameters.Add(new SqlParameter("@FolderId", SqlDbType.UniqueIdentifier));
				sqlCommand.Parameters["@FolderId"].Value = objectId;
				sqlCommand.Parameters.Add(new SqlParameter("@ReturnValue", SqlDbType.Int));
				sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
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

		// Token: 0x0600F7F9 RID: 63481 RVA: 0x0060C730 File Offset: 0x0060A930
		internal void RefreshSite(SPSite site)
		{
			this.m_site = site;
		}

		// Token: 0x0600F7FA RID: 63482 RVA: 0x0060C73C File Offset: 0x0060A93C
		protected virtual bool RetrieveDataFromDatabase(ExportObject exportObject)
		{
			if (this.m_currentRow >= this.m_currentRowCount)
			{
				int num = 1;
				for (;;)
				{
					Stopwatch stopwatch = new Stopwatch();
					stopwatch.Start();
					try
					{
						this.GetNextBatch();
						break;
					}
					catch (SqlException ex)
					{
						if (this.Settings == null || num >= 3)
						{
							throw;
						}
						this.Settings.Logger.Log(DeploymentLogSeverity.Error, ex, false);
						Thread.Sleep(num * 1000);
						this.Settings.Logger.Log(DeploymentLogSeverity.Verbose, SPResource.GetString("SqlCommandRestarted", new object[0]));
					}
					finally
					{
						stopwatch.Stop();
						ULS.SendTraceTag(22927559U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "GetNextBatch time for {0}: {1}ms", new object[] { exportObject.ObjectType, stopwatch.ElapsedMilliseconds });
					}
					num++;
				}
			}
			if (this.m_dataCache.Tables[0].Rows.Count == 0)
			{
				exportObject.IgnoreForExport = true;
				if (this.Settings != null)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Object with URL {0} and Id {1} cannot be processed. This usually occurs when the object has been deleted during the export process.", new object[] { exportObject.Url, exportObject.Id });
					this.Settings.Logger.Log(DeploymentLogSeverity.Verbose, text);
				}
				return false;
			}
			DataRow dataRow = this.m_dataCache.Tables[0].Rows[this.m_currentRow];
			this.m_lastObjectOrdinal = (int)dataRow.ItemArray[2];
			if (!this.SetCurrentObject(exportObject, this.m_currentRow))
			{
				this.m_lastObjectOrdinal = exportObject.Ordinal - 1;
				this.GetNextBatch();
				for (int i = 0; i < this.m_dataCache.Tables[0].Rows.Count; i++)
				{
					if (this.SetCurrentObject(exportObject, i))
					{
						dataRow = this.m_dataCache.Tables[0].Rows[i];
						this.m_lastObjectOrdinal = (int)dataRow.ItemArray[2];
						return true;
					}
				}
				exportObject.IgnoreForExport = true;
				string text2 = string.Format(CultureInfo.InvariantCulture, "Object with URL {0} and Id {1} cannot be found. This usually occurs when the object has been deleted during export.", new object[] { exportObject.Url, exportObject.Id });
				this.Settings.Logger.Log(DeploymentLogSeverity.Verbose, text2);
				return false;
			}
			return true;
		}

		// Token: 0x0600F7FB RID: 63483 RVA: 0x0060C9BC File Offset: 0x0060ABBC
		private bool SetCurrentObject(ExportObject exportObject, int index)
		{
			DataRow dataRow = this.m_dataCache.Tables[0].Rows[index];
			Guid guid = (Guid)dataRow.ItemArray[0];
			if (exportObject.Id == guid)
			{
				exportObject.DataSet = this.m_dataCache;
				exportObject.DataSetRow = this.m_currentRow;
				this.m_currentRow = index + 1;
				return true;
			}
			return false;
		}

		// Token: 0x0600F7FC RID: 63484 RVA: 0x0060CA28 File Offset: 0x0060AC28
		protected virtual void GetNextBatch()
		{
			using (SqlCommand nextBatchQuery = this.GetNextBatchQuery())
			{
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(nextBatchQuery))
				{
					string[] array = new string[] { "ObjectMetaData" };
					this.m_dataCache = new DataSet();
					this.m_dataCache.Locale = CultureInfo.InvariantCulture;
					this.m_dataCache.Load(sqlDataReader, LoadOption.OverwriteChanges, array);
					this.m_currentRowCount = this.m_dataCache.Tables[0].Rows.Count;
					this.m_currentRow = 0;
				}
			}
		}

		// Token: 0x0600F7FD RID: 63485
		protected abstract SqlCommand GetNextBatchQuery();

		// Token: 0x040099F5 RID: 39413
		private SPSite m_site;

		// Token: 0x040099F6 RID: 39414
		private SqlSession m_sqlSession;

		// Token: 0x040099F7 RID: 39415
		private SPDeploymentSettings m_Settings;

		// Token: 0x040099F8 RID: 39416
		protected DataSet m_dataCache;

		// Token: 0x040099F9 RID: 39417
		protected int m_currentRow;

		// Token: 0x040099FA RID: 39418
		protected int m_currentRowCount;

		// Token: 0x040099FB RID: 39419
		protected int m_lastObjectOrdinal;
	}
}
