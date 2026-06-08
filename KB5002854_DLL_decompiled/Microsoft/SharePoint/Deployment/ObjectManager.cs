using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal abstract class ObjectManager
{
	protected SqlSession m_sqlSession;

	private SPSite m_site;

	private SiteObjectHelper m_siteHelper;

	private SecurityObjectHelper m_securityHelper;

	private WebObjectHelper m_webHelper;

	private ListObjectHelper m_listHelper;

	private ListItemObjectHelper m_listItemHelper;

	private FolderObjectHelper m_folderHelper;

	private FileObjectHelper m_fileHelper;

	private AlertObjectHelper m_alertHelper;

	private WebStructureObjectHelper m_webStructureHelper;

	private ContentTypeObjectHelper m_contentTypeHelper;

	private FieldTemplateObjectHelper m_fieldHelper;

	private SPDeploymentSettings m_Settings;

	private Dictionary<Guid, DeploymentObject> m_systemObjectMap;

	private Dictionary<Guid, DeploymentLookupList> m_lookupListMap;

	private Dictionary<Guid, bool> m_rootWebOnlyList;

	private SPDeployment m_deploymentDriver;

	private SPWeb m_currentWeb;

	private DateTime m_RequestTimeout;

	private SafeControls m_WebPartSafeControls;

	private Dictionary<Guid, bool> m_VerifiedWebParts = new Dictionary<Guid, bool>();

	public SPSite Site => m_site;

	internal SPWeb CurrentWeb
	{
		get
		{
			if (m_currentWeb != null)
			{
				if (DateTime.Now > m_RequestTimeout)
				{
					m_currentWeb.Close();
					m_currentWeb = null;
					OnCurrentWebClosed();
					RefreshSite();
					UpdateTokenTimeoutMinutes();
				}
				else
				{
					m_currentWeb.IncludeSupportingFolders = true;
				}
			}
			return m_currentWeb;
		}
		private set
		{
			m_currentWeb = value;
			if (m_currentWeb != null)
			{
				m_currentWeb.IncludeSupportingFolders = true;
			}
		}
	}

	public SqlSession SqlSession
	{
		get
		{
			return m_sqlSession;
		}
		set
		{
			m_sqlSession = value;
		}
	}

	public SPDeploymentSettings Settings
	{
		get
		{
			return m_Settings;
		}
		set
		{
			m_Settings = value;
		}
	}

	public Dictionary<Guid, DeploymentObject> SystemObjectMap
	{
		get
		{
			if (m_systemObjectMap == null)
			{
				m_systemObjectMap = new Dictionary<Guid, DeploymentObject>();
			}
			return m_systemObjectMap;
		}
	}

	public Dictionary<Guid, DeploymentLookupList> LookupListMap
	{
		get
		{
			if (m_lookupListMap == null)
			{
				m_lookupListMap = new Dictionary<Guid, DeploymentLookupList>();
			}
			return m_lookupListMap;
		}
	}

	internal Dictionary<Guid, bool> RootWebOnlyList
	{
		get
		{
			if (m_rootWebOnlyList == null)
			{
				m_rootWebOnlyList = new Dictionary<Guid, bool>();
			}
			return m_rootWebOnlyList;
		}
	}

	internal Dictionary<Guid, bool> VerifiedWebParts => m_VerifiedWebParts;

	protected ObjectManager()
	{
		UpdateTokenTimeoutMinutes();
	}

	public ObjectManager(SPDeployment deploymentDriver, SPSite site)
		: this()
	{
		m_site = site;
		m_deploymentDriver = deploymentDriver;
	}

	public ObjectManager(SPDeployment deploymentDriver, SPSite site, SqlSession sqlSession, SPDeploymentSettings settings)
		: this()
	{
		m_site = site;
		m_sqlSession = sqlSession;
		m_Settings = settings;
		m_deploymentDriver = deploymentDriver;
	}

	public bool IsSystemObject(Guid objectId, SPObjectType objectType)
	{
		if (SystemObjectMap.ContainsKey(objectId))
		{
			DeploymentObject deploymentObject = SystemObjectMap[objectId];
			if (deploymentObject != null)
			{
				return deploymentObject.ObjectType == objectType;
			}
		}
		return false;
	}

	public void OnError(SPDeploymentErrorEventArgs e)
	{
		m_deploymentDriver.OnError(e);
	}

	internal SafeControls GetWebPartSafeControlList(SPSite site)
	{
		if (m_WebPartSafeControls == null)
		{
			m_WebPartSafeControls = new SafeControls(site.WebApplication, site.Zone);
		}
		return m_WebPartSafeControls;
	}

	public SPWeb GetWeb(Guid webId)
	{
		bool cache = true;
		return GetWeb(webId, ref cache);
	}

	public SPWeb GetWeb(Guid webId, ref bool cache)
	{
		SPWeb sPWeb = null;
		if (CurrentWeb != null && CurrentWeb.ID == webId)
		{
			cache = true;
			return m_currentWeb;
		}
		try
		{
			ULS.SendTraceTag(24417093u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Opening web by id '{0}' from site id '{1}'", webId, Site.ID);
			sPWeb = Site.OpenWeb(webId);
			_ = sPWeb?.Title;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24417094u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Exception occurred during OpenWeb. Error: {0}", ex);
			if (!(ex is ArgumentException) && !(ex is FileNotFoundException) && !(ex is DirectoryNotFoundException))
			{
				throw;
			}
			sPWeb = null;
		}
		if (cache && sPWeb != null)
		{
			if (m_currentWeb != null)
			{
				m_currentWeb.Close();
				OnCurrentWebClosed();
			}
			CurrentWeb = sPWeb;
		}
		return sPWeb;
	}

	public void SetCurrentWeb(SPWeb web)
	{
		if (m_currentWeb != null && m_currentWeb != web)
		{
			m_currentWeb.Close();
			OnCurrentWebClosed();
		}
		CurrentWeb = web;
	}

	public SPWeb GetWeb(SPResourcePath webUrl)
	{
		return GetWeb(SPResourcePath.GetDecodedUrlOrDefault(webUrl));
	}

	public SPWeb GetWeb(string webUrl)
	{
		SPWeb sPWeb = null;
		if (CurrentWeb != null && CurrentWeb.ServerRelativeUrl == webUrl)
		{
			return m_currentWeb;
		}
		try
		{
			sPWeb = ((webUrl.Length != 0) ? Site.OpenWeb(webUrl) : Site.OpenWeb(string.Empty));
			_ = sPWeb?.Title;
		}
		catch (ArgumentException)
		{
			sPWeb?.Close();
			sPWeb = null;
		}
		catch (FileNotFoundException)
		{
			sPWeb?.Close();
			sPWeb = null;
		}
		if (sPWeb != null)
		{
			if (m_currentWeb != null)
			{
				m_currentWeb.Close();
				OnCurrentWebClosed();
			}
			CurrentWeb = sPWeb;
		}
		return sPWeb;
	}

	private void RefreshSite()
	{
		m_site.Close();
		if (Settings is SPExportSettings sPExportSettings && sPExportSettings.UnattachedContentDatabase != null)
		{
			Uri uri = new Uri(Settings.SiteUrl);
			m_site = new SPSite(sPExportSettings.UnattachedContentDatabase, uri, SPUnattachedDatabaseUtility.IsHostHeaderUrl(sPExportSettings.UnattachedContentDatabase.WebApplication, uri));
		}
		else if (Settings.UserToken != null)
		{
			m_site = new SPSite(Settings.SiteUrl, Settings.UserToken);
		}
		else
		{
			m_site = new SPSite(Settings.SiteUrl);
		}
		if (m_deploymentDriver != null)
		{
			m_deploymentDriver.RefreshSite(m_site);
		}
		if (m_siteHelper != null)
		{
			m_siteHelper.RefreshSite(m_site);
		}
		if (m_securityHelper != null)
		{
			m_securityHelper.RefreshSite(m_site);
		}
		if (m_webHelper != null)
		{
			m_webHelper.RefreshSite(m_site);
		}
		if (m_listHelper != null)
		{
			m_listHelper.RefreshSite(m_site);
		}
		if (m_listItemHelper != null)
		{
			m_listItemHelper.RefreshSite(m_site);
		}
		if (m_folderHelper != null)
		{
			m_folderHelper.RefreshSite(m_site);
		}
		if (m_fileHelper != null)
		{
			m_fileHelper.RefreshSite(m_site);
		}
		if (m_alertHelper != null)
		{
			m_alertHelper.RefreshSite(m_site);
		}
		if (m_webStructureHelper != null)
		{
			m_webStructureHelper.RefreshSite(m_site);
		}
		if (m_contentTypeHelper != null)
		{
			m_contentTypeHelper.RefreshSite(m_site);
		}
		if (m_fieldHelper != null)
		{
			m_fieldHelper.RefreshSite(m_site);
		}
	}

	private void UpdateTokenTimeoutMinutes()
	{
		SPWebService contentService = SPWebService.ContentService;
		int num = ((!(contentService != null)) ? 1440 : Convert.ToInt32(contentService.TokenTimeout.TotalMinutes));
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
		m_RequestTimeout = DateTime.Now.AddMinutes(num);
	}

	protected virtual void OnCurrentWebClosed()
	{
	}

	protected ObjectHelper GetObjectHelper(SPObjectType objectType)
	{
		switch (objectType)
		{
		case SPObjectType.Min:
			if (m_siteHelper == null)
			{
				m_siteHelper = new SiteObjectHelper();
			}
			return m_siteHelper;
		case SPObjectType.Web:
			if (m_webHelper == null)
			{
				m_webHelper = new WebObjectHelper(m_site, m_sqlSession, this);
			}
			return m_webHelper;
		case SPObjectType.List:
			if (m_listHelper == null)
			{
				m_listHelper = new ListObjectHelper(m_site, m_sqlSession, m_Settings);
			}
			return m_listHelper;
		case SPObjectType.ListItem:
			if (m_listItemHelper == null)
			{
				m_listItemHelper = new ListItemObjectHelper(m_site, m_sqlSession, m_Settings, this);
			}
			return m_listItemHelper;
		case SPObjectType.Folder:
		case SPObjectType.DocLibFolder:
			if (m_folderHelper == null)
			{
				m_folderHelper = new FolderObjectHelper(m_site, m_sqlSession, m_Settings);
			}
			return m_folderHelper;
		case SPObjectType.File:
		case SPObjectType.DocLibFile:
			if (m_fileHelper == null)
			{
				m_fileHelper = new FileObjectHelper(m_site, m_sqlSession, m_Settings);
			}
			return m_fileHelper;
		case SPObjectType.Alert:
			if (m_alertHelper == null)
			{
				m_alertHelper = new AlertObjectHelper(m_site, m_sqlSession, m_Settings);
			}
			return m_alertHelper;
		case SPObjectType.WebStructure:
			if (m_webStructureHelper == null)
			{
				m_webStructureHelper = new WebStructureObjectHelper();
			}
			return m_webStructureHelper;
		case SPObjectType.ContentType:
			if (m_contentTypeHelper == null)
			{
				m_contentTypeHelper = new ContentTypeObjectHelper(m_site, m_sqlSession);
			}
			return m_contentTypeHelper;
		case SPObjectType.Field:
			if (m_fieldHelper == null)
			{
				m_fieldHelper = new FieldTemplateObjectHelper(m_site, m_sqlSession);
			}
			return m_fieldHelper;
		case SPObjectType.Users:
		case SPObjectType.UserX:
		case SPObjectType.Groups:
		case SPObjectType.GroupX:
		case SPObjectType.Roles:
		case SPObjectType.RoleX:
		case SPObjectType.RoleAssignments:
		case SPObjectType.RoleAssignmentX:
			if (m_securityHelper == null)
			{
				m_securityHelper = new SecurityObjectHelper(m_site, m_sqlSession);
			}
			return m_securityHelper;
		default:
			throw new ArgumentOutOfRangeException("objectType");
		}
	}

	protected ObjectHelper GetObjectHelper(Type objectType)
	{
		if (objectType == typeof(SPSite))
		{
			if (m_siteHelper == null)
			{
				m_siteHelper = new SiteObjectHelper();
			}
			return m_siteHelper;
		}
		if (objectType == typeof(SPWeb))
		{
			if (m_webHelper == null)
			{
				m_webHelper = new WebObjectHelper(m_site, m_sqlSession, this);
			}
			return m_webHelper;
		}
		if (objectType == typeof(SPList))
		{
			if (m_listHelper == null)
			{
				m_listHelper = new ListObjectHelper(m_site, m_sqlSession, m_Settings);
			}
			return m_listHelper;
		}
		if (objectType == typeof(SPFolder))
		{
			if (m_folderHelper == null)
			{
				m_folderHelper = new FolderObjectHelper(m_site, m_sqlSession, m_Settings);
			}
			return m_folderHelper;
		}
		if (objectType == typeof(SPListItem))
		{
			if (m_listItemHelper == null)
			{
				m_listItemHelper = new ListItemObjectHelper(m_site, m_sqlSession, m_Settings, this);
			}
			return m_listItemHelper;
		}
		if (objectType == typeof(SPAlert))
		{
			if (m_alertHelper == null)
			{
				m_alertHelper = new AlertObjectHelper(m_site, m_sqlSession, m_Settings);
			}
			return m_alertHelper;
		}
		if (objectType == typeof(DeploymentWebStructure))
		{
			if (m_webStructureHelper == null)
			{
				m_webStructureHelper = new WebStructureObjectHelper();
			}
			return m_webStructureHelper;
		}
		if (objectType == typeof(SPContentType))
		{
			if (m_contentTypeHelper == null)
			{
				m_contentTypeHelper = new ContentTypeObjectHelper(m_site, m_sqlSession);
			}
			return m_contentTypeHelper;
		}
		if (objectType == typeof(DeploymentFieldTemplate))
		{
			if (m_fieldHelper == null)
			{
				m_fieldHelper = new FieldTemplateObjectHelper(m_site, m_sqlSession);
			}
			return m_fieldHelper;
		}
		if (objectType == typeof(DeploymentUsers) || objectType == typeof(DeploymentGroups) || objectType == typeof(DeploymentRoles) || objectType == typeof(DeploymentRoleAssignments) || objectType == typeof(DeploymentUserX) || objectType == typeof(DeploymentGroupX) || objectType == typeof(DeploymentRoleX) || objectType == typeof(DeploymentRoleAssignmentX))
		{
			if (m_securityHelper == null)
			{
				m_securityHelper = new SecurityObjectHelper(m_site, m_sqlSession);
			}
			return m_securityHelper;
		}
		throw new ArgumentOutOfRangeException("objectType");
	}
}
