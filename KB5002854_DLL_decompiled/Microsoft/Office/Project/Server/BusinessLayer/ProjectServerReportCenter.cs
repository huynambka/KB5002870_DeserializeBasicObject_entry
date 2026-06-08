using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.Win32;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectServerReportCenter : BusinessObject, IDisposable
{
	internal enum DocLibrary
	{
		DataConnections,
		Templates,
		Reports
	}

	internal enum ContentTarget
	{
		ForOlapDb = 2,
		ForOData
	}

	private const string REPORTCENTERCONTENTMETADATA = "ReportCenterContentMetadata.xml";

	internal const string REPORTCENTERDEFAULTRELATIVEURL = "ProjectBICenter";

	private DirectoryInfo SourceRootFolder;

	private ISharePointAccess _sharePointWrapper;

	private IHelpersFactory _helpersFactory;

	private bool _disposed;

	private string _disposedMessage;

	internal SPWeb RCWeb
	{
		get
		{
			if (_sharePointWrapper != null)
			{
				return _sharePointWrapper.RCWeb;
			}
			return null;
		}
	}

	public ProjectServerReportCenter(IPlatformContext context)
		: base(context)
	{
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0"))
		{
			string text = (string)registryKey.GetValue("InstallPath");
			SourceRootFolder = new DirectoryInfo(string.Format(CultureInfo.InvariantCulture, "{0}{1}ReportCenterContent\\ProjectServer\\", new object[2]
			{
				text,
				text.EndsWith("\\", StringComparison.Ordinal) ? string.Empty : "\\"
			}));
		}
		_helpersFactory = CreateHelpersFactory();
		_sharePointWrapper = CreateSharePointWrapper(_helpersFactory);
	}

	protected virtual IHelpersFactory CreateHelpersFactory()
	{
		return new MetadataHelpersFactory();
	}

	protected virtual ContentManager CreateContentManager(IMetadataLoader metadata)
	{
		return new ContentManager(metadata, _sharePointWrapper, SourceRootFolder.FullName);
	}

	protected virtual IMetadataLoader CreateMetadataLoader(CultureInfo[] cultures)
	{
		Dictionary<CultureInfo, Dictionary<Guid, string[]>> dictionary = new Dictionary<CultureInfo, Dictionary<Guid, string[]>>();
		foreach (CultureInfo cultureInfo in cultures)
		{
			if (!dictionary.ContainsKey(cultureInfo))
			{
				dictionary.Add(cultureInfo, GetCustomFieldNames(cultureInfo));
			}
		}
		return new MetadataLoader(_helpersFactory, dictionary);
	}

	protected virtual ISharePointAccess CreateSharePointWrapper(IHelpersFactory helpersFactory)
	{
		return new SharePointAccessObject(_context.Site, _context.PWAWebId);
	}

	public void OpenReportCenter()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ProjectServerReportCenter", _disposedMessage);
		string text = ReadReportCenterLinkFromPWA();
		if (string.IsNullOrEmpty(text))
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidLink, string.Format(CultureInfo.InvariantCulture, "Failed to read the Business Intelligence Center Url from the '{0}' site", new object[1] { _sharePointWrapper.PwaUrl }));
		}
		if (!_sharePointWrapper.OpenReportCenterWebByRelativeUrl(text))
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.WebNotFound, string.Format(CultureInfo.InvariantCulture, "Failed to open the Business Intelligence Center Site ({0}) from the '{1}' collection", new object[2] { text, _sharePointWrapper.PwaUrl }));
		}
		_sharePointWrapper.ValidateReportCenterWeb();
	}

	public bool OpenReportCenterIfExists()
	{
		try
		{
			OpenReportCenter();
			return RCWeb != null;
		}
		catch (PsReportCenterException ex)
		{
			_context.SendTraceTag(2413826u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed to try to open report center: Exception: {0}", new object[1] { ex.ToString() }));
			return false;
		}
	}

	public void UpdateReportCenterTitle(CultureInfo titleLanguage)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ProjectServerReportCenter", _disposedMessage);
		_sharePointWrapper.UpdateWebTitleWithTheLocalizedValue(titleLanguage, "$Resources:pws,REPORTCENTER_WEB_TITLE_TXT;", "$Resources:pws,REPORTCENTER_WEB_DESCRIPTION_TXT;");
	}

	public void DeployAllLegacyContent(CultureInfo[] cultures)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ProjectServerReportCenter", _disposedMessage);
		IMetadataLoader metadataLoader = CreateMetadataLoader(cultures);
		string fileName = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[2] { SourceRootFolder.FullName, "ReportCenterContentMetadata.xml" });
		metadataLoader.LoadFromFile(fileName);
		ContentManager deployer = CreateContentManager(metadataLoader);
		CubeAdmin cubeAdmin = null;
		bool flag = true;
		CubeSettingsDataSet cubeSettingsDataSet = _context.Dal.CubeAdmin.ReadOlapDatabaseSettingList();
		foreach (CubeSettingsDataSet.CubeSettingsRow row in cubeSettingsDataSet.CubeSettings.Rows)
		{
			Guid wADMIN_AS_DATABASE_UID = row.WADMIN_AS_DATABASE_UID;
			CubeStatus.OlapDatabaseStatus aS_DATABASE_STATUS = (CubeStatus.OlapDatabaseStatus)row.AS_DATABASE_STATUS;
			if (aS_DATABASE_STATUS == CubeStatus.OlapDatabaseStatus.Success)
			{
				if (cubeAdmin == null)
				{
					cubeAdmin = new CubeAdmin(_context);
				}
				DeployDataSourceInfo olapDatabaseInformation = GetOlapDatabaseInformation(cubeAdmin, wADMIN_AS_DATABASE_UID);
				if (!DeployContentInternal(deployer, cultures, olapDatabaseInformation))
				{
					flag = false;
				}
			}
		}
		if (!flag)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToDeployContent, "Deployment failed for at least one OLAP database");
		}
	}

	public void DeployAllContentForOlapDatabase(Guid olapDatabaseUid, CultureInfo[] cultures)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ProjectServerReportCenter", _disposedMessage);
		IMetadataLoader metadataLoader = CreateMetadataLoader(cultures);
		string fileName = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[2] { SourceRootFolder.FullName, "ReportCenterContentMetadata.xml" });
		metadataLoader.LoadFromFile(fileName);
		ContentManager deployer = CreateContentManager(metadataLoader);
		DeployDataSourceInfo olapDatabaseInformation = GetOlapDatabaseInformation(null, olapDatabaseUid);
		DeployContentInternal(deployer, cultures, olapDatabaseInformation);
	}

	public void DeployAllODataContent(CultureInfo[] cultures)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ProjectServerReportCenter", _disposedMessage);
		IMetadataLoader metadataLoader = CreateMetadataLoader(cultures);
		string fileName = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[2] { SourceRootFolder.FullName, "ReportCenterContentMetadata.xml" });
		metadataLoader.LoadFromFile(fileName);
		ContentManager deployer = CreateContentManager(metadataLoader);
		DeployDataSourceInfo oDataInformation = GetODataInformation();
		DeployContentInternal(deployer, cultures, oDataInformation);
	}

	public bool CheckIfReportCenterContentExistsForLanguage(int lcid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ProjectServerReportCenter", _disposedMessage);
		return Directory.Exists(string.Format(CultureInfo.InvariantCulture, "{0}ExcelContent\\{1}\\", new object[2] { SourceRootFolder.FullName, lcid }));
	}

	public void DeleteAllLegacyContent(CultureInfo[] cultures)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ProjectServerReportCenter", _disposedMessage);
		IMetadataLoader metadataLoader = CreateMetadataLoader(cultures);
		string fileName = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[2] { SourceRootFolder.FullName, "ReportCenterContentMetadata.xml" });
		metadataLoader.LoadFromFile(fileName);
		ContentManager deployer = CreateContentManager(metadataLoader);
		CubeAdmin cubeAdmin = null;
		bool flag = true;
		CubeSettingsDataSet cubeSettingsDataSet = _context.Dal.CubeAdmin.ReadOlapDatabaseSettingList();
		foreach (CubeSettingsDataSet.CubeSettingsRow row in cubeSettingsDataSet.CubeSettings.Rows)
		{
			Guid wADMIN_AS_DATABASE_UID = row.WADMIN_AS_DATABASE_UID;
			CubeStatus.OlapDatabaseStatus aS_DATABASE_STATUS = (CubeStatus.OlapDatabaseStatus)row.AS_DATABASE_STATUS;
			if (aS_DATABASE_STATUS == CubeStatus.OlapDatabaseStatus.Success)
			{
				if (cubeAdmin == null)
				{
					cubeAdmin = new CubeAdmin(_context);
				}
				DeployDataSourceInfo olapDatabaseInformation = GetOlapDatabaseInformation(cubeAdmin, wADMIN_AS_DATABASE_UID);
				if (!DeleteContentInternal(deployer, cultures, olapDatabaseInformation))
				{
					flag = false;
				}
			}
		}
		if (!flag)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToDeleteContent, "Delete failed for at least one OLAP database");
		}
	}

	private string ReadReportCenterLinkFromPWA()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ProjectServerReportCenter", _disposedMessage);
		return _sharePointWrapper.ReadReportCenterLink(_context);
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing && _sharePointWrapper != null)
			{
				_sharePointWrapper.Dispose();
				_sharePointWrapper = null;
			}
			_disposed = true;
			_disposedMessage = string.Format(CultureInfo.InvariantCulture, "dispose stacktrace = {0}, managed thread id = {1}", new object[2]
			{
				new StackTrace(),
				Thread.CurrentThread.ManagedThreadId
			});
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private bool DeployContentInternal(ContentManager deployer, CultureInfo[] cultures, DeployDataSourceInfo dsInfo)
	{
		try
		{
			Dictionary<ContentTarget, DeployDataSourceInfo> dictionary = new Dictionary<ContentTarget, DeployDataSourceInfo>();
			dictionary.Add(dsInfo.Target, dsInfo);
			deployer.DeployContent(dictionary, cultures);
			return true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1442373u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to deploy content for Project Server. Content Type: {0} Exception: {1}", new object[2]
			{
				dsInfo.Target.ToString(),
				ex.Message
			}));
			_context.Error.SendTraceTag(1442374u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to deploy content for Project Server. Content Type: {0} Stack trace: {1}", new object[2]
			{
				dsInfo.Target.ToString(),
				ex.ToString()
			}));
			return false;
		}
	}

	private bool DeleteContentInternal(ContentManager deployer, CultureInfo[] cultures, DeployDataSourceInfo dsInfo)
	{
		try
		{
			Dictionary<ContentTarget, DeployDataSourceInfo> dictionary = new Dictionary<ContentTarget, DeployDataSourceInfo>();
			dictionary.Add(dsInfo.Target, dsInfo);
			deployer.DeleteContent(dictionary, cultures);
			return true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1709714u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to delete content for Project Server. Content Type: {0} Exception: {1}", new object[2]
			{
				dsInfo.Target.ToString(),
				ex.Message
			}));
			return false;
		}
	}

	private Dictionary<Guid, string[]> GetCustomFieldNames(CultureInfo ci)
	{
		Dictionary<Guid, string[]> customFieldColumnNames = _context.Dal.Reporting.ReportingMetadata.GetCustomFieldColumnNames();
		CultureInfo cultureInfo = new CultureInfo(_context.DefaultLCID);
		if (!customFieldColumnNames.ContainsKey(CustomField.RBS_MD_PROP_UID))
		{
			customFieldColumnNames.Add(CustomField.RBS_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_RBS_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_RBS_NAME_TXT", ci)
			});
		}
		else
		{
			customFieldColumnNames[CustomField.RBS_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_RBS_NAME_TXT", ci);
		}
		if (!customFieldColumnNames.ContainsKey(CustomField.TEAM_MD_PROP_UID))
		{
			customFieldColumnNames.Add(CustomField.TEAM_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_TEAMNAME_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_TEAMNAME_NAME_TXT", ci)
			});
		}
		else
		{
			customFieldColumnNames[CustomField.TEAM_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_TEAMNAME_NAME_TXT", ci);
		}
		if (!customFieldColumnNames.ContainsKey(CustomField.COST_TYPE_MD_PROP_UID))
		{
			customFieldColumnNames.Add(CustomField.COST_TYPE_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_COSTTYPE_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_COSTTYPE_NAME_TXT", ci)
			});
		}
		else
		{
			customFieldColumnNames[CustomField.COST_TYPE_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_COSTTYPE_NAME_TXT", ci);
		}
		if (!customFieldColumnNames.ContainsKey(CustomField.PROJECT_STATE_MD_PROP_UID))
		{
			customFieldColumnNames.Add(CustomField.PROJECT_STATE_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_STATE_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_STATE_NAME_TXT", ci)
			});
		}
		else
		{
			customFieldColumnNames[CustomField.PROJECT_STATE_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_STATE_NAME_TXT", ci);
		}
		if (!customFieldColumnNames.ContainsKey(CustomField.TASK_HEALTH_MD_PROP_UID))
		{
			customFieldColumnNames.Add(CustomField.TASK_HEALTH_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_HEALTH_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_HEALTH_NAME_TXT", ci)
			});
		}
		else
		{
			customFieldColumnNames[CustomField.TASK_HEALTH_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_HEALTH_NAME_TXT", ci);
		}
		if (!customFieldColumnNames.ContainsKey(CustomField.PROJECT_IMPACT_MD_PROP_UID))
		{
			customFieldColumnNames.Add(CustomField.PROJECT_IMPACT_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_PROJECT_IMPACT_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_PROJECT_IMPACT_NAME_TXT", ci)
			});
		}
		else
		{
			customFieldColumnNames[CustomField.PROJECT_IMPACT_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_PROJECT_IMPACT_NAME_TXT", ci);
		}
		if (!customFieldColumnNames.ContainsKey(CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID))
		{
			customFieldColumnNames.Add(CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_RELATIVE_IMPORTANCE_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_RELATIVE_IMPORTANCE_NAME_TXT", ci)
			});
		}
		else
		{
			customFieldColumnNames[CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_RELATIVE_IMPORTANCE_NAME_TXT", ci);
		}
		if (!customFieldColumnNames.ContainsKey(CustomField.PROJECT_DEPARTMENT_MD_PROP_UID))
		{
			customFieldColumnNames.Add(CustomField.PROJECT_DEPARTMENT_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_PROJECT_DEPARTMENTS_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_PROJECT_DEPARTMENTS_NAME_TXT", ci)
			});
		}
		else
		{
			customFieldColumnNames[CustomField.PROJECT_DEPARTMENT_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_PROJECT_DEPARTMENTS_NAME_TXT", ci);
		}
		if (!customFieldColumnNames.ContainsKey(CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID))
		{
			customFieldColumnNames.Add(CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_RESOURCE_DEPARTMENTS_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_RESOURCE_DEPARTMENTS_NAME_TXT", ci)
			});
		}
		else
		{
			customFieldColumnNames[CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_RESOURCE_DEPARTMENTS_NAME_TXT", ci);
		}
		WorkflowConfigMetaData instance = WorkflowConfigMetaData.GetInstance(ci);
		WorkflowConfigMetaData instance2 = WorkflowConfigMetaData.GetInstance(cultureInfo);
		for (int i = 0; i < instance.CustomFields.Count; i++)
		{
			if (!customFieldColumnNames.ContainsKey(instance.CustomFields[i].PropUid))
			{
				customFieldColumnNames.Add(instance.CustomFields[i].PropUid, new string[2]
				{
					instance2.CustomFields[i].Name,
					instance.CustomFields[i].Name
				});
			}
			else
			{
				customFieldColumnNames[instance.CustomFields[i].PropUid][1] = instance.CustomFields[i].Name;
			}
		}
		return customFieldColumnNames;
	}

	private DeployDataSourceInfo GetOlapDatabaseInformation(CubeAdmin cubeAdmin, Guid olapDatabaseGuid)
	{
		if (cubeAdmin == null)
		{
			cubeAdmin = new CubeAdmin(_context);
		}
		CubeSettingsDataSet cubeSettingsDataSet = _context.Dal.Operational.CubeAdmin.ReadOlapDatabaseSetting(olapDatabaseGuid);
		if (cubeSettingsDataSet.CubeSettings.Rows.Count <= 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Failed to get Olap database information: The specified Olap database ('{0}}') was not found", new object[1] { olapDatabaseGuid.ToString(string.Empty, CultureInfo.InvariantCulture) }));
		}
		CubeSettingsDataSet.CubeSettingsRow cubeSettingsRow = cubeSettingsDataSet.CubeSettings[0];
		DeployDataSourceInfo instance = DeployDataSourceInfo.GetInstance(cubeSettingsRow.WADMIN_CUBE_OLAP_SERVER, cubeSettingsRow.WADMIN_CUBE_NAME, ContentTarget.ForOlapDb);
		if (string.IsNullOrEmpty(instance.ServerName) || string.IsNullOrEmpty(instance.DatabaseName))
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToGetOlapDbInfo, "Failed to get Olap database information");
		}
		return instance;
	}

	private DeployDataSourceInfo GetODataInformation()
	{
		DeployDataSourceInfo instance = DeployDataSourceInfo.GetInstance(_sharePointWrapper.PwaUrl, "N/A", ContentTarget.ForOData);
		if (string.IsNullOrEmpty(instance.ServerName))
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToGetODataInfo, "Failed to get OData information");
		}
		return instance;
	}
}
