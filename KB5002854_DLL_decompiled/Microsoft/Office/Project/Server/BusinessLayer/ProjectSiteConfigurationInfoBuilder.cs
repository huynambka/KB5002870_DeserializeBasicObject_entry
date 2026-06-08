using System;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectSiteConfigurationInfoBuilder
{
	private readonly IPlatformContext _context;

	private readonly ISharePointWrapper _sharepointWrapper;

	internal ProjectSiteConfigurationInfoBuilder(IPlatformContext context, ISharePointWrapper sharepointWrapper)
	{
		_context = context;
		_sharepointWrapper = sharepointWrapper;
	}

	public bool TryBuild(Guid projectUID, Guid wssServerUID, string wssWebFullUrl, int webTemplateLcid, string webTemplateName, Guid projectSiteModeFeatureUID, EnsureProjectSiteExistsPolicy policy, out ProjectSiteConfigurationInfo configInfo)
	{
		configInfo = new ProjectSiteConfigurationInfo();
		configInfo.OwnerUserName = _context.UserName;
		ProjectSiteAdminSettings projectSiteAdminSettings = GetProjectSiteAdminSettings();
		ProjectSiteCollectionDefaultSettings projectSiteCollectionDefaultSettings = null;
		Guid eptUid;
		try
		{
			eptUid = _context.Dal.Project.GetEptFromProject(projectUID);
		}
		catch (InvalidCastException)
		{
			_context.Error.SendTraceTag(34395094u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "No EPT returned for project {0}. Falling back to default EPT.", projectUID);
			eptUid = Project.GetDefaultEPT(_context).ENTERPRISE_PROJECT_TYPE_UID;
		}
		projectSiteCollectionDefaultSettings = new ProjectSiteCollectionDefaultSettings(_context.Dal, eptUid);
		configInfo.ShouldAddUserToSubWeb = projectSiteAdminSettings.ForceSyncProjectUsersToProjectSite;
		if (!TryGetWssInfoFromProjectUid(projectUID, out var dsProject))
		{
			return false;
		}
		if (!AssertValidWssServerUID(wssServerUID, wssWebFullUrl))
		{
			return false;
		}
		string absoluteUri = _sharepointWrapper.GetWssVirtualServerUriObjectFromWssServerUid(projectSiteCollectionDefaultSettings.GetSiteCollectionGuid()).AbsoluteUri;
		bool flag = false;
		if (webTemplateLcid > 0)
		{
			if (!AssertValidWebTemplateLCID(absoluteUri, webTemplateLcid, wssWebFullUrl))
			{
				return false;
			}
			configInfo.WebTemplateLcid = webTemplateLcid;
		}
		else
		{
			configInfo.WebTemplateLcid = projectSiteCollectionDefaultSettings.GetDefaultLanguage();
			flag = true;
		}
		bool flag2 = projectSiteModeFeatureUID == WSS.PWSManagedFeatureUid;
		string projectSiteTemplateName = GetProjectSiteTemplateName(projectUID, projectSiteCollectionDefaultSettings.GetTemplateName());
		if (!string.IsNullOrEmpty(webTemplateName))
		{
			if (!AssertValidWebTemplateName(absoluteUri, configInfo.WebTemplateLcid, webTemplateName, wssWebFullUrl))
			{
				return false;
			}
			configInfo.WebTemplateName = webTemplateName;
		}
		else
		{
			configInfo.WebTemplateName = projectSiteTemplateName;
			if (flag)
			{
				int currentLcid = configInfo.WebTemplateLcid;
				int[] array = _sharepointWrapper.SupportedTemplateLCID(absoluteUri, configInfo.WebTemplateName).ToArray();
				if (!array.Any((int lcid) => lcid == currentLcid))
				{
					_context.Error.SendTraceTag(2433183u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "The default language '{0}' is not supported for the template '{1}'. Looking for alternative languages installed", configInfo.WebTemplateLcid, configInfo.WebTemplateName);
					if (array.Length <= 0)
					{
						_context.Error.AddGeneralErrorTag(2433185u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "The template '{0}' was not found in any installed language", PSErrorID.EnterpriseProjectTypeInvalidWorkspaceTemplateName, configInfo.WebTemplateName);
						return false;
					}
					configInfo.WebTemplateLcid = array[0];
					_context.Error.SendTraceTag(2433184u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "The using language '{0}' for the template '{1}'.", configInfo.WebTemplateLcid, configInfo.WebTemplateName);
				}
			}
		}
		if (!AssertNonEmptyUrlOrAutomaticSiteCreationPolicy(flag2, wssWebFullUrl, projectSiteAdminSettings, projectUID))
		{
			return false;
		}
		if (!AssertProjectHasNoProjectSite(projectUID, dsProject))
		{
			return false;
		}
		if (!TryComputeProjectSiteLocation(projectUID, wssServerUID, wssWebFullUrl, projectSiteAdminSettings, projectSiteCollectionDefaultSettings, policy, configInfo))
		{
			return false;
		}
		if (!configInfo.SPWebExists && !AssertUserHasPermissionsToCreateAProjectSite(projectUID))
		{
			return false;
		}
		if (projectSiteAdminSettings.ForceProjectSitesIntoSPSiteHostingProjectData && (flag2 || !configInfo.SPWebExists))
		{
			Guid siteCollectionGuid = projectSiteCollectionDefaultSettings.GetSiteCollectionGuid();
			string siteCollectionUrl = projectSiteCollectionDefaultSettings.GetSiteCollectionUrl();
			if (!_sharepointWrapper.CheckIfUrlIsInDefaultSiteCollection(configInfo.WssWorkspaceUrl, siteCollectionGuid, siteCollectionUrl))
			{
				_context.Error.AddGeneralErrorTag(1361669u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Web is not a child of the default site collection", PSErrorID.WSSWebIsNotUnderDefaultCollection, projectUID, configInfo.WssWorkspaceUrl);
				return false;
			}
		}
		return true;
	}

	private ProjectSiteAdminSettings GetProjectSiteAdminSettings()
	{
		WssSettingsDataSet wssSettingsDataSet = new Admin(_context).ReadWssSettings();
		if (wssSettingsDataSet.WssAdmin.Rows.Count > 0)
		{
			return new ProjectSiteAdminSettings(wssSettingsDataSet.WssAdmin[0]);
		}
		throw new InvalidOperationException("ReadWssSettings unexpectedly returned no data");
	}

	private string GetProjectSiteTemplateName(Guid projectUID, string defaultTemplateName)
	{
		using IProjectServerDataReader projectServerDataReader = _context.Dal.Operational.Workflow.ReadWorkspaceTemplateForProject(projectUID);
		if (projectServerDataReader.Read())
		{
			return projectServerDataReader.GetString(0);
		}
		return defaultTemplateName;
	}

	private bool TryComputeProjectSiteLocation(Guid projectUID, Guid wssServerUID, string wssWebFullUrl, ProjectSiteAdminSettings psAdminSettings, ProjectSiteCollectionDefaultSettings defaultSettings, EnsureProjectSiteExistsPolicy policy, ProjectSiteConfigurationInfo configInfo)
	{
		if (string.IsNullOrEmpty(wssWebFullUrl))
		{
			configInfo.WssWorkspaceUrl = ComputeDefaultProjectSiteURL(projectUID, defaultSettings.GetSiteCollectionGuid(), psAdminSettings, defaultSettings);
			configInfo.CurrentWssServerUid = GetWssServerUidFromUrl(configInfo.WssWorkspaceUrl);
			return AssertValidProjectSiteLocation(configInfo, projectUID, policy);
		}
		configInfo.WssWorkspaceUrl = RemoveLeadingUnderscoresFromLastURLComponent(wssWebFullUrl);
		if (wssServerUID != Guid.Empty)
		{
			configInfo.CurrentWssServerUid = wssServerUID;
		}
		else
		{
			try
			{
				configInfo.CurrentWssServerUid = GetWssServerUidFromUrl(configInfo.WssWorkspaceUrl);
			}
			catch (Exception)
			{
				_context.Error.AddGeneralErrorTag(1361671u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Cannot obtain a valid WSS Server UID from URL", PSErrorID.WSSInvalidWssServerUid, wssServerUID, configInfo.WssWorkspaceUrl);
				return false;
			}
		}
		return AssertValidProjectSiteLocation(configInfo, projectUID, policy);
	}

	private bool AssertValidProjectSiteLocation(ProjectSiteConfigurationInfo configInfo, Guid projectUID, EnsureProjectSiteExistsPolicy policy)
	{
		string refSPWebName = string.Empty;
		string refNormalizedUrl = string.Empty;
		int num = _sharepointWrapper.CheckSPWebUrl(configInfo.WssWorkspaceUrl, checkSPWebPresence: true, comingFromPwa: true, ref refSPWebName, ref refNormalizedUrl);
		configInfo.SPWebName = refSPWebName;
		configInfo.NormalizedSPWebUrl = refNormalizedUrl;
		configInfo.SPWebExists = num == 4;
		if (num == 0 || (configInfo.SPWebExists && policy == EnsureProjectSiteExistsPolicy.TakeOverIfSiteAlreadyExists))
		{
			return true;
		}
		if (configInfo.SPWebExists)
		{
			_context.Error.AddGeneralErrorTag(1361674u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "The web that you are trying to create already exists.", PSErrorID.WSSWebAlreadyExists, projectUID, configInfo.WssWorkspaceUrl);
		}
		_context.Error.SendTraceTag(1361675u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "CreateWssSiteContent: Project workspace validation failed. Project Uid = {0}", projectUID);
		return false;
	}

	private Guid GetWssServerUidFromUrl(string wssWorkspaceUrl)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		Guid retUid = Guid.Empty;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(wssWorkspaceUrl);
			try
			{
				retUid = val.ID;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return retUid;
	}

	private static string RemoveLeadingUnderscoresFromLastURLComponent(string wssWebFullUrl)
	{
		string text = "";
		int num = wssWebFullUrl.LastIndexOf('/');
		if (num >= 0)
		{
			text = wssWebFullUrl.Substring(0, num + 1);
		}
		return text + wssWebFullUrl.Substring(num + 1).TrimStart('_');
	}

	private string ComputeDefaultProjectSiteURL(Guid projectUID, Guid currentWSSServerUID, ProjectSiteAdminSettings psAdminSettings, ProjectSiteCollectionDefaultSettings defaultSettings)
	{
		Guid siteCollectionGuid = defaultSettings.GetSiteCollectionGuid();
		string text = _sharepointWrapper.GetWssServerRootUrlFromWssServerUid(siteCollectionGuid);
		string siteCollectionUrl = defaultSettings.GetSiteCollectionUrl();
		if (!string.IsNullOrEmpty(siteCollectionUrl))
		{
			text = SPUtility.ConcatUrls(text, siteCollectionUrl);
		}
		string text2 = _context.Security.RunWithElevatedProjectServerPermissions(() => new Project(_context).GetProjectNameFromProjectUid(projectUID, DataStoreEnum.PublishedStore));
		return SPUtility.ConcatUrls(text, text2.TrimStart('_'));
	}

	private bool AssertProjectHasNoProjectSite(Guid projectUID, DataSet dsProject)
	{
		DataRow row = dsProject.Tables[0].Rows[0];
		if (!string.IsNullOrEmpty(row.Field<string>("WPROJ_STS_SUBWEB_NAME")))
		{
			_context.Error.AddGeneralErrorTag(1361677u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Given project already has a web associated with it", PSErrorID.WSSProjectAlreadyHasSpWeb, projectUID);
			return false;
		}
		return true;
	}

	private bool AssertNonEmptyUrlOrAutomaticSiteCreationPolicy(bool? isManaged, string wssWebFullUrl, ProjectSiteAdminSettings psAdminSettings, Guid projectUid)
	{
		if (isManaged == true)
		{
			AdminCreateSubWeb autoCreateSubweb = (AdminCreateSubWeb)_context.Dal.Project.GetAutoCreateSubweb(projectUid);
			if (string.IsNullOrEmpty(wssWebFullUrl) && autoCreateSubweb != AdminCreateSubWeb.Automatic)
			{
				_context.Error.SendTraceTag(1361678u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Not creating a site because the caller has not requested a Project Site and the Project Server service's Provisioning Mode is not set to automatically create one.");
				return false;
			}
		}
		return true;
	}

	private bool AssertValidWebTemplateName(string pwaUrl, int webTemplateLcid, string webTemplateName, string wssWebFullUrl)
	{
		if (!_sharepointWrapper.EnsureWebTemplate(pwaUrl, webTemplateLcid, webTemplateName))
		{
			_context.Error.AddGeneralErrorTag(1361679u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Invalid web template name passed in", PSErrorID.WSSWrongWebTemplate, wssWebFullUrl, webTemplateName);
			return false;
		}
		return true;
	}

	private bool AssertValidWebTemplateLCID(string pwaUrl, int webTemplateLcid, string wssWebFullUrl)
	{
		if (!_sharepointWrapper.EnsureWebTemplateLCID(pwaUrl, webTemplateLcid))
		{
			_context.Error.AddGeneralErrorTag(1361680u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Invalid web template LCID passed in", PSErrorID.WSSWrongWebTemplateLCID, wssWebFullUrl, webTemplateLcid);
			return false;
		}
		return true;
	}

	private bool AssertValidWssServerUID(Guid wssServerUID, string wssWebFullUrl)
	{
		if (wssServerUID != Guid.Empty && _sharepointWrapper.GetWssVirtualServerUriObjectFromWssServerUid(wssServerUID) == null)
		{
			_context.Error.AddGeneralErrorTag(1361681u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Invalid Wss UID was passed in", PSErrorID.WSSInvalidWssServerUid, wssServerUID, wssWebFullUrl);
			return false;
		}
		return true;
	}

	private bool TryGetWssInfoFromProjectUid(Guid projectUID, out DataSet dsProject)
	{
		Admin admin = new Admin(_context);
		if (!admin.TryGetWssInfoFromProjectUid(projectUID, out dsProject))
		{
			_context.Error.AddGeneralErrorTag(1361682u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Invalid Project UID was passed in", PSErrorID.WSSInvalidProjectUID, projectUID);
			return false;
		}
		return true;
	}

	private bool AssertUserHasPermissionsToCreateAProjectSite(Guid projectUID)
	{
		if (!UserHasPermissionToCreateAProjectSite(projectUID))
		{
			_context.Error.AddGeneralErrorTag(1361684u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "User does not have permission to create a WSS site.", PSErrorID.GeneralSecurityAccessDenied);
			return false;
		}
		return true;
	}

	private bool UserHasPermissionToCreateAProjectSite(Guid projUid)
	{
		if (!_context.Security.AccessCheckGlobalAnyOf(new Guid[2]
		{
			PSSecurityGlobalPermission.ManageWindowsSharePointServices,
			PSSecurityGlobalPermission.NewProject
		}))
		{
			return _context.Security.AccessCheckProject(PSSecurityCategoryPermission.PublishProject, projUid);
		}
		return true;
	}
}
