using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200177E RID: 6014
	internal class ExportObjectManager : ObjectManager, IEnumerable
	{
		// Token: 0x0600F969 RID: 63849 RVA: 0x00618E0F File Offset: 0x0061700F
		private ExportObjectManager()
		{
		}

		// Token: 0x0600F96A RID: 63850 RVA: 0x00618E17 File Offset: 0x00617017
		public ExportObjectManager(SPDeployment deploymentDriver, SPSite site, SqlSession sqlSession, SPDeploymentSettings settings)
			: base(deploymentDriver, site, sqlSession, settings)
		{
		}

		// Token: 0x17004CFA RID: 19706
		// (get) Token: 0x0600F96B RID: 63851 RVA: 0x00618E24 File Offset: 0x00617024
		internal Guid SolutionGalleryId
		{
			get
			{
				if (this.m_SolutionGalleryId == Guid.Empty)
				{
					try
					{
						SPList catalog = base.Site.RootWeb.GetCatalog(SPListTemplateType.SolutionCatalog);
						if (catalog != null)
						{
							this.m_SolutionGalleryId = catalog.ID;
						}
					}
					catch (Exception ex)
					{
						if (!(ex is UnauthorizedAccessException) && !(ex is SecurityException))
						{
							throw;
						}
						ULS.SendTraceTag(1664104311U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Could not access the solution gallery.", new object[0]));
						this.m_SolutionGalleryId = Guid.NewGuid();
					}
				}
				return this.m_SolutionGalleryId;
			}
		}

		// Token: 0x17004CFB RID: 19707
		// (get) Token: 0x0600F96C RID: 63852 RVA: 0x00618EC8 File Offset: 0x006170C8
		public Dictionary<Guid, string> ListToRootFolderMap
		{
			get
			{
				if (this.m_listToRootFolderMap == null)
				{
					this.m_listToRootFolderMap = new Dictionary<Guid, string>();
				}
				return this.m_listToRootFolderMap;
			}
		}

		// Token: 0x17004CFC RID: 19708
		// (get) Token: 0x0600F96D RID: 63853 RVA: 0x00618EE3 File Offset: 0x006170E3
		public Dictionary<int, bool> UserGroupExportMap
		{
			get
			{
				if (this.m_userGroupExportMap == null)
				{
					this.m_userGroupExportMap = new Dictionary<int, bool>();
				}
				return this.m_userGroupExportMap;
			}
		}

		// Token: 0x17004CFD RID: 19709
		// (get) Token: 0x0600F96E RID: 63854 RVA: 0x00618EFE File Offset: 0x006170FE
		public Dictionary<string, SPUser> UserLoginMap
		{
			get
			{
				if (this.m_userLoginMap == null)
				{
					this.m_userLoginMap = new Dictionary<string, SPUser>();
				}
				return this.m_userLoginMap;
			}
		}

		// Token: 0x17004CFE RID: 19710
		// (get) Token: 0x0600F96F RID: 63855 RVA: 0x00618F19 File Offset: 0x00617119
		internal Dictionary<Guid, bool> NonDocLibListWithModeration
		{
			get
			{
				if (this.m_nonDocLibListWithModeration == null)
				{
					this.m_nonDocLibListWithModeration = new Dictionary<Guid, bool>();
				}
				return this.m_nonDocLibListWithModeration;
			}
		}

		// Token: 0x0600F970 RID: 63856 RVA: 0x00618F34 File Offset: 0x00617134
		public bool IsNonDocumentLibraryWithModeration(Guid listId)
		{
			return this.NonDocLibListWithModeration.ContainsKey(listId) && this.NonDocLibListWithModeration[listId];
		}

		// Token: 0x0600F971 RID: 63857 RVA: 0x00618F58 File Offset: 0x00617158
		public SPIncludeVersions GetEffectiveIncludeVersions(Guid listId)
		{
			SPExportSettings spexportSettings = base.Settings as SPExportSettings;
			SPIncludeVersions spincludeVersions = spexportSettings.IncludeVersions;
			if (this.NonDocLibListWithModeration.ContainsKey(listId) && this.NonDocLibListWithModeration[listId] && (spexportSettings.IncludeVersions == SPIncludeVersions.LastMajor || spexportSettings.IncludeVersions == SPIncludeVersions.LastMajorAndMinor))
			{
				spincludeVersions = SPIncludeVersions.All;
			}
			return spincludeVersions;
		}

		// Token: 0x17004CFF RID: 19711
		// (get) Token: 0x0600F972 RID: 63858 RVA: 0x00618FA9 File Offset: 0x006171A9
		public Dictionary<Guid, bool> IgnoredWebsMap
		{
			get
			{
				if (this.m_ignoredWebsMap == null)
				{
					this.m_ignoredWebsMap = new Dictionary<Guid, bool>();
				}
				return this.m_ignoredWebsMap;
			}
		}

		// Token: 0x0600F973 RID: 63859 RVA: 0x00618FC4 File Offset: 0x006171C4
		public ExportObjectManager.ExportObjectEnumerator GetEnumerator()
		{
			this.Reset();
			return new ExportObjectManager.ExportObjectEnumerator(this);
		}

		// Token: 0x0600F974 RID: 63860 RVA: 0x00618FD2 File Offset: 0x006171D2
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600F975 RID: 63861 RVA: 0x00618FDF File Offset: 0x006171DF
		public void Reset()
		{
			this.ResetExportObjectList();
			this.m_eof = false;
			this.m_lastExportObjectOrdinal = 0;
		}

		// Token: 0x0600F976 RID: 63862 RVA: 0x00618FF8 File Offset: 0x006171F8
		public ExportObject MoveNext()
		{
			ExportObject exportObject = null;
			if (!this.m_eof && this.m_currentExportObjectListIndex >= this.m_exportObjectList.Count)
			{
				this.GetNextExportObjectBatch();
				if (this.m_exportObjectList.Count == 0)
				{
					this.m_eof = true;
				}
			}
			if (!this.m_eof)
			{
				exportObject = this.m_exportObjectList[this.m_currentExportObjectListIndex];
				this.GetObjectData(exportObject);
				this.m_currentExportObjectListIndex++;
			}
			return exportObject;
		}

		// Token: 0x0600F977 RID: 63863 RVA: 0x0061906C File Offset: 0x0061726C
		public bool ShouldExportUser(int userid)
		{
			SPExportSettings spexportSettings = base.Settings as SPExportSettings;
			return (spexportSettings.ExportMethod == SPExportMethodType.ExportAll && base.Settings.IncludeSecurity == SPIncludeSecurity.All) || this.HasUserLookup(userid);
		}

		// Token: 0x0600F978 RID: 63864 RVA: 0x006190A4 File Offset: 0x006172A4
		public bool ShouldExportGroup(int groupid)
		{
			SPExportSettings spexportSettings = base.Settings as SPExportSettings;
			return (spexportSettings.ExportMethod == SPExportMethodType.ExportAll && (base.Settings.IncludeSecurity == SPIncludeSecurity.All || base.Settings.IncludeSecurity == SPIncludeSecurity.WssOnly)) || this.HasGroupLookup(groupid);
		}

		// Token: 0x0600F979 RID: 63865 RVA: 0x006190EA File Offset: 0x006172EA
		public bool ShouldExportUserInfoListItems()
		{
			return base.Settings.IncludeSecurity == SPIncludeSecurity.All;
		}

		// Token: 0x0600F97A RID: 63866 RVA: 0x006190FA File Offset: 0x006172FA
		public bool ShouldExportUserIncr()
		{
			return base.Settings.IncludeSecurity == SPIncludeSecurity.All;
		}

		// Token: 0x0600F97B RID: 63867 RVA: 0x0061910A File Offset: 0x0061730A
		public bool ShouldExportGroupIncr()
		{
			return base.Settings.IncludeSecurity == SPIncludeSecurity.All || base.Settings.IncludeSecurity == SPIncludeSecurity.WssOnly;
		}

		// Token: 0x0600F97C RID: 63868 RVA: 0x0061912C File Offset: 0x0061732C
		public SPUser GetUserByLogin(string loginName)
		{
			SPUser spuser = null;
			if (string.IsNullOrEmpty(loginName))
			{
				return spuser;
			}
			if (this.UserLoginMap.ContainsKey(loginName))
			{
				spuser = this.UserLoginMap[loginName];
			}
			else
			{
				try
				{
					spuser = base.CurrentWeb.SiteUsers.GetByLoginNoThrow(loginName);
					this.UserLoginMap.Add(loginName, spuser);
				}
				catch (SPException)
				{
				}
			}
			return spuser;
		}

		// Token: 0x0600F97D RID: 63869 RVA: 0x00619198 File Offset: 0x00617398
		internal void SetNewList(SPWeb web, Guid listId)
		{
			try
			{
				if (this.ListFieldHelper.ListId != listId)
				{
					this.ListFieldHelper.SetNewList(web, listId);
				}
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode == -2130575322 || ex.ErrorCode == -2130575237)
				{
					base.Settings.Logger.Log(DeploymentLogSeverity.Warning, ex, false);
				}
			}
			catch (Exception ex2)
			{
				base.Settings.Logger.Log(DeploymentLogSeverity.Error, ex2, false);
			}
		}

		// Token: 0x17004D00 RID: 19712
		// (get) Token: 0x0600F97E RID: 63870 RVA: 0x00619238 File Offset: 0x00617438
		internal ListItemFieldHelper ListFieldHelper
		{
			get
			{
				if (this.m_ListFieldHelper == null)
				{
					this.m_ListFieldHelper = new ListItemFieldHelper(this);
				}
				return this.m_ListFieldHelper;
			}
		}

		// Token: 0x0600F97F RID: 63871 RVA: 0x00619254 File Offset: 0x00617454
		private void GetNextExportObjectBatch()
		{
			if (this.m_eof)
			{
				return;
			}
			this.ResetExportObjectList();
			using (SqlDataReader nextExportObjectBatchFromDatabase = this.GetNextExportObjectBatchFromDatabase())
			{
				ExportObject exportObject = null;
				while (nextExportObjectBatchFromDatabase.Read())
				{
					exportObject = this.CreateExportObjectFromResultset(nextExportObjectBatchFromDatabase);
					this.m_exportObjectList.Add(exportObject);
				}
				if (exportObject != null)
				{
					this.m_lastExportObjectOrdinal = exportObject.Ordinal;
				}
			}
		}

		// Token: 0x0600F980 RID: 63872 RVA: 0x006192C4 File Offset: 0x006174C4
		private void ResetExportObjectList()
		{
			this.m_exportObjectList = new List<ExportObject>(100);
			this.m_currentExportObjectListIndex = 0;
		}

		// Token: 0x0600F981 RID: 63873 RVA: 0x006192DC File Offset: 0x006174DC
		private SqlDataReader GetNextExportObjectBatchFromDatabase()
		{
			SqlDataReader sqlDataReader;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandText = "exec proc_DeplGetNextObjectBatch @LastOrdinal ";
				sqlCommand.Parameters.Add(new SqlParameter("@LastOrdinal", SqlDbType.Int));
				sqlCommand.Parameters["@LastOrdinal"].Value = this.m_lastExportObjectOrdinal;
				sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand);
			}
			return sqlDataReader;
		}

		// Token: 0x0600F982 RID: 63874 RVA: 0x0061935C File Offset: 0x0061755C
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
			exportObject.IsDeleted = reader.GetByte(6) != 0;
			exportObject.IsSiteRename = reader.GetByte(11) != 0;
			if (exportObject.IsSiteRename)
			{
				if (!this.IgnoredWebsMap.ContainsKey(exportObject.Id))
				{
					this.IgnoredWebsMap.Add(exportObject.Id, true);
				}
				exportObject.Id = exportObject.ParentWebId;
			}
			exportObject.IsProvisioned = reader.GetByte(12) != 0;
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

		// Token: 0x0600F983 RID: 63875 RVA: 0x006194C8 File Offset: 0x006176C8
		private void GetObjectData(ExportObject exportObject)
		{
			ObjectHelper objectHelper = base.GetObjectHelper(exportObject.ObjectType);
			if (this.IgnoredWebsMap.ContainsKey(exportObject.ParentWebId))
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
				ULS.SendTraceTag(1664104312U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed to retrieve data. Access denied to export object.", new object[0]));
			}
			if (this.IgnoredWebsMap.ContainsKey(exportObject.ParentWebId))
			{
				exportObject.IgnoreForExport = true;
			}
		}

		// Token: 0x0600F984 RID: 63876 RVA: 0x0061955C File Offset: 0x0061775C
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
			this.AddUserGroupLookup(pid, flag);
		}

		// Token: 0x0600F985 RID: 63877 RVA: 0x006195AC File Offset: 0x006177AC
		public void AddUserGroupLookup(int pid, bool bIsGroup)
		{
			if (!this.UserGroupExportMap.ContainsKey(pid))
			{
				this.UserGroupExportMap.Add(pid, bIsGroup);
				return;
			}
			bool flag = this.UserGroupExportMap[pid];
		}

		// Token: 0x0600F986 RID: 63878 RVA: 0x006195D8 File Offset: 0x006177D8
		private bool HasUserLookup(int userid)
		{
			if (this.UserGroupExportMap.ContainsKey(userid))
			{
				bool flag = this.UserGroupExportMap[userid];
				return !flag;
			}
			return false;
		}

		// Token: 0x0600F987 RID: 63879 RVA: 0x00619608 File Offset: 0x00617808
		private bool HasGroupLookup(int groupid)
		{
			return this.UserGroupExportMap.ContainsKey(groupid) && this.UserGroupExportMap[groupid];
		}

		// Token: 0x0600F988 RID: 63880 RVA: 0x00619634 File Offset: 0x00617834
		internal bool ShouldExportAlerts()
		{
			SPExportSettings spexportSettings = base.Settings as SPExportSettings;
			return spexportSettings.IncludeAlerts;
		}

		// Token: 0x04009A94 RID: 39572
		private int m_currentExportObjectListIndex;

		// Token: 0x04009A95 RID: 39573
		private List<ExportObject> m_exportObjectList;

		// Token: 0x04009A96 RID: 39574
		private int m_lastExportObjectOrdinal;

		// Token: 0x04009A97 RID: 39575
		private Dictionary<Guid, string> m_listToRootFolderMap;

		// Token: 0x04009A98 RID: 39576
		private Dictionary<int, bool> m_userGroupExportMap;

		// Token: 0x04009A99 RID: 39577
		private Dictionary<string, SPUser> m_userLoginMap;

		// Token: 0x04009A9A RID: 39578
		private Dictionary<Guid, bool> m_ignoredWebsMap;

		// Token: 0x04009A9B RID: 39579
		private Dictionary<Guid, bool> m_nonDocLibListWithModeration;

		// Token: 0x04009A9C RID: 39580
		private bool m_eof;

		// Token: 0x04009A9D RID: 39581
		private ListItemFieldHelper m_ListFieldHelper;

		// Token: 0x04009A9E RID: 39582
		private Guid m_SolutionGalleryId;

		// Token: 0x0200177F RID: 6015
		internal struct ExportObjectEnumerator : IEnumerator
		{
			// Token: 0x0600F989 RID: 63881 RVA: 0x00619653 File Offset: 0x00617853
			public ExportObjectEnumerator(ExportObjectManager objectManager)
			{
				this.m_objectManager = objectManager;
				this.m_currentNode = null;
			}

			// Token: 0x17004D01 RID: 19713
			// (get) Token: 0x0600F98A RID: 63882 RVA: 0x00619663 File Offset: 0x00617863
			public ExportObject Current
			{
				get
				{
					return this.m_currentNode;
				}
			}

			// Token: 0x17004D02 RID: 19714
			// (get) Token: 0x0600F98B RID: 63883 RVA: 0x0061966B File Offset: 0x0061786B
			object IEnumerator.Current
			{
				get
				{
					return this.m_currentNode;
				}
			}

			// Token: 0x0600F98C RID: 63884 RVA: 0x00619673 File Offset: 0x00617873
			public bool MoveNext()
			{
				this.m_currentNode = this.m_objectManager.MoveNext();
				return this.m_currentNode != null;
			}

			// Token: 0x0600F98D RID: 63885 RVA: 0x00619692 File Offset: 0x00617892
			public void Reset()
			{
				this.m_currentNode = null;
				this.m_objectManager.Reset();
			}

			// Token: 0x04009A9F RID: 39583
			private ExportObject m_currentNode;

			// Token: 0x04009AA0 RID: 39584
			private ExportObjectManager m_objectManager;
		}
	}
}
