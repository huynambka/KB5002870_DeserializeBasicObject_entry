using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("9425AD4C-E595-42f9-92BF-B33AE4EF3C68")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSolution : SPPersistedObject, IBackupRestoreConfiguration, IBackupRestore
{
	[Persisted]
	private Guid m_Id = Guid.Empty;

	[Persisted]
	private bool m_WebPartPackage;

	[Persisted]
	internal Guid m_Wppid = Guid.Empty;

	[Persisted]
	private SPServerRole m_DeploymentServerType = SPServerRole.WebFrontEnd;

	[Persisted]
	private bool m_HasWebAppResource;

	internal SPSolutionLanguagePack m_LangNeutralSolution;

	private SPSolutionLanguagePackCollection m_LanguagePacks;

	private bool m_CanSelectForBackupAndRestore = true;

	public new SPFarm Farm => (SPFarm)base.Parent;

	public new string Name => base.Name;

	string IBackupRestore.Name
	{
		get
		{
			return base.Name;
		}
		set
		{
			base.Name = value;
		}
	}

	public bool Deployed
	{
		get
		{
			EnsureLangNeutralSolution();
			return m_LangNeutralSolution.Deployed;
		}
	}

	public Collection<SPWebApplication> DeployedWebApplications
	{
		get
		{
			EnsureLangNeutralSolution();
			return m_LangNeutralSolution.DeployedWebApplications;
		}
	}

	public Collection<SPServer> DeployedServers
	{
		get
		{
			EnsureLangNeutralSolution();
			return m_LangNeutralSolution.DeployedServers;
		}
	}

	public SPSolutionDeploymentState DeploymentState
	{
		get
		{
			EnsureLangNeutralSolution();
			return m_LangNeutralSolution.DeploymentState;
		}
	}

	public SPPersistedFile SolutionFile
	{
		get
		{
			EnsureLangNeutralSolution();
			return m_LangNeutralSolution.SolutionFile;
		}
	}

	public bool ContainsGlobalAssembly
	{
		get
		{
			EnsureLangNeutralSolution();
			return m_LangNeutralSolution.ContainsGlobalAssembly;
		}
	}

	public bool ContainsCasPolicy
	{
		get
		{
			EnsureLangNeutralSolution();
			return m_LangNeutralSolution.ContainsCasPolicy;
		}
	}

	public bool ContainsWebApplicationResource => m_HasWebAppResource;

	internal SPServerRole DeploymentServerType => m_DeploymentServerType;

	public Guid SolutionId => m_Id;

	public bool IsWebPartPackage => m_WebPartPackage;

	public SPSolutionLanguagePackCollection LanguagePacks
	{
		get
		{
			SPSolutionLanguagePackCollection sPSolutionLanguagePackCollection = m_LanguagePacks;
			if (sPSolutionLanguagePackCollection == null)
			{
				sPSolutionLanguagePackCollection = (m_LanguagePacks = new SPSolutionLanguagePackCollection(this));
			}
			return sPSolutionLanguagePackCollection;
		}
	}

	public bool Added
	{
		get
		{
			if (m_LangNeutralSolution == null)
			{
				m_LangNeutralSolution = GetLanguagePack(0u);
			}
			return m_LangNeutralSolution != null;
		}
	}

	public SPSolutionOperationResult LastOperationResult
	{
		get
		{
			EnsureLangNeutralSolution();
			return m_LangNeutralSolution.LastOperationResult;
		}
	}

	public DateTime LastOperationEndTime
	{
		get
		{
			EnsureLangNeutralSolution();
			return m_LangNeutralSolution.LastOperationEndTime;
		}
	}

	public string LastOperationDetails
	{
		get
		{
			EnsureLangNeutralSolution();
			return m_LangNeutralSolution.LastOperationDetails;
		}
	}

	public SPRunningJobStatus JobStatus
	{
		get
		{
			EnsureLangNeutralSolution();
			return m_LangNeutralSolution.JobStatus;
		}
	}

	public bool JobExists
	{
		get
		{
			EnsureLangNeutralSolution();
			return m_LangNeutralSolution.JobExists;
		}
	}

	bool IBackupRestoreConfiguration.CanBackupRestoreAsConfiguration => true;

	ulong IBackupRestore.DiskSizeRequired => 0uL;

	public bool CanSelectForBackup
	{
		get
		{
			return m_CanSelectForBackupAndRestore;
		}
		set
		{
			m_CanSelectForBackupAndRestore = value;
		}
	}

	bool IBackupRestore.CanRenameOnRestore => false;

	public bool CanSelectForRestore
	{
		get
		{
			return m_CanSelectForBackupAndRestore;
		}
		set
		{
			m_CanSelectForBackupAndRestore = value;
		}
	}

	public SPSolution()
	{
	}

	internal SPSolutionLanguagePack AddLanguagePack(SPFarmSolutionPackage solnPackage, string path, uint lcid)
	{
		return AddLanguagePack(solnPackage, path, lcid, isRestore: false);
	}

	internal SPSolutionLanguagePack AddLanguagePack(SPFarmSolutionPackage solnPackage, string path, uint lcid, bool isRestore)
	{
		return AddLanguagePack(solnPackage, path, lcid, null, isRestore);
	}

	internal SPSolutionLanguagePack AddLanguagePack(SPFarmSolutionPackage solnPackage, string path, uint lcid, string name, bool isRestore)
	{
		if (string.IsNullOrEmpty(name))
		{
			name = Path.GetFileName(path);
		}
		SPSolutionLanguagePack sPSolutionLanguagePack;
		try
		{
			sPSolutionLanguagePack = new SPSolutionLanguagePack(lcid, this);
			sPSolutionLanguagePack.Update();
		}
		catch (Exception ex)
		{
			if (ex is SPDuplicateObjectException)
			{
				ULS.SendTraceTag(947206453u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Language pack for lcid {0} already present for solution {1}", lcid, Name);
				if (lcid == 0)
				{
					if (IsWebPartPackage)
					{
						throw new ArgumentException(SPResource.GetString("PackageAlreadyInstalled"));
					}
					throw new ArgumentException(SPResource.GetString("SolutionAlreadyExists", Name, base.Id.ToString()));
				}
				throw new ArgumentException(SPResource.GetString("SolutionLangPackAlreadyExists", lcid.ToString(NumberFormatInfo.InvariantInfo)));
			}
			throw;
		}
		try
		{
			sPSolutionLanguagePack.SetSolutionFile(solnPackage, path, name, isRestore);
			if (LanguagePacks.Count == 1)
			{
				InitSolutionProperties(sPSolutionLanguagePack);
				if (IsWebPartPackage)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMADDWEBPARTPACKAGE);
				}
				else
				{
					SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMADDSOLUTION);
				}
			}
			else
			{
				VerifyLangPack(sPSolutionLanguagePack);
				if (IsWebPartPackage)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMADDWEBPARTPACKAGELANGUAGEPACK);
				}
				else
				{
					SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMADDLANGUAGEPACK);
				}
			}
			if (sPSolutionLanguagePack.ContainsCasPolicy)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONHASCASPOLICY);
			}
		}
		catch (Exception)
		{
			RemoveLanguagePack(lcid, isRestore);
			throw;
		}
		sPSolutionLanguagePack.DeleteExtractedFiles();
		if (lcid == 0)
		{
			m_LangNeutralSolution = sPSolutionLanguagePack;
		}
		return sPSolutionLanguagePack;
	}

	internal void RemoveLanguagePack(uint lcid)
	{
		RemoveLanguagePack(lcid, isRestore: false);
	}

	internal static void EnsureSolutionOperationPermission()
	{
		if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin() && !SPAdministrationServiceJobDefinition.AllowTimerUpdate)
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
	}

	private void RemoveLanguagePack(uint lcid, bool isRestore)
	{
		if (!isRestore)
		{
			EnsureSolutionOperationPermission();
		}
		SPSolutionLanguagePack sPSolutionLanguagePack = EnsureLanguagePack(lcid);
		SPSolutionDeploymentJobDefinition sPSolutionDeploymentJobDefinition = SPSolutionDeploymentJobDefinition.RetrieveJob(Name, SolutionId, lcid, Farm);
		if (sPSolutionDeploymentJobDefinition != null && sPSolutionDeploymentJobDefinition.LocaleId == lcid)
		{
			throw new InvalidOperationException(SPResource.GetString("SolutionRemovalJobPending"));
		}
		if (lcid == 0 && !IsWebPartPackage && LanguagePacks.Count > 1)
		{
			throw new InvalidOperationException(SPResource.GetString("SolutionRemoveLangPacksFirst"));
		}
		SPPersistedFile solutionFile = sPSolutionLanguagePack.SolutionFile;
		if (solutionFile != null)
		{
			solutionFile.Delete();
		}
		sPSolutionLanguagePack.DeleteExtractedFiles();
		foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig in sPSolutionLanguagePack.DeploymentConfigs)
		{
			deploymentConfig.Delete();
		}
		sPSolutionLanguagePack.Delete();
		SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMREMOVE);
		if (lcid == 0)
		{
			m_LangNeutralSolution = null;
		}
	}

	internal SPSolution(string name, SPFarm farm)
		: this(name, farm, Guid.NewGuid())
	{
	}

	internal SPSolution(string name, SPFarm farm, Guid id)
		: base(name.ToLower(CultureInfo.CurrentCulture), farm, id)
	{
	}

	internal SPSolutionLanguagePack EnsureLanguagePack(uint lcid)
	{
		SPSolutionLanguagePack languagePack = GetLanguagePack(lcid);
		if (languagePack == null)
		{
			if (lcid == 0)
			{
				throw new SPException(SPResource.GetString("SolutionLangNeutralNotFound"));
			}
			string text = lcid.ToString(NumberFormatInfo.InvariantInfo);
			throw new SPException(SPResource.GetString("SolutionLangPackNotFound", text));
		}
		return languagePack;
	}

	internal static bool IsOperationResultError(SPSolutionOperationResult result)
	{
		return result > SPSolutionOperationResult.DeploymentWarningsOccurred;
	}

	internal static bool IsApplicationServer(SPServerRole role)
	{
		if (role != SPServerRole.Invalid)
		{
			return true;
		}
		return false;
	}

	internal static bool IsWebApplicationReady(SPWebApplication webApp)
	{
		return webApp.IisSettings.Count > 0;
	}

	internal static void RemoveServerReference(SPFarm farm, Guid serverid)
	{
		ULS.SendTraceTag(959983969u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Removing server id {0} from DeploymentConfigs in solutions when restoring old farm.", serverid.ToString());
		foreach (SPSolution solution in farm.Solutions)
		{
			foreach (SPSolutionLanguagePack languagePack in solution.LanguagePacks)
			{
				foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig in languagePack.DeploymentConfigs)
				{
					try
					{
						if (deploymentConfig.ServerIds.Contains(serverid))
						{
							deploymentConfig.ServerIds.Remove(serverid);
							deploymentConfig.Update();
						}
					}
					catch
					{
						ULS.SendTraceTag(959983970u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Error removing serverId {0} from config object {1} for solution {2} when restoring old farm.", serverid.ToString(), deploymentConfig.Name, languagePack.DisplayName);
					}
				}
			}
		}
	}

	internal static void RemoveAllServerReferences(SPFarm farm)
	{
		ULS.SendTraceTag(959983971u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Removing server ids from DeploymentConfigs in solutions when creating new farm.");
		foreach (SPSolution solution in farm.Solutions)
		{
			foreach (SPSolutionLanguagePack languagePack in solution.LanguagePacks)
			{
				foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig in languagePack.DeploymentConfigs)
				{
					try
					{
						if (deploymentConfig.ServerIds.Count > 0)
						{
							deploymentConfig.ServerIds.Clear();
							deploymentConfig.Update();
						}
					}
					catch
					{
						ULS.SendTraceTag(959983972u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Error removing serverIds from config object {0} for solution {1} when creating new farm.", deploymentConfig.Name, languagePack.DisplayName);
					}
				}
			}
		}
	}

	internal static void RetractSolutions(SPFarm farm, Guid webAppId, string[] vdirs, string[] serverComments, bool lastVdir)
	{
		foreach (SPSolution solution in farm.Solutions)
		{
			foreach (SPSolutionLanguagePack languagePack in solution.LanguagePacks)
			{
				if (!languagePack.GlobalDeployment && languagePack.DeploymentConfigs.Count > 0)
				{
					try
					{
						languagePack.OnUnextendWebApp(webAppId, vdirs, serverComments, lastVdir);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(947548012u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error removing {0} during webapp unprovisioning {1}. Exception - {2}", languagePack.DisplayName, webAppId.ToString(), ex.Message);
					}
				}
			}
		}
	}

	internal static void RetractSolutions(SPFarm farm)
	{
		using (new SPMonitoredScope("Retracting Solutions"))
		{
			foreach (SPSolution solution in farm.Solutions)
			{
				foreach (SPSolutionLanguagePack languagePack in solution.LanguagePacks)
				{
					if (languagePack.GlobalDeployment && languagePack.DeploymentConfigs.Count > 0)
					{
						try
						{
							languagePack.OnFarmUnjoin();
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(947548013u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error removing {0} during farm Unjoin. Exception - {1}", languagePack.DisplayName, ex.Message);
						}
					}
				}
			}
		}
	}

	internal static void DeployApplicationServerSolutions(SPFarm farm, SPServerRole role)
	{
		if (farm == null || !IsApplicationServer(role))
		{
			return;
		}
		foreach (SPSolution solution in farm.Solutions)
		{
			foreach (SPSolutionLanguagePack languagePack in solution.LanguagePacks)
			{
				if (languagePack.ApplicationServerDeployment && languagePack.DeploymentConfigs.Count > 0 && !languagePack.IsDeployedToServer(SPServer.Local.Id))
				{
					try
					{
						ULS.SendTraceTag(947206456u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Synchronizing app server solution {0} during Farm join.", languagePack.DisplayName);
						languagePack.CopySolutionFiles(null);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(947548014u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error synchronizing App Server solution {0} during Farm Join. Exception - {1}", languagePack.DisplayName, ex.Message);
					}
				}
			}
		}
	}

	internal static void DeployGlobalWfeSolutions(SPFarm farm)
	{
		foreach (SPSolution solution in farm.Solutions)
		{
			foreach (SPSolutionLanguagePack languagePack in solution.LanguagePacks)
			{
				if (languagePack.WfeGlobalDeployment && languagePack.DeploymentConfigs.Count > 0 && !languagePack.IsDeployedToServer(SPServer.Local.Id))
				{
					try
					{
						ULS.SendTraceTag(947206497u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Synchronizing global WFE solution {0} during Web serviceinstance provisioning.", languagePack.DisplayName);
						languagePack.CopySolutionFiles(null);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(947548015u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error synchronizing global WFE solution {0} during Web serviceinstance provisioning. Exception - {1}", languagePack.DisplayName, ex.Message);
					}
				}
			}
		}
	}

	internal static void DeployWebAppSolutions(SPFarm farm, SPWebApplication webApp, string vdir, string serverComment)
	{
		foreach (SPSolution solution in farm.Solutions)
		{
			foreach (SPSolutionLanguagePack languagePack in solution.LanguagePacks)
			{
				if (!languagePack.GlobalDeployment)
				{
					try
					{
						languagePack.OnWebAppProvision(webApp, vdir, serverComment);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(947548016u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error synchronizing solution {0} during webapp provisioning to '{1}'. Exception - {2}", languagePack.DisplayName, serverComment, ex.Message);
					}
				}
			}
		}
	}

	public SPSolutionLanguagePack GetLanguagePack(uint lcid)
	{
		string name = lcid.ToString(NumberFormatInfo.InvariantInfo);
		return LanguagePacks[name];
	}

	public void Deploy(DateTime dt, bool globalInstallWPPackDlls, bool force)
	{
		SPSolutionLanguagePack sPSolutionLanguagePack = EnsureLanguagePack(0u);
		sPSolutionLanguagePack.Deploy(dt, globalInstallWPPackDlls, force);
	}

	public void Deploy(DateTime dt, bool globalInstallWPPackDlls, Collection<SPWebApplication> webApplications, bool force)
	{
		SPSolutionLanguagePack sPSolutionLanguagePack = EnsureLanguagePack(0u);
		sPSolutionLanguagePack.Deploy(dt, globalInstallWPPackDlls, webApplications, force);
	}

	public void Retract(DateTime dt)
	{
		SPSolutionLanguagePack sPSolutionLanguagePack = EnsureLanguagePack(0u);
		sPSolutionLanguagePack.Retract(dt);
	}

	public void Retract(DateTime dt, Collection<SPWebApplication> webApplications)
	{
		SPSolutionLanguagePack sPSolutionLanguagePack = EnsureLanguagePack(0u);
		sPSolutionLanguagePack.Retract(dt, webApplications);
	}

	public void DeployLocal(bool globalInstallWPPackDlls, bool force)
	{
		SPSolutionLanguagePack sPSolutionLanguagePack = EnsureLanguagePack(0u);
		sPSolutionLanguagePack.DeployLocal(globalInstallWPPackDlls, force);
	}

	public void DeployLocal(bool globalInstallWPPackDlls, Collection<SPWebApplication> webApplications, bool force)
	{
		SPSolutionLanguagePack sPSolutionLanguagePack = EnsureLanguagePack(0u);
		sPSolutionLanguagePack.DeployLocal(globalInstallWPPackDlls, webApplications, force);
	}

	public void RetractLocal(Collection<SPWebApplication> webApplications)
	{
		SPSolutionLanguagePack sPSolutionLanguagePack = EnsureLanguagePack(0u);
		sPSolutionLanguagePack.RetractLocal(webApplications);
	}

	public void RetractLocal()
	{
		SPSolutionLanguagePack sPSolutionLanguagePack = EnsureLanguagePack(0u);
		sPSolutionLanguagePack.RetractLocal();
	}

	public void Upgrade(string path)
	{
		SPSolutionLanguagePack sPSolutionLanguagePack = EnsureLanguagePack(0u);
		sPSolutionLanguagePack.Upgrade(path);
	}

	public void Upgrade(string path, DateTime dt)
	{
		SPSolutionLanguagePack sPSolutionLanguagePack = EnsureLanguagePack(0u);
		sPSolutionLanguagePack.Upgrade(path, dt);
	}

	public void Synchronize()
	{
		SPSolutionLanguagePack sPSolutionLanguagePack = EnsureLanguagePack(0u);
		sPSolutionLanguagePack.Synchronize();
	}

	private void VerifyLangPack(SPSolutionLanguagePack langpack)
	{
		if (m_WebPartPackage != langpack.IsWebPartPackage)
		{
			throw new ArgumentException(SPResource.GetString("SolutionLangPackMismatchedFileFormat"));
		}
		if (!langpack.IsWebPartPackage && SolutionId != langpack.SolutionId)
		{
			throw new ArgumentException(SPResource.GetString("SolutionLangPackMismatchedId"));
		}
		if (DeploymentServerType != langpack.DeploymentServerType)
		{
			throw new ArgumentException(SPResource.GetString("SolutionLangPackMismatchedDeploymentServer"));
		}
	}

	private void InitSolutionProperties(SPSolutionLanguagePack langpack)
	{
		if (!langpack.IsWebPartPackage && langpack.LocaleId != 0)
		{
			throw new ArgumentException(SPResource.GetString("SolutionLangPackWithoutMain", Name));
		}
		m_Id = langpack.SolutionId;
		m_WebPartPackage = langpack.IsWebPartPackage;
		if (m_WebPartPackage)
		{
			m_Wppid = Guid.NewGuid();
		}
		m_HasWebAppResource = langpack.ContainsWebApplicationResource;
		m_DeploymentServerType = langpack.DeploymentServerType;
		Update();
	}

	private void EnsureLangNeutralSolution()
	{
		if (m_LangNeutralSolution == null)
		{
			m_LangNeutralSolution = GetLanguagePack(0u);
			if (m_LangNeutralSolution == null)
			{
				throw new InvalidOperationException(SPResource.GetString("SolutionNoLangNeutral"));
			}
		}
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
		foreach (SPBackupRestoreObject child in info.Children)
		{
			if (child.IBackupRestore is SPSolutionLanguagePack)
			{
				child.IBackupRestore.OnBackup(this, (SPBackupInformation)child.Information);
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
		SPSolution sPSolution = SPFarm.Local.Solutions[Name];
		if (sPSolution != null)
		{
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreSolutionExists"));
		}
		foreach (SPBackupRestoreObject child in info.Children)
		{
			try
			{
				SPSolutionLanguagePack sPSolutionLanguagePack = child.IBackupRestore as SPSolutionLanguagePack;
				if (sPSolutionLanguagePack == null)
				{
					continue;
				}
				string path = Path.Combine(info.Location, child.Information.ReverseFileMapping("solution.bak"));
				SPSolutionLanguagePack sPSolutionLanguagePack2 = null;
				if (sPSolution != null)
				{
					sPSolutionLanguagePack2 = sPSolution.LanguagePacks[sPSolutionLanguagePack.LocaleId.ToString(NumberFormatInfo.InvariantInfo)];
				}
				if (sPSolution != null && sPSolutionLanguagePack2 != null)
				{
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SolutionLangPackAlreadyExists", sPSolutionLanguagePack.LocaleId));
					if (!sPSolutionLanguagePack.IsWebPartPackage && !sPSolutionLanguagePack2.IsWebPartPackage && info.RestoreMethod == SPRestoreMethodType.Overwrite)
					{
						info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreUpgradingSolutionLangPack", sPSolutionLanguagePack.LocaleId));
						sPSolutionLanguagePack2.Upgrade(path, DateTime.Now, isRestore: true);
						Thread.Sleep(5000);
					}
					else
					{
						info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SolutionLangPackIsSkipped", sPSolutionLanguagePack.LocaleId));
					}
				}
				else
				{
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoringSolutionLangPack", sPSolutionLanguagePack.LocaleId));
					SPFarm.Local.Solutions.Add(path, Name, sPSolutionLanguagePack.LocaleId, isRestore: true);
				}
			}
			catch (Exception ex)
			{
				child.Information.Log(SPBackupRestoreLogSeverity.Error, ex.Message);
				child.Information.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
				child.Information.FailureMessage = ex.Message;
				result = false;
			}
		}
		return result;
	}

	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
	{
		bool result = true;
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		SPSolution sPSolution = SPFarm.Local.Solutions[Name];
		if (sPSolution == null)
		{
			throw new SPException(SPResource.GetString("RestoredSolutionNotFound"));
		}
		foreach (SPBackupRestoreObject child in info.Children)
		{
			if (child.Information.IsFailure)
			{
				continue;
			}
			try
			{
				SPSolutionLanguagePack sPSolutionLanguagePack = child.IBackupRestore as SPSolutionLanguagePack;
				if (sPSolutionLanguagePack == null || !child.Information.GetParameterAsBool("IsDeployed", defaultValue: false))
				{
					continue;
				}
				SPSolutionLanguagePack sPSolutionLanguagePack2 = sPSolution.LanguagePacks[sPSolutionLanguagePack.LocaleId.ToString(NumberFormatInfo.InvariantInfo)];
				if (sPSolutionLanguagePack2.DeploymentState != SPSolutionDeploymentState.NotDeployed)
				{
					continue;
				}
				SPBackupRestoreParameter parameterObject = child.Information.GetParameterObject("GlobalDeployment");
				if (parameterObject != null)
				{
					bool flag = false;
					if (!string.IsNullOrEmpty(parameterObject.Value))
					{
						flag = bool.Parse(parameterObject.Value);
					}
					if (flag)
					{
						info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreSolutionDeployToGac"));
					}
					sPSolutionLanguagePack2.WaitForJobCompletion();
					sPSolutionLanguagePack2.CreateSolutionDeployTimerJob(DateTime.Now, null, SPSolutionDeploymentJobType.Deploy, flag, force: true, isRestore: true, null);
					Thread.Sleep(5000);
				}
				parameterObject = child.Information.GetParameterObject("WebApplicationIds");
				if (parameterObject == null || string.IsNullOrEmpty(parameterObject.Value))
				{
					continue;
				}
				Collection<SPWebApplication> collection = new Collection<SPWebApplication>();
				bool flag2 = false;
				string[] array = parameterObject.Value.Split(';');
				string[] array2 = array;
				foreach (string text in array2)
				{
					string[] array3 = text.Split('#');
					if (array3.Length == 2)
					{
						Guid guid = new Guid(array3[0]);
						_ = Guid.Empty;
						if (bool.Parse(array3[1]))
						{
							flag2 = true;
						}
						SPWebApplication sPWebApplication = info.FindRestoredWebApplication(guid);
						if (sPWebApplication == null && info.RestoreMethod == SPRestoreMethodType.Overwrite)
						{
							sPWebApplication = SPFarm.Local.GetObject(guid) as SPWebApplication;
						}
						if (sPWebApplication != null)
						{
							collection.Add(sPWebApplication);
							info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreSolutionWebApplicationDeployed", sPWebApplication.Name));
						}
					}
				}
				if (flag2)
				{
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreSolutionDeployToGac"));
				}
				sPSolutionLanguagePack2.Deploy(DateTime.Now, flag2, collection, force: true, restoreMode: true);
				Thread.Sleep(5000);
			}
			catch (Exception ex)
			{
				child.Information.Log(SPBackupRestoreLogSeverity.Error, ex.Message);
				child.Information.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
				child.Information.FailureMessage = ex.Message;
				result = false;
			}
		}
		info.CurrentProgress = 100;
		return result;
	}

	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		if (!(parent.IBackupRestore is SPFarm))
		{
			SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
			sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("BackupSolutionDescription"));
			sPBackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("BackupSolutionTypeName"));
			sPBackupRestoreObject.AddSPPersistedChildren();
		}
	}
}
