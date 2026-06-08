using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("98541E50-1894-455b-BDA5-A5A2A4CEF7AF")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSolutionLanguagePack : SPPersistedObject, IBackupRestoreConfiguration, IBackupRestore
{
	[Guid("D34FACA2-07D8-40d0-8A94-1E42B16C743F")]
	internal class SolutionOperationStatus : SPPersistedObject
	{
		[Persisted]
		internal SPSolutionOperationResult LastOperationResult;

		[Persisted]
		internal DateTime LastOperationEndTime = DateTime.Now;

		[Persisted]
		internal string LastOperationDetails = string.Empty;

		public SolutionOperationStatus()
		{
		}

		public SolutionOperationStatus(string name, SPSolutionLanguagePack parent)
			: base(name, parent)
		{
		}
	}

	[Guid("F24C0C10-BCF5-447d-8F71-94F6E631E087")]
	internal sealed class DeploymentConfig : SPPersistedObject
	{
		internal const string GlobalName = "global-deployment";

		[Persisted]
		internal bool GlobalInstall;

		[Persisted]
		internal List<Guid> ServerIds;

		public DeploymentConfig()
		{
		}

		internal DeploymentConfig(string name, SPSolutionLanguagePack parent)
			: base(name, parent)
		{
			GlobalInstall = true;
			ServerIds = new List<Guid>();
		}

		internal bool DeployedToWebApplication(Guid id)
		{
			ULS.SendTraceTag(947206500u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Checking if deployed to webapp {0}", id.ToString());
			SPWebApplication sPWebApplication = (SPWebApplication)base.Parent.Farm.GetObject(id);
			if (sPWebApplication == null)
			{
				ULS.SendTraceTag(947206501u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Web application id {0} has been deleted", id.ToString());
				return false;
			}
			SPWebService sPWebService = (SPWebService)sPWebApplication.Parent;
			ULS.SendTraceTag(947206502u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Solution deployed to {0} servers for web app {1}. Service name : {2}. Instances count {3}", ServerIds.Count, sPWebApplication.GetResponseUri(SPUrlZone.Default).ToString(), (sPWebService.Name.Length > 0) ? sPWebService.Name : "Default", sPWebService.Instances.Count);
			if (sPWebService.Instances.Count == 0)
			{
				ULS.SendTraceTag(947206503u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : There are no instances for this service of name {0}", (sPWebService.Name.Length > 0) ? sPWebService.Name : "Default");
				return false;
			}
			foreach (SPServiceInstance instance in sPWebService.Instances)
			{
				if (instance.Status != SPObjectStatus.Online)
				{
					ULS.SendTraceTag(947206504u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Service instance in Server {0} not online", instance.Server.Name);
				}
				else if (!ServerIds.Contains(instance.Server.Id))
				{
					ULS.SendTraceTag(947206505u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Solution not deployed in Server {0} for web app {1}", instance.Server.Name, sPWebApplication.GetResponseUri(SPUrlZone.Default).ToString());
					return false;
				}
			}
			return true;
		}
	}

	internal class DeploymentConfigCollection : SPPersistedChildCollection<DeploymentConfig>
	{
		internal DeploymentConfigCollection(SPSolutionLanguagePack langpack)
			: base((SPPersistedObject)langpack)
		{
		}
	}

	private const string m_SolutionOpStatusName = "SolutionOperationStatus";

	[Persisted]
	private SPPersistedFile m_SolutionFile;

	[Persisted]
	private SPPersistedFile m_SolutionFileBackup;

	[Persisted]
	private bool m_HasGlobalAssembly;

	[Persisted]
	private bool m_HasBinAssembly;

	[Persisted]
	private bool m_HasWebAppResource;

	[Persisted]
	private bool m_HasTemplateFiles;

	[Persisted]
	private bool m_HasCasPolicies;

	private DeploymentConfigCollection m_DeploymentConfigs;

	[Persisted]
	private bool m_WebPartPackage;

	private SPFarmSolutionPackage m_SolutionPackage;

	[Persisted]
	private uint m_Lcid;

	[Persisted]
	private Guid m_Id = Guid.Empty;

	[Persisted]
	private SPServerRole m_DeploymentServerType = SPServerRole.WebFrontEnd;

	[Persisted]
	private bool m_ResetWebServer = true;

	[Persisted]
	private SPSolutionPackage.SPResetOnUpgrade m_ResetModeOnUpgrade = SPSolutionPackage.SPResetOnUpgrade.StartStop;

	[Persisted]
	private List<int> m_CompatibilityLevels;

	private List<Guid> m_lstGlobalDeploymentServers;

	internal bool ApplicationServerDeployment => DeploymentServerType == SPServerRole.Application;

	internal bool WfeGlobalDeployment
	{
		get
		{
			if (!ApplicationServerDeployment && !IsWebPartPackage)
			{
				return !ContainsWebApplicationResource;
			}
			return false;
		}
	}

	internal bool GlobalDeployment
	{
		get
		{
			if (!ApplicationServerDeployment)
			{
				return WfeGlobalDeployment;
			}
			return true;
		}
	}

	public bool Deployed
	{
		get
		{
			if (GlobalDeployment)
			{
				return GloballyDeployed();
			}
			foreach (DeploymentConfig deploymentConfig in DeploymentConfigs)
			{
				Guid id = new Guid(deploymentConfig.Name);
				if (deploymentConfig.DeployedToWebApplication(id))
				{
					return true;
				}
			}
			return false;
		}
	}

	public uint LocaleId => m_Lcid;

	public Collection<SPWebApplication> DeployedWebApplications
	{
		get
		{
			SPFarm farm = base.Parent.Farm;
			Collection<SPWebApplication> collection = new Collection<SPWebApplication>();
			foreach (DeploymentConfig deploymentConfig in DeploymentConfigs)
			{
				Guid id = new Guid(deploymentConfig.Name);
				SPWebApplication sPWebApplication = farm.GetObject(id) as SPWebApplication;
				if (sPWebApplication != null && deploymentConfig.DeployedToWebApplication(id))
				{
					collection.Add(sPWebApplication);
				}
			}
			return collection;
		}
	}

	public Collection<SPServer> DeployedServers
	{
		get
		{
			SPFarm farm = base.Parent.Farm;
			Collection<SPServer> collection = new Collection<SPServer>();
			foreach (DeploymentConfig deploymentConfig in DeploymentConfigs)
			{
				foreach (Guid serverId in deploymentConfig.ServerIds)
				{
					SPServer sPServer = farm.GetObject(serverId) as SPServer;
					if (sPServer != null && !collection.Contains(sPServer))
					{
						collection.Add(sPServer);
					}
				}
			}
			return collection;
		}
	}

	public bool IsWebPartPackage => m_WebPartPackage;

	public SPSolutionDeploymentState DeploymentState
	{
		get
		{
			SPSolutionDeploymentState result = SPSolutionDeploymentState.NotDeployed;
			if (Deployed)
			{
				if (!IsWebPartPackage)
				{
					result = ((ContainsWebApplicationResource && ContainsGlobalAssembly) ? SPSolutionDeploymentState.GlobalAndWebApplicationDeployed : ((!ContainsWebApplicationResource) ? SPSolutionDeploymentState.GlobalDeployed : SPSolutionDeploymentState.WebApplicationDeployed));
				}
				else
				{
					bool flag = false;
					foreach (DeploymentConfig deploymentConfig in DeploymentConfigs)
					{
						if (deploymentConfig.GlobalInstall)
						{
							flag = true;
							break;
						}
					}
					result = (flag ? SPSolutionDeploymentState.GlobalDeployed : SPSolutionDeploymentState.WebApplicationDeployed);
				}
			}
			return result;
		}
	}

	public SPPersistedFile SolutionFile => m_SolutionFile;

	public bool ContainsGlobalAssembly => m_HasGlobalAssembly;

	public bool ContainsBinAssembly => m_HasBinAssembly;

	public bool ContainsWebApplicationResource => m_HasWebAppResource;

	public bool ContainsCasPolicy => m_HasCasPolicies;

	public Guid SolutionId => m_Id;

	internal bool ContainsPreviousVersion => SolutionFileBackup != null;

	public SPSolutionOperationResult LastOperationResult
	{
		get
		{
			SolutionOperationStatus solutionOperationStatus = EnsureSolutionOperationStatus();
			return solutionOperationStatus.LastOperationResult;
		}
	}

	public DateTime LastOperationEndTime
	{
		get
		{
			SolutionOperationStatus solutionOperationStatus = EnsureSolutionOperationStatus();
			return solutionOperationStatus.LastOperationEndTime;
		}
	}

	public string LastOperationDetails
	{
		get
		{
			SolutionOperationStatus solutionOperationStatus = EnsureSolutionOperationStatus();
			return solutionOperationStatus.LastOperationDetails;
		}
	}

	public SPRunningJobStatus JobStatus
	{
		get
		{
			SPSolutionDeploymentJobDefinition sPSolutionDeploymentJobDefinition = SPSolutionDeploymentJobDefinition.RetrieveJob(base.Parent.Name, SolutionId, LocaleId, base.Farm);
			if (sPSolutionDeploymentJobDefinition == null)
			{
				throw new InvalidOperationException(SPResource.GetString("SolutionTimerJobDoesNotExist"));
			}
			return sPSolutionDeploymentJobDefinition.JobStatus;
		}
	}

	public bool JobExists => SPSolutionDeploymentJobDefinition.RetrieveJob(base.Parent.Name, SolutionId, LocaleId, base.Farm) != null;

	internal string LastOperationResultDescription => LastOperationResult.ToString();

	internal bool ResetWebServer => m_ResetWebServer;

	internal SPSolutionPackage.SPResetOnUpgrade ResetModeOnUpgrade => m_ResetModeOnUpgrade;

	internal SPServerRole DeploymentServerType => m_DeploymentServerType;

	internal List<int> CompatibilityLevels
	{
		get
		{
			if (m_CompatibilityLevels == null || m_CompatibilityLevels.Count == 0)
			{
				EnsureSolutionPackage();
				List<int> list = new List<int>();
				list.Add(m_SolutionPackage.CompatibilityLevel);
				return list;
			}
			return m_CompatibilityLevels;
		}
		set
		{
			m_CompatibilityLevels = value;
		}
	}

	internal DeploymentConfigCollection DeploymentConfigs
	{
		get
		{
			DeploymentConfigCollection deploymentConfigCollection = m_DeploymentConfigs;
			if (deploymentConfigCollection == null)
			{
				deploymentConfigCollection = (m_DeploymentConfigs = new DeploymentConfigCollection(this));
			}
			return deploymentConfigCollection;
		}
	}

	public override string DisplayName
	{
		get
		{
			string text = base.Parent.Name;
			if (LocaleId != 0)
			{
				text = text + "(" + LocaleId.ToString(NumberFormatInfo.InvariantInfo) + ")";
			}
			return text;
		}
	}

	private SPPersistedFile SolutionFileBackup
	{
		get
		{
			return m_SolutionFileBackup;
		}
		set
		{
			m_SolutionFileBackup = value;
		}
	}

	bool IBackupRestoreConfiguration.CanBackupRestoreAsConfiguration => true;

	string IBackupRestore.Name
	{
		get
		{
			string text = null;
			try
			{
				if (LocaleId != 0)
				{
					CultureInfo cultureInfo = new CultureInfo((int)LocaleId);
					text = cultureInfo.Name;
				}
			}
			catch
			{
			}
			if (string.IsNullOrEmpty(text))
			{
				text = Name;
			}
			return text;
		}
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired
	{
		get
		{
			if (SolutionFile != null && SolutionFile.FileSize >= 0)
			{
				return (ulong)SolutionFile.FileSize;
			}
			return 0uL;
		}
	}

	bool IBackupRestore.CanSelectForBackup
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	bool IBackupRestore.CanRenameOnRestore => false;

	bool IBackupRestore.CanSelectForRestore
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private void RefreshDeploymentConfigs()
	{
		m_DeploymentConfigs = null;
	}

	internal static string CabExtractionDirectory()
	{
		string empty = string.Empty;
		string text = Path.Combine(SPServer.GetWindowsTempDirectory(), "solution-");
		do
		{
			empty = text + Guid.NewGuid().ToString();
		}
		while (Directory.Exists(empty));
		ULS.SendTraceTag(947206506u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : CabExtractionDirectory : {0}", empty);
		EnsureDir(empty);
		return empty;
	}

	private void UpdateCompatibilityLevels(int compatibilityLevel, bool fDeploy)
	{
		if (fDeploy)
		{
			if (m_CompatibilityLevels == null)
			{
				m_CompatibilityLevels = new List<int>();
			}
			if (!m_CompatibilityLevels.Contains(compatibilityLevel))
			{
				m_CompatibilityLevels.Add(compatibilityLevel);
				ULS.SendTraceTag(2449408u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Add {0} into compatibility level list", compatibilityLevel);
			}
		}
		else
		{
			if (m_CompatibilityLevels != null && m_CompatibilityLevels.Contains(compatibilityLevel))
			{
				m_CompatibilityLevels.Remove(compatibilityLevel);
				ULS.SendTraceTag(2449409u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Remove {0} from compatibility level list", compatibilityLevel);
			}
			if (m_CompatibilityLevels != null && m_CompatibilityLevels.Count == 0)
			{
				m_CompatibilityLevels = null;
			}
		}
	}

	private void GetGlobalDeploymentServers()
	{
		m_lstGlobalDeploymentServers = new List<Guid>();
		if (ApplicationServerDeployment)
		{
			GetApplicationServers();
		}
		else
		{
			if (!WfeGlobalDeployment)
			{
				return;
			}
			ULS.SendTraceTag(947206507u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Getting list of WFE servers to deploy to");
			foreach (SPWebServiceInstance instance in SPWebService.ContentService.Instances)
			{
				if (instance.Status == SPObjectStatus.Online)
				{
					SPServer server = instance.Server;
					ULS.SendTraceTag(947206508u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Adding {0} as an WFE server", server.Name);
					if (!m_lstGlobalDeploymentServers.Contains(server.Id))
					{
						m_lstGlobalDeploymentServers.Add(server.Id);
					}
				}
			}
			foreach (SPWebServiceInstance instance2 in SPWebService.AdministrationService.Instances)
			{
				if (instance2.Status == SPObjectStatus.Online)
				{
					SPServer server2 = instance2.Server;
					ULS.SendTraceTag(947206509u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Adding {0} as an WFE server", server2.Name);
					if (!m_lstGlobalDeploymentServers.Contains(server2.Id))
					{
						m_lstGlobalDeploymentServers.Add(server2.Id);
					}
				}
			}
			ULS.SendTraceTag(947206510u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Number of unique servers running SharePoint Foundation in farm : {0}", m_lstGlobalDeploymentServers.Count);
		}
	}

	private void GetApplicationServers()
	{
		SPFarm farm = base.Parent.Farm;
		ULS.SendTraceTag(947206511u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Getting list of Application servers to deploy to");
		foreach (SPServer server in farm.Servers)
		{
			if (SPSolution.IsApplicationServer(server.Role))
			{
				ULS.SendTraceTag(947206512u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Adding {0} as an Application server", server.Name);
				m_lstGlobalDeploymentServers.Add(server.Id);
			}
		}
		ULS.SendTraceTag(947206513u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Number of application servers in farm : {0}", m_lstGlobalDeploymentServers.Count);
	}

	private bool GloballyDeployed()
	{
		ULS.SendTraceTag(947206514u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Checking if {0} is globally deployed.", DisplayName);
		DeploymentConfig deploymentConfig = DeploymentConfigs["global-deployment"];
		if (deploymentConfig == null)
		{
			ULS.SendTraceTag(947206515u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Global solution {0}, deployed to 0 servers. Deployment config object is null", DisplayName);
			return false;
		}
		GetGlobalDeploymentServers();
		ULS.SendTraceTag(947206516u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Global solution {0}, deployed to {1} servers, required servers : {2}", DisplayName, deploymentConfig.ServerIds.Count, m_lstGlobalDeploymentServers.Count);
		if (m_lstGlobalDeploymentServers.Count == 0)
		{
			return false;
		}
		foreach (Guid lstGlobalDeploymentServer in m_lstGlobalDeploymentServers)
		{
			if (!deploymentConfig.ServerIds.Contains(lstGlobalDeploymentServer))
			{
				ULS.SendTraceTag(947206517u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Global solution {0}, not yet deployed to {1}", DisplayName, lstGlobalDeploymentServer.ToString());
				return false;
			}
		}
		return true;
	}

	private void EnsureSolutionPackage()
	{
		if (m_SolutionPackage == null)
		{
			if (SolutionFile == null)
			{
				throw new InvalidOperationException(SPResource.GetString("SolutionNoCabFile"));
			}
			m_SolutionPackage = CreateSolutionPackage(SolutionFile);
			if (m_SolutionPackage.WspSolutionDependencies.Count > 0)
			{
				string text = string.Empty;
				SPSolutionCollection solutions = SPFarm.Local.Solutions;
				foreach (SPSolutionPackage.SolutionDependencies wspSolutionDependency in m_SolutionPackage.WspSolutionDependencies)
				{
					if (wspSolutionDependency.SolutionId == Guid.Empty)
					{
						text = text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString("ActivationSolutionDependencyEmpty"));
						continue;
					}
					SPSolution sPSolution = solutions[wspSolutionDependency.SolutionId];
					if (sPSolution == null)
					{
						text = text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString("ActivationSolutionDependencyNotFound"), new object[2]
						{
							wspSolutionDependency.SolutionId.ToString(),
							wspSolutionDependency.SolutionName
						});
					}
					else if (!sPSolution.Deployed)
					{
						text = ((!sPSolution.Added) ? (text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString("ActivationSolutionDependencyDeactivated"), new object[1] { wspSolutionDependency.SolutionId.ToString() })) : (text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString("ActivationSolutionDependencyNotActivated"), new object[1] { wspSolutionDependency.SolutionId.ToString() })));
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(1633972788u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, text));
					throw new InvalidOperationException(text);
				}
			}
		}
		if (IsWebPartPackage)
		{
			m_SolutionPackage.WppackId = ((SPSolution)base.Parent).m_Wppid;
		}
	}

	private void SetSolutionPackage(SPFarmSolutionPackage solnPackage)
	{
		m_SolutionPackage = solnPackage;
		m_HasGlobalAssembly = solnPackage.ContainsGlobalAssembly;
		m_HasBinAssembly = solnPackage.ContainsBinAssembly;
		m_HasWebAppResource = solnPackage.ContainsWebApplicationResource;
		m_HasTemplateFiles = solnPackage.ContainsTemplateFiles;
		m_HasCasPolicies = solnPackage.ContainsCasPolicy;
		m_WebPartPackage = solnPackage.WebPartPackage;
		m_Id = solnPackage.SolutionId;
		m_DeploymentServerType = solnPackage.DeploymentServerType;
		m_ResetWebServer = solnPackage.ResetWebServer;
		m_ResetModeOnUpgrade = solnPackage.ResetModeOnUpgrade;
	}

	private SPFarmSolutionPackage CreateSolutionPackage(SPPersistedFile cabFile)
	{
		string text = ExtractSolutionCab(cabFile);
		SPFarmSolutionPackage sPFarmSolutionPackage;
		try
		{
			sPFarmSolutionPackage = new SPFarmSolutionPackage(base.Parent.Name, text);
			sPFarmSolutionPackage.Load();
			if (IsWebPartPackage)
			{
				sPFarmSolutionPackage.WppackId = ((SPSolution)base.Parent).m_Wppid;
			}
		}
		catch (Exception ex)
		{
			DeleteTempDir(text);
			SetOperationResult(SPSolutionOperationResult.DeploymentSolutionValidationFailed, ex.Message, null, base.Parent.Farm.Servers.Count);
			ULS.SendTraceTag(947548017u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Validation of cab failed for solution {0}. Exception info : {1}", DisplayName, ex.Message);
			throw;
		}
		return sPFarmSolutionPackage;
	}

	internal static void EnsureDir(string path)
	{
		DeleteTempDir(path);
		try
		{
			Directory.CreateDirectory(path);
		}
		catch (Exception innerEx)
		{
			if (!Directory.Exists(path))
			{
				throw new SPException(SPResource.GetString("CouldNotCreateDir", path), innerEx);
			}
		}
	}

	private string ExtractSolutionCab(SPPersistedFile cabFile)
	{
		string text = CabExtractionDirectory();
		string text2 = Path.Combine(text, base.Parent.Name);
		try
		{
			cabFile.SaveAs(text2);
			ExtractCabFiles(null, text, text2);
			return text;
		}
		catch (Exception ex)
		{
			Exception ex2 = null;
			if (ex is SPException)
			{
				ex2 = ex.InnerException;
			}
			SetOperationResult(SPSolutionOperationResult.DeploymentFailedCabExtraction, (ex2 != null) ? ex2.Message : ex.Message, null, base.Parent.Farm.Servers.Count);
			throw;
		}
	}

	private static void ExtractCabFiles(SPRequest request, string targetDir, string cabFile)
	{
		try
		{
			if (request == null)
			{
				using (SPRequest sPRequest = SPFarm.RequestNoAuth)
				{
					sPRequest.ExtractFilesFromCabinet(targetDir, cabFile);
					return;
				}
			}
			request.ExtractFilesFromCabinet(targetDir, cabFile);
		}
		catch (Exception ex)
		{
			Exception ex2 = ex.InnerException;
			if (ex2 == null)
			{
				ex2 = ex;
			}
			ULS.SendTraceTag(947548018u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error - CabExtraction failed Cabfile {0} TargetDir : {1} Exception info : {2}", cabFile, targetDir, ex2.Message);
			ULS.SendTraceTag(947206520u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Cab Extraction failed. Deleting directory {0}", targetDir);
			DeleteTempDir(targetDir);
			throw new SPException(SPResource.GetString("SolutionCabExtractionFailed"), (ex2 != null) ? ex2 : ex);
		}
	}

	internal void DeleteExtractedFiles()
	{
		if (m_SolutionPackage != null)
		{
			DeleteTempDir(m_SolutionPackage.CabFileLocation);
			m_SolutionPackage = null;
		}
	}

	internal static void DeleteTempDir(string dir)
	{
		try
		{
			ULS.SendTraceTag(947206521u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Deleting temporary directory {0}", dir);
			if (Directory.Exists(dir))
			{
				Directory.Delete(dir, recursive: true);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(947206522u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Error deleting temporary directory {0}. Exception : {1}", dir, ex.Message);
		}
	}

	private SPDeployStatus DeploySolutionPackage(SPWebApplication webApp, bool globalInstall, bool force, int compatibilityLevel, out string errMsg)
	{
		SPDeployStatus sPDeployStatus = SPDeployStatus.Success;
		errMsg = string.Empty;
		if (webApp != null)
		{
			ULS.SendTraceTag(947216688u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Deploying {0} to web application {1}", DisplayName, webApp.GetResponseUri(SPUrlZone.Default).ToString());
			foreach (SPIisSettings value in webApp.IisSettings.Values)
			{
				ULS.SendTraceTag(947548019u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deploying {0} to IIS site '{1}'. Vdir - {2}", DisplayName, value.ServerComment, value.Path.ToString());
				SPDeployStatus sPDeployStatus2;
				try
				{
					sPDeployStatus2 = m_SolutionPackage.EnableWebApplication(value.Path.ToString(), globalInstall, null, force, compatibilityLevel);
				}
				catch (Exception ex)
				{
					string text = errMsg;
					errMsg = text + value.ServerComment + " : " + m_SolutionPackage.ErrorMessage + Environment.NewLine + ex.Message;
					ULS.SendTraceTag(947548020u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error Deployment failed for {0} IIS site '{1}'. Vdir - {2}. Exception - {3}", DisplayName, value.ServerComment, value.Path.ToString(), errMsg);
					throw;
				}
				switch (sPDeployStatus2)
				{
				case SPDeployStatus.Error:
				{
					sPDeployStatus = sPDeployStatus2;
					string text3 = errMsg;
					errMsg = text3 + value.ServerComment + " : " + m_SolutionPackage.ErrorMessage + Environment.NewLine;
					ULS.SendTraceTag(947548021u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error Deployment failed for {0} IIS site '{1}'. Vdir - {2}. Message - {3}", DisplayName, value.ServerComment, value.Path.ToString(), m_SolutionPackage.ErrorMessage);
					return sPDeployStatus;
				}
				case SPDeployStatus.Warning:
				{
					sPDeployStatus = sPDeployStatus2;
					string text2 = errMsg;
					errMsg = text2 + value.ServerComment + " : " + m_SolutionPackage.WarningMessage + Environment.NewLine;
					ULS.SendTraceTag(947548022u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Deployment Warnings for {0} IIS site '{1}'. Vdir - {2}. Message - {3}", DisplayName, value.ServerComment, value.Path.ToString(), m_SolutionPackage.WarningMessage);
					break;
				}
				}
			}
		}
		else
		{
			ULS.SendTraceTag(947216693u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deploying {0} globally", DisplayName);
			try
			{
				sPDeployStatus = m_SolutionPackage.EnableWebApplication(string.Empty, globalInstall, null, force, compatibilityLevel);
			}
			catch (Exception ex2)
			{
				errMsg = errMsg + m_SolutionPackage.ErrorMessage + Environment.NewLine + ex2.Message;
				ULS.SendTraceTag(947548023u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error Global Deployment failed for {0}. Exception - {1}", DisplayName, errMsg);
				throw;
			}
			switch (sPDeployStatus)
			{
			case SPDeployStatus.Error:
				errMsg = m_SolutionPackage.ErrorMessage;
				ULS.SendTraceTag(947548024u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error Global Deployment failed for {0}. Message - {1}", DisplayName, m_SolutionPackage.ErrorMessage);
				break;
			case SPDeployStatus.Warning:
				errMsg = m_SolutionPackage.WarningMessage;
				ULS.SendTraceTag(947548025u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Warnings Global Deployment for {0}. Message - {1}", DisplayName, m_SolutionPackage.WarningMessage);
				break;
			}
		}
		return sPDeployStatus;
	}

	private SPDeployStatus RetractSolutionPackage(SPFarmSolutionPackage package, SPWebApplication webApp, bool globallyInstalledOnThisVserver, int numGlobalInstallsOnAllVservers, int numGlobalLangPackInstallsOnAllVservers, int numGlobalLangPackInstallsOnThisVserver, int compatibilityLevel, out string errMsg)
	{
		SPDeployStatus sPDeployStatus = SPDeployStatus.Success;
		errMsg = string.Empty;
		bool flag = false;
		if (webApp != null)
		{
			ULS.SendTraceTag(947216697u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Retracting {0} from web application {1}", DisplayName, webApp.GetResponseUri(SPUrlZone.Default).ToString());
			foreach (SPIisSettings value in webApp.IisSettings.Values)
			{
				ULS.SendTraceTag(947548026u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Retracting {0} from IIS site '{1}'. Vdir - {2}", DisplayName, value.ServerComment, value.Path.ToString());
				SPDeployStatus sPDeployStatus2;
				try
				{
					sPDeployStatus2 = package.DisableWebApplication(value.Path.ToString(), globallyInstalledOnThisVserver, numGlobalInstallsOnAllVservers, numGlobalLangPackInstallsOnAllVservers, numGlobalLangPackInstallsOnThisVserver, null, compatibilityLevel, CompatibilityLevels.Count);
				}
				catch (Exception ex)
				{
					string text = errMsg;
					errMsg = text + value.ServerComment + " : " + ex.Message + Environment.NewLine;
					ULS.SendTraceTag(947548208u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error Retracting {0} from IIS site '{1}'. Vdir - {2}. Exception- {3}", DisplayName, value.ServerComment, value.Path.ToString(), errMsg);
					sPDeployStatus2 = SPDeployStatus.Error;
					if (ex is RemotingException)
					{
						flag = true;
					}
				}
				switch (sPDeployStatus2)
				{
				case SPDeployStatus.Error:
				{
					sPDeployStatus = sPDeployStatus2;
					string text3 = errMsg;
					errMsg = text3 + value.ServerComment + " : " + package.ErrorMessage + Environment.NewLine;
					ULS.SendTraceTag(947548209u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error Retracting {0} from IIS site '{1}'. Vdir - {2}. Message - {3}", DisplayName, value.ServerComment, value.Path.ToString(), package.ErrorMessage);
					break;
				}
				case SPDeployStatus.Warning:
				{
					if (sPDeployStatus != SPDeployStatus.Error)
					{
						sPDeployStatus = sPDeployStatus2;
					}
					string text2 = errMsg;
					errMsg = text2 + value.ServerComment + " : " + package.WarningMessage + Environment.NewLine;
					ULS.SendTraceTag(947548210u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Retraction Warnings for {0} IIS site '{1}'. Vdir - {2}. Message - {3}", DisplayName, value.ServerComment, value.Path.ToString(), package.WarningMessage);
					break;
				}
				}
				if (flag)
				{
					break;
				}
			}
		}
		else
		{
			ULS.SendTraceTag(947216741u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Retracting {0} globally", DisplayName);
			try
			{
				sPDeployStatus = package.DisableWebApplication(string.Empty, globallyInstalled: true, 1, 1, 1, null, compatibilityLevel, CompatibilityLevels.Count);
			}
			catch (Exception ex2)
			{
				errMsg = ex2.Message + Environment.NewLine;
				ULS.SendTraceTag(947548211u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error Global Retraction failed for {0}. Exception - {1}", DisplayName, errMsg);
				sPDeployStatus = SPDeployStatus.Error;
			}
			switch (sPDeployStatus)
			{
			case SPDeployStatus.Error:
				errMsg += package.ErrorMessage;
				ULS.SendTraceTag(947548212u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error Global Retraction failed for {0}. Message - {1}", DisplayName, package.ErrorMessage);
				break;
			case SPDeployStatus.Warning:
				errMsg = package.WarningMessage;
				ULS.SendTraceTag(947548213u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Warnings Global Retraction for {0}. Message - {1}", DisplayName, package.WarningMessage);
				break;
			}
		}
		return sPDeployStatus;
	}

	private DeploymentConfig AddDeploymentConfig(SPWebApplication webApp, bool globalInstallWPPackDlls)
	{
		int num = 0;
		string text = webApp.Id.ToString();
		DeploymentConfig config = DeploymentConfigs[text];
		if (null == config)
		{
			ULS.SendTraceTag(947216745u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Creating new deploymentConfig {0} for {1}", text, DisplayName);
			config = new DeploymentConfig(text, this);
			config.GlobalInstall = globalInstallWPPackDlls;
		}
		SPWebService sPWebService = (SPWebService)webApp.Parent;
		num = sPWebService.Instances.Count;
		UpdateDeploymentConfig(ref config, num);
		return config;
	}

	private DeploymentConfig AddGlobalDeploymentConfig()
	{
		int num = 0;
		string text = "global-deployment";
		DeploymentConfig config = DeploymentConfigs[text];
		if (null == config)
		{
			ULS.SendTraceTag(947216746u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Creating new deploymentConfig {0} for {1}.", text, DisplayName);
			config = new DeploymentConfig(text, this);
			config.GlobalInstall = true;
		}
		num = base.Parent.Farm.TimerService.Instances.Count;
		UpdateDeploymentConfig(ref config, num);
		return config;
	}

	private void UpdateDeploymentConfig(ref DeploymentConfig config, int numServers)
	{
		int num = 0;
		string name = config.Name;
		ULS.SendTraceTag(947216747u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Updating deploymentConfig {0} for {1}.", name, DisplayName);
		while (!config.ServerIds.Contains(SPServer.Local.Id))
		{
			config.ServerIds.Add(SPServer.Local.Id);
			ULS.SendTraceTag(947216748u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Try {0} : Adding server {1} to deploymentConfig {2} for {3}", num + 1, SPServer.Local.Name, name, DisplayName);
			try
			{
				num++;
				ULS.SendTraceTag(947216749u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Updating DeploymentConfig object with id : {0} ", config.Id.ToString());
				config.Update();
				break;
			}
			catch (Exception ex)
			{
				if ((ex is SPUpdatedConcurrencyException || ex is SPDuplicateObjectException) && num < numServers)
				{
					ULS.SendTraceTag(947548214u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Try {0} : {1} adding server {2} to deploymentConfig {3} for {4}. Trying again.", num, (ex is SPUpdatedConcurrencyException) ? "Concurrency Exception" : "DuplicateObjectException", SPServer.Local.Name, name, DisplayName);
					int num2 = 50;
					for (int i = 0; i < 9; i++)
					{
						num2 *= 2;
						Thread.Sleep(num2);
						RefreshDeploymentConfigs();
						config = DeploymentConfigs[name];
						if (config != null)
						{
							break;
						}
					}
					if (config == null)
					{
						ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Solution Deployment : Config not populated after concurrency/duplicate exception");
						throw;
					}
					ULS.SendTraceTag(947216751u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : New DeploymentConfig object's id : {0} ", (config == null) ? "NULL object" : config.Id.ToString());
					continue;
				}
				ULS.SendTraceTag(947216752u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Error adding server {0} to deploymentConfig {1} for {2}. Exception info : {3}.", SPServer.Local.Name, name, DisplayName, ex.Message);
				throw;
			}
		}
	}

	private void RemoveDeploymentConfig(Guid webAppId)
	{
		RemoveDeploymentConfig(webAppId.ToString());
	}

	private void RemoveGlobalDeploymentConfig()
	{
		RemoveDeploymentConfig("global-deployment");
	}

	private void RemoveDeploymentConfig(string name)
	{
		int num = 0;
		int count = base.Parent.Farm.Servers.Count;
		ULS.SendTraceTag(947216753u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : RemoveDeploymentConfig {0} for {1}.", name, DisplayName);
		DeploymentConfig deploymentConfig = DeploymentConfigs[name];
		while (true)
		{
			if (null == deploymentConfig)
			{
				ULS.SendTraceTag(947216754u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : DeploymentConfig {0} for {1} has already been deleted", name, DisplayName);
				break;
			}
			if (CompatibilityLevels.Count != 1 || !deploymentConfig.ServerIds.Contains(SPServer.Local.Id))
			{
				break;
			}
			deploymentConfig.ServerIds.Remove(SPServer.Local.Id);
			if (deploymentConfig.ServerIds.Count == 0)
			{
				try
				{
					ULS.SendTraceTag(947216755u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Deleting deploymentConfig {0} for {1}", name, DisplayName);
					deploymentConfig.Delete();
					break;
				}
				catch (SPDeletedConcurrencyException)
				{
					break;
				}
			}
			ULS.SendTraceTag(947216756u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Try {0} : Removing server {1} from deploymentConfig {2} for {3}", num + 1, SPServer.Local.Id.ToString(), name, DisplayName);
			try
			{
				num++;
				deploymentConfig.Update();
				break;
			}
			catch (Exception ex2)
			{
				if ((ex2 is SPUpdatedConcurrencyException || ex2 is SPDuplicateObjectException) && num < count)
				{
					deploymentConfig = DeploymentConfigs[name];
					continue;
				}
				throw;
			}
		}
	}

	public SPSolutionLanguagePack()
	{
	}

	internal SPSolutionLanguagePack(uint lcid, SPSolution ParentSolution)
		: base(lcid.ToString(NumberFormatInfo.InvariantInfo), ParentSolution)
	{
		m_Lcid = lcid;
	}

	internal void WaitForJobCompletion()
	{
		SPSolutionDeploymentJobDefinition sPSolutionDeploymentJobDefinition = SPSolutionDeploymentJobDefinition.RetrieveJob(base.Parent.Name, SolutionId, LocaleId, base.Farm);
		if (!(sPSolutionDeploymentJobDefinition == null))
		{
			sPSolutionDeploymentJobDefinition.WaitForCompletion(new TimeSpan(0, 5, 0));
		}
	}

	internal static SPFarmSolutionPackage CreateSolutionPackageFromFile(string path)
	{
		return CreateSolutionPackageFromFile(path, Path.GetFileName(path));
	}

	internal static SPFarmSolutionPackage CreateSolutionPackageFromFile(string path, string name)
	{
		SPFarmSolutionPackage sPFarmSolutionPackage = null;
		if (string.IsNullOrEmpty(name))
		{
			name = Path.GetFileName(path);
		}
		string text = CabExtractionDirectory();
		try
		{
			string text2 = Path.Combine(text, name);
			FileInfo fileInfo = new FileInfo(path);
			fileInfo.CopyTo(text2, overwrite: true);
			File.SetAttributes(text2, FileAttributes.Normal);
			ExtractCabFiles(null, text, text2);
			sPFarmSolutionPackage = new SPFarmSolutionPackage(name, text);
			sPFarmSolutionPackage.Load();
			return sPFarmSolutionPackage;
		}
		catch
		{
			DeleteTempDir(text);
			throw;
		}
	}

	private static void GetSolutionInfoFromGallery(Guid siteId, Guid solutionId, string solutionHash, out string fileName, out string hash, out byte[] fileBytes)
	{
		fileName = null;
		fileBytes = null;
		using SPSite sPSite = new SPSite(siteId);
		SPWeb rootWeb = sPSite.RootWeb;
		SPList catalog = rootWeb.GetCatalog(SPListTemplateType.SolutionCatalog);
		if (catalog == null)
		{
			throw new ArgumentNullException(SPResource.GetString("AccessDenied"));
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><And><And><Eq><FieldRef Name='SolutionId'/><Value Type='Guid'>" + solutionId.ToString("B") + "</Value></Eq><Eq><FieldRef Name='Status'/><Value Type='Integer'>1</Value></Eq></And><Eq><FieldRef Name='SolutionHash'/><Value Type='Text'>" + solutionHash + "</Value></Eq></And></Where>";
		sPQuery.ViewFields = "<FieldRef Name='ID'/><FieldRef Name='SolutionHash'/><FieldRef Name='Status'/>";
		sPQuery.RowLimit = 2u;
		SPListItemCollection items = catalog.GetItems(sPQuery);
		SPListItem sPListItem = items[0];
		hash = (string)sPListItem["SolutionHash"];
		SPFile file = sPListItem.File;
		fileBytes = file.OpenBinary();
		fileName = file.Name;
	}

	internal static SPUserCodeSolutionPackage CreateSolutionPackage(SPRequest request, Guid siteId, Guid solutionId, string solutionHash)
	{
		string fileName = null;
		string hash = null;
		byte[] fileBytes = null;
		GetSolutionInfoFromGallery(siteId, solutionId, solutionHash, out fileName, out hash, out fileBytes);
		return CreateSolutionPackage(request, fileName, hash, fileBytes);
	}

	internal static SPUserCodeSolutionPackage CreateSolutionPackage(SPRequest request, string name, string signature, byte[] fileBytes)
	{
		Verify.ArgumentNotEmptyTag(1717908342u, ULSCat.msoulscat_WSS_Topology, name, "name");
		Verify.ArgumentNotEmptyTag(1717908343u, ULSCat.msoulscat_WSS_Topology, signature, "signature");
		Verify.ArgumentNotNullTag(1717908344u, ULSCat.msoulscat_WSS_Topology, fileBytes, "fileBytes");
		SPUserCodeSolutionPackage sPUserCodeSolutionPackage = null;
		string text = null;
		try
		{
			text = CreateTempDirectoryPath();
			EnsureDir(text);
			string cabDir = WriteAndExtractCab(request, name, fileBytes, text);
			sPUserCodeSolutionPackage = new SPUserCodeSolutionPackage(null, name, signature, cabDir, text, null);
			sPUserCodeSolutionPackage.Load();
			return sPUserCodeSolutionPackage;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(140552u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Exception thrown during solution loading: {0}, {1}", ex.Message, ex.StackTrace);
			sPUserCodeSolutionPackage?.CloseTempDirectory(delete: false);
			if (text != null)
			{
				DeleteTempDir(text);
			}
			throw;
		}
	}

	internal static string CreateTempDirectoryPath()
	{
		string environmentVariable = Environment.GetEnvironmentVariable("TMP");
		if (string.IsNullOrEmpty(environmentVariable))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "CouldNotCreateDir", "TMP"), null);
		}
		string text = "solution-" + Guid.NewGuid().ToString();
		string text2 = Path.Combine(environmentVariable, text);
		if (Directory.Exists(text2))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "CouldNotCreateDir", text), null);
		}
		return text2;
	}

	internal static string WriteAndExtractCab(SPRequest request, string name, byte[] fileBytes, string solutionDirectory)
	{
		string text = Path.Combine(solutionDirectory, name);
		using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write))
		{
			fileStream.Write(fileBytes, 0, fileBytes.Length);
		}
		return ExtractCab(request, text, solutionDirectory);
	}

	internal static string ExtractCab(SPRequest request, string cabFilePath, string solutionDirectory)
	{
		string text = Path.Combine(solutionDirectory, "cab");
		EnsureDir(text);
		ExtractCabFiles(request, text, cabFilePath);
		return text;
	}

	internal void SetSolutionFile(SPFarmSolutionPackage solnPackage, string path)
	{
		SetSolutionFile(solnPackage, path, isRestore: false);
	}

	internal void SetSolutionFile(SPFarmSolutionPackage solnPackage, string path, bool isRestore)
	{
		SetSolutionFile(solnPackage, path, null, isRestore);
	}

	internal void SetSolutionFile(SPFarmSolutionPackage solnPackage, string path, string solutionName, bool isRestore)
	{
		ULS.SendTraceTag(959473769u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Creating a new cab file for solution {0} from file {1}.", DisplayName, path);
		if (string.IsNullOrEmpty(solutionName))
		{
			solutionName = Path.GetFileName(path);
		}
		if (!isRestore)
		{
			SPSolution.EnsureSolutionOperationPermission();
		}
		if (SolutionFile != null)
		{
			EnsureSolutionPackageCompatibility(solnPackage, path);
		}
		SPPersistedFile sPPersistedFile = new SPPersistedFile(solutionName, path, this);
		sPPersistedFile.Update();
		ULS.SendTraceTag(959473770u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Created a new SPPersistedFile with name {0} for solution {1} from file {2}.", sPPersistedFile.Name, DisplayName, path);
		DeleteExtractedFiles();
		try
		{
			m_SolutionFile = sPPersistedFile;
			SetSolutionPackage(solnPackage);
			Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(959473771u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error updating solution properties {0} to new cab file. Deleting SPPersistedFile {1}. Exception - {2}.", DisplayName, sPPersistedFile.Name, ex.ToString());
			try
			{
				sPPersistedFile.Delete();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(959473772u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Solution : {0} Error deleting SPPersistedFile object for new cab file.Exception - {1}", DisplayName, ex2.ToString());
				ULS.SendTraceTag(959473773u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Solution : {0} SPPersistedFile object orphaned in config db. Name - {1} Id - {2}. Use stsadm -o deleteconfigurationobject to delete it.", DisplayName, sPPersistedFile.Name, sPPersistedFile.Id.ToString());
			}
		}
	}

	private void EnsureSolutionPackageCompatibility(SPSolutionPackage solnPackage, string path)
	{
		string text = SPResource.GetString("SolutionUpgradeMismatchFile", path, base.Parent.Name);
		if (solnPackage.WebPartPackage != IsWebPartPackage)
		{
			throw new ArgumentException(text);
		}
		if (solnPackage.SolutionId != SolutionId)
		{
			string text2 = SPResource.GetString("SolutionUpgradeMismatchId");
			throw new ArgumentException(text + text2);
		}
		if (DeploymentServerType != solnPackage.DeploymentServerType)
		{
			string text3 = SPResource.GetString("SolutionUpgradeMismatchServerType");
			throw new ArgumentException(text + text3);
		}
		if (ContainsWebApplicationResource != solnPackage.ContainsWebApplicationResource)
		{
			string text4 = SPResource.GetString("SolutionUpgradeMismatchWebAppRes");
			throw new ArgumentException(text + text4);
		}
	}

	internal void CreateSolutionDeployTimerJob(DateTime dt, Collection<SPWebApplication> webApplications, SPSolutionDeploymentJobType jobType, bool globalInstallDlls, bool force)
	{
		CreateSolutionDeployTimerJob(dt, webApplications, jobType, globalInstallDlls, force, isRestore: false, null);
	}

	internal void CreateSolutionDeployTimerJob(DateTime dt, Collection<SPWebApplication> webApplications, SPSolutionDeploymentJobType jobType, bool globalInstallDlls, bool force, bool isRestore, SPCompatibilityRange compatibilityRange)
	{
		switch (jobType)
		{
		case SPSolutionDeploymentJobType.Deploy:
			CheckDeployParameters(webApplications, globalInstallDlls, force, checkIfDeployed: true);
			break;
		case SPSolutionDeploymentJobType.Retract:
			CheckRetractParameters(webApplications);
			break;
		default:
			if (!isRestore && jobType == SPSolutionDeploymentJobType.Upgrade)
			{
				CheckIfDeployed();
			}
			break;
		}
		SPSolutionDeploymentJobDefinition sPSolutionDeploymentJobDefinition = new SPSolutionDeploymentJobDefinition(base.Parent.Name, SolutionId, LocaleId, base.Parent.Farm.TimerService, compatibilityRange);
		if (webApplications != null && webApplications.Count > 0)
		{
			foreach (SPWebApplication webApplication in webApplications)
			{
				sPSolutionDeploymentJobDefinition.WebApplications.Add(webApplication);
			}
		}
		ULS.SendTraceTag(947548215u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Creating timer job for {0}, jobType {1} Target : {2} Force : {3}", DisplayName, jobType.ToString(), (webApplications != null && webApplications.Count > 0) ? "Webapplications" : "global", force ? 1 : 0);
		SPOneTimeSchedule schedule = new SPOneTimeSchedule(dt);
		sPSolutionDeploymentJobDefinition.Schedule = schedule;
		sPSolutionDeploymentJobDefinition.LocaleId = LocaleId;
		sPSolutionDeploymentJobDefinition.DeploymentType = jobType;
		sPSolutionDeploymentJobDefinition.GlobalInstallDlls = globalInstallDlls;
		sPSolutionDeploymentJobDefinition.ForceDeployment = force;
		try
		{
			sPSolutionDeploymentJobDefinition.Update();
		}
		catch (Exception ex)
		{
			if (ex is SPDuplicateObjectException || ex is SPUpdatedConcurrencyException)
			{
				throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentAlreadyInProgress", DisplayName));
			}
			throw;
		}
		ULS.SendTraceTag(947216758u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Created timer job for {0}, id : {1}", DisplayName, sPSolutionDeploymentJobDefinition.Id.ToString());
		DeleteSolutionOperationStatus();
	}

	internal void DeployLocalCore(bool globalInstallWPPackDlls, Collection<SPWebApplication> webApplications, bool useAdminService, bool force, bool checkIfDeployed, SPCompatibilityRange compatibilityRange)
	{
		if (!useAdminService)
		{
			IsLocalDeploymentAllowed();
		}
		CheckDeployParameters(webApplications, globalInstallWPPackDlls, force, checkIfDeployed);
		bool globalInstallWPPackDlls2 = !IsWebPartPackage || globalInstallWPPackDlls;
		EnsureSolutionPackage();
		try
		{
			List<int> list = ((compatibilityRange == null) ? new List<int>(CompatibilityLevels) : new List<int>(compatibilityRange.CompatibilityLevels));
			foreach (int item in list)
			{
				if (webApplications != null && webApplications.Count > 0)
				{
					foreach (SPWebApplication webApplication in webApplications)
					{
						SPDeployStatus sPDeployStatus = DeployFilesInstallFeatures(webApplication, globalInstallWPPackDlls2, installFeatures: true, force, webApplications.Count, item);
						if (sPDeployStatus == SPDeployStatus.Error)
						{
							ULS.SendTraceTag(947548216u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error in deploying {0} to Target {1} in Compatibility Level {2}. Not deploying to other web applications.", DisplayName, webApplication.GetResponseUri(SPUrlZone.Default).ToString(), item);
							break;
						}
					}
				}
				else
				{
					DeployFilesInstallFeatures(null, globalInstallWPPackDlls: true, installFeatures: true, force, 1, item);
				}
			}
		}
		finally
		{
			DeleteExtractedFiles();
		}
	}

	private SPDeployStatus DeployFilesInstallFeatures(SPWebApplication webApp, bool globalInstallWPPackDlls, bool installFeatures, bool force, int tries, int compatibilityLevel)
	{
		string errMsg = string.Empty;
		DeploymentConfig deploymentConfig = null;
		ULS.SendTraceTag(947548217u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deploying solution {0} Target {1}", DisplayName, (webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global");
		SPDeployStatus sPDeployStatus;
		try
		{
			sPDeployStatus = DeploySolutionPackage(webApp, globalInstallWPPackDlls, force, compatibilityLevel, out errMsg);
		}
		catch
		{
			ULS.SendTraceTag(947548257u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error : DeploySolutionPackage for {0} for Target {1}. Exception message - {2}", DisplayName, (webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global", errMsg);
			SetOperationResult(SPSolutionOperationResult.DeploymentFailedFileCopy, errMsg, webApp, tries + 1);
			throw;
		}
		if (sPDeployStatus != SPDeployStatus.Error)
		{
			deploymentConfig = ((!(webApp != null)) ? AddGlobalDeploymentConfig() : AddDeploymentConfig(webApp, globalInstallWPPackDlls));
			if (installFeatures)
			{
				InstallFeatures(webApp, force, deploymentConfig, compatibilityLevel);
			}
			UpdateCompatibilityLevels(compatibilityLevel, fDeploy: true);
			if (sPDeployStatus == SPDeployStatus.Warning)
			{
				ULS.SendTraceTag(947548258u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Warnings in deployment for {0} for Target {1} . Warning message - {2}", DisplayName, (webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global", errMsg);
				SetOperationResult(SPSolutionOperationResult.DeploymentWarningsOccurred, errMsg, webApp, tries + 1);
			}
			else
			{
				ULS.SendTraceTag(947216944u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Success - Deployment for {0} Target - {1}.", DisplayName, (webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global");
				SetOperationResult(SPSolutionOperationResult.DeploymentSucceeded, SPResource.GetString("SolutionDeploymentSucceeded"), webApp, tries + 1);
			}
		}
		else
		{
			ULS.SendTraceTag(947548259u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error - DeploySolutionPackage for {0} for Target {1}. Error message - {2}", DisplayName, (webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global", errMsg);
			SetOperationResult(SPSolutionOperationResult.DeploymentFailedFileCopy, errMsg, webApp, tries + 1);
		}
		return sPDeployStatus;
	}

	private void CanRunOperationInLocalServer()
	{
		if (DeploymentServerType == SPServerRole.Application)
		{
			SPServerRole role = SPServer.LocalServerRole;
			if (SPServer.Local != null)
			{
				role = SPServer.Local.Role;
			}
			if (!SPSolution.IsApplicationServer(role))
			{
				ULS.SendTraceTag(943220019u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Solution Deployment : Local server is not an app or single server.");
				throw new InvalidOperationException(SPResource.GetString("SolutionInvalidServerWebApplicationServer"));
			}
			return;
		}
		SPServiceInstance localContent = SPWebServiceInstance.LocalContent;
		bool flag = localContent != null && localContent.Status == SPObjectStatus.Online;
		localContent = SPWebServiceInstance.LocalAdministration;
		bool flag2 = localContent != null && localContent.Status == SPObjectStatus.Online;
		ULS.SendTraceTag(943220020u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Solution Deployment : Checking for SharePoint Foundation service instances to run");
		if (!flag && !flag2)
		{
			ULS.SendTraceTag(943220021u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Solution Deployment : The content and admin WebServices are not running in this server.");
			throw new InvalidOperationException(SPResource.GetString("SolutionInvalidServerWebFrontEnd"));
		}
	}

	private void CheckRetractParameters(Collection<SPWebApplication> collWebApps)
	{
		if (collWebApps != null && collWebApps.Count > 0)
		{
			if (GlobalDeployment)
			{
				throw new SPException(SPResource.GetString("SolutionRetractionNoVServerAssembly"));
			}
			foreach (SPWebApplication collWebApp in collWebApps)
			{
				if (!SPSolution.IsWebApplicationReady(collWebApp))
				{
					throw new SPException(SPResource.GetString("SolutionNeedsWssWebApplication", collWebApp.GetResponseUri(SPUrlZone.Default).ToString()));
				}
			}
			if (IsWebPartPackage || LocaleId != 0)
			{
				return;
			}
			SPSolution sPSolution = (SPSolution)base.Parent;
			{
				foreach (SPSolutionLanguagePack languagePack in sPSolution.LanguagePacks)
				{
					if (languagePack.LocaleId == 0 || !languagePack.ContainsWebApplicationResource)
					{
						continue;
					}
					foreach (SPWebApplication collWebApp2 in collWebApps)
					{
						if (languagePack.IsDeployedToWebApplication(collWebApp2.Id))
						{
							throw new SPException(SPResource.GetString("SolutionRetractLangPacksFirst", languagePack.LocaleId.ToString(NumberFormatInfo.InvariantInfo)));
						}
					}
				}
				return;
			}
		}
		if (IsWebPartPackage || ContainsWebApplicationResource)
		{
			throw new SPException(SPResource.GetString("SolutionRetractionNoUrlForVServerAssembly"));
		}
		SPSolution sPSolution2 = (SPSolution)base.Parent;
		if (IsWebPartPackage || LocaleId != 0)
		{
			return;
		}
		foreach (SPSolutionLanguagePack languagePack2 in sPSolution2.LanguagePacks)
		{
			if (languagePack2.LocaleId != 0 && languagePack2.Deployed)
			{
				throw new SPException(SPResource.GetString("SolutionRetractLangPacksFirst", languagePack2.LocaleId.ToString(NumberFormatInfo.InvariantInfo)));
			}
		}
	}

	private void CheckIfDeployed()
	{
		if (DeploymentConfigs.Count <= 0)
		{
			throw new InvalidOperationException(SPResource.GetString("SolutionUpgradedNotDeployed", DisplayName));
		}
	}

	private void CheckDeployParameters(Collection<SPWebApplication> collWebApps, bool globalInstallWPPackDlls, bool force, bool checkIfDeployed)
	{
		if (collWebApps != null && collWebApps.Count > 0)
		{
			if (GlobalDeployment)
			{
				throw new SPException(SPResource.GetString("SolutionDeploymentNoVServerAssembly"));
			}
			SPSolution sPSolution = (SPSolution)base.Parent;
			SPSolutionLanguagePack languagePack = sPSolution.GetLanguagePack(0u);
			if (IsWebPartPackage && LocaleId != 0 && !globalInstallWPPackDlls)
			{
				throw new SPException(SPResource.GetString("WppackLangPacksNeedsGlobalInst"));
			}
			{
				foreach (SPWebApplication collWebApp in collWebApps)
				{
					if (IsDeployedToWebApplication(collWebApp.Id) && !force)
					{
						throw new SPException(SPResource.GetString("SolutionAlreadyDeployedToWebApp", DisplayName, collWebApp.GetResponseUri(SPUrlZone.Default).ToString()));
					}
					if (IsWebPartPackage)
					{
						DeploymentConfig deploymentConfig = DeploymentConfigs[collWebApp.Id.ToString()];
						if (deploymentConfig != null && deploymentConfig.GlobalInstall != globalInstallWPPackDlls)
						{
							string text = ((!globalInstallWPPackDlls) ? "Global Assembly Cache" : "bin");
							throw new SPException(SPResource.GetString("WppackPreviousInstallLocationMismatch", text));
						}
					}
					if (!IsWebPartPackage && LocaleId != 0 && (languagePack == null || (languagePack.ContainsWebApplicationResource && !languagePack.IsDeployedToWebApplication(collWebApp.Id)) || (!languagePack.ContainsWebApplicationResource && !languagePack.Deployed)))
					{
						throw new SPException(SPResource.GetString("SolutionDeployCoreSolutionFirst"));
					}
					if (!SPSolution.IsWebApplicationReady(collWebApp))
					{
						throw new SPException(SPResource.GetString("SolutionNeedsWssWebApplication", collWebApp.GetResponseUri(SPUrlZone.Default).ToString()));
					}
				}
				return;
			}
		}
		if (IsWebPartPackage || ContainsWebApplicationResource)
		{
			throw new SPException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly"));
		}
		if (Deployed && !force)
		{
			throw new SPException(SPResource.GetString("SolutionAlreadyDeployedGlobally", DisplayName));
		}
		if (!IsWebPartPackage && LocaleId != 0)
		{
			SPSolution sPSolution2 = (SPSolution)base.Parent;
			SPSolutionLanguagePack languagePack2 = sPSolution2.GetLanguagePack(0u);
			if (languagePack2 == null || !languagePack2.Deployed)
			{
				throw new SPException(SPResource.GetString("SolutionDeployCoreSolutionFirst"));
			}
		}
	}

	private void IsLocalDeploymentAllowed()
	{
		CheckPermissionJobScheduled();
		CanRunOperationInLocalServer();
		DeleteSolutionOperationStatus();
	}

	private void CheckPermissionJobScheduled()
	{
		SPSolution.EnsureSolutionOperationPermission();
		if (SPSolutionDeploymentJobDefinition.Exists(base.Parent.Name, SolutionId, LocaleId, SPFarm.Local))
		{
			throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentAlreadyInProgress", DisplayName));
		}
	}

	private void InstallFeatures(SPWebApplication webApp, bool force, DeploymentConfig config, int compatibilityLevel)
	{
		if (IsWebPartPackage || LocaleId != 0)
		{
			return;
		}
		ULS.SendTraceTag(1970043506u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Invoking deployment call out for {0} for deployment {1}", DisplayName, (webApp == null) ? "global" : webApp.GetResponseUri(SPUrlZone.Default).ToString());
		try
		{
			m_SolutionPackage.DeploymentCallout(base.Parent as SPSolution, webApp);
			ULS.SendTraceTag(1970043507u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Success : Deployment call out finished for {0}.", DisplayName);
		}
		catch (Exception e)
		{
			HandlePostDeploymentException(e, webApp, SPSolutionOperationResult.DeploymentFailedCallout, compatibilityLevel);
			throw;
		}
		bool flag = false;
		if (DeploymentServerType != SPServerRole.Application)
		{
			ULS.SendTraceTag(947216946u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Checking if features need to be installed for solution {0}", DisplayName);
			if (webApp != null)
			{
				ULS.SendTraceTag(947216947u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Number of web applications {0} has been deployed to {1}", DisplayName, DeploymentConfigs.Count);
				if (config.DeployedToWebApplication(webApp.Id) && (DeployedWebApplications.Count == 1 || force))
				{
					flag = true;
				}
			}
			else if (Deployed)
			{
				flag = true;
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(947216948u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Installing features for {0} for deployment {1}", DisplayName, (webApp == null) ? "global" : webApp.GetResponseUri(SPUrlZone.Default).ToString());
			try
			{
				m_SolutionPackage.AddFeatureDefinitions(force, compatibilityLevel);
				ULS.SendTraceTag(947216949u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Success : Feature definitions added for {0}.", DisplayName);
			}
			catch (Exception e2)
			{
				HandlePostDeploymentException(e2, webApp, SPSolutionOperationResult.DeploymentFailedFeatureInstall, compatibilityLevel);
				throw;
			}
		}
	}

	private void HandlePostDeploymentException(Exception e, SPWebApplication webApp, SPSolutionOperationResult operationResult, int compatibilityLevel)
	{
		string text = string.Empty;
		switch (operationResult)
		{
		case SPSolutionOperationResult.DeploymentFailedFeatureInstall:
			text = "Feature installation";
			break;
		case SPSolutionOperationResult.DeploymentFailedCallout:
			text = "Deployment callout";
			break;
		}
		ULS.SendTraceTag(947548260u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error - {0} failed for solution {1} Exception message - {2}", text, DisplayName, e.Message);
		SetOperationResult(operationResult, e.Message, null, 1);
		if (webApp == null)
		{
			ULS.SendTraceTag(947548261u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : {0} failed. Removing global config object for {1}", text, DisplayName);
			RemoveGlobalDeploymentConfig();
		}
		else
		{
			ULS.SendTraceTag(947548262u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : {0} failed. Removing config object for web app {1} Id : {2}", text, webApp.GetResponseUri(SPUrlZone.Default).ToString(), webApp.Id.ToString());
			RemoveDeploymentConfig(webApp.Id);
		}
		ULS.SendTraceTag(947548263u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : {0} failed. Retracting {1}", text, DisplayName);
		string errMsg = string.Empty;
		SPDeployStatus sPDeployStatus = SPDeployStatus.Success;
		sPDeployStatus = RetractSolutionPackage(m_SolutionPackage, webApp, globallyInstalledOnThisVserver: true, 1, 1, 1, compatibilityLevel, out errMsg);
		if (sPDeployStatus != SPDeployStatus.Success)
		{
			ULS.SendTraceTag(947548264u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : {0} failure induced retraction failed as well for {1}. Message - {2}", text, DisplayName, errMsg);
		}
		if (sPDeployStatus != SPDeployStatus.Error)
		{
			UpdateCompatibilityLevels(compatibilityLevel, fDeploy: false);
		}
	}

	internal bool QueryDeploymentConfig(Guid webId, bool checkLocalServer, out bool bLpGloballyInstalledOnThisVserver, out int numLpGlobalInstallsOnAllVservers, out int numGlobalInstallsOnAllVservers, out int numInstallsOnThisVserver)
	{
		bool result = false;
		bLpGloballyInstalledOnThisVserver = false;
		numLpGlobalInstallsOnAllVservers = 0;
		numGlobalInstallsOnAllVservers = 0;
		numInstallsOnThisVserver = 0;
		if (IsWebPartPackage)
		{
			SPSolution sPSolution = (SPSolution)base.Parent;
			foreach (SPSolutionLanguagePack languagePack in sPSolution.LanguagePacks)
			{
				int num = 0;
				foreach (DeploymentConfig deploymentConfig in languagePack.DeploymentConfigs)
				{
					if (checkLocalServer && !deploymentConfig.ServerIds.Contains(SPServer.Local.Id))
					{
						continue;
					}
					Guid g = new Guid(deploymentConfig.Name);
					if (deploymentConfig.GlobalInstall)
					{
						num++;
					}
					if (!webId.Equals(g))
					{
						continue;
					}
					numInstallsOnThisVserver++;
					if (languagePack.LocaleId == m_Lcid)
					{
						result = true;
						if (deploymentConfig.GlobalInstall)
						{
							bLpGloballyInstalledOnThisVserver = true;
						}
					}
				}
				if (languagePack.LocaleId == m_Lcid)
				{
					numLpGlobalInstallsOnAllVservers = num;
				}
				numGlobalInstallsOnAllVservers += num;
			}
		}
		else
		{
			foreach (DeploymentConfig deploymentConfig2 in DeploymentConfigs)
			{
				if (checkLocalServer && !deploymentConfig2.ServerIds.Contains(SPServer.Local.Id))
				{
					continue;
				}
				Guid g2 = new Guid(deploymentConfig2.Name);
				if (deploymentConfig2.GlobalInstall)
				{
					numLpGlobalInstallsOnAllVservers++;
				}
				if (webId.Equals(g2))
				{
					result = true;
					numInstallsOnThisVserver++;
					if (deploymentConfig2.GlobalInstall)
					{
						bLpGloballyInstalledOnThisVserver = true;
					}
				}
			}
			numGlobalInstallsOnAllVservers = numLpGlobalInstallsOnAllVservers;
		}
		return result;
	}

	internal void RetractLocalCore(Collection<SPWebApplication> webApplications, bool useAdminService, SPCompatibilityRange compatibilityRange)
	{
		if (!useAdminService)
		{
			IsLocalDeploymentAllowed();
		}
		CheckRetractParameters(webApplications);
		EnsureSolutionPackage();
		try
		{
			List<int> list = ((compatibilityRange == null) ? new List<int>(CompatibilityLevels) : new List<int>(compatibilityRange.CompatibilityLevels));
			foreach (int item in list)
			{
				if (webApplications != null && webApplications.Count > 0)
				{
					foreach (SPWebApplication webApplication in webApplications)
					{
						try
						{
							RetractFilesRemoveFeatures(webApplication, webApplications.Count, item);
						}
						catch
						{
						}
					}
				}
				else
				{
					RetractFilesRemoveFeatures(null, 1, item);
				}
			}
		}
		finally
		{
			DeleteExtractedFiles();
		}
	}

	internal bool IsDeployedToServer(Guid serverId)
	{
		foreach (DeploymentConfig deploymentConfig in DeploymentConfigs)
		{
			if (deploymentConfig.ServerIds.Contains(serverId))
			{
				return true;
			}
		}
		return false;
	}

	internal void OnFarmUnjoin()
	{
		ULS.SendTraceTag(947548265u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Retracting solution {0} during farm Unjoin", DisplayName);
		if (!IsDeployedToServer(SPServer.Local.Id) || !GlobalDeployment)
		{
			return;
		}
		try
		{
			EnsureSolutionPackage();
			RemoveGlobalDeploymentConfig();
			List<int> list = new List<int>(CompatibilityLevels);
			if (LocaleId == 0 && DeploymentServerType != SPServerRole.Application && DeploymentConfigs.Count == 0)
			{
				ULS.SendTraceTag(947216995u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Removing feature for solution {0} during farm Unjoin", DisplayName);
				foreach (int item in list)
				{
					try
					{
						m_SolutionPackage.RemoveFeatureDefinitions(item);
						ULS.SendTraceTag(947216996u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Success : Feature definitions REMOVED for {0} in compatibility Level {1}", DisplayName, item);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(947548266u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error removing feature for solution {0} in compatibility Level {1} during farm unjoin. Exception - {2}", DisplayName, item, ex.Message);
						SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFeature, ex.Message, null, 1);
					}
				}
			}
			foreach (int item2 in list)
			{
				RemoveFiles(m_SolutionPackage, null, 1, reportStatus: true, item2);
				ULS.SendTraceTag(947216998u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Success - Removed files for {0} during farm Unjoin", DisplayName);
			}
		}
		finally
		{
			DeleteExtractedFiles();
		}
	}

	internal void OnWebAppProvision(SPWebApplication webApp, string vdir, string serverComment)
	{
		if (GlobalDeployment)
		{
			return;
		}
		ULS.SendTraceTag(947548267u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Deploying solution {0} during Web app rovisioning of {1} to IIS site '{2}'. Vdir - {3}. ", DisplayName, webApp.GetResponseUri(SPUrlZone.Default).ToString(), serverComment, (vdir == null) ? string.Empty : vdir);
		DeploymentConfig deploymentConfig = DeploymentConfigs[webApp.Id.ToString()];
		if (deploymentConfig == null)
		{
			ULS.SendTraceTag(947548268u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : {0} Not Deployed to web app {1}. Id : {2}", DisplayName, webApp.GetResponseUri(SPUrlZone.Default).ToString(), webApp.Id.ToString());
			return;
		}
		try
		{
			EnsureSolutionPackage();
			List<int> list = new List<int>(CompatibilityLevels);
			foreach (int item in list)
			{
				SPDeployStatus sPDeployStatus = SPDeployStatus.Error;
				string errMsg = string.Empty;
				try
				{
					if (vdir == null || vdir.Length == 0)
					{
						ULS.SendTraceTag(947548269u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Vdir not passed. Deploying to all IIS sites in Webapplication {0}", webApp.GetResponseUri(SPUrlZone.Default).ToString());
						if (!SPSolution.IsWebApplicationReady(webApp))
						{
							ULS.SendTraceTag(947217001u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Iis settings for webapp {0} not found. Not copying files.", webApp.GetResponseUri(SPUrlZone.Default).ToString());
							break;
						}
						sPDeployStatus = DeploySolutionPackage(webApp, deploymentConfig.GlobalInstall, force: true, item, out errMsg);
					}
					else
					{
						ULS.SendTraceTag(947548270u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Deploying {0} to IIS site '{1}' vdir {2} in OnWebAppProvision", DisplayName, serverComment, vdir);
						sPDeployStatus = m_SolutionPackage.EnableWebApplication(vdir, deploymentConfig.GlobalInstall, null, force: true, item);
					}
				}
				catch (Exception ex)
				{
					sPDeployStatus = SPDeployStatus.Error;
					errMsg = serverComment + ": " + m_SolutionPackage.ErrorMessage + Environment.NewLine + ex.Message;
					ULS.SendTraceTag(947548271u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error copying files for {0} during webAppProvision to IIS site '{1}'. Vdir - {2}. Exception - {3}", DisplayName, serverComment, (vdir == null) ? string.Empty : vdir, ex.Message);
				}
				switch (sPDeployStatus)
				{
				case SPDeployStatus.Success:
					ULS.SendTraceTag(947548272u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Success - {0} during web app provisioning to IIS site '{1}'. Vdir - {2}.", DisplayName, serverComment, (vdir == null) ? string.Empty : vdir);
					SetOperationResult(SPSolutionOperationResult.DeploymentSucceeded, SPResource.GetString("SolutionDeploymentIisSiteSucceeded", serverComment), webApp, 1);
					break;
				case SPDeployStatus.Warning:
					SetOperationResult(SPSolutionOperationResult.DeploymentWarningsOccurred, serverComment + ": " + errMsg, webApp, 1);
					break;
				case SPDeployStatus.Error:
					ULS.SendTraceTag(947548273u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error {0} during web app provisioning to IIS site '{1}'. Vdir - {2}. Error - {3}", DisplayName, serverComment, (vdir == null) ? string.Empty : vdir, errMsg);
					SetOperationResult(SPSolutionOperationResult.DeploymentFailedFileCopy, serverComment + ": " + errMsg, webApp, 1);
					break;
				}
				if (sPDeployStatus != SPDeployStatus.Error)
				{
					try
					{
						AddDeploymentConfig(webApp, deploymentConfig.GlobalInstall);
					}
					catch
					{
					}
					UpdateCompatibilityLevels(item, fDeploy: true);
				}
			}
		}
		catch
		{
		}
		finally
		{
			DeleteExtractedFiles();
		}
	}

	internal void OnUnextendWebApp(Guid webAppId, string[] vdirs, string[] serverComments, bool webAppUnprovision)
	{
		ULS.SendTraceTag(947217006u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Retracting solution {0} WebAppUnextend of {1}", DisplayName, webAppId.ToString());
		if (GlobalDeployment)
		{
			return;
		}
		if (!QueryDeploymentConfig(webAppId, checkLocalServer: true, out var bLpGloballyInstalledOnThisVserver, out var numLpGlobalInstallsOnAllVservers, out var numGlobalInstallsOnAllVservers, out var numInstallsOnThisVserver))
		{
			ULS.SendTraceTag(947217007u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : {0} Not Deployed to {1}", DisplayName, webAppId.ToString());
			return;
		}
		try
		{
			EnsureSolutionPackage();
			if (webAppUnprovision)
			{
				ULS.SendTraceTag(947217008u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : WebAppUnextend - Removing config object for web app {0} for {1}", webAppId.ToString(), DisplayName);
				RemoveDeploymentConfig(webAppId);
				if (!IsWebPartPackage && LocaleId == 0 && DeploymentServerType != SPServerRole.Application && DeploymentConfigs.Count == 0)
				{
					List<int> list = new List<int>(CompatibilityLevels);
					foreach (int item in list)
					{
						ULS.SendTraceTag(947548274u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Removing feature for {0} during WebAppUnextend {1} in compatibilityLevel {2}", DisplayName, webAppId.ToString(), item);
						try
						{
							m_SolutionPackage.RemoveFeatureDefinitions(item);
							ULS.SendTraceTag(947217010u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Success : Feature definitions REMOVED for {0}", DisplayName);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(947548275u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error removing feature for {0} during WebAppUnextend {1}. Exception - {2}", DisplayName, webAppId.ToString(), ex.Message);
							SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFeature, ex.Message, null, 1);
						}
					}
				}
			}
			else
			{
				numLpGlobalInstallsOnAllVservers = 2;
				numGlobalInstallsOnAllVservers = 2;
				numInstallsOnThisVserver = 1;
			}
			int num = 0;
			foreach (string text in vdirs)
			{
				SPDeployStatus sPDeployStatus = SPDeployStatus.Error;
				string text2 = serverComments[num++];
				List<int> list2 = new List<int>(CompatibilityLevels);
				foreach (int item2 in list2)
				{
					try
					{
						sPDeployStatus = m_SolutionPackage.DisableWebApplication(text, bLpGloballyInstalledOnThisVserver, numLpGlobalInstallsOnAllVservers, numGlobalInstallsOnAllVservers, numInstallsOnThisVserver, null, item2, CompatibilityLevels.Count);
						if (sPDeployStatus != SPDeployStatus.Error)
						{
							UpdateCompatibilityLevels(item2, fDeploy: false);
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(947548276u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error Removing files failed for {0} from IIS site {1} in WebAppUnextend. Vdir - {2}. Message - {3}", DisplayName, text2, text, ex2.Message);
						SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFile, text2 + " : " + ex2.Message, null, 1);
					}
				}
				switch (sPDeployStatus)
				{
				case SPDeployStatus.Error:
					ULS.SendTraceTag(947548277u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error : Removing files for {0} from IIS site {1} in WebAppUnextend. Vdir - {2}. ErrorMessage - {3}", DisplayName, text2, text, m_SolutionPackage.ErrorMessage);
					SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFile, text2 + " : " + m_SolutionPackage.ErrorMessage, null, 1);
					break;
				case SPDeployStatus.Warning:
					ULS.SendTraceTag(947548278u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Warning : Removing files for {0} for IIS site {1} in WebAppUnextend. Vdir - {2}. Warning - {3}", DisplayName, text2, text, m_SolutionPackage.WarningMessage);
					SetOperationResult(SPSolutionOperationResult.RetractionWarningsOccurred, text2 + " : " + m_SolutionPackage.WarningMessage, null, 1);
					break;
				default:
					ULS.SendTraceTag(947548279u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Success : Removing files for {0} from IIS site {1} in WebAppUnextend. Vdir - {2}", DisplayName, text2, text);
					SetOperationResult(SPSolutionOperationResult.RetractionSucceeded, SPResource.GetString("SolutionRetractionIisSiteSucceeded", text2), null, 1);
					break;
				}
			}
		}
		finally
		{
			DeleteExtractedFiles();
		}
	}

	private SPDeployStatus RetractFilesRemoveFeatures(SPWebApplication webApp, int tries, int compatibilityLevel)
	{
		ULS.SendTraceTag(947217016u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Retracting {0} Target {1}", DisplayName, (webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global");
		bool bLpGloballyInstalledOnThisVserver;
		int numLpGlobalInstallsOnAllVservers;
		int numGlobalInstallsOnAllVservers;
		int numInstallsOnThisVserver;
		if (webApp != null)
		{
			if (!QueryDeploymentConfig(webApp.Id, checkLocalServer: true, out bLpGloballyInstalledOnThisVserver, out numLpGlobalInstallsOnAllVservers, out numGlobalInstallsOnAllVservers, out numInstallsOnThisVserver))
			{
				ULS.SendTraceTag(947217017u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : {0} not Deployed to this web application", DisplayName);
				if (!IsWebPartPackage)
				{
					bLpGloballyInstalledOnThisVserver = true;
					if (DeploymentConfigs.Count == 0)
					{
						ULS.SendTraceTag(947287905u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : {0} not Deployed to ANY web application. Removing ALL files.", DisplayName);
						numLpGlobalInstallsOnAllVservers = 1;
						numGlobalInstallsOnAllVservers = 1;
						numInstallsOnThisVserver = 1;
					}
					else
					{
						numLpGlobalInstallsOnAllVservers++;
						numGlobalInstallsOnAllVservers++;
						numInstallsOnThisVserver++;
					}
				}
				else
				{
					numGlobalInstallsOnAllVservers++;
					numInstallsOnThisVserver++;
					numLpGlobalInstallsOnAllVservers++;
					bLpGloballyInstalledOnThisVserver = LocaleId != 0 || numLpGlobalInstallsOnAllVservers <= 1;
				}
			}
		}
		else
		{
			bLpGloballyInstalledOnThisVserver = true;
			numLpGlobalInstallsOnAllVservers = 1;
			numGlobalInstallsOnAllVservers = 1;
			numInstallsOnThisVserver = 1;
		}
		RemoveFeatures(webApp, compatibilityLevel);
		if (webApp != null)
		{
			RemoveDeploymentConfig(webApp.Id);
		}
		else
		{
			RemoveGlobalDeploymentConfig();
		}
		string errMsg;
		SPDeployStatus sPDeployStatus = RetractSolutionPackage(m_SolutionPackage, webApp, bLpGloballyInstalledOnThisVserver, numLpGlobalInstallsOnAllVservers, numGlobalInstallsOnAllVservers, numInstallsOnThisVserver, compatibilityLevel, out errMsg);
		switch (sPDeployStatus)
		{
		case SPDeployStatus.Error:
			ULS.SendTraceTag(947548280u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error - Retraction failed for {0} Target {1}. Error - {2}", DisplayName, (webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global", errMsg);
			SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFile, errMsg, webApp, tries + 1);
			break;
		case SPDeployStatus.Warning:
			ULS.SendTraceTag(947548281u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Warnings in retraction for {0} Target {1}. Warning - {2}", DisplayName, (webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global", errMsg);
			SetOperationResult(SPSolutionOperationResult.RetractionWarningsOccurred, errMsg, webApp, tries + 1);
			break;
		default:
			ULS.SendTraceTag(947217202u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Success : retraction for {0} Target {1}", DisplayName, (webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global");
			SetOperationResult(SPSolutionOperationResult.RetractionSucceeded, SPResource.GetString("SolutionRetractionSucceeded"), webApp, tries + 1);
			break;
		}
		if (sPDeployStatus != SPDeployStatus.Error)
		{
			UpdateCompatibilityLevels(compatibilityLevel, fDeploy: false);
		}
		return sPDeployStatus;
	}

	private void RemoveFeatures(SPWebApplication webApp, int compatibilityLevel)
	{
		if (!IsWebPartPackage && LocaleId == 0 && DeploymentServerType != SPServerRole.Application && (DeploymentConfigs.Count < 1 || webApp == null || (DeploymentConfigs.Count == 1 && DeploymentConfigs[webApp.Id.ToString()] != null)))
		{
			ULS.SendTraceTag(947217203u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Removing feature for {0} Target {1}", DisplayName, (webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global");
			try
			{
				m_SolutionPackage.RemoveFeatureDefinitions(compatibilityLevel);
				ULS.SendTraceTag(947217204u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Success : Feature definitions REMOVED for {0}.", DisplayName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947548282u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error removing feature for {0}.", DisplayName);
				SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFeature, ex.Message, null, 1);
				throw;
			}
		}
	}

	internal bool IsDeployedToWebApplication(Guid id)
	{
		string name = id.ToString();
		DeploymentConfig deploymentConfig = DeploymentConfigs[name];
		if (deploymentConfig != null)
		{
			return deploymentConfig.DeployedToWebApplication(id);
		}
		return false;
	}

	private void UpgradeCabFile(string path, bool isRestore)
	{
		if (IsWebPartPackage)
		{
			throw new SPException(SPResource.GetString("SolutionNoUpgradeWppack"));
		}
		if (path == null || path.Length == 0)
		{
			if (ContainsPreviousVersion)
			{
				ULS.SendTraceTag(1630696297u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : No path specified for upgrade. Not updating the cab file for {0}", DisplayName);
				return;
			}
			throw new ArgumentNullException("path");
		}
		if (!isRestore)
		{
			CheckPermissionJobScheduled();
		}
		SPFarmSolutionPackage sPFarmSolutionPackage = CreateSolutionPackageFromFile(path);
		try
		{
			if (sPFarmSolutionPackage.WebPartPackage)
			{
				throw new ArgumentException(SPResource.GetString("SolutionNoUpgradeWppack"));
			}
			EnsureSolutionPackageCompatibility(sPFarmSolutionPackage, path);
			UpdateCabFile(sPFarmSolutionPackage, path, isRestore);
		}
		catch
		{
			DeleteTempDir(sPFarmSolutionPackage.CabFileLocation);
			throw;
		}
		SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMUPGRADE);
	}

	internal void UpdateCabFile(SPFarmSolutionPackage solnPackage, string path)
	{
		UpdateCabFile(solnPackage, path, isRestore: false);
	}

	internal void UpdateCabFile(SPFarmSolutionPackage solnPackage, string path, bool isRestore)
	{
		ULS.SendTraceTag(959473774u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Updating cab file for solution {0} with file {1}.", DisplayName, path);
		string text = string.Empty;
		string text2 = string.Empty;
		if (SolutionFile != null)
		{
			text = SolutionFile.Name;
			text2 = Path.GetFileNameWithoutExtension(SolutionFile.Name);
			if (text2.Length > 50)
			{
				text2 = text.Substring(0, 50);
			}
			text2 = text2 + "-" + Guid.NewGuid().ToString();
			text2 += ".bak";
			ULS.SendTraceTag(959473775u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Creating backup cab file {0} for solution {1}.", text2, DisplayName);
			SolutionFile.Name = text2;
			SolutionFile.Update();
			ULS.SendTraceTag(959473776u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Successfully created backup cab file {0} for solution {1}.", text2, DisplayName);
			if (SolutionFileBackup != null)
			{
				SolutionFileBackup.Delete();
			}
			SolutionFileBackup = SolutionFile;
		}
		try
		{
			SetSolutionFile(solnPackage, path, isRestore);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(959473777u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error while upgrading solution {0} with file {1}. Exception - {2}. Going back to old cab file {3} from {4}.", DisplayName, path, text, text2, ex.ToString());
			try
			{
				if (text.Length > 0)
				{
					SolutionFile.Name = text;
					SolutionFile.Update();
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(959473778u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error while going back to original cab file while updating cab file for solution {0} from {1} to {2}. Exception - {3}.", DisplayName, text2, text, ex2.ToString());
			}
			throw;
		}
	}

	private void RemoveOldDeployedFiles(List<SPWebApplication> webApps)
	{
		if (SolutionFileBackup == null)
		{
			throw new SPException(SPResource.GetString("SolutionNotUpgradedToRevert"));
		}
		ULS.SendTraceTag(947217206u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Removing old deployed files for {0}", DisplayName);
		SPFarmSolutionPackage sPFarmSolutionPackage = CreateSolutionPackage(SolutionFileBackup);
		try
		{
			int count = DeploymentConfigs.Count + 1;
			List<int> list = new List<int>(CompatibilityLevels);
			foreach (int item in list)
			{
				if (GlobalDeployment)
				{
					RemoveFiles(sPFarmSolutionPackage, null, 1, reportStatus: false, item);
					continue;
				}
				foreach (SPWebApplication webApp in webApps)
				{
					RemoveFiles(sPFarmSolutionPackage, webApp, count, reportStatus: false, item);
				}
			}
		}
		finally
		{
			DeleteTempDir(sPFarmSolutionPackage.CabFileLocation);
		}
	}

	private void RemoveFiles(SPFarmSolutionPackage solnPackage, SPWebApplication webApp, int count, bool reportStatus, int compatibilityLevel)
	{
		bool flag = true;
		SPDeployStatus sPDeployStatus = SPDeployStatus.Error;
		ULS.SendTraceTag(947548464u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : RemoveFiles for solution {0}. Target {1}", DisplayName, (webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global");
		if (webApp == null)
		{
			flag = true;
		}
		else
		{
			DeploymentConfig deploymentConfig = DeploymentConfigs[webApp.Id.ToString()];
			if (deploymentConfig == null)
			{
				if (IsWebPartPackage)
				{
					ULS.SendTraceTag(947548465u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Solution {0} not deployed to web app {1}. Not removing files.", DisplayName, webApp.GetResponseUri(SPUrlZone.Default).ToString());
					return;
				}
				flag = true;
			}
			else
			{
				flag = deploymentConfig.GlobalInstall;
			}
		}
		sPDeployStatus = RetractSolutionPackage(solnPackage, webApp, flag, 1, 1, 1, compatibilityLevel, out var errMsg);
		switch (sPDeployStatus)
		{
		case SPDeployStatus.Warning:
			ULS.SendTraceTag(947548466u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Warning : Removing old deployed Files for {0} for Target {1}. Warning - {2}", DisplayName, (webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global", errMsg);
			if (reportStatus)
			{
				SetOperationResult(SPSolutionOperationResult.RetractionWarningsOccurred, errMsg, webApp, count);
			}
			break;
		case SPDeployStatus.Error:
			ULS.SendTraceTag(947548467u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error : Removing old deployed files for {0} for Target {1}. Error - {2}", DisplayName, (webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global", errMsg);
			if (reportStatus)
			{
				SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFile, errMsg, webApp, count);
			}
			break;
		default:
			ULS.SendTraceTag(947217250u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Success : Removing old deployed files for {0} for Target {1}.", DisplayName, (webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global");
			if (reportStatus)
			{
				SetOperationResult(SPSolutionOperationResult.RetractionSucceeded, SPResource.GetString("SolutionRetractionSucceeded"), webApp, count);
			}
			break;
		}
		if (sPDeployStatus != SPDeployStatus.Error)
		{
			UpdateCompatibilityLevels(compatibilityLevel, fDeploy: false);
		}
	}

	internal void CopySolutionFiles(List<SPWebApplication> webApps)
	{
		ULS.SendTraceTag(947548468u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : CopySolutionFiles for {0}", DisplayName);
		if (DeploymentConfigs.Count < 1)
		{
			ULS.SendTraceTag(947217252u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : {0} has not been deployed. NOT copying files", DisplayName);
			return;
		}
		try
		{
			SPDeployStatus sPDeployStatus = SPDeployStatus.Success;
			EnsureSolutionPackage();
			List<int> list = new List<int>(CompatibilityLevels);
			foreach (int item in list)
			{
				if (GlobalDeployment)
				{
					ULS.SendTraceTag(947217253u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Copying files for {0} Globally", DisplayName);
					try
					{
						sPDeployStatus = DeployFilesInstallFeatures(null, globalInstallWPPackDlls: true, installFeatures: false, force: true, 1, item);
					}
					catch
					{
						sPDeployStatus = SPDeployStatus.Error;
					}
					if (sPDeployStatus == SPDeployStatus.Error)
					{
						ULS.SendTraceTag(947548469u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error while copying files for {0} in compatibility level {1}. Removing global config object.", DisplayName, item);
						RemoveGlobalDeploymentConfig();
					}
					continue;
				}
				foreach (SPWebApplication webApp in webApps)
				{
					ULS.SendTraceTag(947548470u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Copying files for solution {0} to webapp {1}", DisplayName, webApp.GetResponseUri(SPUrlZone.Default).ToString());
					DeploymentConfig deploymentConfig = DeploymentConfigs[webApp.Id.ToString()];
					if (deploymentConfig == null)
					{
						ULS.SendTraceTag(947217256u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : DeploymentConfig object for solution {0} for webapp {1} not found. Not copying files.", DisplayName, webApp.GetResponseUri(SPUrlZone.Default).ToString());
						continue;
					}
					if (!SPSolution.IsWebApplicationReady(webApp))
					{
						ULS.SendTraceTag(947217257u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Iis settings for webapp {0} not found. Not copying files.", webApp.GetResponseUri(SPUrlZone.Default).ToString());
						continue;
					}
					try
					{
						sPDeployStatus = DeployFilesInstallFeatures(webApp, deploymentConfig.GlobalInstall, installFeatures: false, force: true, DeploymentConfigs.Count, item);
					}
					catch
					{
						sPDeployStatus = SPDeployStatus.Error;
					}
					if (sPDeployStatus == SPDeployStatus.Error)
					{
						ULS.SendTraceTag(947548471u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error while copying files for {0} in compatibility level {1}. Removing config object for webapp {2}.", DisplayName, item, webApp.GetResponseUri(SPUrlZone.Default).ToString());
						RemoveDeploymentConfig(webApp.Id);
					}
				}
			}
		}
		finally
		{
			DeleteExtractedFiles();
		}
	}

	internal void UpgradeFilesInServer(bool useAdminService)
	{
		ULS.SendTraceTag(947287906u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Upgrading solution {0}.", DisplayName);
		if (!useAdminService)
		{
			IsLocalDeploymentAllowed();
		}
		List<SPWebApplication> webApps = DeployedWebApplicationsInLocalServer();
		RemoveOldDeployedFiles(webApps);
		CopySolutionFiles(webApps);
	}

	internal List<SPWebApplication> DeployedWebApplicationsInLocalServer()
	{
		if (GlobalDeployment)
		{
			return null;
		}
		List<SPWebApplication> list = new List<SPWebApplication>();
		SPFarm farm = base.Parent.Farm;
		SPServiceInstance localContent = SPWebServiceInstance.LocalContent;
		bool flag = localContent != null && localContent.Status == SPObjectStatus.Online;
		localContent = SPWebServiceInstance.LocalAdministration;
		bool flag2 = localContent != null && localContent.Status == SPObjectStatus.Online;
		if (!flag && !flag2)
		{
			ULS.SendTraceTag(947217259u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : The content and admin WebServices are not running in this server. Not upgrading {0}", DisplayName);
			return list;
		}
		foreach (DeploymentConfig deploymentConfig in DeploymentConfigs)
		{
			Guid id = new Guid(deploymentConfig.Name);
			SPWebApplication sPWebApplication = farm.GetObject(id) as SPWebApplication;
			if (sPWebApplication == null || !SPSolution.IsWebApplicationReady(sPWebApplication))
			{
				ULS.SendTraceTag(947217260u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : This web application {0} is deleted or not extended.", (sPWebApplication == null) ? id.ToString() : sPWebApplication.GetResponseUri(SPUrlZone.Default).ToString());
			}
			else if (sPWebApplication is SPAdministrationWebApplication)
			{
				if (flag2)
				{
					list.Add(sPWebApplication);
					continue;
				}
				ULS.SendTraceTag(947287907u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Administration WebService instance not present. Not copying files for web app {0}.", sPWebApplication.GetResponseUri(SPUrlZone.Default).ToString());
			}
			else if (flag)
			{
				list.Add(sPWebApplication);
			}
			else
			{
				ULS.SendTraceTag(947287908u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Content WebService instance not present. Not copying files for web app {0}.", sPWebApplication.GetResponseUri(SPUrlZone.Default).ToString());
			}
		}
		return list;
	}

	private SolutionOperationStatus EnsureSolutionOperationStatus()
	{
		SolutionOperationStatus solutionOperationStatus = GetSolutionOperationStatus();
		if (solutionOperationStatus == null)
		{
			ULS.SendTraceTag(947217261u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Creating OperationStatus object for solution {0}", DisplayName);
			solutionOperationStatus = new SolutionOperationStatus("SolutionOperationStatus", this);
		}
		return solutionOperationStatus;
	}

	private SolutionOperationStatus GetSolutionOperationStatus()
	{
		SPFarm farm = base.Parent.Farm;
		return (SolutionOperationStatus)farm.GetObject("SolutionOperationStatus", base.Id, typeof(SolutionOperationStatus));
	}

	private void DeleteSolutionOperationStatus()
	{
		ULS.SendTraceTag(947217262u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Deleting OperationStatus object for solution {0}", DisplayName);
		SolutionOperationStatus solutionOperationStatus = GetSolutionOperationStatus();
		if (solutionOperationStatus != null)
		{
			solutionOperationStatus.Delete();
		}
	}

	internal void SetOperationResult(SPSolutionOperationResult opResult, string msg, SPWebApplication webApp, int updatesPerServer)
	{
		SolutionOperationStatus solutionOperationStatus = EnsureSolutionOperationStatus();
		int num = 0;
		int count = base.Parent.Farm.TimerService.Instances.Count;
		int num2 = updatesPerServer * count;
		while (true)
		{
			if (opResult > solutionOperationStatus.LastOperationResult)
			{
				solutionOperationStatus.LastOperationResult = opResult;
			}
			if (msg.Length > 0)
			{
				string text = SPServer.Local.Name + " : ";
				if (webApp != null)
				{
					text = text + webApp.GetResponseUri(SPUrlZone.Default).ToString() + " : ";
				}
				text = text + msg + "\r\n";
				solutionOperationStatus.LastOperationDetails += text;
				solutionOperationStatus.LastOperationEndTime = DateTime.Now;
			}
			try
			{
				num++;
				solutionOperationStatus.Update();
				break;
			}
			catch (Exception ex)
			{
				if ((!(ex is SPUpdatedConcurrencyException) && !(ex is SPDuplicateObjectException)) || num >= num2)
				{
					break;
				}
				int num3 = 50;
				for (int i = 0; i < 9; i++)
				{
					num3 *= 2;
					Thread.Sleep(num3);
					solutionOperationStatus = GetSolutionOperationStatus();
					if (solutionOperationStatus != null)
					{
						break;
					}
				}
				if (solutionOperationStatus != null)
				{
					continue;
				}
				ULS.SendTraceTag(577885009u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Solution Deployment : opStatus not populated after concurrency/duplicate exception");
				break;
			}
		}
	}

	public void Deploy(DateTime dt, bool globalInstallWPPackDlls, bool force)
	{
		CreateSolutionDeployTimerJob(dt, null, SPSolutionDeploymentJobType.Deploy, globalInstallWPPackDlls, force, isRestore: false, null);
	}

	public void Deploy(DateTime dt, bool globalInstallWPPackDlls, Collection<SPWebApplication> webApplications, bool force)
	{
		Deploy(dt, globalInstallWPPackDlls, webApplications, force, restoreMode: false);
	}

	internal void Deploy(DateTime dt, bool globalInstallWPPackDlls, Collection<SPWebApplication> webApplications, bool force, bool restoreMode)
	{
		CreateSolutionDeployTimerJob(dt, webApplications, SPSolutionDeploymentJobType.Deploy, globalInstallWPPackDlls, force, restoreMode, null);
	}

	public void Retract(DateTime dt)
	{
		CreateSolutionDeployTimerJob(dt, null, SPSolutionDeploymentJobType.Retract, globalInstallDlls: true, force: false, isRestore: false, SPCompatibilityRange.AllVersions);
	}

	public void Retract(DateTime dt, Collection<SPWebApplication> webApplications)
	{
		if (webApplications == null || webApplications.Count <= 0)
		{
			throw new ArgumentNullException("webApplications");
		}
		CreateSolutionDeployTimerJob(dt, webApplications, SPSolutionDeploymentJobType.Retract, globalInstallDlls: true, force: false, isRestore: false, SPCompatibilityRange.AllVersions);
	}

	public void DeployLocal(bool globalInstallWPPackDlls, bool force)
	{
		DeployLocal(globalInstallWPPackDlls, force, null);
	}

	public void DeployLocal(bool globalInstallWPPackDlls, bool force, SPCompatibilityRange compatibilityRange)
	{
		SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMDEPLOYFARM);
		DeployLocalCore(globalInstallWPPackDlls, null, useAdminService: false, force, checkIfDeployed: true, compatibilityRange);
	}

	public void DeployLocal(bool globalInstallWPPackDlls, Collection<SPWebApplication> webApplications, bool force)
	{
		DeployLocal(globalInstallWPPackDlls, webApplications, force, null);
	}

	public void DeployLocal(bool globalInstallWPPackDlls, Collection<SPWebApplication> webApplications, bool force, SPCompatibilityRange compatibilityRange)
	{
		if (webApplications == null || webApplications.Count <= 0)
		{
			throw new ArgumentNullException("webApplications");
		}
		if (IsWebPartPackage)
		{
			if (globalInstallWPPackDlls)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMDEPLOYWEBPARTPACKAGEGLOBAL);
			}
			else
			{
				SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMDEPLOYWEBPARTPACKAGEBIN);
			}
		}
		else
		{
			SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMDEPLOYWEBAPPLICATION);
		}
		DeployLocalCore(globalInstallWPPackDlls, webApplications, useAdminService: false, force, checkIfDeployed: true, compatibilityRange);
	}

	public void RetractLocal(Collection<SPWebApplication> webApplications)
	{
		RetractLocal(webApplications, SPCompatibilityRange.AllVersions);
	}

	internal void RetractLocal(Collection<SPWebApplication> webApplications, SPCompatibilityRange compatibilityRange)
	{
		if (webApplications == null || webApplications.Count <= 0)
		{
			throw new ArgumentNullException("webApplications");
		}
		SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMRETRACT);
		RetractLocalCore(webApplications, useAdminService: false, compatibilityRange);
	}

	public void RetractLocal()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMRETRACT);
		RetractLocalCore(null, useAdminService: false, SPCompatibilityRange.AllVersions);
	}

	internal void RetractLocal(SPCompatibilityRange compatibilityRange)
	{
		SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMRETRACT);
		RetractLocalCore(null, useAdminService: false, compatibilityRange);
	}

	public void Upgrade(string path)
	{
		UpgradeCabFile(path, isRestore: false);
		CheckIfDeployed();
		UpgradeFilesInServer(useAdminService: false);
	}

	public void Upgrade(string path, DateTime dt)
	{
		Upgrade(path, dt, isRestore: false);
	}

	internal void Upgrade(string path, DateTime dt, bool isRestore)
	{
		UpgradeCabFile(path, isRestore);
		DeleteExtractedFiles();
		CreateSolutionDeployTimerJob(dt, null, SPSolutionDeploymentJobType.Upgrade, globalInstallDlls: false, force: true, isRestore, null);
	}

	public void Synchronize()
	{
		SPSolution.EnsureSolutionOperationPermission();
		if (DeploymentConfigs.Count <= 0)
		{
			throw new InvalidOperationException(SPResource.GetString("SolutionSynchronizeNotDeployed", DisplayName));
		}
		ULS.SendTraceTag(947287909u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Synchronizing solution {0}.", DisplayName);
		try
		{
			IsLocalDeploymentAllowed();
		}
		catch (InvalidOperationException)
		{
			return;
		}
		List<SPWebApplication> webApps = DeployedWebApplicationsInLocalServer();
		CopySolutionFiles(webApps);
	}

	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		return true;
	}

	bool IBackupRestore.OnBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (!(sender is SPSolution))
		{
			return true;
		}
		info.SetParameter("IsDeployed", DeploymentState != SPSolutionDeploymentState.NotDeployed);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (DeploymentConfig deploymentConfig in DeploymentConfigs)
		{
			if (deploymentConfig.Name == "global-deployment")
			{
				info.SetParameter("GlobalDeployment", deploymentConfig.GlobalInstall);
				continue;
			}
			try
			{
				Guid guid = new Guid(deploymentConfig.Name);
				stringBuilder.AppendFormat("{0}#{1};", guid, deploymentConfig.GlobalInstall);
			}
			catch
			{
			}
		}
		if (stringBuilder.Length > 0)
		{
			info.SetParameter("WebApplicationIds", stringBuilder.ToString());
		}
		if (SolutionFile != null)
		{
			using (SecurityContext.RevertToSelf())
			{
				string fileName = Path.Combine(info.Location, info.GenerateFileMapping("solution.bak"));
				SolutionFile.SaveAs(fileName);
			}
		}
		info.CurrentProgress = 50;
		return true;
	}

	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 100;
		return true;
	}

	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
	{
		bool result = true;
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 50;
		return result;
	}

	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 100;
		return true;
	}

	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("BackupSolutionLanguagePackDescription"));
		sPBackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("BackupSolutionLanguagePackTypeName"));
	}
}
