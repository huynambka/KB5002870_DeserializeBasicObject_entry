using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class ExportObjectManager : ObjectManager, IEnumerable
{
	internal struct ExportObjectEnumerator : IEnumerator
	{
		private ExportObject m_currentNode;

		private ExportObjectManager m_objectManager;

		public ExportObject Current => m_currentNode;

		object IEnumerator.Current => m_currentNode;

		public ExportObjectEnumerator(ExportObjectManager objectManager)
		{
			m_objectManager = objectManager;
			m_currentNode = null;
		}

		public bool MoveNext()
		{
			m_currentNode = m_objectManager.MoveNext();
			return m_currentNode != null;
		}

		public void Reset()
		{
			m_currentNode = null;
			m_objectManager.Reset();
		}
	}

	private int m_currentExportObjectListIndex;

	private List<ExportObject> m_exportObjectList;

	private int m_lastExportObjectOrdinal;

	private Dictionary<Guid, string> m_listToRootFolderMap;

	private Dictionary<int, bool> m_userGroupExportMap;

	private Dictionary<string, SPUser> m_userLoginMap;

	private Dictionary<Guid, bool> m_ignoredWebsMap;

	private Dictionary<Guid, bool> m_nonDocLibListWithModeration;

	private bool m_eof;

	private ListItemFieldHelper m_ListFieldHelper;

	private Guid m_SolutionGalleryId;

	internal Guid SolutionGalleryId
	{
		get
		{
			if (m_SolutionGalleryId == Guid.Empty)
			{
				try
				{
					SPList catalog = base.Site.RootWeb.GetCatalog(SPListTemplateType.SolutionCatalog);
					if (catalog != null)
					{
						m_SolutionGalleryId = catalog.ID;
					}
				}
				catch (Exception ex)
				{
					if (!(ex is UnauthorizedAccessException) && !(ex is SecurityException))
					{
						throw;
					}
					ULS.SendTraceTag(1664104311u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Could not access the solution gallery."));
					m_SolutionGalleryId = Guid.NewGuid();
				}
			}
			return m_SolutionGalleryId;
		}
	}

	public Dictionary<Guid, string> ListToRootFolderMap
	{
		get
		{
			if (m_listToRootFolderMap == null)
			{
				m_listToRootFolderMap = new Dictionary<Guid, string>();
			}
			return m_listToRootFolderMap;
		}
	}

	public Dictionary<int, bool> UserGroupExportMap
	{
		get
		{
			if (m_userGroupExportMap == null)
			{
				m_userGroupExportMap = new Dictionary<int, bool>();
			}
			return m_userGroupExportMap;
		}
	}

	public Dictionary<string, SPUser> UserLoginMap
	{
		get
		{
			if (m_userLoginMap == null)
			{
				m_userLoginMap = new Dictionary<string, SPUser>();
			}
			return m_userLoginMap;
		}
	}

	internal Dictionary<Guid, bool> NonDocLibListWithModeration
	{
		get
		{
			if (m_nonDocLibListWithModeration == null)
			{
				m_nonDocLibListWithModeration = new Dictionary<Guid, bool>();
			}
			return m_nonDocLibListWithModeration;
		}
	}

	public Dictionary<Guid, bool> IgnoredWebsMap
	{
		get
		{
			if (m_ignoredWebsMap == null)
			{
				m_ignoredWebsMap = new Dictionary<Guid, bool>();
			}
			return m_ignoredWebsMap;
		}
	}

	internal ListItemFieldHelper ListFieldHelper
	{
		get
		{
			if (m_ListFieldHelper == null)
			{
				m_ListFieldHelper = new ListItemFieldHelper(this);
			}
			return m_ListFieldHelper;
		}
	}

	private ExportObjectManager()
	{
	}

	public ExportObjectManager(SPDeployment deploymentDriver, SPSite site, SqlSession sqlSession, SPDeploymentSettings settings)
		: base(deploymentDriver, site, sqlSession, settings)
	{
	}

	public bool IsNonDocumentLibraryWithModeration(Guid listId)
	{
		if (NonDocLibListWithModeration.ContainsKey(listId) && NonDocLibListWithModeration[listId])
		{
			return true;
		}
		return false;
	}

	public SPIncludeVersions GetEffectiveIncludeVersions(Guid listId)
	{
		SPExportSettings sPExportSettings = base.Settings as SPExportSettings;
		SPIncludeVersions result = sPExportSettings.IncludeVersions;
		if (NonDocLibListWithModeration.ContainsKey(listId) && NonDocLibListWithModeration[listId] && (sPExportSettings.IncludeVersions == SPIncludeVersions.LastMajor || sPExportSettings.IncludeVersions == SPIncludeVersions.LastMajorAndMinor))
		{
			result = SPIncludeVersions.All;
		}
		return result;
	}

	public ExportObjectEnumerator GetEnumerator()
	{
		Reset();
		return new ExportObjectEnumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Reset()
	{
		ResetExportObjectList();
		m_eof = false;
		m_lastExportObjectOrdinal = 0;
	}

	public ExportObject MoveNext()
	{
		ExportObject exportObject = null;
		if (!m_eof && m_currentExportObjectListIndex >= m_exportObjectList.Count)
		{
			GetNextExportObjectBatch();
			if (m_exportObjectList.Count == 0)
			{
				m_eof = true;
			}
		}
		if (!m_eof)
		{
			exportObject = m_exportObjectList[m_currentExportObjectListIndex];
			GetObjectData(exportObject);
			m_currentExportObjectListIndex++;
		}
		return exportObject;
	}

	public bool ShouldExportUser(int userid)
	{
		SPExportSettings sPExportSettings = base.Settings as SPExportSettings;
		if (sPExportSettings.ExportMethod == SPExportMethodType.ExportAll && base.Settings.IncludeSecurity == SPIncludeSecurity.All)
		{
			return true;
		}
		return HasUserLookup(userid);
	}

	public bool ShouldExportGroup(int groupid)
	{
		SPExportSettings sPExportSettings = base.Settings as SPExportSettings;
		if (sPExportSettings.ExportMethod == SPExportMethodType.ExportAll && (base.Settings.IncludeSecurity == SPIncludeSecurity.All || base.Settings.IncludeSecurity == SPIncludeSecurity.WssOnly))
		{
			return true;
		}
		return HasGroupLookup(groupid);
	}

	public bool ShouldExportUserInfoListItems()
	{
		return base.Settings.IncludeSecurity == SPIncludeSecurity.All;
	}

	public bool ShouldExportUserIncr()
	{
		return base.Settings.IncludeSecurity == SPIncludeSecurity.All;
	}

	public bool ShouldExportGroupIncr()
	{
		if (base.Settings.IncludeSecurity != SPIncludeSecurity.All)
		{
			return base.Settings.IncludeSecurity == SPIncludeSecurity.WssOnly;
		}
		return true;
	}

	public SPUser GetUserByLogin(string loginName)
	{
		SPUser sPUser = null;
		if (string.IsNullOrEmpty(loginName))
		{
			return sPUser;
		}
		if (UserLoginMap.ContainsKey(loginName))
		{
			sPUser = UserLoginMap[loginName];
		}
		else
		{
			try
			{
				sPUser = base.CurrentWeb.SiteUsers.GetByLoginNoThrow(loginName);
				UserLoginMap.Add(loginName, sPUser);
			}
			catch (SPException)
			{
			}
		}
		return sPUser;
	}

	internal void SetNewList(SPWeb web, Guid listId)
	{
		try
		{
			if (ListFieldHelper.ListId != listId)
			{
				ListFieldHelper.SetNewList(web, listId);
			}
		}
		catch (UnauthorizedAccessException)
		{
		}
		catch (SPException ex2)
		{
			if (ex2.ErrorCode == -2130575322 || ex2.ErrorCode == -2130575237)
			{
				base.Settings.Logger.Log(DeploymentLogSeverity.Warning, ex2, throwNewException: false);
			}
		}
		catch (Exception exception)
		{
			base.Settings.Logger.Log(DeploymentLogSeverity.Error, exception, throwNewException: false);
		}
	}

	private void GetNextExportObjectBatch()
	{
		if (m_eof)
		{
			return;
		}
		ResetExportObjectList();
		using SqlDataReader sqlDataReader = GetNextExportObjectBatchFromDatabase();
		ExportObject exportObject = null;
		while (sqlDataReader.Read())
		{
			exportObject = CreateExportObjectFromResultset(sqlDataReader);
			m_exportObjectList.Add(exportObject);
		}
		if (exportObject != null)
		{
			m_lastExportObjectOrdinal = exportObject.Ordinal;
		}
	}

	private void ResetExportObjectList()
	{
		m_exportObjectList = new List<ExportObject>(100);
		m_currentExportObjectListIndex = 0;
	}

	private SqlDataReader GetNextExportObjectBatchFromDatabase()
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = "exec proc_DeplGetNextObjectBatch @LastOrdinal ";
		sqlCommand.Parameters.Add(new SqlParameter("@LastOrdinal", SqlDbType.Int));
		sqlCommand.Parameters["@LastOrdinal"].Value = m_lastExportObjectOrdinal;
		return base.SqlSession.ExecuteReader(sqlCommand);
	}

	private ExportObject CreateExportObjectFromResultset(SqlDataReader reader)
	{
		ExportObject exportObject = new ExportObject();
		exportObject.Id = reader.GetGuid(0);
		exportObject.ObjectType = (SPObjectType)reader.GetByte(1);
		if (!reader.IsDBNull(2))
		{
			exportObject.ParentId = reader.GetGuid(2);
		}
		if (!reader.IsDBNull(3))
		{
			exportObject.ParentWebId = reader.GetGuid(3);
		}
		if (!reader.IsDBNull(4))
		{
			exportObject.Path = SPResourcePath.FromDecodedUrl(reader.GetString(4));
		}
		if (!reader.IsDBNull(5))
		{
			exportObject.Ordinal = reader.GetInt32(5);
		}
		exportObject.IsDeleted = ((reader.GetByte(6) != 0) ? true : false);
		exportObject.IsSiteRename = ((reader.GetByte(11) != 0) ? true : false);
		if (exportObject.IsSiteRename)
		{
			if (!IgnoredWebsMap.ContainsKey(exportObject.Id))
			{
				IgnoredWebsMap.Add(exportObject.Id, value: true);
			}
			exportObject.Id = exportObject.ParentWebId;
		}
		exportObject.IsProvisioned = ((reader.GetByte(12) != 0) ? true : false);
		if (!reader.IsDBNull(7))
		{
			exportObject.ContentTypeId = new SPContentTypeId(reader[7] as byte[]);
		}
		if (!reader.IsDBNull(8))
		{
			exportObject.ParentWebPath = SPResourcePath.FromDecodedUrl(reader.GetString(8));
		}
		if (!reader.IsDBNull(9))
		{
			exportObject.EventTime = reader.GetDateTime(9);
		}
		if (!reader.IsDBNull(10))
		{
			exportObject.ChangeLogId = reader.GetInt64(10);
		}
		return exportObject;
	}

	private void GetObjectData(ExportObject exportObject)
	{
		ObjectHelper objectHelper = GetObjectHelper(exportObject.ObjectType);
		if (IgnoredWebsMap.ContainsKey(exportObject.ParentWebId))
		{
			exportObject.IgnoreForExport = true;
			return;
		}
		try
		{
			objectHelper.RetrieveData(exportObject);
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(1664104312u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed to retrieve data. Access denied to export object."));
		}
		if (IgnoredWebsMap.ContainsKey(exportObject.ParentWebId))
		{
			exportObject.IgnoreForExport = true;
		}
	}

	public void AddUserGroupLookup(int pid)
	{
		bool flag = false;
		try
		{
			SPGroup byID = base.Site.RootWeb.SiteGroups.GetByID(pid);
			flag = byID.ID == pid;
		}
		catch (SPException)
		{
			flag = false;
		}
		AddUserGroupLookup(pid, flag);
	}

	public void AddUserGroupLookup(int pid, bool bIsGroup)
	{
		if (!UserGroupExportMap.ContainsKey(pid))
		{
			UserGroupExportMap.Add(pid, bIsGroup);
		}
		else
		{
			_ = UserGroupExportMap[pid];
		}
	}

	private bool HasUserLookup(int userid)
	{
		if (UserGroupExportMap.ContainsKey(userid))
		{
			bool flag = UserGroupExportMap[userid];
			return !flag;
		}
		return false;
	}

	private bool HasGroupLookup(int groupid)
	{
		if (UserGroupExportMap.ContainsKey(groupid))
		{
			return UserGroupExportMap[groupid];
		}
		return false;
	}

	internal bool ShouldExportAlerts()
	{
		SPExportSettings sPExportSettings = base.Settings as SPExportSettings;
		return sPExportSettings.IncludeAlerts;
	}
}
