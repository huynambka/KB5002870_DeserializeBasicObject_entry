using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using Microsoft.Office.Project.Server.Data;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.HealthRules.Database;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("2C490094-FFD8-4983-94B7-7A2A9D53237A")]
[PSWebServiceBackupBehavior]
internal sealed class PsiServiceApplication : SPIisWebServiceApplication, IPsiServiceApplication, IServiceIdentityWithAccessToDatabase, IServiceApplicationStaticDeployment
{
	private const string _typeNameFormat = "{0}, {1}, Version={2}, Culture=neutral, PublicKeyToken={3}";

	private const string EndUserHelpCollection = "PSEndUser";

	private const int ERROR_RETRY = 1237;

	internal const string ApplicationIdQueryString = "appid";

	internal const string SharedApplicationCreateLink = "/_admin/pwa/createpsiserviceapp.aspx";

	internal const string SharedApplicationEditLink = "/_admin/pwa/managepsiserviceapp.aspx";

	internal const string SharedApplicationManagePwaLink = "/_admin/pwa/managepwa.aspx";

	internal const string SharedApplicationCreatePwaLink = "/_admin/pwa/createpwa.aspx";

	private static Type _contextFactoryType;

	private static Type _configBusinessObjectType;

	private string _newUsername;

	internal static readonly Guid PwaSiteFeatureID;

	private ProjectSiteCollection _projectSiteCollection;

	public IEnumerable<IProjectDataStorage> Databases
	{
		get
		{
			List<IProjectDataStorage> list = new List<IProjectDataStorage>();
			foreach (SPWebApplication webApplication in WebApplications)
			{
				foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
				{
					try
					{
						if (((IEnumerable<SPContentDatabaseExtension>)contentDatabase.DatabaseExtensions).Any((SPContentDatabaseExtension extension) => ((object)extension).GetType().FullName == "Microsoft.Office.Project.Server.Database.Extension.ProjectDatabaseExtension"))
						{
							list.Add(ProjectContentDatabase.GetInstance(contentDatabase));
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6944910u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, "Exception while checking if the DB has ProjectDatabaseExtension enabled on it. DB:{0}, Exception:{1}", ((SPPersistedObject)contentDatabase).DisplayName, ex);
					}
				}
			}
			return list;
		}
	}

	internal IEnumerable<SPWebApplication> WebApplications => ((IEnumerable<SPWebApplication>)SPWebService.ContentService.WebApplications).Where((SPWebApplication webApp) => webApp.IsConnected(this)).ToArray();

	internal IEnumerable<SPServer> DatabaseServers => Databases.Select((IProjectDataStorage ps) => ps.SPDatabase.Server).Distinct((SPServer server) => ((SPPersistedObject)server).Id).ToArray();

	public override Guid ApplicationClassId => new Guid("5548BADA-C9C8-4F7E-8708-8E347154E16A");

	public override string TypeName => PrjAdminResourceManager.GetLocalizedString("PsiServiceApp_TypeName");

	public override System.Version ApplicationVersion => new System.Version("1.0.0.0");

	protected override string InstallPath
	{
		get
		{
			string installLocation = SetupUtility.InstallLocation;
			if (installLocation != null)
			{
				return Path.Combine(installLocation, "WebServices\\Shared\\ProjectServer");
			}
			return null;
		}
	}

	protected override string VirtualPath => "PSI";

	protected override string DefaultEndpointName => "http";

	[Obsolete("Not supported, please use ProjectInstanceManager", true)]
	public ProjectSiteCollection SiteCollection
	{
		get
		{
			if (_projectSiteCollection == null)
			{
				_projectSiteCollection = new ProjectSiteCollection(this);
			}
			return _projectSiteCollection;
		}
	}

