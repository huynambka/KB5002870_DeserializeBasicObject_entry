using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200177D RID: 6013
	internal abstract class ObjectManager
	{
		// Token: 0x0600F94E RID: 63822 RVA: 0x006182F8 File Offset: 0x006164F8
		protected ObjectManager()
		{
			this.UpdateTokenTimeoutMinutes();
		}

		// Token: 0x0600F94F RID: 63823 RVA: 0x00618311 File Offset: 0x00616511
		public ObjectManager(SPDeployment deploymentDriver, SPSite site)
			: this()
		{
			this.m_site = site;
			this.m_deploymentDriver = deploymentDriver;
		}

		// Token: 0x0600F950 RID: 63824 RVA: 0x00618327 File Offset: 0x00616527
		public ObjectManager(SPDeployment deploymentDriver, SPSite site, SqlSession sqlSession, SPDeploymentSettings settings)
			: this()
		{
			this.m_site = site;
			this.m_sqlSession = sqlSession;
			this.m_Settings = settings;
			this.m_deploymentDriver = deploymentDriver;
		}

		// Token: 0x17004CF2 RID: 19698
		// (get) Token: 0x0600F951 RID: 63825 RVA: 0x0061834C File Offset: 0x0061654C
		public SPSite Site
		{
			get
			{
				return this.m_site;
			}
		}

		// Token: 0x17004CF3 RID: 19699
		// (get) Token: 0x0600F952 RID: 63826 RVA: 0x00618354 File Offset: 0x00616554
		// (set) Token: 0x0600F953 RID: 63827 RVA: 0x006183B3 File Offset: 0x006165B3
		internal SPWeb CurrentWeb
		{
			get
			{
				if (this.m_currentWeb != null)
				{
					if (DateTime.Now > this.m_RequestTimeout)
					{
						this.m_currentWeb.Close();
						this.m_currentWeb = null;
						this.OnCurrentWebClosed();
						this.RefreshSite();
						this.UpdateTokenTimeoutMinutes();
					}
					else
					{
						this.m_currentWeb.IncludeSupportingFolders = true;
					}
				}
				return this.m_currentWeb;
			}
			private set
			{
				this.m_currentWeb = value;
				if (this.m_currentWeb != null)
				{
					this.m_currentWeb.IncludeSupportingFolders = true;
				}
			}
		}

		// Token: 0x17004CF4 RID: 19700
		// (get) Token: 0x0600F954 RID: 63828 RVA: 0x006183D0 File Offset: 0x006165D0
		// (set) Token: 0x0600F955 RID: 63829 RVA: 0x006183D8 File Offset: 0x006165D8
		public SqlSession SqlSession
		{
			get
			{
				return this.m_sqlSession;
			}
			set
			{
				this.m_sqlSession = value;
			}
		}

		// Token: 0x17004CF5 RID: 19701
		// (get) Token: 0x0600F956 RID: 63830 RVA: 0x006183E1 File Offset: 0x006165E1
		// (set) Token: 0x0600F957 RID: 63831 RVA: 0x006183E9 File Offset: 0x006165E9
		public SPDeploymentSettings Settings
		{
			get
			{
				return this.m_Settings;
			}
			set
			{
				this.m_Settings = value;
			}
		}

		// Token: 0x17004CF6 RID: 19702
		// (get) Token: 0x0600F958 RID: 63832 RVA: 0x006183F2 File Offset: 0x006165F2
		public Dictionary<Guid, DeploymentObject> SystemObjectMap
		{
			get
			{
				if (this.m_systemObjectMap == null)
				{
					this.m_systemObjectMap = new Dictionary<Guid, DeploymentObject>();
				}
				return this.m_systemObjectMap;
			}
		}

		// Token: 0x17004CF7 RID: 19703
		// (get) Token: 0x0600F959 RID: 63833 RVA: 0x0061840D File Offset: 0x0061660D
		public Dictionary<Guid, DeploymentLookupList> LookupListMap
		{
			get
			{
				if (this.m_lookupListMap == null)
				{
					this.m_lookupListMap = new Dictionary<Guid, DeploymentLookupList>();
				}
				return this.m_lookupListMap;
			}
		}

		// Token: 0x17004CF8 RID: 19704
		// (get) Token: 0x0600F95A RID: 63834 RVA: 0x00618428 File Offset: 0x00616628
		internal Dictionary<Guid, bool> RootWebOnlyList
		{
			get
			{
				if (this.m_rootWebOnlyList == null)
				{
					this.m_rootWebOnlyList = new Dictionary<Guid, bool>();
				}
				return this.m_rootWebOnlyList;
			}
		}

		// Token: 0x0600F95B RID: 63835 RVA: 0x00618444 File Offset: 0x00616644
		public bool IsSystemObject(Guid objectId, SPObjectType objectType)
		{
			if (this.SystemObjectMap.ContainsKey(objectId))
			{
				DeploymentObject deploymentObject = this.SystemObjectMap[objectId];
				if (deploymentObject != null)
				{
					return deploymentObject.ObjectType == objectType;
				}
			}
			return false;
		}

		// Token: 0x0600F95C RID: 63836 RVA: 0x0061847A File Offset: 0x0061667A
		public void OnError(SPDeploymentErrorEventArgs e)
		{
			this.m_deploymentDriver.OnError(e);
		}

		// Token: 0x0600F95D RID: 63837 RVA: 0x00618488 File Offset: 0x00616688
		internal SafeControls GetWebPartSafeControlList(SPSite site)
		{
			if (this.m_WebPartSafeControls == null)
			{
				this.m_WebPartSafeControls = new SafeControls(site.WebApplication, site.Zone);
			}
			return this.m_WebPartSafeControls;
		}

		// Token: 0x17004CF9 RID: 19705
		// (get) Token: 0x0600F95E RID: 63838 RVA: 0x006184AF File Offset: 0x006166AF
		internal Dictionary<Guid, bool> VerifiedWebParts
		{
			get
			{
				return this.m_VerifiedWebParts;
			}
		}

		// Token: 0x0600F95F RID: 63839 RVA: 0x006184B8 File Offset: 0x006166B8
		public SPWeb GetWeb(Guid webId)
		{
			bool flag = true;
			return this.GetWeb(webId, ref flag);
		}

		// Token: 0x0600F960 RID: 63840 RVA: 0x006184D0 File Offset: 0x006166D0
		public SPWeb GetWeb(Guid webId, ref bool cache)
		{
			SPWeb spweb = null;
			if (this.CurrentWeb != null && this.CurrentWeb.ID == webId)
			{
				cache = true;
				return this.m_currentWeb;
			}
			try
			{
				ULS.SendTraceTag(24417093U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Opening web by id '{0}' from site id '{1}'", new object[]
				{
					webId,
					this.Site.ID
				});
				spweb = this.Site.OpenWeb(webId);
				if (spweb != null)
				{
					string title = spweb.Title;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24417094U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Exception occurred during OpenWeb. Error: {0}", new object[] { ex });
				if (!(ex is ArgumentException) && !(ex is FileNotFoundException) && !(ex is DirectoryNotFoundException))
				{
					throw;
				}
				spweb = null;
			}
			if (cache && spweb != null)
			{
				if (this.m_currentWeb != null)
				{
					this.m_currentWeb.Close();
					this.OnCurrentWebClosed();
				}
				this.CurrentWeb = spweb;
			}
			return spweb;
		}

		// Token: 0x0600F961 RID: 63841 RVA: 0x006185D4 File Offset: 0x006167D4
		public void SetCurrentWeb(SPWeb web)
		{
			if (this.m_currentWeb != null && this.m_currentWeb != web)
			{
				this.m_currentWeb.Close();
				this.OnCurrentWebClosed();
			}
			this.CurrentWeb = web;
		}

		// Token: 0x0600F962 RID: 63842 RVA: 0x006185FF File Offset: 0x006167FF
		public SPWeb GetWeb(SPResourcePath webUrl)
		{
			return this.GetWeb(SPResourcePath.GetDecodedUrlOrDefault(webUrl));
		}

		// Token: 0x0600F963 RID: 63843 RVA: 0x00618610 File Offset: 0x00616810
		public SPWeb GetWeb(string webUrl)
		{
			SPWeb spweb = null;
			if (this.CurrentWeb != null && this.CurrentWeb.ServerRelativeUrl == webUrl)
			{
				return this.m_currentWeb;
			}
			try
			{
				if (webUrl.Length == 0)
				{
					spweb = this.Site.OpenWeb(string.Empty);
				}
				else
				{
					spweb = this.Site.OpenWeb(webUrl);
				}
				if (spweb != null)
				{
					string title = spweb.Title;
				}
			}
			catch (ArgumentException)
			{
				if (spweb != null)
				{
					spweb.Close();
				}
				spweb = null;
			}
			catch (FileNotFoundException)
			{
				if (spweb != null)
				{
					spweb.Close();
				}
				spweb = null;
			}
			if (spweb != null)
			{
				if (this.m_currentWeb != null)
				{
					this.m_currentWeb.Close();
					this.OnCurrentWebClosed();
				}
				this.CurrentWeb = spweb;
			}
			return spweb;
		}

		// Token: 0x0600F964 RID: 63844 RVA: 0x006186D4 File Offset: 0x006168D4
		private void RefreshSite()
		{
			this.m_site.Close();
			SPExportSettings spexportSettings = this.Settings as SPExportSettings;
			if (spexportSettings != null && spexportSettings.UnattachedContentDatabase != null)
			{
				Uri uri = new Uri(this.Settings.SiteUrl);
				this.m_site = new SPSite(spexportSettings.UnattachedContentDatabase, uri, SPUnattachedDatabaseUtility.IsHostHeaderUrl(spexportSettings.UnattachedContentDatabase.WebApplication, uri));
			}
			else if (this.Settings.UserToken != null)
			{
				this.m_site = new SPSite(this.Settings.SiteUrl, this.Settings.UserToken);
			}
			else
			{
				this.m_site = new SPSite(this.Settings.SiteUrl);
			}
			if (this.m_deploymentDriver != null)
			{
				this.m_deploymentDriver.RefreshSite(this.m_site);
			}
			if (this.m_siteHelper != null)
			{
				this.m_siteHelper.RefreshSite(this.m_site);
			}
			if (this.m_securityHelper != null)
			{
				this.m_securityHelper.RefreshSite(this.m_site);
			}
			if (this.m_webHelper != null)
			{
				this.m_webHelper.RefreshSite(this.m_site);
			}
			if (this.m_listHelper != null)
			{
				this.m_listHelper.RefreshSite(this.m_site);
			}
			if (this.m_listItemHelper != null)
			{
				this.m_listItemHelper.RefreshSite(this.m_site);
			}
			if (this.m_folderHelper != null)
			{
				this.m_folderHelper.RefreshSite(this.m_site);
			}
			if (this.m_fileHelper != null)
			{
				this.m_fileHelper.RefreshSite(this.m_site);
			}
			if (this.m_alertHelper != null)
			{
				this.m_alertHelper.RefreshSite(this.m_site);
			}
			if (this.m_webStructureHelper != null)
			{
				this.m_webStructureHelper.RefreshSite(this.m_site);
			}
			if (this.m_contentTypeHelper != null)
			{
				this.m_contentTypeHelper.RefreshSite(this.m_site);
			}
			if (this.m_fieldHelper != null)
			{
				this.m_fieldHelper.RefreshSite(this.m_site);
			}
		}

		// Token: 0x0600F965 RID: 63845 RVA: 0x006188B4 File Offset: 0x00616AB4
		private void UpdateTokenTimeoutMinutes()
		{
			SPWebService contentService = SPWebService.ContentService;
			int num;
			if (contentService != null)
			{
				num = Convert.ToInt32(contentService.TokenTimeout.TotalMinutes);
			}
			else
			{
				num = 1440;
			}
			if (num <= 0)
			{
				num = 1440;
			}
			if (num > 120)
			{
				num -= 30;
			}
			else if (num > 10)
			{
				num = (num >> 2) * 3;
			}
			this.m_RequestTimeout = DateTime.Now.AddMinutes((double)num);
		}

		// Token: 0x0600F966 RID: 63846 RVA: 0x00618922 File Offset: 0x00616B22
		protected virtual void OnCurrentWebClosed()
		{
		}

		// Token: 0x0600F967 RID: 63847 RVA: 0x00618924 File Offset: 0x00616B24
		protected ObjectHelper GetObjectHelper(SPObjectType objectType)
		{
			switch (objectType)
			{
			case SPObjectType.Min:
				if (this.m_siteHelper == null)
				{
					this.m_siteHelper = new SiteObjectHelper();
				}
				return this.m_siteHelper;
			case SPObjectType.Web:
				if (this.m_webHelper == null)
				{
					this.m_webHelper = new WebObjectHelper(this.m_site, this.m_sqlSession, this);
				}
				return this.m_webHelper;
			case SPObjectType.Folder:
			case SPObjectType.DocLibFolder:
				if (this.m_folderHelper == null)
				{
					this.m_folderHelper = new FolderObjectHelper(this.m_site, this.m_sqlSession, this.m_Settings);
				}
				return this.m_folderHelper;
			case SPObjectType.List:
				if (this.m_listHelper == null)
				{
					this.m_listHelper = new ListObjectHelper(this.m_site, this.m_sqlSession, this.m_Settings);
				}
				return this.m_listHelper;
			case SPObjectType.ListItem:
				if (this.m_listItemHelper == null)
				{
					this.m_listItemHelper = new ListItemObjectHelper(this.m_site, this.m_sqlSession, this.m_Settings, this);
				}
				return this.m_listItemHelper;
			case SPObjectType.File:
			case SPObjectType.DocLibFile:
				if (this.m_fileHelper == null)
				{
					this.m_fileHelper = new FileObjectHelper(this.m_site, this.m_sqlSession, this.m_Settings);
				}
				return this.m_fileHelper;
			case SPObjectType.ContentType:
				if (this.m_contentTypeHelper == null)
				{
					this.m_contentTypeHelper = new ContentTypeObjectHelper(this.m_site, this.m_sqlSession);
				}
				return this.m_contentTypeHelper;
			case SPObjectType.WebStructure:
				if (this.m_webStructureHelper == null)
				{
					this.m_webStructureHelper = new WebStructureObjectHelper();
				}
				return this.m_webStructureHelper;
			case SPObjectType.Field:
				if (this.m_fieldHelper == null)
				{
					this.m_fieldHelper = new FieldTemplateObjectHelper(this.m_site, this.m_sqlSession);
				}
				return this.m_fieldHelper;
			case SPObjectType.Users:
			case SPObjectType.UserX:
			case SPObjectType.Groups:
			case SPObjectType.GroupX:
			case SPObjectType.Roles:
			case SPObjectType.RoleX:
			case SPObjectType.RoleAssignments:
			case SPObjectType.RoleAssignmentX:
				if (this.m_securityHelper == null)
				{
					this.m_securityHelper = new SecurityObjectHelper(this.m_site, this.m_sqlSession);
				}
				return this.m_securityHelper;
			case SPObjectType.Alert:
				if (this.m_alertHelper == null)
				{
					this.m_alertHelper = new AlertObjectHelper(this.m_site, this.m_sqlSession, this.m_Settings);
				}
				return this.m_alertHelper;
			}
			throw new ArgumentOutOfRangeException("objectType");
		}

		// Token: 0x0600F968 RID: 63848 RVA: 0x00618B48 File Offset: 0x00616D48
		protected ObjectHelper GetObjectHelper(Type objectType)
		{
			if (objectType == typeof(SPSite))
			{
				if (this.m_siteHelper == null)
				{
					this.m_siteHelper = new SiteObjectHelper();
				}
				return this.m_siteHelper;
			}
			if (objectType == typeof(SPWeb))
			{
				if (this.m_webHelper == null)
				{
					this.m_webHelper = new WebObjectHelper(this.m_site, this.m_sqlSession, this);
				}
				return this.m_webHelper;
			}
			if (objectType == typeof(SPList))
			{
				if (this.m_listHelper == null)
				{
					this.m_listHelper = new ListObjectHelper(this.m_site, this.m_sqlSession, this.m_Settings);
				}
				return this.m_listHelper;
			}
			if (objectType == typeof(SPFolder))
			{
				if (this.m_folderHelper == null)
				{
					this.m_folderHelper = new FolderObjectHelper(this.m_site, this.m_sqlSession, this.m_Settings);
				}
				return this.m_folderHelper;
			}
			if (objectType == typeof(SPListItem))
			{
				if (this.m_listItemHelper == null)
				{
					this.m_listItemHelper = new ListItemObjectHelper(this.m_site, this.m_sqlSession, this.m_Settings, this);
				}
				return this.m_listItemHelper;
			}
			if (objectType == typeof(SPAlert))
			{
				if (this.m_alertHelper == null)
				{
					this.m_alertHelper = new AlertObjectHelper(this.m_site, this.m_sqlSession, this.m_Settings);
				}
				return this.m_alertHelper;
			}
			if (objectType == typeof(DeploymentWebStructure))
			{
				if (this.m_webStructureHelper == null)
				{
					this.m_webStructureHelper = new WebStructureObjectHelper();
				}
				return this.m_webStructureHelper;
			}
			if (objectType == typeof(SPContentType))
			{
				if (this.m_contentTypeHelper == null)
				{
					this.m_contentTypeHelper = new ContentTypeObjectHelper(this.m_site, this.m_sqlSession);
				}
				return this.m_contentTypeHelper;
			}
			if (objectType == typeof(DeploymentFieldTemplate))
			{
				if (this.m_fieldHelper == null)
				{
					this.m_fieldHelper = new FieldTemplateObjectHelper(this.m_site, this.m_sqlSession);
				}
				return this.m_fieldHelper;
			}
			if (objectType == typeof(DeploymentUsers) || objectType == typeof(DeploymentGroups) || objectType == typeof(DeploymentRoles) || objectType == typeof(DeploymentRoleAssignments) || objectType == typeof(DeploymentUserX) || objectType == typeof(DeploymentGroupX) || objectType == typeof(DeploymentRoleX) || objectType == typeof(DeploymentRoleAssignmentX))
			{
				if (this.m_securityHelper == null)
				{
					this.m_securityHelper = new SecurityObjectHelper(this.m_site, this.m_sqlSession);
				}
				return this.m_securityHelper;
			}
			throw new ArgumentOutOfRangeException("objectType");
		}

		// Token: 0x04009A7E RID: 39550
		protected SqlSession m_sqlSession;

		// Token: 0x04009A7F RID: 39551
		private SPSite m_site;

		// Token: 0x04009A80 RID: 39552
		private SiteObjectHelper m_siteHelper;

		// Token: 0x04009A81 RID: 39553
		private SecurityObjectHelper m_securityHelper;

		// Token: 0x04009A82 RID: 39554
		private WebObjectHelper m_webHelper;

		// Token: 0x04009A83 RID: 39555
		private ListObjectHelper m_listHelper;

		// Token: 0x04009A84 RID: 39556
		private ListItemObjectHelper m_listItemHelper;

		// Token: 0x04009A85 RID: 39557
		private FolderObjectHelper m_folderHelper;

		// Token: 0x04009A86 RID: 39558
		private FileObjectHelper m_fileHelper;

		// Token: 0x04009A87 RID: 39559
		private AlertObjectHelper m_alertHelper;

		// Token: 0x04009A88 RID: 39560
		private WebStructureObjectHelper m_webStructureHelper;

		// Token: 0x04009A89 RID: 39561
		private ContentTypeObjectHelper m_contentTypeHelper;

		// Token: 0x04009A8A RID: 39562
		private FieldTemplateObjectHelper m_fieldHelper;

		// Token: 0x04009A8B RID: 39563
		private SPDeploymentSettings m_Settings;

		// Token: 0x04009A8C RID: 39564
		private Dictionary<Guid, DeploymentObject> m_systemObjectMap;

		// Token: 0x04009A8D RID: 39565
		private Dictionary<Guid, DeploymentLookupList> m_lookupListMap;

		// Token: 0x04009A8E RID: 39566
		private Dictionary<Guid, bool> m_rootWebOnlyList;

		// Token: 0x04009A8F RID: 39567
		private SPDeployment m_deploymentDriver;

		// Token: 0x04009A90 RID: 39568
		private SPWeb m_currentWeb;

		// Token: 0x04009A91 RID: 39569
		private DateTime m_RequestTimeout;

		// Token: 0x04009A92 RID: 39570
		private SafeControls m_WebPartSafeControls;

		// Token: 0x04009A93 RID: 39571
		private Dictionary<Guid, bool> m_VerifiedWebParts = new Dictionary<Guid, bool>();
	}
}
