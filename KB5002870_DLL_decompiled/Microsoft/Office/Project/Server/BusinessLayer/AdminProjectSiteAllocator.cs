using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class AdminProjectSiteAllocator
{
	internal const string MPP_URL_LIST_PROP_KEY = "MppUrl";

	internal const string SYNCED_PROJECT_GUID_FIELD_NAME = "SyncedProjectGUID";

	private readonly IPlatformContext _context;

	private readonly ISharePointWrapper _sharepointWrapper;

	internal AdminProjectSiteAllocator(IPlatformContext context)
	{
		_context = context;
		_sharepointWrapper = new SharePointWrapper(_context);
	}

	internal void CreateProjectSite(Guid projectUID, Guid wssServerUID, string wssWebFullUrl, int webTemplateLcid, string webTemplateName)
	{
		_context.Error.SendTraceTag(1361624u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Creating a new Project Site [projectUID={0}] [wssServerUID={1}] [wssWebFullUrl=\"{2}\"] [webTemplateLcid={3}] [webTemplateName=\"{4}\"]", projectUID, wssServerUID, wssWebFullUrl, webTemplateLcid, webTemplateName);
		Guid pWSManagedFeatureUid = WSS.PWSManagedFeatureUid;
		EnsureProjectSiteExists(projectUID, wssServerUID, wssWebFullUrl, webTemplateLcid, webTemplateName, pWSManagedFeatureUid, EnsureProjectSiteExistsPolicy.FailIfSiteAlreadyExists);
	}

	internal void EnsureProjectSiteExists(Guid projectUID, Guid wssServerUID, string wssWebFullUrl, int webTemplateLcid, string webTemplateName, Guid projectSiteModeFeatureUID)
	{
		_context.Error.SendTraceTag(1361625u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Ensuring a Project Site exists [projectUID={0}] [wssServerUID={1}] [wssWebFullUrl=\"{2}\"] [webTemplateLcid={3}] [webTemplateName=\"{4}\"] [projectSiteModeFeatureUID={5}]", projectUID, wssServerUID, wssWebFullUrl, webTemplateLcid, webTemplateName, projectSiteModeFeatureUID);
		EnsureProjectSiteExists(projectUID, wssServerUID, wssWebFullUrl, webTemplateLcid, webTemplateName, projectSiteModeFeatureUID, EnsureProjectSiteExistsPolicy.TakeOverIfSiteAlreadyExists);
	}

	internal static void BreakLinkFromTaskListToDocLibMpp(SPWeb workspaceWeb)
	{
		SPList taskList = GetTaskList(workspaceWeb);
		if (taskList != null && taskList.RootFolder.Properties["MppUrl"] != null)
		{
			taskList.RootFolder.Properties.Remove("MppUrl");
			taskList.RootFolder.Update();
		}
	}

	internal static SPList GetTaskList(SPWeb workspaceWeb, bool ensureListIsOverwritable = false)
	{
		SPList taskListNoDefault = GetTaskListNoDefault(workspaceWeb);
		if (taskListNoDefault != null)
		{
			return taskListNoDefault;
		}
		if (ensureListIsOverwritable && GetPersistedTaskListUid(workspaceWeb) != Guid.Empty)
		{
			return null;
		}
		IEnumerable<SPList> source = from item in ((IEnumerable)workspaceWeb.Lists).OfType<SPList>()
			where (int)item.BaseTemplate == 171
			select item;
		return source.OrderBy((SPList item) => item.Created).FirstOrDefault();
	}

	internal static bool HasMppInDocLib(SPList projectTaskList)
	{
		if (projectTaskList == null)
		{
			throw new ArgumentNullException("projectTaskList");
		}
		string mppUrlPropertyValue = GetMppUrlPropertyValue(projectTaskList);
		if (string.IsNullOrEmpty(mppUrlPropertyValue) || mppUrlPropertyValue.Contains('/'))
		{
			return false;
		}
		SPWeb parentWeb = projectTaskList.ParentWeb;
		string serverRelativeUrl = parentWeb.ServerRelativeUrl;
		string text = SPUtility.ConcatUrls(serverRelativeUrl, SPUtility.ConcatUrls("SiteAssets", mppUrlPropertyValue));
		SPFile file = parentWeb.GetFile(text);
		if (file != null)
		{
			return file.Exists;
		}
		return false;
	}

	internal static void AppendQueryStringToMppUrl(ITracer tracer, SPList taskList, Guid projUid)
	{
		if (tracer == null)
		{
			throw new ArgumentNullException("tracer");
		}
		if (taskList == null)
		{
			throw new ArgumentNullException("taskList");
		}
		string text = GetMppUrlPropertyValue(taskList);
		int num = text.IndexOf('?');
		if (num >= 0)
		{
			tracer.SendTraceTag(1966726u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Stripping the query string from the existing {0} on list {1}: <{2}>", "MppUrl", taskList.ID, PIIUtility.FormatForPIIScrub(text));
			text = text.Substring(0, num);
		}
		string text2 = string.Format(CultureInfo.InvariantCulture, "{0}?p={1}", new object[2] { text, projUid });
		tracer.SendTraceTag(1966727u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Setting the \"{0}\" property of list {1} to <{2}>", "MppUrl", taskList.ID, PIIUtility.FormatForPIIScrub(text2));
		taskList.RootFolder.Properties["MppUrl"] = text2;
		taskList.Update();
	}

	private static void EnsureMppUrlHasNoQueryString(ITracer tracer, SPList taskList)
	{
		string mppUrlPropertyValue = GetMppUrlPropertyValue(taskList);
		if (mppUrlPropertyValue == null)
		{
			tracer.SendTraceTag(1966729u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Task list {0} has no {1} to update", taskList.ID, "MppUrl");
			return;
		}
		int num = mppUrlPropertyValue.IndexOf('?');
		if (num < 0)
		{
			tracer.SendTraceTag(1966730u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Task list {0} has an {1} with no query string <{2}>", taskList.ID, "MppUrl", PIIUtility.FormatForPIIScrub(mppUrlPropertyValue));
			return;
		}
		string text = mppUrlPropertyValue.Substring(0, num);
		tracer.SendTraceTag(1966731u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Updating the {0} property of task list {1} from <{2}> to <{3}>.", "MppUrl", taskList.ID, mppUrlPropertyValue, PIIUtility.FormatForPIIScrub(text));
		taskList.RootFolder.Properties["MppUrl"] = text;
		taskList.Update();
	}

	internal static bool HasMppInDocLib(SPWeb workspaceWeb)
	{
		SPList taskList = GetTaskList(workspaceWeb);
		if (taskList != null)
		{
			return HasMppInDocLib(taskList);
		}
		return false;
	}

	internal static void AssociateWorkspaceWithProject(ITracer tracer, SPWeb workspace, SPSite psiEndpoint, Guid projectUID)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		tracer.SendTraceTag(2426267u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "AssociateWorkspaceWithProject: associating web {0} with project {1} in the Project Server instance at {2}", workspace.ID, projectUID, psiEndpoint.Url);
		workspace.AllProperties["MSPWAPROJUID"] = projectUID.ToString(string.Empty, CultureInfo.InvariantCulture);
		workspace.AllProperties["PWAURL"] = psiEndpoint.Url.ToLowerInvariant();
		workspace.AllProperties["MSPWASITEUID"] = psiEndpoint.ID.ToString(string.Empty, CultureInfo.InvariantCulture);
		SPList taskList = GetTaskList(workspace);
		if (taskList != null)
		{
			workspace.AllProperties["DistinguishedListUid"] = taskList.ID.ToString(string.Empty, CultureInfo.InvariantCulture);
		}
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
		try
		{
			workspace.Update();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void DisassociatedWorkspaceFromProjectServer(SPWeb web)
	{
		DisassociatedWorkspaceFromProjectServer(ULSTracer.Instance, web);
	}

	internal static void DisassociatedWorkspaceFromProjectServer(ITracer tracer, SPWeb web)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		tracer.SendTraceTag(2426268u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "DisassociatedWorkspaceFromProjectServer: Clearing web properties for web {0}", web.ID);
		SPList taskListNoDefault = GetTaskListNoDefault(web);
		if (taskListNoDefault != null)
		{
			EnsureMppUrlHasNoQueryString(tracer, taskListNoDefault);
			if (!HasMppInDocLib(taskListNoDefault))
			{
				DeletedSyncedProjectGuidFieldFromTaskListSchema(taskListNoDefault);
			}
		}
		web.AllProperties.Remove("MSPWAPROJUID");
		web.AllProperties.Remove("PWAURL");
		web.AllProperties.Remove("DistinguishedListUid");
		web.AllProperties.Remove("MSPWASITEUID");
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
		try
		{
			web.Update();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void DeletedSyncedProjectGuidFieldFromTaskListSchema(SPList taskList)
	{
		SPField val = taskList.Fields.TryGetFieldByStaticName("SyncedProjectGUID");
		if (val != null)
		{
			val.AllowDeletion = true;
			val.Update();
			taskList.Fields.Delete("SyncedProjectGUID");
			taskList.Update();
		}
	}

	private static string GetMppUrlPropertyValue(SPList projectTaskList)
	{
		return projectTaskList.RootFolder.Properties["MppUrl"] as string;
	}

	private void EnsureProjectSiteExists(Guid projectUID, Guid wssServerUID, string wssWebFullUrl, int webTemplateLcid, string webTemplateName, Guid projectSiteModeFeatureUID, EnsureProjectSiteExistsPolicy policy)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (!TryGetProjectSiteConfigurationInfo(projectUID, wssServerUID, wssWebFullUrl, webTemplateLcid, webTemplateName, projectSiteModeFeatureUID, policy, out var configInfo))
		{
			ULS.SendTraceTag(1361626u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Not creating or taking over a Project Site because the function arguments were invalid");
			ULS.SendTraceTag(1361627u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "[projectUID={0}], [wssServerUID={1}], [wssWebFullUrl=\"{2}\"], [webTemplateLcid={3}], [webTemplateName=\"{4}\"], [projectSiteModeFeatureUID={5}], [policy={6}]", projectUID, wssServerUID, wssWebFullUrl, webTemplateLcid, webTemplateName, projectSiteModeFeatureUID, policy);
			return;
		}
		string wssRelativeUrl = string.Empty;
		SPMonitoredScope val2 = new SPMonitoredScope("Preparing to ensure that a Project SPSite exists at " + configInfo.NormalizedSPWebUrl);
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_000b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0011: Expected O, but got Unknown
					//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
					//IL_00f1: Expected O, but got Unknown
					//IL_014b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0152: Expected O, but got Unknown
					//IL_0287: Unknown result type (might be due to invalid IL or missing references)
					//IL_028c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0292: Expected O, but got Unknown
					//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
					//IL_03d5: Expected O, but got Unknown
					//IL_0407: Unknown result type (might be due to invalid IL or missing references)
					//IL_040e: Expected O, but got Unknown
					//IL_0445: Unknown result type (might be due to invalid IL or missing references)
					//IL_044c: Expected O, but got Unknown
					SPSite val3 = new SPSite(configInfo.WssWorkspaceUrl);
					try
					{
						_context.Error.SendTraceTag(1361628u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "CreateWssSiteContent: Creating project workspace. Project Uid={0}, workspace URL={1}, workspace name={2}", projectUID, configInfo.NormalizedSPWebUrl, PIIUtility.FormatForPIIScrub(configInfo.SPWebName));
						if (!AssertDomainCompatibility(val3, projectUID, configInfo.WssWorkspaceUrl) || !AssertContentDBIsReadWrite(val3, projectUID, configInfo.WssWorkspaceUrl) || !AssertWorkspaceNotAlreadyInUse(val3, projectUID, configInfo.WssWorkspaceUrl))
						{
							return;
						}
						try
						{
							SPMonitoredScope val4 = new SPMonitoredScope("Preparing to ensure that a Project SPWeb exists at " + configInfo.WssWorkspaceUrl);
							try
							{
								SPWeb val5 = EnsureSPWebExists(configInfo, val3, policy, projectSiteModeFeatureUID == WSS.PWSVisibilityFeatureUid);
								try
								{
									ULS.ShipAssertTag(1361629u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, val5 != null, "EnsureSPWebExists did not throw, but SPWeb is null");
									SPMonitoredScope val6 = new SPMonitoredScope("Adding Project Server features for " + val5.Name);
									try
									{
										if (val5.Features[WSS.PWSManagedFeatureUid] != null)
										{
											((StringDictionary)(object)val5.Properties)["PWAMODE_BYPASS_VALIDATION"] = "1";
											val5.Features.Remove(WSS.PWSManagedFeatureUid);
											((StringDictionary)(object)val5.Properties).Remove("PWAMODE_BYPASS_VALIDATION");
										}
										if (val5.Features[WSS.PWSVisibilityFeatureUid] != null)
										{
											((StringDictionary)(object)val5.Properties)["PWAMODE_BYPASS_VALIDATION"] = "1";
											val5.Features.Remove(WSS.PWSVisibilityFeatureUid);
											((StringDictionary)(object)val5.Properties).Remove("PWAMODE_BYPASS_VALIDATION");
										}
										if (val5.Features[WSS.PWSManagedFeatureUid] == null && val5.Features[WSS.PWSVisibilityFeatureUid] == null)
										{
											val5.AllProperties["MSPWAPROJUID"] = projectUID.ToString(string.Empty, CultureInfo.InvariantCulture);
											val5.AllProperties["MSPWASITEUID"] = _context.Site.ID.ToString(string.Empty, CultureInfo.InvariantCulture);
											SPSite val7 = new SPSite(_context.Site.ID, _context.UrlZone);
											try
											{
												val5.AllProperties["PWAURL"] = val7.Url;
											}
											finally
											{
												((IDisposable)val7)?.Dispose();
											}
											SPList taskList = GetTaskList(val5);
											if (taskList != null)
											{
												val5.AllProperties["DistinguishedListUid"] = taskList.ID.ToString(string.Empty, CultureInfo.InvariantCulture);
											}
											((StringDictionary)(object)val5.Properties)["PWAMODE_BYPASS_VALIDATION"] = "1";
											val5.Features.Add(projectSiteModeFeatureUID);
											((StringDictionary)(object)val5.Properties).Remove("PWAMODE_BYPASS_VALIDATION");
										}
										SPList taskList2 = GetTaskList(val5);
										if (taskList2 != null && projectSiteModeFeatureUID == WSS.PWSVisibilityFeatureUid)
										{
											ProjectModeVisibility projectModeVisibility = new ProjectModeVisibility(_context, ignoreErrorsNotFatalToSynchronizer: false);
											projectModeVisibility.TriggerInitialSyncFromList(projectUID, taskList2, val5, forcePublish: false);
										}
										if (val5.Features[WSS.WssProjectWorkspaceFeatureUid] == null)
										{
											val5.Features.Add(WSS.WssProjectWorkspaceFeatureUid);
										}
										val5.IsMultilingual = true;
										foreach (CultureInfo supportedUICulture in val3.RootWeb.SupportedUICultures)
										{
											val5.AddSupportedUICulture(supportedUICulture);
										}
										GrantAdditionalPermissionsInScope val8 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
										try
										{
											val5.Update();
										}
										finally
										{
											((IDisposable)val8)?.Dispose();
										}
									}
									finally
									{
										((IDisposable)val6)?.Dispose();
									}
									SPMonitoredScope val9 = new SPMonitoredScope("Handling Project Site feature activation for web " + val5.Name);
									try
									{
										new Security(_context).HandleProjectSiteFeatureActivation(val5);
									}
									finally
									{
										((IDisposable)val9)?.Dispose();
									}
									if (!configInfo.SPWebExists)
									{
										GrantAdditionalPermissionsInScope val10 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
										try
										{
											SetPWSTheme(val5);
										}
										finally
										{
											((IDisposable)val10)?.Dispose();
										}
									}
									wssServerUID = val3.ID;
									wssRelativeUrl = val5.ServerRelativeUrl;
								}
								finally
								{
									((IDisposable)val5)?.Dispose();
								}
							}
							finally
							{
								((IDisposable)val4)?.Dispose();
							}
						}
						catch (EnsureSPWebExistsFailedException ex)
						{
							string text = string.Format(CultureInfo.InvariantCulture, "CreateWssSiteContent: Creating project site failed! Project Uid={0}, site URL={1}, site name={2}. ", new object[3]
							{
								projectUID.ToString(string.Empty, CultureInfo.InvariantCulture),
								configInfo.NormalizedSPWebUrl,
								configInfo.SPWebName
							});
							string text2 = configInfo.NormalizedSPWebUrl + "/" + configInfo.SPWebName;
							_context.Error.AddGeneralErrorTag(1361630u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, text + ex.Message, PSErrorID.WSSCreateSiteFailure, projectUID, text2, configInfo.SPWebName);
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			if (!_context.Error.HasErrors)
			{
				PostProcessProjectSite(projectUID, wssServerUID, wssRelativeUrl, configInfo);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private void SetPWSTheme(SPWeb projectSiteWeb)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Setting PWS Theme for web " + projectSiteWeb.Name);
		try
		{
			SPSite val2 = new SPSite(_context.Site.ID, _context.Site.Zone, SPUserToken.SystemAccount);
			string themedCssFolderUrl;
			try
			{
				SPWeb val3 = val2.OpenWeb(_context.PWAWebId);
				try
				{
					themedCssFolderUrl = val3.ThemedCssFolderUrl;
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (!string.IsNullOrWhiteSpace(themedCssFolderUrl))
			{
				_context.Error.SendTraceTag(2422785u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Found Theme for the PWA Web, applying it to the Project Site with ID {0} as well", projectSiteWeb.ID);
				projectSiteWeb.ThemedCssFolderUrl = themedCssFolderUrl;
				projectSiteWeb.Update();
				_context.Error.SendTraceTag(2422786u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "PWA Web Theme applied to the Project Site with ID {0} as well", projectSiteWeb.ID);
			}
			else
			{
				_context.Error.SendTraceTag(2422787u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "No theme found for the PWA web, skipping...");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool AssertDomainCompatibility(SPSite topSite, Guid projectUID, string wssWorkspaceUrl)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Asserting Domain compatibility for " + wssWorkspaceUrl);
		try
		{
			if (!SPSite.ValidateDomainCompatibility(_context.Site, topSite))
			{
				_context.Error.AddGeneralErrorTag(1361631u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Project Site creation failed because the subscription ID of this site collection and the subscription of the target site collection do not match.", PSErrorID.GeneralSecurityAccessDenied, projectUID, wssWorkspaceUrl);
				ULS.SendTraceTag(1361632u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Not creating or taking over a Project Site at {0} for project {1} because {0} is not domain compatible with the SPSite with ID={2}", wssWorkspaceUrl, projectUID, topSite.ID);
				return false;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return true;
	}

	private bool AssertWorkspaceNotAlreadyInUse(SPSite topSite, Guid projectUID, string wssWorkspaceUrl)
	{
		Admin admin = new Admin(_context);
		DataSet allProjectsWSSInfo = admin.GetAllProjectsWSSInfo();
		foreach (DataRow row in allProjectsWSSInfo.Tables[0].Rows)
		{
			if (row.GetValue<Guid>("PROJ_UID") != projectUID && string.Compare(row.GetValue<string>("WSS_WORKSPACE_URL"), wssWorkspaceUrl, StringComparison.OrdinalIgnoreCase) == 0)
			{
				_context.Error.AddGeneralErrorTag(2405647u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "Project Site creation it is already in use by another project", PSErrorID.WSSSpWebAlreadyLinkedToProject, projectUID, wssWorkspaceUrl);
				return false;
			}
		}
		return true;
	}

	private bool AssertContentDBIsReadWrite(SPSite topSite, Guid projectUID, string wssWorkspaceUrl)
	{
		if (Admin.IsContentDBReadOnly(topSite))
		{
			_context.Error.AddGeneralErrorTag(1361633u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "CreateWssSiteContent", PSErrorID.GeneralWSSContentDBNotWritable);
			ULS.SendTraceTag(1361634u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Not creating or taking over a Project Site at {0} for project {1} because the content DB is read-only", wssWorkspaceUrl, projectUID);
			return false;
		}
		return true;
	}

	private void PostProcessProjectSite(Guid projectUID, Guid wssServerUID, string wssRelativeUrl, ProjectSiteConfigurationInfo configInfo)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Post processing project site at " + configInfo.WssWorkspaceUrl);
		try
		{
			if (_sharepointWrapper.WSSWebExists(configInfo.NormalizedSPWebUrl))
			{
				_context.Error.SendTraceTag(1361635u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "CreateWssSiteContent: Workspace created. Now trying to obtain Risks/Issues lists Uids, setting site propesties, creating roles and roling users. Project Uid={0}, workspace URL={1}, workspace name={2}", projectUID, configInfo.NormalizedSPWebUrl, PIIUtility.FormatForPIIScrub(configInfo.SPWebName));
				new Admin(_context).StoreProjectSiteBaseUrl(configInfo.CurrentWssServerUid);
				string serverRelativeUrl = _sharepointWrapper.GetServerRelativeUrl(configInfo.NormalizedSPWebUrl);
				Project project = new Project(_context);
				project.AddOrChangeProjectWorkspaceAddress(projectUID, serverRelativeUrl, configInfo.CurrentWssServerUid, _sharepointWrapper, configInfo.NormalizedSPWebUrl, configInfo.ShouldAddUserToSubWeb, synchronizeSitePermissions: true);
				ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
				serverEventManager.WssInterop.FireWssWorkspaceCreated(_context, new WssWorkspaceCreatedEventArgs(wssServerUID, wssRelativeUrl, projectUID, configInfo.WebTemplateLcid, configInfo.WebTemplateName));
			}
			else
			{
				_context.Error.AddGeneralErrorTag(1361664u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, $"CreateWssSiteContent: Creating project site failed! Project Uid={projectUID.ToString(string.Empty, CultureInfo.InvariantCulture)}, site URL={configInfo.NormalizedSPWebUrl}, site name={configInfo.SPWebName}. ", PSErrorID.WSSCreateSiteFailure, projectUID, configInfo.NormalizedSPWebUrl, configInfo.SPWebName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool TryGetProjectSiteConfigurationInfo(Guid projectUID, Guid wssServerUID, string wssWebFullUrl, int webTemplateLcid, string webTemplateName, Guid projectSiteModeFeatureUID, EnsureProjectSiteExistsPolicy policy, out ProjectSiteConfigurationInfo configInfo)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Trying to get project site configuration information for " + wssWebFullUrl);
		try
		{
			ProjectSiteConfigurationInfoBuilder projectSiteConfigurationInfoBuilder = new ProjectSiteConfigurationInfoBuilder(_context, _sharepointWrapper);
			return projectSiteConfigurationInfoBuilder.TryBuild(projectUID, wssServerUID, wssWebFullUrl, webTemplateLcid, webTemplateName, projectSiteModeFeatureUID, policy, out configInfo);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private SPWeb EnsureSPWebExists(ProjectSiteConfigurationInfo configInfo, SPSite topSite, EnsureProjectSiteExistsPolicy policy, bool force)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		SPWeb val = null;
		if (configInfo.SPWebExists)
		{
			if (policy != EnsureProjectSiteExistsPolicy.TakeOverIfSiteAlreadyExists)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Trying to EnsureSPWebExists with policy == {0} and an existing site", new object[1] { policy });
				throw new InvalidOperationException(message);
			}
			SPMonitoredScope val2 = new SPMonitoredScope("Opening existing SPWeb at " + configInfo.WssWorkspaceUrl);
			try
			{
				string siteRelativeUrlForWeb = GetSiteRelativeUrlForWeb(configInfo, topSite);
				val = ((!(siteRelativeUrlForWeb != "/")) ? topSite.OpenWeb() : topSite.OpenWeb(siteRelativeUrlForWeb));
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (!force && val.Features[WSS.PWSManagedFeatureUid] == null && val.Features[WSS.PWSVisibilityFeatureUid] == null)
			{
				throw new EnsureSPWebExistsFailedException("Cannot attach workspace without either PWSVisibility or PWSManaged feature enabled", null);
			}
			if (!val.IsRootWeb)
			{
				SPMonitoredScope val3 = new SPMonitoredScope("Breaking role inheritance for " + configInfo.WssWorkspaceUrl);
				try
				{
					((SPSecurableObject)val).BreakRoleInheritance(true);
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
		}
		else
		{
			val = CreateSPWeb(configInfo, topSite);
		}
		return val;
	}

	private static string GetSiteRelativeUrlForWeb(ProjectSiteConfigurationInfo configInfo, SPSite topSite)
	{
		Uri uri = new Uri(configInfo.NormalizedSPWebUrl);
		Uri uri2 = new Uri(topSite.Url);
		if (uri.Segments.Length < uri2.Segments.Length)
		{
			string format = "Can't compute relative URL for web because the full URL has less segments than the containing site's URL: \"{0}\" has less segments than \"{1}\"";
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, format, new object[2] { configInfo.NormalizedSPWebUrl, topSite.Url }));
		}
		string text = string.Join("", uri.Segments.Select((string s) => HttpUtility.UrlDecode(s)));
		string text2 = string.Join("", uri2.Segments.Select((string s) => HttpUtility.UrlDecode(s)));
		if (text.Length == text2.Length)
		{
			return "/";
		}
		string text3 = text.Substring(text2.Length);
		if (text3.StartsWith("/"))
		{
			text3 = text3.Substring(1);
		}
		return text3;
	}

	private static SPWeb CreateSPWeb(ProjectSiteConfigurationInfo configInfo, SPSite topSite)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0164: Expected O, but got Unknown
		//IL_029c: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected O, but got Unknown
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Creating SPWeb at " + configInfo.WssWorkspaceUrl);
		try
		{
			SPSite val2 = new SPSite(topSite.ID, SPUserToken.SystemAccount);
			try
			{
				val2.AllowUnsafeUpdates = true;
				SPWeb val3 = null;
				SPUser val4 = null;
				SPMonitoredScope val5 = new SPMonitoredScope("Adding the SPWeb at " + configInfo.WssWorkspaceUrl);
				try
				{
					int num = 15000;
					Random random = new Random();
					bool flag = false;
					for (int i = 0; i < 3; i++)
					{
						try
						{
							val3 = val2.AllWebs.Add(GetSiteRelativeUrlForWeb(configInfo, val2), configInfo.SPWebName, string.Empty, (uint)configInfo.WebTemplateLcid, configInfo.WebTemplateName, true, false);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(20709568u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "SPException caught in SPSite.AllWebs.Add method. We unsuccessfully completed attempt {0} of {1}. Going to retry. Exception: {2}", i + 1, 3, ex);
							if (i >= 2)
							{
								ULS.SendTraceTag(20709569u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "SPSite.AllWebs.Add failed after " + 3 + " retries. No more retries");
								throw;
							}
							Thread.Sleep(num + random.Next(1, 11));
							num *= 4;
							flag = true;
						}
						if (flag)
						{
							flag = false;
							continue;
						}
						break;
					}
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
				SPMonitoredScope val6 = new SPMonitoredScope("Setting owner and site logo for " + configInfo.WssWorkspaceUrl);
				try
				{
					try
					{
						val4 = val3.EnsureUser(configInfo.OwnerUserName);
					}
					catch (SPException ex2)
					{
						SPException ex3 = ex2;
						ULS.SendTraceTag(1361668u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Could not find the current user on the target site; leaving the project site's author as default. The exception returned from SPWeb.EnsureUser was: {0}", ex3);
					}
					if (val4 != null)
					{
						val3.Author = val4;
					}
					val3.IsMultilingual = true;
					val3.Update();
				}
				finally
				{
					((IDisposable)val6)?.Dispose();
				}
				SPMonitoredScope val7 = new SPMonitoredScope("Creating default association groups for " + val3.Name);
				try
				{
					val3.AssociatedOwnerGroup = null;
					val3.AssociatedMemberGroup = null;
					val3.AssociatedVisitorGroup = null;
					val3.CreateDefaultAssociatedGroups((string)null, (string)null, val3.Name);
				}
				finally
				{
					((IDisposable)val7)?.Dispose();
				}
				if (val4 != null)
				{
					SPMonitoredScope val8 = new SPMonitoredScope("Clear out the Associated Owner Group group for " + val3.Name);
					try
					{
						val3.AssociatedOwnerGroup.Users.RemoveCollection((from u in ((IEnumerable)val3.AssociatedOwnerGroup.Users).OfType<SPUser>()
							select ((SPPrincipal)u).LoginName).ToArray());
						val3.AssociatedOwnerGroup.AddUser(val4);
						val3.AssociatedOwnerGroup.Update();
					}
					finally
					{
						((IDisposable)val8)?.Dispose();
					}
				}
				BreakLinkFromTaskListToDocLibMpp(val3);
				return val3;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (SPException ex4)
		{
			SPException ex5 = ex4;
			StringBuilder stringBuilder = new StringBuilder();
			if (((Exception)(object)ex5).InnerException != null)
			{
				stringBuilder.Append(((Exception)(object)ex5).InnerException.ToString());
			}
			stringBuilder.Append(((object)ex5).ToString());
			if (-2130245272 == ex5.ErrorCode)
			{
				stringBuilder.Append("The specified file or folder name is too long.");
			}
			throw new EnsureSPWebExistsFailedException(stringBuilder.ToString(), (Exception)(object)ex5);
		}
		catch (FileNotFoundException ex6)
		{
			string text = ((ex6.InnerException != null) ? ex6.InnerException.ToString() : "[null]");
			string errorMessage = string.Format(CultureInfo.InvariantCulture, "CreateSPWeb: Creating of web {0} failed. Feature files may not be deployed or activated correctly. Wss reported error {1}. Inner exception: {2}", new object[3]
			{
				configInfo.NormalizedSPWebUrl,
				ex6.ToString(),
				text
			});
			throw new EnsureSPWebExistsFailedException(errorMessage, ex6);
		}
		catch (Exception ex7)
		{
			string text2 = ((ex7.InnerException != null) ? ex7.InnerException.ToString() : "[null]");
			string errorMessage2 = string.Format(CultureInfo.InvariantCulture, "CreateSPWeb: Creating of web {0} failed. Wss reported error {1}. Inner exception: {2}", new object[3]
			{
				configInfo.NormalizedSPWebUrl,
				ex7.ToString(),
				text2
			});
			throw new EnsureSPWebExistsFailedException(errorMessage2, ex7);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static SPList GetTaskListNoDefault(SPWeb workspaceWeb)
	{
		//IL_006b: Expected O, but got Unknown
		Guid persistedTaskListUid = GetPersistedTaskListUid(workspaceWeb);
		if (persistedTaskListUid != Guid.Empty)
		{
			try
			{
				return workspaceWeb.Lists[persistedTaskListUid];
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1943702u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "List with ID={0} could not be found for web with ID={1}. Error={2}", persistedTaskListUid, workspaceWeb.ID, ex);
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				ULS.SendTraceTag(2170892u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "List with ID={0} could not be found for web with ID={1}. Error={2}", persistedTaskListUid, workspaceWeb.ID, ex3);
			}
		}
		return null;
	}

	internal static Guid GetPersistedTaskListUid(SPWeb workspaceWeb)
	{
		string text = workspaceWeb.AllProperties["DistinguishedListUid"] as string;
		Guid result = Guid.Empty;
		if (!string.IsNullOrEmpty(text) && !Guid.TryParse(text, out result))
		{
			result = Guid.Empty;
		}
		return result;
	}
}
