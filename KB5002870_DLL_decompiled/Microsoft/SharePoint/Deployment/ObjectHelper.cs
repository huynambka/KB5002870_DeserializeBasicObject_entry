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

namespace Microsoft.SharePoint.Deployment;

internal abstract class ObjectHelper
{
	private SPSite m_site;

	private SqlSession m_sqlSession;

	private SPDeploymentSettings m_Settings;

	protected DataSet m_dataCache;

	protected int m_currentRow;

	protected int m_currentRowCount;

	protected int m_lastObjectOrdinal;

	protected SPSite Site => m_site;

	protected SqlSession SqlSession
	{
		get
		{
			if (m_sqlSession == null)
			{
				m_sqlSession = Site.SqlSession;
			}
			return m_sqlSession;
		}
	}

	protected SPDeploymentSettings Settings => m_Settings;

	public bool UseNewSproc
	{
		get
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobSprocPerf) && Settings.MigrationType == SPMigrationType.Copy)
			{
				return Site.ContentDatabase.SupportsMigrationCopyJobNewSproc;
			}
			return false;
		}
	}

	protected ObjectHelper()
	{
	}

	public ObjectHelper(SPSite site, SqlSession sqlSession)
		: this(site, sqlSession, null)
	{
	}

	public ObjectHelper(SPSite site, SqlSession sqlSession, SPDeploymentSettings settings)
	{
		m_site = site;
		m_sqlSession = sqlSession;
		m_Settings = settings;
	}

	public virtual void RetrieveData(ExportObject exportObject)
	{
	}

	public virtual Guid GetParentWebId(string objectUrl)
	{
		Guid guidWeb = Guid.Empty;
		Guid guidList = Guid.Empty;
		GetParentWebIdAndListId(objectUrl, ref guidWeb, ref guidList);
		return guidWeb;
	}

	public virtual void GetParentWebIdAndListId(string objectUrl, ref Guid guidWeb, ref Guid guidList)
	{
		guidWeb = Guid.Empty;
		guidList = Guid.Empty;
		int size = 400;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = "exec proc_DeplGetParentWebIdFromDocUrl @SiteId, @DocUrl ";
		sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier)).Value = Site.ID;
		sqlCommand.Parameters.Add(new SqlParameter("@DocUrl", SqlDbType.NVarChar, size));
		string text = SPUtility.ServerRelativeUrlForStore(objectUrl);
		if (text.EndsWith("/"))
		{
			text = text.Substring(0, text.Length - 1);
		}
		sqlCommand.Parameters["@DocUrl"].Value = text;
		using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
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

	public virtual void GetParentWebIdAndListId(Guid objectId, ref Guid guidWeb, ref Guid guidList)
	{
		guidWeb = Guid.Empty;
		guidList = Guid.Empty;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = "proc_DeplGetParentWebIdFromDocId ";
		sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier)).Value = Site.ID;
		sqlCommand.Parameters.Add(new SqlParameter("@DocId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@DocId"].Value = objectId;
		using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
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

	public virtual Guid GetParentWebId(Guid objectId)
	{
		Guid result = Guid.Empty;
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandText = "proc_DeplGetFolderById ";
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@SiteId"].Value = Site.ID;
			sqlCommand.Parameters.Add(new SqlParameter("@FolderId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@FolderId"].Value = objectId;
			sqlCommand.Parameters.Add(new SqlParameter("@ReturnValue", SqlDbType.Int));
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				result = sqlDataReader.GetGuid(0);
			}
		}
		return result;
	}

	internal void RefreshSite(SPSite site)
	{
		m_site = site;
	}

	protected virtual bool RetrieveDataFromDatabase(ExportObject exportObject)
	{
		if (m_currentRow >= m_currentRowCount)
		{
			int num = 1;
			while (true)
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				try
				{
					GetNextBatch();
				}
				catch (SqlException exception)
				{
					if (Settings != null && num < 3)
					{
						Settings.Logger.Log(DeploymentLogSeverity.Error, exception, throwNewException: false);
						Thread.Sleep(num * 1000);
						Settings.Logger.Log(DeploymentLogSeverity.Verbose, SPResource.GetString("SqlCommandRestarted"));
						goto IL_00c0;
					}
					throw;
				}
				finally
				{
					stopwatch.Stop();
					ULS.SendTraceTag(22927559u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "GetNextBatch time for {0}: {1}ms", exportObject.ObjectType, stopwatch.ElapsedMilliseconds);
				}
				break;
				IL_00c0:
				num++;
			}
		}
		if (m_dataCache.Tables[0].Rows.Count == 0)
		{
			exportObject.IgnoreForExport = true;
			if (Settings != null)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Object with URL {0} and Id {1} cannot be processed. This usually occurs when the object has been deleted during the export process.", new object[2] { exportObject.Url, exportObject.Id });
				Settings.Logger.Log(DeploymentLogSeverity.Verbose, message);
			}
			return false;
		}
		DataRow dataRow = m_dataCache.Tables[0].Rows[m_currentRow];
		m_lastObjectOrdinal = (int)dataRow.ItemArray[2];
		if (!SetCurrentObject(exportObject, m_currentRow))
		{
			m_lastObjectOrdinal = exportObject.Ordinal - 1;
			GetNextBatch();
			for (int i = 0; i < m_dataCache.Tables[0].Rows.Count; i++)
			{
				if (SetCurrentObject(exportObject, i))
				{
					dataRow = m_dataCache.Tables[0].Rows[i];
					m_lastObjectOrdinal = (int)dataRow.ItemArray[2];
					return true;
				}
			}
			exportObject.IgnoreForExport = true;
			string message2 = string.Format(CultureInfo.InvariantCulture, "Object with URL {0} and Id {1} cannot be found. This usually occurs when the object has been deleted during export.", new object[2] { exportObject.Url, exportObject.Id });
			Settings.Logger.Log(DeploymentLogSeverity.Verbose, message2);
			return false;
		}
		return true;
	}

	private bool SetCurrentObject(ExportObject exportObject, int index)
	{
		DataRow dataRow = m_dataCache.Tables[0].Rows[index];
		Guid guid = (Guid)dataRow.ItemArray[0];
		if (exportObject.Id == guid)
		{
			exportObject.DataSet = m_dataCache;
			exportObject.DataSetRow = m_currentRow;
			m_currentRow = index + 1;
			return true;
		}
		return false;
	}

	protected virtual void GetNextBatch()
	{
		using SqlCommand command = GetNextBatchQuery();
		using SqlDataReader reader = SqlSession.ExecuteReader(command);
		string[] tables = new string[1] { "ObjectMetaData" };
		m_dataCache = new DataSet();
		m_dataCache.Locale = CultureInfo.InvariantCulture;
		m_dataCache.Load(reader, LoadOption.OverwriteChanges, tables);
		m_currentRowCount = m_dataCache.Tables[0].Rows.Count;
		m_currentRow = 0;
	}

	protected abstract SqlCommand GetNextBatchQuery();
}
