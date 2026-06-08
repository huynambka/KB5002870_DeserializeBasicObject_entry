using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal sealed class ListObjectHelper : ObjectHelper
{
	public ListObjectHelper(SPSite site, SqlSession sqlSession, SPDeploymentSettings settings)
		: base(site, sqlSession, settings)
	{
	}

	public override void RetrieveData(ExportObject exportObject)
	{
		if (!exportObject.IsDeleted)
		{
			if (RetrieveDataFromDatabase(exportObject))
			{
				DataRow dataRow = exportObject.DataSet.Tables[0].Rows[exportObject.DataSetRow];
				switch ((SPBaseType)dataRow.ItemArray[8])
				{
				case SPBaseType.DocumentLibrary:
					exportObject.Type = typeof(SPDocumentLibrary);
					break;
				default:
					exportObject.Type = typeof(SPList);
					break;
				}
			}
		}
		else
		{
			exportObject.Type = typeof(SPList);
		}
	}

	public override Guid GetParentWebId(Guid objectId)
	{
		Guid result = Guid.Empty;
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandText = "proc_DeplGetParentWebIdForList ";
			sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier)).Value = base.Site.ID;
			sqlCommand.Parameters.Add(new SqlParameter("@ListId", SqlDbType.UniqueIdentifier)).Value = objectId;
			using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				result = sqlDataReader.GetGuid(0);
			}
		}
		return result;
	}

	protected override void GetNextBatch()
	{
		using SqlCommand command = GetNextBatchQuery();
		using SqlDataReader reader = base.SqlSession.ExecuteReader(command);
		string[] tables = new string[9] { "ObjectMetaData", "WebParts", "EventReceivers", "DeletedFields", "DeletedViews", "DeletedContentTypes", "UserCustomActions", "UniqueResources", "AllResources" };
		m_dataCache = new DataSet();
		m_dataCache.Locale = CultureInfo.InvariantCulture;
		m_dataCache.Load(reader, LoadOption.OverwriteChanges, tables);
		m_dataCache.Relations.Add("WebPartsRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[1].Columns[1]);
		m_dataCache.Relations.Add("EventReceiversRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[2].Columns[1]);
		m_dataCache.Relations.Add("DeletedFieldsRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[3].Columns[0]);
		m_dataCache.Relations.Add("DeletedViewsRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[4].Columns[0]);
		m_dataCache.Relations.Add("DeletedContentTypesRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[5].Columns[0]);
		m_dataCache.Relations.Add("UserCustomActionRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[6].Columns[1]);
		m_dataCache.Relations.Add("ResourcesRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[7].Columns[0]);
		DataColumn[] parentColumns = new DataColumn[2]
		{
			m_dataCache.Tables[7].Columns[0],
			m_dataCache.Tables[7].Columns[1]
		};
		DataColumn[] childColumns = new DataColumn[2]
		{
			m_dataCache.Tables[8].Columns[0],
			m_dataCache.Tables[8].Columns[1]
		};
		m_dataCache.Relations.Add("AllResourcesRelation", parentColumns, childColumns);
		m_currentRowCount = m_dataCache.Tables[0].Rows.Count;
		m_currentRow = 0;
	}

	protected override SqlCommand GetNextBatchQuery()
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = "proc_DeplGetListData";
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@SiteId"].Value = base.Site.ID;
		sqlCommand.Parameters.Add(new SqlParameter("@LastOrdinal", SqlDbType.Int));
		sqlCommand.Parameters["@LastOrdinal"].Value = m_lastObjectOrdinal;
		SPExportSettings sPExportSettings = base.Settings as SPExportSettings;
		bool flag = sPExportSettings.ExportMethod == SPExportMethodType.ExportChanges;
		if (flag)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@ChangeTimeStart", SqlDbType.DateTime));
			sqlCommand.Parameters.Add(new SqlParameter("@ChangeNumberStart", SqlDbType.Int));
			bool flag2 = sPExportSettings.ExportObjects.Count == 0 || sPExportSettings.ExportObjects[0].Type == SPDeploymentObjectType.Site;
			SPChangeToken sPChangeToken = null;
			if (flag2)
			{
				if (sPExportSettings.ExportObjects.Count > 0 && !string.IsNullOrEmpty(sPExportSettings.ExportObjects[0].ExportChangeToken))
				{
					sPChangeToken = new SPChangeToken(sPExportSettings.ExportObjects[0].ExportChangeToken);
				}
				else if (!string.IsNullOrEmpty(sPExportSettings.ExportChangeToken))
				{
					sPChangeToken = new SPChangeToken(sPExportSettings.ExportChangeToken);
				}
				flag = sPChangeToken != null;
				sqlCommand.Parameters["@ChangeTimeStart"].Value = ((sPChangeToken != null) ? ((object)sPChangeToken.ChangeTime) : DBNull.Value);
				sqlCommand.Parameters["@ChangeNumberStart"].Value = ((sPChangeToken != null) ? ((object)sPChangeToken.ChangeNumber) : ((object)(sPChangeToken != null)));
			}
			else
			{
				sqlCommand.Parameters["@ChangeTimeStart"].Value = DBNull.Value;
				sqlCommand.Parameters["@ChangeNumberStart"].Value = DBNull.Value;
			}
			sqlCommand.Parameters.Add(new SqlParameter("@ChangeTimeEnd", SqlDbType.DateTime));
			sqlCommand.Parameters.Add(new SqlParameter("@ChangeNumberEnd", SqlDbType.Int));
			sPChangeToken = new SPChangeToken(sPExportSettings.CurrentChangeToken);
			sqlCommand.Parameters["@ChangeTimeEnd"].Value = sPChangeToken.ChangeTime;
			sqlCommand.Parameters["@ChangeNumberEnd"].Value = sPChangeToken.ChangeNumber;
		}
		sqlCommand.Parameters.Add(new SqlParameter("@IsIncremental", SqlDbType.Bit));
		sqlCommand.Parameters["@IsIncremental"].Value = flag;
		return sqlCommand;
	}
}