	public override SPAdministrationLink ManageLink
	{
		get
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Expected O, but got Unknown
			string text = string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}", new object[3]
			{
				"/_admin/pwa/managepwa.aspx",
				"appid",
				((SPPersistedObject)this).Id
			});
			return new SPAdministrationLink(text);
		}
	}

	public override SPAdministrationLink PropertiesLink
	{
		get
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Expected O, but got Unknown
			string text = string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}", new object[3]
			{
				"/_admin/pwa/managepsiserviceapp.aspx",
				"appid",
				((SPPersistedObject)this).Id
			});
			return new SPAdministrationLink(text);
		}
	}

	public string Username
	{
		get
		{
			SecurityIdentifier securityIdentifier = ((SPIisWebServiceApplication)this).ApplicationPool.GetSecurityIdentifier();
			return securityIdentifier.Translate(typeof(NTAccount)).Value;
		}
	}

	internal IdentityType CurrentIdentityType
	{
		get
		{
			SecurityIdentifier securityIdentifier = ((SPIisWebServiceApplication)this).ApplicationPool.ProcessAccount.SecurityIdentifier;
			if (!securityIdentifier.IsWellKnown(WellKnownSidType.NetworkServiceSid))
			{
				if (!securityIdentifier.IsWellKnown(WellKnownSidType.LocalServiceSid))
				{
					if (!securityIdentifier.IsWellKnown(WellKnownSidType.LocalSystemSid))
					{
						return (IdentityType)3;
					}
					return (IdentityType)0;
				}
				return (IdentityType)1;
			}
			return (IdentityType)2;
		}
	}

	public SqlDatabaseRole[] SqlRolesTheIdentityMustBeIn => new SqlDatabaseRole[1] { ContentDatabaseRole.SPDataAccessRole };

	public string NewUsername => _newUsername ?? Username;

	static PsiServiceApplication()
	{
		PwaSiteFeatureID = new Guid("697C64B9-3DFF-4981-9394-0A62632120EC");
		AssemblyName assemblyName = new AssemblyName(Assembly.GetExecutingAssembly().FullName);
		byte[] publicKeyToken = assemblyName.GetPublicKeyToken();
		StringBuilder stringBuilder = new StringBuilder(20);
		byte[] array = publicKeyToken;
		foreach (byte b in array)
		{
			stringBuilder.AppendFormat("{0:x2}", b);
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0}, {1}, Version={2}, Culture=neutral, PublicKeyToken={3}", "Microsoft.Office.Project.Server.Base.ContextFactory", "Microsoft.Office.Project.Server", assemblyName.Version.ToString(), stringBuilder.ToString());
		string text2 = string.Format(CultureInfo.InvariantCulture, "{0}, {1}, Version={2}, Culture=neutral, PublicKeyToken={3}", "Microsoft.Office.Project.Server.BusinessLayer.Config", "Microsoft.Office.Project.Server", assemblyName.Version.ToString(), stringBuilder.ToString());
		try
		{
			_contextFactoryType = Type.GetType(text);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946565241u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "Exception occurred loading {0} type.\n Exception: {1}.", text, ex.ToString());
		}
		try
		{
			_configBusinessObjectType = Type.GetType(text2);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(946565242u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "Exception occurred loading {0} type.\n Exception: {1}.", text2, ex2.ToString());
		}
	}

	internal static PsiServiceApplication GetServiceAppByUrl(string url)
	{
		SPWebApplication webApp = SPWebApplication.Lookup(new Uri(url));
		return GetServiceAppByWebApp(webApp);
	}

	internal static PsiServiceApplication GetServiceAppByWebApp(SPWebApplication webApp)
	{
		GetServiceApplicationAndProxyByWebApplication(((SPPersistedObject)webApp).Id, out var serviceApplication, out var _);
		return serviceApplication;
	}

	internal static bool TryGetProjectServiceApp(SPWebApplication webApp, out PsiServiceApplication psiApp)
	{
		psiApp = null;
		if ((SPPersistedObject)(object)webApp == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(4506245u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Unexpected, "Cannot find the web application");
			return false;
		}
		psiApp = GetServiceAppByWebApp(webApp);
		if ((SPPersistedObject)(object)psiApp == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(4506246u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "Cannot find the project service application connected to web application with Id='{0}', Name='{1}'", ((SPPersistedObject)webApp).Id, ((SPPersistedObject)webApp).Name);
			return false;
		}
		return true;
	}

	private static bool GetServiceApplicationAndProxyByWebApplication(Guid webAppId, out PsiServiceApplication serviceApplication, out PsiServiceApplicationProxy serviceAppProxy)
	{
		serviceApplication = null;
		serviceAppProxy = null;
		SPPersistedObject obj = SPFarm.Local.GetObject(webAppId);
		SPWebApplication val = (SPWebApplication)(object)((obj is SPWebApplication) ? obj : null);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cannot find Web application with Id={0}", new object[1] { webAppId }));
		}
		PsiService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<PsiService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(4535065u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "Unable to find the PsiService in the config database");
			return false;
		}
		serviceAppProxy = val.ServiceApplicationProxyGroup.Proxies.OfType<PsiServiceApplicationProxy>().FirstOrDefault();
		if ((SPPersistedObject)(object)serviceAppProxy == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(4535066u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "Unable to find the PSI Service Application proxy for webApp id={0}", webAppId);
			return false;
		}
		PsiServiceApplicationProxy proxy = serviceAppProxy;
		serviceApplication = (from sa in ((IEnumerable)((SPService)value).Applications).OfType<PsiServiceApplication>()
			where ((SPServiceApplication)sa).IsConnected((SPServiceApplicationProxy)(object)proxy)
			select sa).FirstOrDefault();
		if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(4535067u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "Unable to find a PSI Service Application that owns the proxy id={0} for webApp id={1}", ((SPPersistedObject)proxy).Id, webAppId);
			return false;
		}
		return true;
	}

	internal static SPPersistedTypeDescription GetTypeDescription()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		return new SPPersistedTypeDescription(PrjAdminResourceManager.GetLocalizedString("PsiServiceApp_Name"), PrjAdminResourceManager.GetLocalizedString("PsiServiceApp_Desc"));
	}

	public PsiServiceApplication()
	{
	}

	public PsiServiceApplication(string name, PsiService service, SPIisWebServiceApplicationPool appPool)
		: base(name, (SPIisWebService)(object)service, appPool)
	{
		SetApplicationPool(appPool);
	}

	internal static IEnumerable<PsiServiceApplication> GetAllPsiServiceApplications()
	{
		return (from psi in ((IEnumerable)((SPService)PsiService.Local).Applications).OfType<PsiServiceApplication>()
			where (SPPersistedObject)(object)psi != (SPPersistedObject)null
			select psi).ToArray();
	}

	public string GetServiceApplicationName()
	{
		return ((SPPersistedObject)this).Name;
	}

	public override void Unprovision(bool deleteData)
	{
		ULS.SendTraceTag(963605048u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Unprovisioning service app {0}", ((SPPersistedObject)this).Name);
		if (ProjectInstanceManager.GetFirstValidInstance(this) != null)
		{
			throw new InvalidOperationException("Service application cannot be deleted due to existing project sites");
		}
		try
		{
			((SPIisWebServiceApplication)this).Unprovision(deleteData);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1414406u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ex);
			throw;
		}
	}

	public override void Delete()
	{
		ULS.SendTraceTag(963605049u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Delete service app {0}", ((SPPersistedObject)this).Name);
		if (ProjectInstanceManager.GetFirstValidInstance(this) != null)
		{
			throw new InvalidOperationException("Service application cannot be deleted due to existing project sites");
		}
		Type typeViaReflection = Utils.GetTypeViaReflection(Assembly.GetExecutingAssembly(), "Microsoft.Office.Project.Server.Administration.ServiceApplicationLevelTimerJob");
		Utils.ExecuteStaticMethodThroughReflection(typeViaReflection, "UnregisterAll", false, this);
		try
		{
			((SPIisWebServiceApplication)this).Delete();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1414407u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ex);
			throw;
		}
	}

	protected override void OnProcessIdentityChanged(SecurityIdentifier sid)
	{
		ULS.SendTraceTag(4735373u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Entering OnProcessIdentityChanged...");
		try
		{
			_newUsername = sid.Translate(typeof(NTAccount)).Value;
		}
		catch (IdentityNotMappedException ex)
		{
			_newUsername = null;
			ULS.SendExceptionTag(1381461u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ex, string.Format(CultureInfo.InvariantCulture, "Failed to obtain the NTAccount for new identity: {0}", new object[1] { sid }));
		}
		GrantServiceAppPermissions();
		((SPIisWebServiceApplication)this).OnProcessIdentityChanged(sid);
		OnApplicationPoolUpdated();
		ULS.SendTraceTag(4735374u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Leaving OnProcessIdentityChanged...");
	}

	public void Update(SPIisWebServiceApplicationPool appPool)
	{
		if ((SPPersistedObject)(object)appPool == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("Application Pool");
		}
		ULS.SendTraceTag(1650669176u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Updating application pool of service application {0} to {1}", ((SPPersistedObject)this).Name, appPool.Name);
		SetApplicationPool(appPool);
		((SPPersistedObject)this).Update(true);
		((SPPersistedObject)this).Provision();
	}

	internal IEnumerable<SPWebApplication> GetWebApplicationsWithFullControl()
	{
		SPWebService webService = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>();
		if (!((SPPersistedObject)(object)webService != (SPPersistedObject)null))
		{
			yield break;
		}
		foreach (SPWebApplication webApp in (SPPersistedObjectCollection<SPWebApplication>)new SPWebApplicationCollection(webService))
		{
			if (HasWebAppFullControl(webApp, Username))
			{
				yield return webApp;
			}
		}
	}

	private static bool HasWebAppFullControl(SPWebApplication webApp, string userName)
	{
		if (SPClaimProviderManager.IsEncodedClaim(userName))
		{
			SPClaim val = SPClaimProviderManager.Local.DecodeClaim(userName);
			userName = val.Value;
		}
		SPPolicy val2 = webApp.Policies[userName];
		if (val2 == null)
		{
			val2 = webApp.Policies[ClaimsHelper.ConvertAccountFormat(userName)];
			if (val2 == null)
			{
				return false;
			}
		}
		SPPolicyRole specialRole = webApp.PolicyRoles.GetSpecialRole((SPPolicyRoleType)4);
		if (specialRole == null)
		{
			return false;
		}
		return val2.PolicyRoleBindings[specialRole] != null;
	}

	private void GrantServiceAppPermissions()
	{
		ULS.SendTraceTag(4735375u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Entering GrantServiceAppPermissions...");
		foreach (IProjectDataStorage database in Databases)
		{
			GrantPermissionsToProjectSchema(database);
		}
		GrantAccessToWebApps(WebApplications.Select((SPWebApplication wa) => ((SPPersistedObject)wa).Id), NewUsername);
		ULS.SendTraceTag(1651192696u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "Granting {0} access to service application {1}.", NewUsername, ((SPPersistedObject)this).Name);
		SPIisWebServiceApplicationSecurity accessControl = ((SPIisWebServiceApplication)this).GetAccessControl();
		((SPAclSecurity<SPIisWebServiceApplicationRights>)(object)accessControl).SetAccessRule(new SPAclAccessRule<SPIisWebServiceApplicationRights>((IdentityReference)((SPIisWebServiceApplication)this).ApplicationPool.GetSecurityIdentifier(), (SPIisWebServiceApplicationRights)(-1)));
		((SPIisWebServiceApplication)this).SetAccessControl(accessControl);
		ULS.SendTraceTag(4735376u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Leaving GrantServiceAppPermissions...");
	}

	internal void GrantAccessToWebApps(IEnumerable<Guid> webApps, params string[] userNames)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		ULS.SendTraceTag(4735377u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Entering GrantAccessToWebApps...");
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			foreach (Guid webApp in webApps)
			{
				SPPersistedObject obj = SPFarm.Local.GetObject(webApp);
				SPWebApplication val = (SPWebApplication)(object)((obj is SPWebApplication) ? obj : null);
				if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
				{
					foreach (string item in userNames.Distinct())
					{
						try
						{
							if (!HasWebAppFullControl(val, item))
							{
								ULS.SendTraceTag(1651192697u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "Granting {0} full control to web application with Id='{1}', Name='{2}'", item, ((SPPersistedObject)val).Id, ((SPPersistedObject)val).Name);
								val.GrantAccessToProcessIdentity(item);
							}
						}
						catch (Exception ex)
						{
							ULSEvent.eventProvGrantServiceAppAccessFail.Send(item, ((object)val).ToString(), ex.ToString());
						}
					}
				}
			}
		});
		ULS.SendTraceTag(4735378u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Leaving GrantAccessToWebApps...");
	}

	internal void GrantPermissionsToProjectSchemaInContentDatabase(SPContentDatabase contentDatabase)
	{
		ULS.SendTraceTag(22872202u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Entering GrantPermissionsToProjectSchemaInContentDatabase...");
		if ((SPPersistedObject)(object)contentDatabase == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("contentDatabase");
		}
		GrantPermissionsToProjectSchema(ProjectContentDatabase.GetInstance(contentDatabase));
	}

	internal void GrantPermissionsToProjectSchema(IProjectDataStorage database)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		SPMonitoredScope val2 = new SPMonitoredScope("GrantPermissionsToProjectSchema");
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					DatabasePermissionsManager instance = DatabasePermissionsManager.GetInstance(this, database);
					instance.TryGrantServiceWindowsIdentitiesPermissionsToProjectServerSchema();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	internal PsiServiceApplicationProxy AddServiceProxy(string name)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(4735379u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Entering AddServiceProxy...");
		PsiService local = PsiService.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new InvalidOperationException("Project Server service not installed.");
		}
		if (!KillSwitch.SkipReprovisionPsiStaticProxyKillSwitch_IsActivated)
		{
			PsiServiceApplicationProxy psiServiceApplicationProxy = ((SPPersistedObjectCollection<SPService>)(object)((SPPersistedObject)this).Farm.Services).GetValue<PsiServiceApplicationProxy>();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)psiServiceApplicationProxy)
			{
				try
				{
					psiServiceApplicationProxy = (PsiServiceApplicationProxy)(object)local.CreateProxy(name, (SPServiceApplication)(object)this, null);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4555674u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Unexpected, "Failed to create service application proxy {0}. Exception: {1}", name, ex.ToString());
					throw;
				}
			}
			if ((int)((SPPersistedObject)psiServiceApplicationProxy).Status != 0 || ((SPIisWebServiceApplicationProxy)psiServiceApplicationProxy).ServiceEndpointUri != ((SPIisWebServiceApplication)this).Uri)
			{
				((SPPersistedObject)psiServiceApplicationProxy).Provision();
			}
			((SPPersistedObject)psiServiceApplicationProxy).Update(true);
			SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
			if (!val.Contains((SPServiceApplicationProxy)(object)psiServiceApplicationProxy))
			{
				val.Add((SPServiceApplicationProxy)(object)psiServiceApplicationProxy);
				((SPPersistedObject)val).Update();
			}
			GrantAccessToWebApps(WebApplications.Select((SPWebApplication wa) => ((SPPersistedObject)wa).Id), Username);
			if (SPFarm.IsSPO)
			{
				OnApplicationPoolUpdated();
			}
			ULS.SendTraceTag(4735380u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Leaving AddServiceProxy...");
			return psiServiceApplicationProxy;
		}
		PsiServiceApplicationProxy psiServiceApplicationProxy2 = null;
		try
		{
			psiServiceApplicationProxy2 = (PsiServiceApplicationProxy)(object)local.CreateProxy(name, (SPServiceApplication)(object)this, null);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(36708771u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Unexpected, "Failed to create service application proxy {0}. Exception: {1}", name, ex2.ToString());
			throw;
		}
		((SPPersistedObject)psiServiceApplicationProxy2).Provision();
		((SPPersistedObject)psiServiceApplicationProxy2).Update(true);
		SPServiceApplicationProxyGroup val2 = SPServiceApplicationProxyGroup.Default;
		val2.Add((SPServiceApplicationProxy)(object)psiServiceApplicationProxy2);
		((SPPersistedObject)val2).Update();
		GrantAccessToWebApps(WebApplications.Select((SPWebApplication wa) => ((SPPersistedObject)wa).Id), Username);
		if (SPFarm.IsSPO)
		{
			OnApplicationPoolUpdated();
		}
		ULS.SendTraceTag(36708800u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Leaving AddServiceProxy...");
		return psiServiceApplicationProxy2;
	}

	internal void ProjectSitePostProvisionSetup(ProjectInstance projectInstance)
	{
		if (projectInstance == null)
		{
			throw new ArgumentNullException("projectInstance");
		}
		if (projectInstance.SiteId == Guid.Empty)
		{
			throw new ArgumentException("Empty SiteId", "projectInstance");
		}
		string url = projectInstance.Url;
		try
		{
			ULSEvent.eventULS6038.Send(url);
			using IDisposable disposable = GetPlatformContext(projectInstance.SiteId);
			IAdminPostConfigSetup configObject = GetConfigObject(disposable);
			if (disposable == null || configObject == null)
			{
				ULSEvent.eventULS7010.Send(url);
				throw new ProvisionException("Failed to call post provision setup business object");
			}
			ULS.SendTraceTag(946627703u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Provisioning '{0}': Successfully got post provision setup business object.", url);
			ULSEvent.eventULS7011.Send(url);
			configObject.PostProvisioningSetup(projectInstance);
			ULSEvent.eventULS7012.Send(url);
		}
		catch (Exception ex)
		{
			ULSEvent.eventULS7013.Send(url, ex.Message);
			throw new ProvisionException(string.Format(CultureInfo.InvariantCulture, "Post provision setup failed. {0}", new object[1] { ex.Message }));
		}
		finally
		{
			ULS.SendTraceTag(2425489u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Provisioning '{0}': Resetting the IsUpdating flag to False.", url);
			projectInstance.IsUpdating = false;
			projectInstance.Update();
		}
		projectInstance.OnPostSiteProvision();
	}

	private void SetApplicationPool(SPIisWebServiceApplicationPool appPool)
	{
		if ((SPPersistedObject)(object)appPool == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("appPool");
		}
		((SPIisWebServiceApplication)this).ApplicationPool = appPool;
		_newUsername = appPool.GetSecurityIdentifier().Translate(typeof(NTAccount)).Value;
		GrantServiceAppPermissions();
	}

	internal static IDisposable GetPlatformContext(Guid siteId)
	{
		bool flag = false;
		try
		{
			flag = SPFarm.Local.CurrentUserIsAdministrator();
		}
		catch (UnauthorizedAccessException)
		{
		}
		if (flag)
		{
			return (IDisposable)_contextFactoryType.InvokeMember("CreatePlatformContextAsFarmAdmin", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[2]
			{
				siteId,
				(object)(SPUrlZone)0
			}, CultureInfo.InvariantCulture);
		}
		return (IDisposable)_contextFactoryType.InvokeMember("CreatePlatformContextForIdentity", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[3]
		{
			null,
			siteId,
			(object)(SPUrlZone)0
		}, CultureInfo.InvariantCulture);
	}

	private static IAdminPostConfigSetup GetConfigObject(object context)
	{
		return (IAdminPostConfigSetup)_configBusinessObjectType.InvokeMember("Config", BindingFlags.CreateInstance, null, null, new object[1] { context }, CultureInfo.InvariantCulture);
	}

	public override void Provision()
	{
		((SPIisWebServiceApplication)this).Provision();
		Type typeViaReflection = Utils.GetTypeViaReflection(Assembly.GetExecutingAssembly(), "Microsoft.Office.Project.Server.Administration.ServiceApplicationLevelTimerJob");
		Utils.ExecuteStaticMethodThroughReflection(typeViaReflection, "RegisterAll", false, this);
	}

	protected override void OnDependentProcessIdentityChanged()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		ULS.SendTraceTag(4735381u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Entering OnDependentProcessIdentityChanged...");
		if (SPFarm.IsSPO)
		{
			ULS.SendTraceTag(9315481u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Not doing anything in OnDependencyProcessIdentityChanged for SPO.");
		}
		else
		{
			SPMonitoredScope val = new SPMonitoredScope("Processing OnDependentProcessIdentityChanged to update any permissions needed.");
			try
			{
				((SPServiceApplication)this).OnDependentProcessIdentityChanged();
				OnApplicationPoolUpdated();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		ULS.SendTraceTag(4735382u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Leaving OnDependentProcessIdentityChanged...");
	}

	public HashSet<Guid> ReadProjectSiteIdsFromDatabase(SPContentDatabase database, Guid? siteId, bool onlineOnly = false)
	{
		if ((SPPersistedObject)(object)database == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("database");
		}
		try
		{
			IProjectServerSqlSession sessionWithoutSiteAffinity = SqlSessionManager.GetSessionWithoutSiteAffinity(((SPDatabase)database).DatabaseConnectionString);
			return ReadProjectSiteIds(sessionWithoutSiteAffinity, siteId, onlineOnly);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(4317411u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Could not read project siteId list from content database with Id='{0}', Name='{1}'. Exception was: {2}", ((SPPersistedObject)database).Id, ((SPPersistedObject)database).Name, ex);
			return null;
		}
	}

	internal static HashSet<Guid> ReadProjectSiteIds(IProjectServerSqlSession session, Guid? siteId, bool onlineOnly = false, bool excludeReadOnly = false)
	{
		HashSet<Guid> hashSet = new HashSet<Guid>();
		string text = $"SELECT SiteId FROM [{DataStoreEnum.PublishedStore.GetSchemaName(session)}].MSP_WEB_ADMIN";
		text = ((!siteId.HasValue) ? (text + " WHERE") : (text + " WHERE SiteId = @siteId AND "));
		text += " WADMIN_IS_DELETED = 0";
		if (excludeReadOnly)
		{
			text += "AND WADMIN_LOGICAL_READONLY = 0";
		}
		if (onlineOnly)
		{
			text = text + " AND WADMIN_IS_UPDATING = 0 AND WADMIN_PROVISIONING_RESULT & 0x" + 4278190080L.ToString("X") + " = 0";
		}
		using SqlCommand sqlCommand = new SqlCommand(text);
		if (siteId.HasValue)
		{
			sqlCommand.Parameters.AddWithValue("@siteId", siteId.Value);
		}
		using IProjectServerDataReader projectServerDataReader = session.ExecuteCommandDataReader(sqlCommand);
		while (projectServerDataReader.Read())
		{
			hashSet.Add(projectServerDataReader.GetGuid(0));
		}
		return hashSet;
	}

	internal static bool IsProjectInstanceDataInContentDatabase(SPSite site)
	{
		SPContentDatabase contentDatabase = site.ContentDatabase;
		if ((SPPersistedObject)(object)contentDatabase != (SPPersistedObject)null && ((IEnumerable<SPContentDatabaseExtension>)contentDatabase.DatabaseExtensions).Any((SPContentDatabaseExtension ex) => ex != null && ((object)ex).GetType().FullName == "Microsoft.Office.Project.Server.Database.Extension.ProjectDatabaseExtension"))
		{
			IProjectServerSqlSession sessionWithoutSiteAffinity = SqlSessionManager.GetSessionWithoutSiteAffinity(((SPDatabase)contentDatabase).DatabaseConnectionString);
			HashSet<Guid> hashSet = ReadProjectSiteIds(sessionWithoutSiteAffinity, site.ID);
			if (hashSet != null && hashSet.Count() > 0)
			{
				return true;
			}
		}
		return false;
	}

	internal void RemoveProjectWebInstanceDataForContent(Guid siteId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		try
		{
			IProjectDataStorage instance = ProjectContentDatabase.GetInstance(siteId);
			IProjectServerSqlSession session = SqlSessionManager.GetSession(instance, siteId, DatabaseAccessLevel.ReadWrite);
			for (int num = 1237; num == 1237; num = session.ExecuteStoredProcedureReturnVal(PSDatabaseUtility.GetSiteDeletionStoredProcedureName(), (SqlParameter[])null))
			{
				ULS.SendTraceTag(36722708u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Removing project web instance data");
			}
			ULS.SendTraceTag(36722709u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Removing project web instance data completed");
			SPSite val = new SPSite(siteId);
			try
			{
				if (val.Features[PwaSiteFeatureID] != null)
				{
					val.Features.Remove(PwaSiteFeatureID);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(4333788u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ex, string.Format(CultureInfo.InvariantCulture, "Failed to remove project instance data for SiteId='{0}'", new object[1] { siteId }));
			throw;
		}
	}

	internal static IEnumerable<SPContentDatabaseTestResult> RunProjectDatabaseHealthChecks(SPContentDatabase database)
	{
		IProjectDataStorage projectDataStorage = ProjectContentDatabase.GetInstance(database);
		SqlSessionManager.GetSessionWithoutSiteAffinity(projectDataStorage.GetConnectionString(DatabaseAccessLevel.Admin)).TestConnection();
		IDatabaseHealthRuleContext context = DatabaseHealthRuleContext.GetInstance(projectDataStorage);
		foreach (DatabaseHealthRule rule in DatabaseHealthRule.GetApplicableRules(context, projectDataStorage))
		{
			SPContentDatabaseTestResult result;
			try
			{
				result = rule.Check();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5629460u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Exception encountered when checking rule '{0}' for database '{1}' on '{2}' SQL server: {3}", rule.GetType().FullName, ((SPPersistedObject)database).Name, ((SPDatabase)database).NormalizedDataSource, ex);
				continue;
			}
			yield return result;
		}
	}

	private void OnApplicationPoolUpdated()
	{
		ULS.SendTraceTag(4735383u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Entering OnApplicationPoolUpdated...");
		foreach (IProjectDataStorage database in Databases)
		{
			GrantPermissionsToProjectSchema(database);
		}
		ULS.SendTraceTag(4735384u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Leaving OnApplicationPoolUpdated...");
	}

	SPServiceApplicationProxy IServiceApplicationStaticDeployment.CreateStaticLocalProxy()
	{
		ULS.SendTraceTag(5329988u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "Creating Project service proxy.");
		return (SPServiceApplicationProxy)(object)AddServiceProxy(PsiServiceProxy.GetDefaultProxyName(((SPPersistedObject)this).Name));
	}
}
