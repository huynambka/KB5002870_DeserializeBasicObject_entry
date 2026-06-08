using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal sealed class FileObjectHelper : ObjectHelper
{
	public FileObjectHelper(SPSite site, SqlSession sqlSession, SPDeploymentSettings settings)
		: base(site, sqlSession, settings)
	{
	}

	public override void RetrieveData(ExportObject exportObject)
	{
		if (exportObject == null)
		{
			throw new ArgumentNullException("exportObject");
		}
		if (!exportObject.IsDeleted)
		{
			RetrieveDataFromDatabase(exportObject);
		}
		exportObject.Type = typeof(SPFile);
	}

	protected override void GetNextBatch()
	{
		using SqlCommand command = GetNextBatchQuery();
		using SqlDataReader reader = base.SqlSession.ExecuteReader(command);
		string[] tables = new string[8] { "ObjectMetaData", "DocsTable", "FileVersions", "WebPart", "Personalizations", "LinksTable", "WebPartVersion", "DocVersionEvents" };
		m_dataCache = new DataSet();
		m_dataCache.Locale = CultureInfo.InvariantCulture;
		m_dataCache.Load(reader, LoadOption.OverwriteChanges, tables);
		m_dataCache.Relations.Add("FileDocsRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[1].Columns[0]);
		m_dataCache.Relations.Add("FileVersionRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[2].Columns[0]);
		m_dataCache.Relations.Add("WebPartRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[3].Columns[35]);
		m_dataCache.Relations.Add("PersonalizationsRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[4].Columns[1]);
		m_dataCache.Relations.Add("FileLinksRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[5].Columns[0]);
		DataColumn[] parentColumns = new DataColumn[2]
		{
			m_dataCache.Tables[2].Columns[0],
			m_dataCache.Tables[2].Columns[1]
		};
		DataColumn[] childColumns = new DataColumn[2]
		{
			m_dataCache.Tables[6].Columns[35],
			m_dataCache.Tables[6].Columns[37]
		};
		m_dataCache.Relations.Add("WebPartVersionRelation", parentColumns, childColumns);
		if (base.Site.ContentDatabase.SupportsDocVersionEventsImportExport)
		{
			m_dataCache.Relations.Add("FileVersionEventsRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[7].Columns[0]);
		}
		m_currentRowCount = m_dataCache.Tables[0].Rows.Count;
		m_currentRow = 0;
	}

	protected override SqlCommand GetNextBatchQuery()
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = (base.UseNewSproc ? "exec proc_DeplGetFileDataForCopyJob @SiteId, @LastOrdinal, @VersionSetting, @GetWebParts, @GetLinks, @GetVersionEvents" : "exec proc_DeplGetFileData @SiteId, @LastOrdinal, @VersionSetting");
		sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@SiteId"].Value = base.Site.ID;
		sqlCommand.Parameters.Add(new SqlParameter("@LastOrdinal", SqlDbType.Int));
		sqlCommand.Parameters["@LastOrdinal"].Value = m_lastObjectOrdinal;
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
