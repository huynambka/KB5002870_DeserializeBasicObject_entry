using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal sealed class ListItemObjectHelper : ObjectHelper
{
	private Guid m_ListId;

	private ObjectManager m_objManager;

	public ListItemObjectHelper(SPSite site, SqlSession sqlSession, SPDeploymentSettings settings, ObjectManager objManager)
		: base(site, sqlSession, settings)
	{
		m_objManager = objManager;
	}

	public override void RetrieveData(ExportObject exportObject)
	{
		if (exportObject == null)
		{
			throw new ArgumentNullException("exportObject");
		}
		if (!exportObject.IsDeleted)
		{
			m_ListId = exportObject.ParentId;
			ExportObjectManager exportObjectManager = m_objManager as ExportObjectManager;
			SPWeb web = exportObjectManager.GetWeb(exportObject.ParentWebId);
			exportObjectManager.SetNewList(web, exportObject.ParentId);
			RetrieveDataFromDatabase(exportObject);
		}
		exportObject.Type = typeof(SPListItem);
	}

	protected override void GetNextBatch()
	{
		using SqlCommand command = GetNextBatchQuery();
		using SqlDataReader reader = base.SqlSession.ExecuteReader(command);
		string[] tables = new string[10] { "ObjectMetaData", "FieldsTable", "MVLFields", "VersionTable", "FieldVersionTable", "MVLFieldVersion", "LinksTable", "Attachments", "EventReceivers", "UserSolutions" };
		m_dataCache = new DataSet();
		m_dataCache.Locale = CultureInfo.InvariantCulture;
		m_dataCache.Load(reader, LoadOption.OverwriteChanges, tables);
		m_dataCache.Relations.Add("ListItemRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[1].Columns[0]);
		m_dataCache.Relations.Add("ListItemMvlRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[2].Columns[0]);
		m_dataCache.Relations.Add("ListItemVersionRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[3].Columns[0]);
		DataColumn[] parentColumns = new DataColumn[2]
		{
			m_dataCache.Tables[3].Columns[0],
			m_dataCache.Tables[3].Columns[8]
		};
		DataColumn[] childColumns = new DataColumn[2]
		{
			m_dataCache.Tables[4].Columns[0],
			m_dataCache.Tables[4].Columns[3]
		};
		m_dataCache.Relations.Add("ListItemVersionFieldVersionRelation", parentColumns, childColumns);
		childColumns = new DataColumn[2]
		{
			m_dataCache.Tables[5].Columns[0],
			m_dataCache.Tables[5].Columns[4]
		};
		m_dataCache.Relations.Add("ListItemMvlVersionFieldVersionRelation", parentColumns, childColumns);
		m_dataCache.Relations.Add("LinksRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[6].Columns[0]);
		m_dataCache.Relations.Add("AttachmentsRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[7].Columns[0]);
		m_dataCache.Relations.Add("EventReceiversRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[8].Columns[18]);
		m_dataCache.Relations.Add("UserSolutionRelation", m_dataCache.Tables[0].Columns[0], m_dataCache.Tables[9].Columns[0]);
		m_currentRowCount = m_dataCache.Tables[0].Rows.Count;
		m_currentRow = 0;
	}

	protected override SqlCommand GetNextBatchQuery()
	{
		ExportObjectManager exportObjectManager = m_objManager as ExportObjectManager;
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = (base.UseNewSproc ? "exec proc_DeplGetListItemDataForCopyJob @SiteId, @LastOrdinal, @VersionSetting, @ListId, @Columns, @IsSolutionGallery, @GetAttachments, @GetLinks, @GetEventReceivers " : "exec proc_DeplGetListItemData @SiteId, @LastOrdinal, @VersionSetting, @ListId, @Columns, @IsSolutionGallery");
		sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@SiteId"].Value = base.Site.ID;
		sqlCommand.Parameters.Add(new SqlParameter("@LastOrdinal", SqlDbType.Int));
		sqlCommand.Parameters["@LastOrdinal"].Value = m_lastObjectOrdinal;
		sqlCommand.Parameters.Add(new SqlParameter("@VersionSetting", SqlDbType.Int));
		sqlCommand.Parameters["@VersionSetting"].Value = (int)exportObjectManager.GetEffectiveIncludeVersions(m_ListId);
		sqlCommand.Parameters.Add(new SqlParameter("@ListId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@ListId"].Value = m_ListId;
		sqlCommand.Parameters.Add(new SqlParameter("@Columns", SqlDbType.NVarChar, -1));
		sqlCommand.Parameters["@Columns"].Value = exportObjectManager.ListFieldHelper.GenerateSqlColumnNames();
		bool flag = m_ListId.Equals(exportObjectManager.SolutionGalleryId);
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
}
