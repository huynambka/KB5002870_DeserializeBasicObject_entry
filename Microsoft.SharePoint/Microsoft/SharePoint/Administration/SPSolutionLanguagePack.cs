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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A00 RID: 2560
	[Guid("98541E50-1894-455b-BDA5-A5A2A4CEF7AF")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSolutionLanguagePack : SPPersistedObject, IBackupRestoreConfiguration, IBackupRestore
	{
		// Token: 0x17001E54 RID: 7764
		// (get) Token: 0x06006AE5 RID: 27365 RVA: 0x00324523 File Offset: 0x00322723
		internal bool ApplicationServerDeployment
		{
			get
			{
				return this.DeploymentServerType == SPServerRole.Application;
			}
		}

		// Token: 0x17001E55 RID: 7765
		// (get) Token: 0x06006AE6 RID: 27366 RVA: 0x0032452E File Offset: 0x0032272E
		internal bool WfeGlobalDeployment
		{
			get
			{
				return !this.ApplicationServerDeployment && !this.IsWebPartPackage && !this.ContainsWebApplicationResource;
			}
		}

		// Token: 0x17001E56 RID: 7766
		// (get) Token: 0x06006AE7 RID: 27367 RVA: 0x0032454B File Offset: 0x0032274B
		internal bool GlobalDeployment
		{
			get
			{
				return this.ApplicationServerDeployment || this.WfeGlobalDeployment;
			}
		}

		// Token: 0x17001E57 RID: 7767
		// (get) Token: 0x06006AE8 RID: 27368 RVA: 0x00324560 File Offset: 0x00322760
		public bool Deployed
		{
			get
			{
				if (this.GlobalDeployment)
				{
					return this.GloballyDeployed();
				}
				foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig in this.DeploymentConfigs)
				{
					Guid guid = new Guid(deploymentConfig.Name);
					if (deploymentConfig.DeployedToWebApplication(guid))
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17001E58 RID: 7768
		// (get) Token: 0x06006AE9 RID: 27369 RVA: 0x003245D4 File Offset: 0x003227D4
		public uint LocaleId
		{
			get
			{
				return this.m_Lcid;
			}
		}

		// Token: 0x17001E59 RID: 7769
		// (get) Token: 0x06006AEA RID: 27370 RVA: 0x003245DC File Offset: 0x003227DC
		public Collection<SPWebApplication> DeployedWebApplications
		{
			get
			{
				SPFarm farm = base.Parent.Farm;
				Collection<SPWebApplication> collection = new Collection<SPWebApplication>();
				foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig in this.DeploymentConfigs)
				{
					Guid guid = new Guid(deploymentConfig.Name);
					SPWebApplication spwebApplication = farm.GetObject(guid) as SPWebApplication;
					if (spwebApplication != null && deploymentConfig.DeployedToWebApplication(guid))
					{
						collection.Add(spwebApplication);
					}
				}
				return collection;
			}
		}

		// Token: 0x17001E5A RID: 7770
		// (get) Token: 0x06006AEB RID: 27371 RVA: 0x00324670 File Offset: 0x00322870
		public Collection<SPServer> DeployedServers
		{
			get
			{
				SPFarm farm = base.Parent.Farm;
				Collection<SPServer> collection = new Collection<SPServer>();
				foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig in this.DeploymentConfigs)
				{
					foreach (Guid guid in deploymentConfig.ServerIds)
					{
						SPServer spserver = farm.GetObject(guid) as SPServer;
						if (spserver != null && !collection.Contains(spserver))
						{
							collection.Add(spserver);
						}
					}
				}
				return collection;
			}
		}

		// Token: 0x17001E5B RID: 7771
		// (get) Token: 0x06006AEC RID: 27372 RVA: 0x00324734 File Offset: 0x00322934
		public bool IsWebPartPackage
		{
			get
			{
				return this.m_WebPartPackage;
			}
		}

		// Token: 0x17001E5C RID: 7772
		// (get) Token: 0x06006AED RID: 27373 RVA: 0x0032473C File Offset: 0x0032293C
		public SPSolutionDeploymentState DeploymentState
		{
			get
			{
				SPSolutionDeploymentState spsolutionDeploymentState = SPSolutionDeploymentState.NotDeployed;
				if (this.Deployed)
				{
					if (this.IsWebPartPackage)
					{
						bool flag = false;
						foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig in this.DeploymentConfigs)
						{
							if (deploymentConfig.GlobalInstall)
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							spsolutionDeploymentState = SPSolutionDeploymentState.GlobalDeployed;
						}
						else
						{
							spsolutionDeploymentState = SPSolutionDeploymentState.WebApplicationDeployed;
						}
					}
					else if (this.ContainsWebApplicationResource && this.ContainsGlobalAssembly)
					{
						spsolutionDeploymentState = SPSolutionDeploymentState.GlobalAndWebApplicationDeployed;
					}
					else if (this.ContainsWebApplicationResource)
					{
						spsolutionDeploymentState = SPSolutionDeploymentState.WebApplicationDeployed;
					}
					else
					{
						spsolutionDeploymentState = SPSolutionDeploymentState.GlobalDeployed;
					}
				}
				return spsolutionDeploymentState;
			}
		}

		// Token: 0x17001E5D RID: 7773
		// (get) Token: 0x06006AEE RID: 27374 RVA: 0x003247D0 File Offset: 0x003229D0
		public SPPersistedFile SolutionFile
		{
			get
			{
				return this.m_SolutionFile;
			}
		}

		// Token: 0x17001E5E RID: 7774
		// (get) Token: 0x06006AEF RID: 27375 RVA: 0x003247D8 File Offset: 0x003229D8
		public bool ContainsGlobalAssembly
		{
			get
			{
				return this.m_HasGlobalAssembly;
			}
		}

		// Token: 0x17001E5F RID: 7775
		// (get) Token: 0x06006AF0 RID: 27376 RVA: 0x003247E0 File Offset: 0x003229E0
		public bool ContainsBinAssembly
		{
			get
			{
				return this.m_HasBinAssembly;
			}
		}

		// Token: 0x17001E60 RID: 7776
		// (get) Token: 0x06006AF1 RID: 27377 RVA: 0x003247E8 File Offset: 0x003229E8
		public bool ContainsWebApplicationResource
		{
			get
			{
				return this.m_HasWebAppResource;
			}
		}

		// Token: 0x17001E61 RID: 7777
		// (get) Token: 0x06006AF2 RID: 27378 RVA: 0x003247F0 File Offset: 0x003229F0
		public bool ContainsCasPolicy
		{
			get
			{
				return this.m_HasCasPolicies;
			}
		}

		// Token: 0x17001E62 RID: 7778
		// (get) Token: 0x06006AF3 RID: 27379 RVA: 0x003247F8 File Offset: 0x003229F8
		public Guid SolutionId
		{
			get
			{
				return this.m_Id;
			}
		}

		// Token: 0x17001E63 RID: 7779
		// (get) Token: 0x06006AF4 RID: 27380 RVA: 0x00324800 File Offset: 0x00322A00
		internal bool ContainsPreviousVersion
		{
			get
			{
				return this.SolutionFileBackup != null;
			}
		}

		// Token: 0x17001E64 RID: 7780
		// (get) Token: 0x06006AF5 RID: 27381 RVA: 0x00324810 File Offset: 0x00322A10
		public SPSolutionOperationResult LastOperationResult
		{
			get
			{
				SPSolutionLanguagePack.SolutionOperationStatus solutionOperationStatus = this.EnsureSolutionOperationStatus();
				return solutionOperationStatus.LastOperationResult;
			}
		}

		// Token: 0x17001E65 RID: 7781
		// (get) Token: 0x06006AF6 RID: 27382 RVA: 0x0032482C File Offset: 0x00322A2C
		public DateTime LastOperationEndTime
		{
			get
			{
				SPSolutionLanguagePack.SolutionOperationStatus solutionOperationStatus = this.EnsureSolutionOperationStatus();
				return solutionOperationStatus.LastOperationEndTime;
			}
		}

		// Token: 0x17001E66 RID: 7782
		// (get) Token: 0x06006AF7 RID: 27383 RVA: 0x00324848 File Offset: 0x00322A48
		public string LastOperationDetails
		{
			get
			{
				SPSolutionLanguagePack.SolutionOperationStatus solutionOperationStatus = this.EnsureSolutionOperationStatus();
				return solutionOperationStatus.LastOperationDetails;
			}
		}

		// Token: 0x17001E67 RID: 7783
		// (get) Token: 0x06006AF8 RID: 27384 RVA: 0x00324864 File Offset: 0x00322A64
		public SPRunningJobStatus JobStatus
		{
			get
			{
				SPSolutionDeploymentJobDefinition spsolutionDeploymentJobDefinition = SPSolutionDeploymentJobDefinition.RetrieveJob(base.Parent.Name, this.SolutionId, this.LocaleId, base.Farm);
				if (spsolutionDeploymentJobDefinition == null)
				{
					throw new InvalidOperationException(SPResource.GetString("SolutionTimerJobDoesNotExist", new object[0]));
				}
				return spsolutionDeploymentJobDefinition.JobStatus;
			}
		}

		// Token: 0x17001E68 RID: 7784
		// (get) Token: 0x06006AF9 RID: 27385 RVA: 0x003248B9 File Offset: 0x00322AB9
		public bool JobExists
		{
			get
			{
				return SPSolutionDeploymentJobDefinition.RetrieveJob(base.Parent.Name, this.SolutionId, this.LocaleId, base.Farm) != null;
			}
		}

		// Token: 0x17001E69 RID: 7785
		// (get) Token: 0x06006AFA RID: 27386 RVA: 0x003248E3 File Offset: 0x00322AE3
		internal string LastOperationResultDescription
		{
			get
			{
				return this.LastOperationResult.ToString();
			}
		}

		// Token: 0x17001E6A RID: 7786
		// (get) Token: 0x06006AFB RID: 27387 RVA: 0x003248F5 File Offset: 0x00322AF5
		internal bool ResetWebServer
		{
			get
			{
				return this.m_ResetWebServer;
			}
		}

		// Token: 0x17001E6B RID: 7787
		// (get) Token: 0x06006AFC RID: 27388 RVA: 0x003248FD File Offset: 0x00322AFD
		internal SPSolutionPackage.SPResetOnUpgrade ResetModeOnUpgrade
		{
			get
			{
				return this.m_ResetModeOnUpgrade;
			}
		}

		// Token: 0x17001E6C RID: 7788
		// (get) Token: 0x06006AFD RID: 27389 RVA: 0x00324905 File Offset: 0x00322B05
		internal SPServerRole DeploymentServerType
		{
			get
			{
				return this.m_DeploymentServerType;
			}
		}

		// Token: 0x17001E6D RID: 7789
		// (get) Token: 0x06006AFE RID: 27390 RVA: 0x00324910 File Offset: 0x00322B10
		// (set) Token: 0x06006AFF RID: 27391 RVA: 0x00324957 File Offset: 0x00322B57
		internal List<int> CompatibilityLevels
		{
			get
			{
				if (this.m_CompatibilityLevels == null || this.m_CompatibilityLevels.Count == 0)
				{
					this.EnsureSolutionPackage();
					return new List<int> { this.m_SolutionPackage.CompatibilityLevel };
				}
				return this.m_CompatibilityLevels;
			}
			set
			{
				this.m_CompatibilityLevels = value;
			}
		}

		// Token: 0x17001E6E RID: 7790
		// (get) Token: 0x06006B00 RID: 27392 RVA: 0x00324960 File Offset: 0x00322B60
		internal SPSolutionLanguagePack.DeploymentConfigCollection DeploymentConfigs
		{
			get
			{
				SPSolutionLanguagePack.DeploymentConfigCollection deploymentConfigCollection = this.m_DeploymentConfigs;
				if (deploymentConfigCollection == null)
				{
					deploymentConfigCollection = new SPSolutionLanguagePack.DeploymentConfigCollection(this);
					this.m_DeploymentConfigs = deploymentConfigCollection;
				}
				return deploymentConfigCollection;
			}
		}

		// Token: 0x06006B01 RID: 27393 RVA: 0x00324986 File Offset: 0x00322B86
		private void RefreshDeploymentConfigs()
		{
			this.m_DeploymentConfigs = null;
		}

		// Token: 0x17001E6F RID: 7791
		// (get) Token: 0x06006B02 RID: 27394 RVA: 0x00324990 File Offset: 0x00322B90
		public override string DisplayName
		{
			get
			{
				string text = base.Parent.Name;
				if (this.LocaleId != 0U)
				{
					text = text + "(" + this.LocaleId.ToString(NumberFormatInfo.InvariantInfo) + ")";
				}
				return text;
			}
		}

		// Token: 0x17001E70 RID: 7792
		// (get) Token: 0x06006B03 RID: 27395 RVA: 0x003249D6 File Offset: 0x00322BD6
		// (set) Token: 0x06006B04 RID: 27396 RVA: 0x003249DE File Offset: 0x00322BDE
		private SPPersistedFile SolutionFileBackup
		{
			get
			{
				return this.m_SolutionFileBackup;
			}
			set
			{
				this.m_SolutionFileBackup = value;
			}
		}

		// Token: 0x06006B05 RID: 27397 RVA: 0x003249E8 File Offset: 0x00322BE8
		internal static string CabExtractionDirectory()
		{
			string text = string.Empty;
			string text2 = Path.Combine(SPServer.GetWindowsTempDirectory(), "solution-");
			do
			{
				text = text2 + Guid.NewGuid().ToString();
			}
			while (Directory.Exists(text));
			ULS.SendTraceTag(947206506U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : CabExtractionDirectory : {0}", new object[] { text });
			SPSolutionLanguagePack.EnsureDir(text);
			return text;
		}

		// Token: 0x06006B06 RID: 27398 RVA: 0x00324A58 File Offset: 0x00322C58
		private void UpdateCompatibilityLevels(int compatibilityLevel, bool fDeploy)
		{
			if (fDeploy)
			{
				if (this.m_CompatibilityLevels == null)
				{
					this.m_CompatibilityLevels = new List<int>();
				}
				if (!this.m_CompatibilityLevels.Contains(compatibilityLevel))
				{
					this.m_CompatibilityLevels.Add(compatibilityLevel);
					ULS.SendTraceTag(2449408U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Add {0} into compatibility level list", new object[] { compatibilityLevel });
					return;
				}
			}
			else
			{
				if (this.m_CompatibilityLevels != null && this.m_CompatibilityLevels.Contains(compatibilityLevel))
				{
					this.m_CompatibilityLevels.Remove(compatibilityLevel);
					ULS.SendTraceTag(2449409U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Remove {0} from compatibility level list", new object[] { compatibilityLevel });
				}
				if (this.m_CompatibilityLevels != null && this.m_CompatibilityLevels.Count == 0)
				{
					this.m_CompatibilityLevels = null;
				}
			}
		}

		// Token: 0x06006B07 RID: 27399 RVA: 0x00324B28 File Offset: 0x00322D28
		private void GetGlobalDeploymentServers()
		{
			this.m_lstGlobalDeploymentServers = new List<Guid>();
			if (this.ApplicationServerDeployment)
			{
				this.GetApplicationServers();
				return;
			}
			if (this.WfeGlobalDeployment)
			{
				ULS.SendTraceTag(947206507U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Getting list of WFE servers to deploy to");
				foreach (SPServiceInstance spserviceInstance in SPWebService.ContentService.Instances)
				{
					SPWebServiceInstance spwebServiceInstance = (SPWebServiceInstance)spserviceInstance;
					if (spwebServiceInstance.Status == SPObjectStatus.Online)
					{
						SPServer server = spwebServiceInstance.Server;
						ULS.SendTraceTag(947206508U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Adding {0} as an WFE server", new object[] { server.Name });
						if (!this.m_lstGlobalDeploymentServers.Contains(server.Id))
						{
							this.m_lstGlobalDeploymentServers.Add(server.Id);
						}
					}
				}
				foreach (SPServiceInstance spserviceInstance2 in SPWebService.AdministrationService.Instances)
				{
					SPWebServiceInstance spwebServiceInstance2 = (SPWebServiceInstance)spserviceInstance2;
					if (spwebServiceInstance2.Status == SPObjectStatus.Online)
					{
						SPServer server2 = spwebServiceInstance2.Server;
						ULS.SendTraceTag(947206509U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Adding {0} as an WFE server", new object[] { server2.Name });
						if (!this.m_lstGlobalDeploymentServers.Contains(server2.Id))
						{
							this.m_lstGlobalDeploymentServers.Add(server2.Id);
						}
					}
				}
				ULS.SendTraceTag(947206510U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Number of unique servers running SharePoint Foundation in farm : {0}", new object[] { this.m_lstGlobalDeploymentServers.Count });
			}
		}

		// Token: 0x06006B08 RID: 27400 RVA: 0x00324CE8 File Offset: 0x00322EE8
		private void GetApplicationServers()
		{
			SPFarm farm = base.Parent.Farm;
			ULS.SendTraceTag(947206511U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Getting list of Application servers to deploy to");
			foreach (SPServer spserver in farm.Servers)
			{
				if (SPSolution.IsApplicationServer(spserver.Role))
				{
					ULS.SendTraceTag(947206512U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Adding {0} as an Application server", new object[] { spserver.Name });
					this.m_lstGlobalDeploymentServers.Add(spserver.Id);
				}
			}
			ULS.SendTraceTag(947206513U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Number of application servers in farm : {0}", new object[] { this.m_lstGlobalDeploymentServers.Count });
		}

		// Token: 0x06006B09 RID: 27401 RVA: 0x00324DCC File Offset: 0x00322FCC
		private bool GloballyDeployed()
		{
			ULS.SendTraceTag(947206514U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Checking if {0} is globally deployed.", new object[] { this.DisplayName });
			SPSolutionLanguagePack.DeploymentConfig deploymentConfig = this.DeploymentConfigs["global-deployment"];
			if (deploymentConfig == null)
			{
				ULS.SendTraceTag(947206515U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Global solution {0}, deployed to 0 servers. Deployment config object is null", new object[] { this.DisplayName });
				return false;
			}
			this.GetGlobalDeploymentServers();
			ULS.SendTraceTag(947206516U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Global solution {0}, deployed to {1} servers, required servers : {2}", new object[]
			{
				this.DisplayName,
				deploymentConfig.ServerIds.Count,
				this.m_lstGlobalDeploymentServers.Count
			});
			if (this.m_lstGlobalDeploymentServers.Count == 0)
			{
				return false;
			}
			foreach (Guid guid in this.m_lstGlobalDeploymentServers)
			{
				if (!deploymentConfig.ServerIds.Contains(guid))
				{
					ULS.SendTraceTag(947206517U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Global solution {0}, not yet deployed to {1}", new object[]
					{
						this.DisplayName,
						guid.ToString()
					});
					return false;
				}
			}
			return true;
		}

		// Token: 0x06006B0A RID: 27402 RVA: 0x00324F40 File Offset: 0x00323140
		private void EnsureSolutionPackage()
		{
			if (this.m_SolutionPackage == null)
			{
				if (this.SolutionFile == null)
				{
					throw new InvalidOperationException(SPResource.GetString("SolutionNoCabFile", new object[0]));
				}
				this.m_SolutionPackage = this.CreateSolutionPackage(this.SolutionFile);
				if (this.m_SolutionPackage.WspSolutionDependencies.Count > 0)
				{
					string text = string.Empty;
					SPSolutionCollection solutions = SPFarm.Local.Solutions;
					foreach (SPSolutionPackage.SolutionDependencies solutionDependencies in this.m_SolutionPackage.WspSolutionDependencies)
					{
						if (solutionDependencies.SolutionId == Guid.Empty)
						{
							text = text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString("ActivationSolutionDependencyEmpty", new object[0]), new object[0]);
						}
						else
						{
							SPSolution spsolution = solutions[solutionDependencies.SolutionId];
							if (spsolution == null)
							{
								text = text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString("ActivationSolutionDependencyNotFound", new object[0]), new object[]
								{
									solutionDependencies.SolutionId.ToString(),
									solutionDependencies.SolutionName
								});
							}
							else if (!spsolution.Deployed)
							{
								if (spsolution.Added)
								{
									text = text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString("ActivationSolutionDependencyNotActivated", new object[0]), new object[] { solutionDependencies.SolutionId.ToString() });
								}
								else
								{
									text = text + "\n\r" + string.Format(CultureInfo.InvariantCulture, SPResource.GetString("ActivationSolutionDependencyDeactivated", new object[0]), new object[] { solutionDependencies.SolutionId.ToString() });
								}
							}
						}
					}
					if (!string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(1633972788U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, text, new object[0]));
						throw new InvalidOperationException(text);
					}
				}
			}
			if (this.IsWebPartPackage)
			{
				this.m_SolutionPackage.WppackId = ((SPSolution)base.Parent).m_Wppid;
			}
		}

		// Token: 0x06006B0B RID: 27403 RVA: 0x003251AC File Offset: 0x003233AC
		private void SetSolutionPackage(SPFarmSolutionPackage solnPackage)
		{
			this.m_SolutionPackage = solnPackage;
			this.m_HasGlobalAssembly = solnPackage.ContainsGlobalAssembly;
			this.m_HasBinAssembly = solnPackage.ContainsBinAssembly;
			this.m_HasWebAppResource = solnPackage.ContainsWebApplicationResource;
			this.m_HasTemplateFiles = solnPackage.ContainsTemplateFiles;
			this.m_HasCasPolicies = solnPackage.ContainsCasPolicy;
			this.m_WebPartPackage = solnPackage.WebPartPackage;
			this.m_Id = solnPackage.SolutionId;
			this.m_DeploymentServerType = solnPackage.DeploymentServerType;
			this.m_ResetWebServer = solnPackage.ResetWebServer;
			this.m_ResetModeOnUpgrade = solnPackage.ResetModeOnUpgrade;
		}

		// Token: 0x06006B0C RID: 27404 RVA: 0x00325238 File Offset: 0x00323438
		private SPFarmSolutionPackage CreateSolutionPackage(SPPersistedFile cabFile)
		{
			string text = this.ExtractSolutionCab(cabFile);
			SPFarmSolutionPackage spfarmSolutionPackage;
			try
			{
				spfarmSolutionPackage = new SPFarmSolutionPackage(base.Parent.Name, text);
				spfarmSolutionPackage.Load();
				if (this.IsWebPartPackage)
				{
					spfarmSolutionPackage.WppackId = ((SPSolution)base.Parent).m_Wppid;
				}
			}
			catch (Exception ex)
			{
				SPSolutionLanguagePack.DeleteTempDir(text);
				this.SetOperationResult(SPSolutionOperationResult.DeploymentSolutionValidationFailed, ex.Message, null, base.Parent.Farm.Servers.Count);
				ULS.SendTraceTag(947548017U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Validation of cab failed for solution {0}. Exception info : {1}", new object[] { this.DisplayName, ex.Message });
				throw;
			}
			return spfarmSolutionPackage;
		}

		// Token: 0x06006B0D RID: 27405 RVA: 0x003252F4 File Offset: 0x003234F4
		internal static void EnsureDir(string path)
		{
			SPSolutionLanguagePack.DeleteTempDir(path);
			try
			{
				Directory.CreateDirectory(path);
			}
			catch (Exception ex)
			{
				if (!Directory.Exists(path))
				{
					throw new SPException(SPResource.GetString("CouldNotCreateDir", new object[] { path }), ex);
				}
			}
		}

		// Token: 0x06006B0E RID: 27406 RVA: 0x00325348 File Offset: 0x00323548
		private string ExtractSolutionCab(SPPersistedFile cabFile)
		{
			string text = SPSolutionLanguagePack.CabExtractionDirectory();
			string text2 = Path.Combine(text, base.Parent.Name);
			try
			{
				cabFile.SaveAs(text2);
				SPSolutionLanguagePack.ExtractCabFiles(null, text, text2);
			}
			catch (Exception ex)
			{
				Exception ex2 = null;
				if (ex is SPException)
				{
					ex2 = ex.InnerException;
				}
				this.SetOperationResult(SPSolutionOperationResult.DeploymentFailedCabExtraction, (ex2 != null) ? ex2.Message : ex.Message, null, base.Parent.Farm.Servers.Count);
				throw;
			}
			return text;
		}

		// Token: 0x06006B0F RID: 27407 RVA: 0x003253D4 File Offset: 0x003235D4
		private static void ExtractCabFiles(SPRequest request, string targetDir, string cabFile)
		{
			try
			{
				if (request == null)
				{
					using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
					{
						requestNoAuth.ExtractFilesFromCabinet(targetDir, cabFile);
						goto IL_0025;
					}
				}
				request.ExtractFilesFromCabinet(targetDir, cabFile);
				IL_0025:;
			}
			catch (Exception ex)
			{
				Exception ex2 = ex.InnerException;
				if (ex2 == null)
				{
					ex2 = ex;
				}
				ULS.SendTraceTag(947548018U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error - CabExtraction failed Cabfile {0} TargetDir : {1} Exception info : {2}", new object[] { cabFile, targetDir, ex2.Message });
				ULS.SendTraceTag(947206520U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Cab Extraction failed. Deleting directory {0}", new object[] { targetDir });
				SPSolutionLanguagePack.DeleteTempDir(targetDir);
				throw new SPException(SPResource.GetString("SolutionCabExtractionFailed", new object[0]), (ex2 != null) ? ex2 : ex);
			}
		}

		// Token: 0x06006B10 RID: 27408 RVA: 0x003254AC File Offset: 0x003236AC
		internal void DeleteExtractedFiles()
		{
			if (this.m_SolutionPackage != null)
			{
				SPSolutionLanguagePack.DeleteTempDir(this.m_SolutionPackage.CabFileLocation);
				this.m_SolutionPackage = null;
			}
		}

		// Token: 0x06006B11 RID: 27409 RVA: 0x003254D0 File Offset: 0x003236D0
		internal static void DeleteTempDir(string dir)
		{
			try
			{
				ULS.SendTraceTag(947206521U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Deleting temporary directory {0}", new object[] { dir });
				if (Directory.Exists(dir))
				{
					Directory.Delete(dir, true);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947206522U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Error deleting temporary directory {0}. Exception : {1}", new object[] { dir, ex.Message });
			}
		}

		// Token: 0x06006B12 RID: 27410 RVA: 0x00325550 File Offset: 0x00323750
		private SPDeployStatus DeploySolutionPackage(SPWebApplication webApp, bool globalInstall, bool force, int compatibilityLevel, out string errMsg)
		{
			SPDeployStatus spdeployStatus = SPDeployStatus.Success;
			errMsg = string.Empty;
			if (webApp != null)
			{
				ULS.SendTraceTag(947216688U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Deploying {0} to web application {1}", new object[]
				{
					this.DisplayName,
					webApp.GetResponseUri(SPUrlZone.Default).ToString()
				});
				using (Dictionary<SPUrlZone, SPIisSettings>.ValueCollection.Enumerator enumerator = webApp.IisSettings.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPIisSettings spiisSettings = enumerator.Current;
						ULS.SendTraceTag(947548019U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deploying {0} to IIS site '{1}'. Vdir - {2}", new object[]
						{
							this.DisplayName,
							spiisSettings.ServerComment,
							spiisSettings.Path.ToString()
						});
						SPDeployStatus spdeployStatus2;
						try
						{
							spdeployStatus2 = this.m_SolutionPackage.EnableWebApplication(spiisSettings.Path.ToString(), globalInstall, null, force, compatibilityLevel);
						}
						catch (Exception ex)
						{
							string text = errMsg;
							errMsg = string.Concat(new string[]
							{
								text,
								spiisSettings.ServerComment,
								" : ",
								this.m_SolutionPackage.ErrorMessage,
								Environment.NewLine,
								ex.Message
							});
							ULS.SendTraceTag(947548020U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error Deployment failed for {0} IIS site '{1}'. Vdir - {2}. Exception - {3}", new object[]
							{
								this.DisplayName,
								spiisSettings.ServerComment,
								spiisSettings.Path.ToString(),
								errMsg
							});
							throw;
						}
						if (spdeployStatus2 == SPDeployStatus.Error)
						{
							spdeployStatus = spdeployStatus2;
							string text2 = errMsg;
							errMsg = string.Concat(new string[]
							{
								text2,
								spiisSettings.ServerComment,
								" : ",
								this.m_SolutionPackage.ErrorMessage,
								Environment.NewLine
							});
							ULS.SendTraceTag(947548021U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error Deployment failed for {0} IIS site '{1}'. Vdir - {2}. Message - {3}", new object[]
							{
								this.DisplayName,
								spiisSettings.ServerComment,
								spiisSettings.Path.ToString(),
								this.m_SolutionPackage.ErrorMessage
							});
							return spdeployStatus;
						}
						if (spdeployStatus2 == SPDeployStatus.Warning)
						{
							spdeployStatus = spdeployStatus2;
							string text3 = errMsg;
							errMsg = string.Concat(new string[]
							{
								text3,
								spiisSettings.ServerComment,
								" : ",
								this.m_SolutionPackage.WarningMessage,
								Environment.NewLine
							});
							ULS.SendTraceTag(947548022U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Deployment Warnings for {0} IIS site '{1}'. Vdir - {2}. Message - {3}", new object[]
							{
								this.DisplayName,
								spiisSettings.ServerComment,
								spiisSettings.Path.ToString(),
								this.m_SolutionPackage.WarningMessage
							});
						}
					}
					return spdeployStatus;
				}
			}
			ULS.SendTraceTag(947216693U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deploying {0} globally", new object[] { this.DisplayName });
			try
			{
				spdeployStatus = this.m_SolutionPackage.EnableWebApplication(string.Empty, globalInstall, null, force, compatibilityLevel);
			}
			catch (Exception ex2)
			{
				errMsg = errMsg + this.m_SolutionPackage.ErrorMessage + Environment.NewLine + ex2.Message;
				ULS.SendTraceTag(947548023U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error Global Deployment failed for {0}. Exception - {1}", new object[] { this.DisplayName, errMsg });
				throw;
			}
			if (spdeployStatus == SPDeployStatus.Error)
			{
				errMsg = this.m_SolutionPackage.ErrorMessage;
				ULS.SendTraceTag(947548024U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error Global Deployment failed for {0}. Message - {1}", new object[]
				{
					this.DisplayName,
					this.m_SolutionPackage.ErrorMessage
				});
			}
			else if (spdeployStatus == SPDeployStatus.Warning)
			{
				errMsg = this.m_SolutionPackage.WarningMessage;
				ULS.SendTraceTag(947548025U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Warnings Global Deployment for {0}. Message - {1}", new object[]
				{
					this.DisplayName,
					this.m_SolutionPackage.WarningMessage
				});
			}
			return spdeployStatus;
		}

		// Token: 0x06006B13 RID: 27411 RVA: 0x003259BC File Offset: 0x00323BBC
		private SPDeployStatus RetractSolutionPackage(SPFarmSolutionPackage package, SPWebApplication webApp, bool globallyInstalledOnThisVserver, int numGlobalInstallsOnAllVservers, int numGlobalLangPackInstallsOnAllVservers, int numGlobalLangPackInstallsOnThisVserver, int compatibilityLevel, out string errMsg)
		{
			SPDeployStatus spdeployStatus = SPDeployStatus.Success;
			errMsg = string.Empty;
			bool flag = false;
			if (webApp != null)
			{
				ULS.SendTraceTag(947216697U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Retracting {0} from web application {1}", new object[]
				{
					this.DisplayName,
					webApp.GetResponseUri(SPUrlZone.Default).ToString()
				});
				using (Dictionary<SPUrlZone, SPIisSettings>.ValueCollection.Enumerator enumerator = webApp.IisSettings.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPIisSettings spiisSettings = enumerator.Current;
						ULS.SendTraceTag(947548026U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Retracting {0} from IIS site '{1}'. Vdir - {2}", new object[]
						{
							this.DisplayName,
							spiisSettings.ServerComment,
							spiisSettings.Path.ToString()
						});
						SPDeployStatus spdeployStatus2;
						try
						{
							spdeployStatus2 = package.DisableWebApplication(spiisSettings.Path.ToString(), globallyInstalledOnThisVserver, numGlobalInstallsOnAllVservers, numGlobalLangPackInstallsOnAllVservers, numGlobalLangPackInstallsOnThisVserver, null, compatibilityLevel, this.CompatibilityLevels.Count);
						}
						catch (Exception ex)
						{
							string text = errMsg;
							errMsg = string.Concat(new string[]
							{
								text,
								spiisSettings.ServerComment,
								" : ",
								ex.Message,
								Environment.NewLine
							});
							ULS.SendTraceTag(947548208U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error Retracting {0} from IIS site '{1}'. Vdir - {2}. Exception- {3}", new object[]
							{
								this.DisplayName,
								spiisSettings.ServerComment,
								spiisSettings.Path.ToString(),
								errMsg
							});
							spdeployStatus2 = SPDeployStatus.Error;
							if (ex is RemotingException)
							{
								flag = true;
							}
						}
						if (spdeployStatus2 == SPDeployStatus.Error)
						{
							spdeployStatus = spdeployStatus2;
							string text2 = errMsg;
							errMsg = string.Concat(new string[]
							{
								text2,
								spiisSettings.ServerComment,
								" : ",
								package.ErrorMessage,
								Environment.NewLine
							});
							ULS.SendTraceTag(947548209U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error Retracting {0} from IIS site '{1}'. Vdir - {2}. Message - {3}", new object[]
							{
								this.DisplayName,
								spiisSettings.ServerComment,
								spiisSettings.Path.ToString(),
								package.ErrorMessage
							});
						}
						else if (spdeployStatus2 == SPDeployStatus.Warning)
						{
							if (spdeployStatus != SPDeployStatus.Error)
							{
								spdeployStatus = spdeployStatus2;
							}
							string text3 = errMsg;
							errMsg = string.Concat(new string[]
							{
								text3,
								spiisSettings.ServerComment,
								" : ",
								package.WarningMessage,
								Environment.NewLine
							});
							ULS.SendTraceTag(947548210U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Retraction Warnings for {0} IIS site '{1}'. Vdir - {2}. Message - {3}", new object[]
							{
								this.DisplayName,
								spiisSettings.ServerComment,
								spiisSettings.Path.ToString(),
								package.WarningMessage
							});
						}
						if (flag)
						{
							break;
						}
					}
					return spdeployStatus;
				}
			}
			ULS.SendTraceTag(947216741U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Retracting {0} globally", new object[] { this.DisplayName });
			try
			{
				spdeployStatus = package.DisableWebApplication(string.Empty, true, 1, 1, 1, null, compatibilityLevel, this.CompatibilityLevels.Count);
			}
			catch (Exception ex2)
			{
				errMsg = ex2.Message + Environment.NewLine;
				ULS.SendTraceTag(947548211U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error Global Retraction failed for {0}. Exception - {1}", new object[] { this.DisplayName, errMsg });
				spdeployStatus = SPDeployStatus.Error;
			}
			if (spdeployStatus == SPDeployStatus.Error)
			{
				errMsg += package.ErrorMessage;
				ULS.SendTraceTag(947548212U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error Global Retraction failed for {0}. Message - {1}", new object[] { this.DisplayName, package.ErrorMessage });
			}
			else if (spdeployStatus == SPDeployStatus.Warning)
			{
				errMsg = package.WarningMessage;
				ULS.SendTraceTag(947548213U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Warnings Global Retraction for {0}. Message - {1}", new object[] { this.DisplayName, package.WarningMessage });
			}
			return spdeployStatus;
		}

		// Token: 0x06006B14 RID: 27412 RVA: 0x00325E10 File Offset: 0x00324010
		private SPSolutionLanguagePack.DeploymentConfig AddDeploymentConfig(SPWebApplication webApp, bool globalInstallWPPackDlls)
		{
			string text = webApp.Id.ToString();
			SPSolutionLanguagePack.DeploymentConfig deploymentConfig = this.DeploymentConfigs[text];
			if (null == deploymentConfig)
			{
				ULS.SendTraceTag(947216745U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Creating new deploymentConfig {0} for {1}", new object[] { text, this.DisplayName });
				deploymentConfig = new SPSolutionLanguagePack.DeploymentConfig(text, this);
				deploymentConfig.GlobalInstall = globalInstallWPPackDlls;
			}
			SPWebService spwebService = (SPWebService)webApp.Parent;
			int count = spwebService.Instances.Count;
			this.UpdateDeploymentConfig(ref deploymentConfig, count);
			return deploymentConfig;
		}

		// Token: 0x06006B15 RID: 27413 RVA: 0x00325EAC File Offset: 0x003240AC
		private SPSolutionLanguagePack.DeploymentConfig AddGlobalDeploymentConfig()
		{
			string text = "global-deployment";
			SPSolutionLanguagePack.DeploymentConfig deploymentConfig = this.DeploymentConfigs[text];
			if (null == deploymentConfig)
			{
				ULS.SendTraceTag(947216746U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Creating new deploymentConfig {0} for {1}.", new object[] { text, this.DisplayName });
				deploymentConfig = new SPSolutionLanguagePack.DeploymentConfig(text, this);
				deploymentConfig.GlobalInstall = true;
			}
			int count = base.Parent.Farm.TimerService.Instances.Count;
			this.UpdateDeploymentConfig(ref deploymentConfig, count);
			return deploymentConfig;
		}

		// Token: 0x06006B16 RID: 27414 RVA: 0x00325F38 File Offset: 0x00324138
		private void UpdateDeploymentConfig(ref SPSolutionLanguagePack.DeploymentConfig config, int numServers)
		{
			int num = 0;
			string name = config.Name;
			ULS.SendTraceTag(947216747U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Updating deploymentConfig {0} for {1}.", new object[] { name, this.DisplayName });
			while (!config.ServerIds.Contains(SPServer.Local.Id))
			{
				config.ServerIds.Add(SPServer.Local.Id);
				ULS.SendTraceTag(947216748U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Try {0} : Adding server {1} to deploymentConfig {2} for {3}", new object[]
				{
					num + 1,
					SPServer.Local.Name,
					name,
					this.DisplayName
				});
				try
				{
					num++;
					ULS.SendTraceTag(947216749U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Updating DeploymentConfig object with id : {0} ", new object[] { config.Id.ToString() });
					config.Update();
				}
				catch (Exception ex)
				{
					if ((!(ex is SPUpdatedConcurrencyException) && !(ex is SPDuplicateObjectException)) || num >= numServers)
					{
						ULS.SendTraceTag(947216752U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Error adding server {0} to deploymentConfig {1} for {2}. Exception info : {3}.", new object[]
						{
							SPServer.Local.Name,
							name,
							this.DisplayName,
							ex.Message
						});
						throw;
					}
					ULS.SendTraceTag(947548214U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Try {0} : {1} adding server {2} to deploymentConfig {3} for {4}. Trying again.", new object[]
					{
						num,
						(ex is SPUpdatedConcurrencyException) ? "Concurrency Exception" : "DuplicateObjectException",
						SPServer.Local.Name,
						name,
						this.DisplayName
					});
					int num2 = 50;
					for (int i = 0; i < 9; i++)
					{
						num2 *= 2;
						Thread.Sleep(num2);
						this.RefreshDeploymentConfigs();
						config = this.DeploymentConfigs[name];
						if (config != null)
						{
							break;
						}
					}
					if (config == null)
					{
						ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Solution Deployment : Config not populated after concurrency/duplicate exception");
						throw;
					}
					ULS.SendTraceTag(947216751U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : New DeploymentConfig object's id : {0} ", new object[] { (config == null) ? "NULL object" : config.Id.ToString() });
					continue;
				}
				break;
			}
		}

		// Token: 0x06006B17 RID: 27415 RVA: 0x003261CC File Offset: 0x003243CC
		private void RemoveDeploymentConfig(Guid webAppId)
		{
			this.RemoveDeploymentConfig(webAppId.ToString());
		}

		// Token: 0x06006B18 RID: 27416 RVA: 0x003261E1 File Offset: 0x003243E1
		private void RemoveGlobalDeploymentConfig()
		{
			this.RemoveDeploymentConfig("global-deployment");
		}

		// Token: 0x06006B19 RID: 27417 RVA: 0x003261F0 File Offset: 0x003243F0
		private void RemoveDeploymentConfig(string name)
		{
			int num = 0;
			int count = base.Parent.Farm.Servers.Count;
			ULS.SendTraceTag(947216753U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : RemoveDeploymentConfig {0} for {1}.", new object[] { name, this.DisplayName });
			SPSolutionLanguagePack.DeploymentConfig deploymentConfig = this.DeploymentConfigs[name];
			while (!(null == deploymentConfig))
			{
				if (this.CompatibilityLevels.Count == 1 && deploymentConfig.ServerIds.Contains(SPServer.Local.Id))
				{
					deploymentConfig.ServerIds.Remove(SPServer.Local.Id);
					if (deploymentConfig.ServerIds.Count == 0)
					{
						try
						{
							ULS.SendTraceTag(947216755U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Deleting deploymentConfig {0} for {1}", new object[] { name, this.DisplayName });
							deploymentConfig.Delete();
							return;
						}
						catch (SPDeletedConcurrencyException)
						{
							return;
						}
					}
					ULS.SendTraceTag(947216756U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Try {0} : Removing server {1} from deploymentConfig {2} for {3}", new object[]
					{
						num + 1,
						SPServer.Local.Id.ToString(),
						name,
						this.DisplayName
					});
					try
					{
						num++;
						deploymentConfig.Update();
					}
					catch (Exception ex)
					{
						if ((ex is SPUpdatedConcurrencyException || ex is SPDuplicateObjectException) && num < count)
						{
							deploymentConfig = this.DeploymentConfigs[name];
							continue;
						}
						throw;
					}
				}
				return;
			}
			ULS.SendTraceTag(947216754U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : DeploymentConfig {0} for {1} has already been deleted", new object[] { name, this.DisplayName });
		}

		// Token: 0x06006B1A RID: 27418 RVA: 0x003263C4 File Offset: 0x003245C4
		public SPSolutionLanguagePack()
		{
		}

		// Token: 0x06006B1B RID: 27419 RVA: 0x003263EC File Offset: 0x003245EC
		internal SPSolutionLanguagePack(uint lcid, SPSolution ParentSolution)
			: base(lcid.ToString(NumberFormatInfo.InvariantInfo), ParentSolution)
		{
			this.m_Lcid = lcid;
		}

		// Token: 0x06006B1C RID: 27420 RVA: 0x00326428 File Offset: 0x00324628
		internal void WaitForJobCompletion()
		{
			SPSolutionDeploymentJobDefinition spsolutionDeploymentJobDefinition = SPSolutionDeploymentJobDefinition.RetrieveJob(base.Parent.Name, this.SolutionId, this.LocaleId, base.Farm);
			if (spsolutionDeploymentJobDefinition == null)
			{
				return;
			}
			spsolutionDeploymentJobDefinition.WaitForCompletion(new TimeSpan(0, 5, 0));
		}

		// Token: 0x06006B1D RID: 27421 RVA: 0x00326470 File Offset: 0x00324670
		internal static SPFarmSolutionPackage CreateSolutionPackageFromFile(string path)
		{
			return SPSolutionLanguagePack.CreateSolutionPackageFromFile(path, Path.GetFileName(path));
		}

		// Token: 0x06006B1E RID: 27422 RVA: 0x00326480 File Offset: 0x00324680
		internal static SPFarmSolutionPackage CreateSolutionPackageFromFile(string path, string name)
		{
			SPFarmSolutionPackage spfarmSolutionPackage = null;
			if (string.IsNullOrEmpty(name))
			{
				name = Path.GetFileName(path);
			}
			string text = SPSolutionLanguagePack.CabExtractionDirectory();
			try
			{
				string text2 = Path.Combine(text, name);
				FileInfo fileInfo = new FileInfo(path);
				fileInfo.CopyTo(text2, true);
				File.SetAttributes(text2, FileAttributes.Normal);
				SPSolutionLanguagePack.ExtractCabFiles(null, text, text2);
				spfarmSolutionPackage = new SPFarmSolutionPackage(name, text);
				spfarmSolutionPackage.Load();
			}
			catch
			{
				SPSolutionLanguagePack.DeleteTempDir(text);
				throw;
			}
			return spfarmSolutionPackage;
		}

		// Token: 0x06006B1F RID: 27423 RVA: 0x003264FC File Offset: 0x003246FC
		private static void GetSolutionInfoFromGallery(Guid siteId, Guid solutionId, string solutionHash, out string fileName, out string hash, out byte[] fileBytes)
		{
			fileName = null;
			fileBytes = null;
			using (SPSite spsite = new SPSite(siteId))
			{
				SPWeb rootWeb = spsite.RootWeb;
				SPList catalog = rootWeb.GetCatalog(SPListTemplateType.SolutionCatalog);
				if (catalog == null)
				{
					throw new ArgumentNullException(SPResource.GetString("AccessDenied", new object[0]));
				}
				SPListItemCollection items = catalog.GetItems(new SPQuery
				{
					Query = string.Concat(new string[]
					{
						"<Where><And><And><Eq><FieldRef Name='SolutionId'/><Value Type='Guid'>",
						solutionId.ToString("B"),
						"</Value></Eq><Eq><FieldRef Name='Status'/><Value Type='Integer'>1</Value></Eq></And><Eq><FieldRef Name='SolutionHash'/><Value Type='Text'>",
						solutionHash,
						"</Value></Eq></And></Where>"
					}),
					ViewFields = "<FieldRef Name='ID'/><FieldRef Name='SolutionHash'/><FieldRef Name='Status'/>",
					RowLimit = 2U
				});
				SPListItem splistItem = items[0];
				hash = (string)splistItem["SolutionHash"];
				SPFile file = splistItem.File;
				fileBytes = file.OpenBinary();
				fileName = file.Name;
			}
		}

		// Token: 0x06006B20 RID: 27424 RVA: 0x003265FC File Offset: 0x003247FC
		internal static SPUserCodeSolutionPackage CreateSolutionPackage(SPRequest request, Guid siteId, Guid solutionId, string solutionHash)
		{
			string text = null;
			string text2 = null;
			byte[] array = null;
			SPSolutionLanguagePack.GetSolutionInfoFromGallery(siteId, solutionId, solutionHash, out text, out text2, out array);
			return SPSolutionLanguagePack.CreateSolutionPackage(request, text, text2, array);
		}

		// Token: 0x06006B21 RID: 27425 RVA: 0x00326628 File Offset: 0x00324828
		internal static SPUserCodeSolutionPackage CreateSolutionPackage(SPRequest request, string name, string signature, byte[] fileBytes)
		{
			Verify.ArgumentNotEmptyTag(1717908342U, ULSCat.msoulscat_WSS_Topology, name, "name");
			Verify.ArgumentNotEmptyTag(1717908343U, ULSCat.msoulscat_WSS_Topology, signature, "signature");
			Verify.ArgumentNotNullTag(1717908344U, ULSCat.msoulscat_WSS_Topology, fileBytes, "fileBytes");
			SPUserCodeSolutionPackage spuserCodeSolutionPackage = null;
			string text = null;
			try
			{
				text = SPSolutionLanguagePack.CreateTempDirectoryPath();
				SPSolutionLanguagePack.EnsureDir(text);
				string text2 = SPSolutionLanguagePack.WriteAndExtractCab(request, name, fileBytes, text);
				spuserCodeSolutionPackage = new SPUserCodeSolutionPackage(null, name, signature, text2, text, null);
				spuserCodeSolutionPackage.Load();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(140552U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Exception thrown during solution loading: {0}, {1}", new object[] { ex.Message, ex.StackTrace });
				if (spuserCodeSolutionPackage != null)
				{
					spuserCodeSolutionPackage.CloseTempDirectory(false);
				}
				if (text != null)
				{
					SPSolutionLanguagePack.DeleteTempDir(text);
				}
				throw;
			}
			return spuserCodeSolutionPackage;
		}

		// Token: 0x06006B22 RID: 27426 RVA: 0x00326708 File Offset: 0x00324908
		internal static string CreateTempDirectoryPath()
		{
			string environmentVariable = Environment.GetEnvironmentVariable("TMP");
			if (string.IsNullOrEmpty(environmentVariable))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "CouldNotCreateDir", new object[] { "TMP" }), null);
			}
			string text = "solution-" + Guid.NewGuid().ToString();
			string text2 = Path.Combine(environmentVariable, text);
			if (Directory.Exists(text2))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "CouldNotCreateDir", new object[] { text }), null);
			}
			return text2;
		}

		// Token: 0x06006B23 RID: 27427 RVA: 0x003267A4 File Offset: 0x003249A4
		internal static string WriteAndExtractCab(SPRequest request, string name, byte[] fileBytes, string solutionDirectory)
		{
			string text = Path.Combine(solutionDirectory, name);
			using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write))
			{
				fileStream.Write(fileBytes, 0, fileBytes.Length);
			}
			return SPSolutionLanguagePack.ExtractCab(request, text, solutionDirectory);
		}

		// Token: 0x06006B24 RID: 27428 RVA: 0x003267F4 File Offset: 0x003249F4
		internal static string ExtractCab(SPRequest request, string cabFilePath, string solutionDirectory)
		{
			string text = Path.Combine(solutionDirectory, "cab");
			SPSolutionLanguagePack.EnsureDir(text);
			SPSolutionLanguagePack.ExtractCabFiles(request, text, cabFilePath);
			return text;
		}

		// Token: 0x06006B25 RID: 27429 RVA: 0x0032681C File Offset: 0x00324A1C
		internal void SetSolutionFile(SPFarmSolutionPackage solnPackage, string path)
		{
			this.SetSolutionFile(solnPackage, path, false);
		}

		// Token: 0x06006B26 RID: 27430 RVA: 0x00326827 File Offset: 0x00324A27
		internal void SetSolutionFile(SPFarmSolutionPackage solnPackage, string path, bool isRestore)
		{
			this.SetSolutionFile(solnPackage, path, null, isRestore);
		}

		// Token: 0x06006B27 RID: 27431 RVA: 0x00326834 File Offset: 0x00324A34
		internal void SetSolutionFile(SPFarmSolutionPackage solnPackage, string path, string solutionName, bool isRestore)
		{
			ULS.SendTraceTag(959473769U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Creating a new cab file for solution {0} from file {1}.", new object[] { this.DisplayName, path });
			if (string.IsNullOrEmpty(solutionName))
			{
				solutionName = Path.GetFileName(path);
			}
			if (!isRestore)
			{
				SPSolution.EnsureSolutionOperationPermission();
			}
			if (this.SolutionFile != null)
			{
				this.EnsureSolutionPackageCompatibility(solnPackage, path);
			}
			SPPersistedFile sppersistedFile = new SPPersistedFile(solutionName, path, this);
			sppersistedFile.Update();
			ULS.SendTraceTag(959473770U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Created a new SPPersistedFile with name {0} for solution {1} from file {2}.", new object[] { sppersistedFile.Name, this.DisplayName, path });
			this.DeleteExtractedFiles();
			try
			{
				this.m_SolutionFile = sppersistedFile;
				this.SetSolutionPackage(solnPackage);
				this.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(959473771U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error updating solution properties {0} to new cab file. Deleting SPPersistedFile {1}. Exception - {2}.", new object[]
				{
					this.DisplayName,
					sppersistedFile.Name,
					ex.ToString()
				});
				try
				{
					sppersistedFile.Delete();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(959473772U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Solution : {0} Error deleting SPPersistedFile object for new cab file.Exception - {1}", new object[]
					{
						this.DisplayName,
						ex2.ToString()
					});
					ULS.SendTraceTag(959473773U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Solution : {0} SPPersistedFile object orphaned in config db. Name - {1} Id - {2}. Use stsadm -o deleteconfigurationobject to delete it.", new object[]
					{
						this.DisplayName,
						sppersistedFile.Name,
						sppersistedFile.Id.ToString()
					});
				}
			}
		}

		// Token: 0x06006B28 RID: 27432 RVA: 0x003269F0 File Offset: 0x00324BF0
		private void EnsureSolutionPackageCompatibility(SPSolutionPackage solnPackage, string path)
		{
			string @string = SPResource.GetString("SolutionUpgradeMismatchFile", new object[]
			{
				path,
				base.Parent.Name
			});
			if (solnPackage.WebPartPackage != this.IsWebPartPackage)
			{
				throw new ArgumentException(@string);
			}
			if (solnPackage.SolutionId != this.SolutionId)
			{
				string string2 = SPResource.GetString("SolutionUpgradeMismatchId", new object[0]);
				throw new ArgumentException(@string + string2);
			}
			if (this.DeploymentServerType != solnPackage.DeploymentServerType)
			{
				string string3 = SPResource.GetString("SolutionUpgradeMismatchServerType", new object[0]);
				throw new ArgumentException(@string + string3);
			}
			if (this.ContainsWebApplicationResource != solnPackage.ContainsWebApplicationResource)
			{
				string string4 = SPResource.GetString("SolutionUpgradeMismatchWebAppRes", new object[0]);
				throw new ArgumentException(@string + string4);
			}
		}

		// Token: 0x06006B29 RID: 27433 RVA: 0x00326AC4 File Offset: 0x00324CC4
		internal void CreateSolutionDeployTimerJob(DateTime dt, Collection<SPWebApplication> webApplications, SPSolutionDeploymentJobType jobType, bool globalInstallDlls, bool force)
		{
			this.CreateSolutionDeployTimerJob(dt, webApplications, jobType, globalInstallDlls, force, false, null);
		}

		// Token: 0x06006B2A RID: 27434 RVA: 0x00326AD8 File Offset: 0x00324CD8
		internal void CreateSolutionDeployTimerJob(DateTime dt, Collection<SPWebApplication> webApplications, SPSolutionDeploymentJobType jobType, bool globalInstallDlls, bool force, bool isRestore, SPCompatibilityRange compatibilityRange)
		{
			if (jobType == SPSolutionDeploymentJobType.Deploy)
			{
				this.CheckDeployParameters(webApplications, globalInstallDlls, force, true);
			}
			else if (jobType == SPSolutionDeploymentJobType.Retract)
			{
				this.CheckRetractParameters(webApplications);
			}
			else if (!isRestore && jobType == SPSolutionDeploymentJobType.Upgrade)
			{
				this.CheckIfDeployed();
			}
			SPSolutionDeploymentJobDefinition spsolutionDeploymentJobDefinition = new SPSolutionDeploymentJobDefinition(base.Parent.Name, this.SolutionId, this.LocaleId, base.Parent.Farm.TimerService, compatibilityRange);
			if (webApplications != null && webApplications.Count > 0)
			{
				foreach (SPWebApplication spwebApplication in webApplications)
				{
					spsolutionDeploymentJobDefinition.WebApplications.Add(spwebApplication);
				}
			}
			ULS.SendTraceTag(947548215U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Creating timer job for {0}, jobType {1} Target : {2} Force : {3}", new object[]
			{
				this.DisplayName,
				jobType.ToString(),
				(webApplications != null && webApplications.Count > 0) ? "Webapplications" : "global",
				force ? 1 : 0
			});
			SPOneTimeSchedule sponeTimeSchedule = new SPOneTimeSchedule(dt);
			spsolutionDeploymentJobDefinition.Schedule = sponeTimeSchedule;
			spsolutionDeploymentJobDefinition.LocaleId = this.LocaleId;
			spsolutionDeploymentJobDefinition.DeploymentType = jobType;
			spsolutionDeploymentJobDefinition.GlobalInstallDlls = globalInstallDlls;
			spsolutionDeploymentJobDefinition.ForceDeployment = force;
			try
			{
				spsolutionDeploymentJobDefinition.Update();
			}
			catch (Exception ex)
			{
				if (ex is SPDuplicateObjectException || ex is SPUpdatedConcurrencyException)
				{
					throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentAlreadyInProgress", new object[] { this.DisplayName }));
				}
				throw;
			}
			ULS.SendTraceTag(947216758U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Created timer job for {0}, id : {1}", new object[]
			{
				this.DisplayName,
				spsolutionDeploymentJobDefinition.Id.ToString()
			});
			this.DeleteSolutionOperationStatus();
		}

		// Token: 0x06006B2B RID: 27435 RVA: 0x00326CBC File Offset: 0x00324EBC
		internal void DeployLocalCore(bool globalInstallWPPackDlls, Collection<SPWebApplication> webApplications, bool useAdminService, bool force, bool checkIfDeployed, SPCompatibilityRange compatibilityRange)
		{
			if (!useAdminService)
			{
				this.IsLocalDeploymentAllowed();
			}
			this.CheckDeployParameters(webApplications, globalInstallWPPackDlls, force, checkIfDeployed);
			bool flag = !this.IsWebPartPackage || globalInstallWPPackDlls;
			this.EnsureSolutionPackage();
			try
			{
				List<int> list = ((compatibilityRange == null) ? new List<int>(this.CompatibilityLevels) : new List<int>(compatibilityRange.CompatibilityLevels));
				foreach (int num in list)
				{
					if (webApplications != null && webApplications.Count > 0)
					{
						using (IEnumerator<SPWebApplication> enumerator2 = webApplications.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								SPWebApplication spwebApplication = enumerator2.Current;
								SPDeployStatus spdeployStatus = this.DeployFilesInstallFeatures(spwebApplication, flag, true, force, webApplications.Count, num);
								if (spdeployStatus == SPDeployStatus.Error)
								{
									ULS.SendTraceTag(947548216U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error in deploying {0} to Target {1} in Compatibility Level {2}. Not deploying to other web applications.", new object[]
									{
										this.DisplayName,
										spwebApplication.GetResponseUri(SPUrlZone.Default).ToString(),
										num
									});
									break;
								}
							}
							continue;
						}
					}
					this.DeployFilesInstallFeatures(null, true, true, force, 1, num);
				}
			}
			finally
			{
				this.DeleteExtractedFiles();
			}
		}

		// Token: 0x06006B2C RID: 27436 RVA: 0x00326E1C File Offset: 0x0032501C
		private SPDeployStatus DeployFilesInstallFeatures(SPWebApplication webApp, bool globalInstallWPPackDlls, bool installFeatures, bool force, int tries, int compatibilityLevel)
		{
			string empty = string.Empty;
			ULS.SendTraceTag(947548217U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deploying solution {0} Target {1}", new object[]
			{
				this.DisplayName,
				(webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global"
			});
			SPDeployStatus spdeployStatus;
			try
			{
				spdeployStatus = this.DeploySolutionPackage(webApp, globalInstallWPPackDlls, force, compatibilityLevel, out empty);
			}
			catch
			{
				ULS.SendTraceTag(947548257U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error : DeploySolutionPackage for {0} for Target {1}. Exception message - {2}", new object[]
				{
					this.DisplayName,
					(webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global",
					empty
				});
				this.SetOperationResult(SPSolutionOperationResult.DeploymentFailedFileCopy, empty, webApp, tries + 1);
				throw;
			}
			if (spdeployStatus != SPDeployStatus.Error)
			{
				SPSolutionLanguagePack.DeploymentConfig deploymentConfig;
				if (webApp != null)
				{
					deploymentConfig = this.AddDeploymentConfig(webApp, globalInstallWPPackDlls);
				}
				else
				{
					deploymentConfig = this.AddGlobalDeploymentConfig();
				}
				if (installFeatures)
				{
					this.InstallFeatures(webApp, force, deploymentConfig, compatibilityLevel);
				}
				this.UpdateCompatibilityLevels(compatibilityLevel, true);
				if (spdeployStatus == SPDeployStatus.Warning)
				{
					ULS.SendTraceTag(947548258U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Warnings in deployment for {0} for Target {1} . Warning message - {2}", new object[]
					{
						this.DisplayName,
						(webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global",
						empty
					});
					this.SetOperationResult(SPSolutionOperationResult.DeploymentWarningsOccurred, empty, webApp, tries + 1);
				}
				else
				{
					ULS.SendTraceTag(947216944U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Success - Deployment for {0} Target - {1}.", new object[]
					{
						this.DisplayName,
						(webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global"
					});
					this.SetOperationResult(SPSolutionOperationResult.DeploymentSucceeded, SPResource.GetString("SolutionDeploymentSucceeded", new object[0]), webApp, tries + 1);
				}
			}
			else
			{
				ULS.SendTraceTag(947548259U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error - DeploySolutionPackage for {0} for Target {1}. Error message - {2}", new object[]
				{
					this.DisplayName,
					(webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global",
					empty
				});
				this.SetOperationResult(SPSolutionOperationResult.DeploymentFailedFileCopy, empty, webApp, tries + 1);
			}
			return spdeployStatus;
		}

		// Token: 0x06006B2D RID: 27437 RVA: 0x0032705C File Offset: 0x0032525C
		private void CanRunOperationInLocalServer()
		{
			if (this.DeploymentServerType == SPServerRole.Application)
			{
				SPServerRole spserverRole = SPServer.LocalServerRole;
				if (SPServer.Local != null)
				{
					spserverRole = SPServer.Local.Role;
				}
				if (!SPSolution.IsApplicationServer(spserverRole))
				{
					ULS.SendTraceTag(943220019U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Solution Deployment : Local server is not an app or single server." });
					throw new InvalidOperationException(SPResource.GetString("SolutionInvalidServerWebApplicationServer", new object[0]));
				}
			}
			else
			{
				SPServiceInstance spserviceInstance = SPWebServiceInstance.LocalContent;
				bool flag = spserviceInstance != null && spserviceInstance.Status == SPObjectStatus.Online;
				spserviceInstance = SPWebServiceInstance.LocalAdministration;
				bool flag2 = spserviceInstance != null && spserviceInstance.Status == SPObjectStatus.Online;
				ULS.SendTraceTag(943220020U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Solution Deployment : Checking for SharePoint Foundation service instances to run" });
				if (!flag && !flag2)
				{
					ULS.SendTraceTag(943220021U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Solution Deployment : The content and admin WebServices are not running in this server." });
					throw new InvalidOperationException(SPResource.GetString("SolutionInvalidServerWebFrontEnd", new object[0]));
				}
			}
		}

		// Token: 0x06006B2E RID: 27438 RVA: 0x00327180 File Offset: 0x00325380
		private void CheckRetractParameters(Collection<SPWebApplication> collWebApps)
		{
			if (collWebApps != null && collWebApps.Count > 0)
			{
				if (this.GlobalDeployment)
				{
					throw new SPException(SPResource.GetString("SolutionRetractionNoVServerAssembly", new object[0]));
				}
				foreach (SPWebApplication spwebApplication in collWebApps)
				{
					if (!SPSolution.IsWebApplicationReady(spwebApplication))
					{
						throw new SPException(SPResource.GetString("SolutionNeedsWssWebApplication", new object[] { spwebApplication.GetResponseUri(SPUrlZone.Default).ToString() }));
					}
				}
				if (this.IsWebPartPackage || this.LocaleId != 0U)
				{
					return;
				}
				SPSolution spsolution = (SPSolution)base.Parent;
				using (IEnumerator<SPSolutionLanguagePack> enumerator2 = spsolution.LanguagePacks.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						SPSolutionLanguagePack spsolutionLanguagePack = enumerator2.Current;
						if (spsolutionLanguagePack.LocaleId != 0U && spsolutionLanguagePack.ContainsWebApplicationResource)
						{
							foreach (SPWebApplication spwebApplication2 in collWebApps)
							{
								if (spsolutionLanguagePack.IsDeployedToWebApplication(spwebApplication2.Id))
								{
									throw new SPException(SPResource.GetString("SolutionRetractLangPacksFirst", new object[] { spsolutionLanguagePack.LocaleId.ToString(NumberFormatInfo.InvariantInfo) }));
								}
							}
						}
					}
					return;
				}
			}
			if (this.IsWebPartPackage || this.ContainsWebApplicationResource)
			{
				throw new SPException(SPResource.GetString("SolutionRetractionNoUrlForVServerAssembly", new object[0]));
			}
			SPSolution spsolution2 = (SPSolution)base.Parent;
			if (!this.IsWebPartPackage && this.LocaleId == 0U)
			{
				foreach (SPSolutionLanguagePack spsolutionLanguagePack2 in spsolution2.LanguagePacks)
				{
					if (spsolutionLanguagePack2.LocaleId != 0U && spsolutionLanguagePack2.Deployed)
					{
						throw new SPException(SPResource.GetString("SolutionRetractLangPacksFirst", new object[] { spsolutionLanguagePack2.LocaleId.ToString(NumberFormatInfo.InvariantInfo) }));
					}
				}
			}
		}

		// Token: 0x06006B2F RID: 27439 RVA: 0x003273D8 File Offset: 0x003255D8
		private void CheckIfDeployed()
		{
			if (this.DeploymentConfigs.Count <= 0)
			{
				throw new InvalidOperationException(SPResource.GetString("SolutionUpgradedNotDeployed", new object[] { this.DisplayName }));
			}
		}

		// Token: 0x06006B30 RID: 27440 RVA: 0x00327414 File Offset: 0x00325614
		private void CheckDeployParameters(Collection<SPWebApplication> collWebApps, bool globalInstallWPPackDlls, bool force, bool checkIfDeployed)
		{
			if (collWebApps != null && collWebApps.Count > 0)
			{
				if (this.GlobalDeployment)
				{
					throw new SPException(SPResource.GetString("SolutionDeploymentNoVServerAssembly", new object[0]));
				}
				SPSolution spsolution = (SPSolution)base.Parent;
				SPSolutionLanguagePack languagePack = spsolution.GetLanguagePack(0U);
				if (this.IsWebPartPackage && this.LocaleId != 0U && !globalInstallWPPackDlls)
				{
					throw new SPException(SPResource.GetString("WppackLangPacksNeedsGlobalInst", new object[0]));
				}
				using (IEnumerator<SPWebApplication> enumerator = collWebApps.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPWebApplication spwebApplication = enumerator.Current;
						if (this.IsDeployedToWebApplication(spwebApplication.Id) && !force)
						{
							throw new SPException(SPResource.GetString("SolutionAlreadyDeployedToWebApp", new object[]
							{
								this.DisplayName,
								spwebApplication.GetResponseUri(SPUrlZone.Default).ToString()
							}));
						}
						if (this.IsWebPartPackage)
						{
							SPSolutionLanguagePack.DeploymentConfig deploymentConfig = this.DeploymentConfigs[spwebApplication.Id.ToString()];
							if (deploymentConfig != null && deploymentConfig.GlobalInstall != globalInstallWPPackDlls)
							{
								string text;
								if (globalInstallWPPackDlls)
								{
									text = "bin";
								}
								else
								{
									text = "Global Assembly Cache";
								}
								throw new SPException(SPResource.GetString("WppackPreviousInstallLocationMismatch", new object[] { text }));
							}
						}
						if (!this.IsWebPartPackage && this.LocaleId != 0U && (languagePack == null || (languagePack.ContainsWebApplicationResource && !languagePack.IsDeployedToWebApplication(spwebApplication.Id)) || (!languagePack.ContainsWebApplicationResource && !languagePack.Deployed)))
						{
							throw new SPException(SPResource.GetString("SolutionDeployCoreSolutionFirst", new object[0]));
						}
						if (!SPSolution.IsWebApplicationReady(spwebApplication))
						{
							throw new SPException(SPResource.GetString("SolutionNeedsWssWebApplication", new object[] { spwebApplication.GetResponseUri(SPUrlZone.Default).ToString() }));
						}
					}
					return;
				}
			}
			if (this.IsWebPartPackage || this.ContainsWebApplicationResource)
			{
				throw new SPException(SPResource.GetString("SolutionDeploymentNoUrlForVServerAssembly", new object[0]));
			}
			if (this.Deployed && !force)
			{
				throw new SPException(SPResource.GetString("SolutionAlreadyDeployedGlobally", new object[] { this.DisplayName }));
			}
			if (!this.IsWebPartPackage && this.LocaleId != 0U)
			{
				SPSolution spsolution2 = (SPSolution)base.Parent;
				SPSolutionLanguagePack languagePack2 = spsolution2.GetLanguagePack(0U);
				if (languagePack2 == null || !languagePack2.Deployed)
				{
					throw new SPException(SPResource.GetString("SolutionDeployCoreSolutionFirst", new object[0]));
				}
			}
		}

		// Token: 0x06006B31 RID: 27441 RVA: 0x003276BC File Offset: 0x003258BC
		private void IsLocalDeploymentAllowed()
		{
			this.CheckPermissionJobScheduled();
			this.CanRunOperationInLocalServer();
			this.DeleteSolutionOperationStatus();
		}

		// Token: 0x06006B32 RID: 27442 RVA: 0x003276D0 File Offset: 0x003258D0
		private void CheckPermissionJobScheduled()
		{
			SPSolution.EnsureSolutionOperationPermission();
			if (SPSolutionDeploymentJobDefinition.Exists(base.Parent.Name, this.SolutionId, this.LocaleId, SPFarm.Local))
			{
				throw new InvalidOperationException(SPResource.GetString("SolutionDeploymentAlreadyInProgress", new object[] { this.DisplayName }));
			}
		}

		// Token: 0x06006B33 RID: 27443 RVA: 0x00327728 File Offset: 0x00325928
		private void InstallFeatures(SPWebApplication webApp, bool force, SPSolutionLanguagePack.DeploymentConfig config, int compatibilityLevel)
		{
			if (!this.IsWebPartPackage && this.LocaleId == 0U)
			{
				ULS.SendTraceTag(1970043506U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Invoking deployment call out for {0} for deployment {1}", new object[]
				{
					this.DisplayName,
					(webApp == null) ? "global" : webApp.GetResponseUri(SPUrlZone.Default).ToString()
				});
				try
				{
					this.m_SolutionPackage.DeploymentCallout(base.Parent as SPSolution, webApp);
					ULS.SendTraceTag(1970043507U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Success : Deployment call out finished for {0}.", new object[] { this.DisplayName });
				}
				catch (Exception ex)
				{
					this.HandlePostDeploymentException(ex, webApp, SPSolutionOperationResult.DeploymentFailedCallout, compatibilityLevel);
					throw;
				}
				bool flag = false;
				if (this.DeploymentServerType != SPServerRole.Application)
				{
					ULS.SendTraceTag(947216946U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Checking if features need to be installed for solution {0}", new object[] { this.DisplayName });
					if (webApp != null)
					{
						ULS.SendTraceTag(947216947U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Number of web applications {0} has been deployed to {1}", new object[]
						{
							this.DisplayName,
							this.DeploymentConfigs.Count
						});
						if (config.DeployedToWebApplication(webApp.Id) && (this.DeployedWebApplications.Count == 1 || force))
						{
							flag = true;
						}
					}
					else if (this.Deployed)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					return;
				}
				ULS.SendTraceTag(947216948U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Installing features for {0} for deployment {1}", new object[]
				{
					this.DisplayName,
					(webApp == null) ? "global" : webApp.GetResponseUri(SPUrlZone.Default).ToString()
				});
				try
				{
					this.m_SolutionPackage.AddFeatureDefinitions(force, compatibilityLevel);
					ULS.SendTraceTag(947216949U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Success : Feature definitions added for {0}.", new object[] { this.DisplayName });
				}
				catch (Exception ex2)
				{
					this.HandlePostDeploymentException(ex2, webApp, SPSolutionOperationResult.DeploymentFailedFeatureInstall, compatibilityLevel);
					throw;
				}
			}
		}

		// Token: 0x06006B34 RID: 27444 RVA: 0x00327944 File Offset: 0x00325B44
		private void HandlePostDeploymentException(Exception e, SPWebApplication webApp, SPSolutionOperationResult operationResult, int compatibilityLevel)
		{
			string text = string.Empty;
			if (operationResult == SPSolutionOperationResult.DeploymentFailedFeatureInstall)
			{
				text = "Feature installation";
			}
			else if (operationResult == SPSolutionOperationResult.DeploymentFailedCallout)
			{
				text = "Deployment callout";
			}
			ULS.SendTraceTag(947548260U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error - {0} failed for solution {1} Exception message - {2}", new object[] { text, this.DisplayName, e.Message });
			this.SetOperationResult(operationResult, e.Message, null, 1);
			if (webApp == null)
			{
				ULS.SendTraceTag(947548261U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : {0} failed. Removing global config object for {1}", new object[] { text, this.DisplayName });
				this.RemoveGlobalDeploymentConfig();
			}
			else
			{
				ULS.SendTraceTag(947548262U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : {0} failed. Removing config object for web app {1} Id : {2}", new object[]
				{
					text,
					webApp.GetResponseUri(SPUrlZone.Default).ToString(),
					webApp.Id.ToString()
				});
				this.RemoveDeploymentConfig(webApp.Id);
			}
			ULS.SendTraceTag(947548263U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : {0} failed. Retracting {1}", new object[] { text, this.DisplayName });
			string empty = string.Empty;
			SPDeployStatus spdeployStatus = this.RetractSolutionPackage(this.m_SolutionPackage, webApp, true, 1, 1, 1, compatibilityLevel, out empty);
			if (spdeployStatus != SPDeployStatus.Success)
			{
				ULS.SendTraceTag(947548264U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : {0} failure induced retraction failed as well for {1}. Message - {2}", new object[] { text, this.DisplayName, empty });
			}
			if (spdeployStatus != SPDeployStatus.Error)
			{
				this.UpdateCompatibilityLevels(compatibilityLevel, false);
			}
		}

		// Token: 0x06006B35 RID: 27445 RVA: 0x00327ADC File Offset: 0x00325CDC
		internal bool QueryDeploymentConfig(Guid webId, bool checkLocalServer, out bool bLpGloballyInstalledOnThisVserver, out int numLpGlobalInstallsOnAllVservers, out int numGlobalInstallsOnAllVservers, out int numInstallsOnThisVserver)
		{
			bool flag = false;
			bLpGloballyInstalledOnThisVserver = false;
			numLpGlobalInstallsOnAllVservers = 0;
			numGlobalInstallsOnAllVservers = 0;
			numInstallsOnThisVserver = 0;
			if (this.IsWebPartPackage)
			{
				SPSolution spsolution = (SPSolution)base.Parent;
				using (IEnumerator<SPSolutionLanguagePack> enumerator = spsolution.LanguagePacks.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPSolutionLanguagePack spsolutionLanguagePack = enumerator.Current;
						int num = 0;
						foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig in spsolutionLanguagePack.DeploymentConfigs)
						{
							if (!checkLocalServer || deploymentConfig.ServerIds.Contains(SPServer.Local.Id))
							{
								Guid guid = new Guid(deploymentConfig.Name);
								if (deploymentConfig.GlobalInstall)
								{
									num++;
								}
								if (webId.Equals(guid))
								{
									numInstallsOnThisVserver++;
									if (spsolutionLanguagePack.LocaleId == this.m_Lcid)
									{
										flag = true;
										if (deploymentConfig.GlobalInstall)
										{
											bLpGloballyInstalledOnThisVserver = true;
										}
									}
								}
							}
						}
						if (spsolutionLanguagePack.LocaleId == this.m_Lcid)
						{
							numLpGlobalInstallsOnAllVservers = num;
						}
						numGlobalInstallsOnAllVservers += num;
					}
					return flag;
				}
			}
			foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig2 in this.DeploymentConfigs)
			{
				if (!checkLocalServer || deploymentConfig2.ServerIds.Contains(SPServer.Local.Id))
				{
					Guid guid2 = new Guid(deploymentConfig2.Name);
					if (deploymentConfig2.GlobalInstall)
					{
						numLpGlobalInstallsOnAllVservers++;
					}
					if (webId.Equals(guid2))
					{
						flag = true;
						numInstallsOnThisVserver++;
						if (deploymentConfig2.GlobalInstall)
						{
							bLpGloballyInstalledOnThisVserver = true;
						}
					}
				}
			}
			numGlobalInstallsOnAllVservers = numLpGlobalInstallsOnAllVservers;
			return flag;
		}

		// Token: 0x06006B36 RID: 27446 RVA: 0x00327CB0 File Offset: 0x00325EB0
		internal void RetractLocalCore(Collection<SPWebApplication> webApplications, bool useAdminService, SPCompatibilityRange compatibilityRange)
		{
			if (!useAdminService)
			{
				this.IsLocalDeploymentAllowed();
			}
			this.CheckRetractParameters(webApplications);
			this.EnsureSolutionPackage();
			try
			{
				List<int> list = ((compatibilityRange == null) ? new List<int>(this.CompatibilityLevels) : new List<int>(compatibilityRange.CompatibilityLevels));
				foreach (int num in list)
				{
					if (webApplications != null && webApplications.Count > 0)
					{
						using (IEnumerator<SPWebApplication> enumerator2 = webApplications.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								SPWebApplication spwebApplication = enumerator2.Current;
								try
								{
									this.RetractFilesRemoveFeatures(spwebApplication, webApplications.Count, num);
								}
								catch
								{
								}
							}
							continue;
						}
					}
					this.RetractFilesRemoveFeatures(null, 1, num);
				}
			}
			finally
			{
				this.DeleteExtractedFiles();
			}
		}

		// Token: 0x06006B37 RID: 27447 RVA: 0x00327DAC File Offset: 0x00325FAC
		internal bool IsDeployedToServer(Guid serverId)
		{
			foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig in this.DeploymentConfigs)
			{
				if (deploymentConfig.ServerIds.Contains(serverId))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06006B38 RID: 27448 RVA: 0x00327E08 File Offset: 0x00326008
		internal void OnFarmUnjoin()
		{
			ULS.SendTraceTag(947548265U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Retracting solution {0} during farm Unjoin", new object[] { this.DisplayName });
			if (!this.IsDeployedToServer(SPServer.Local.Id))
			{
				return;
			}
			if (!this.GlobalDeployment)
			{
				return;
			}
			try
			{
				this.EnsureSolutionPackage();
				this.RemoveGlobalDeploymentConfig();
				List<int> list = new List<int>(this.CompatibilityLevels);
				if (this.LocaleId == 0U && this.DeploymentServerType != SPServerRole.Application && this.DeploymentConfigs.Count == 0)
				{
					ULS.SendTraceTag(947216995U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Removing feature for solution {0} during farm Unjoin", new object[] { this.DisplayName });
					foreach (int num in list)
					{
						try
						{
							this.m_SolutionPackage.RemoveFeatureDefinitions(num);
							ULS.SendTraceTag(947216996U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Success : Feature definitions REMOVED for {0} in compatibility Level {1}", new object[] { this.DisplayName, num });
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(947548266U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error removing feature for solution {0} in compatibility Level {1} during farm unjoin. Exception - {2}", new object[] { this.DisplayName, num, ex.Message });
							this.SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFeature, ex.Message, null, 1);
						}
					}
				}
				foreach (int num2 in list)
				{
					this.RemoveFiles(this.m_SolutionPackage, null, 1, true, num2);
					ULS.SendTraceTag(947216998U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Success - Removed files for {0} during farm Unjoin", new object[] { this.DisplayName });
				}
			}
			finally
			{
				this.DeleteExtractedFiles();
			}
		}

		// Token: 0x06006B39 RID: 27449 RVA: 0x0032805C File Offset: 0x0032625C
		internal void OnWebAppProvision(SPWebApplication webApp, string vdir, string serverComment)
		{
			if (this.GlobalDeployment)
			{
				return;
			}
			ULS.SendTraceTag(947548267U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Deploying solution {0} during Web app rovisioning of {1} to IIS site '{2}'. Vdir - {3}. ", new object[]
			{
				this.DisplayName,
				webApp.GetResponseUri(SPUrlZone.Default).ToString(),
				serverComment,
				(vdir == null) ? string.Empty : vdir
			});
			SPSolutionLanguagePack.DeploymentConfig deploymentConfig = this.DeploymentConfigs[webApp.Id.ToString()];
			if (deploymentConfig == null)
			{
				ULS.SendTraceTag(947548268U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : {0} Not Deployed to web app {1}. Id : {2}", new object[]
				{
					this.DisplayName,
					webApp.GetResponseUri(SPUrlZone.Default).ToString(),
					webApp.Id.ToString()
				});
				return;
			}
			try
			{
				this.EnsureSolutionPackage();
				List<int> list = new List<int>(this.CompatibilityLevels);
				foreach (int num in list)
				{
					SPDeployStatus spdeployStatus = SPDeployStatus.Error;
					string text = string.Empty;
					try
					{
						if (vdir == null || vdir.Length == 0)
						{
							ULS.SendTraceTag(947548269U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Vdir not passed. Deploying to all IIS sites in Webapplication {0}", new object[] { webApp.GetResponseUri(SPUrlZone.Default).ToString() });
							if (!SPSolution.IsWebApplicationReady(webApp))
							{
								ULS.SendTraceTag(947217001U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Iis settings for webapp {0} not found. Not copying files.", new object[] { webApp.GetResponseUri(SPUrlZone.Default).ToString() });
								break;
							}
							spdeployStatus = this.DeploySolutionPackage(webApp, deploymentConfig.GlobalInstall, true, num, out text);
						}
						else
						{
							ULS.SendTraceTag(947548270U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Deploying {0} to IIS site '{1}' vdir {2} in OnWebAppProvision", new object[] { this.DisplayName, serverComment, vdir });
							spdeployStatus = this.m_SolutionPackage.EnableWebApplication(vdir, deploymentConfig.GlobalInstall, null, true, num);
						}
					}
					catch (Exception ex)
					{
						spdeployStatus = SPDeployStatus.Error;
						text = string.Concat(new string[]
						{
							serverComment,
							": ",
							this.m_SolutionPackage.ErrorMessage,
							Environment.NewLine,
							ex.Message
						});
						ULS.SendTraceTag(947548271U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error copying files for {0} during webAppProvision to IIS site '{1}'. Vdir - {2}. Exception - {3}", new object[]
						{
							this.DisplayName,
							serverComment,
							(vdir == null) ? string.Empty : vdir,
							ex.Message
						});
					}
					if (spdeployStatus == SPDeployStatus.Success)
					{
						ULS.SendTraceTag(947548272U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Success - {0} during web app provisioning to IIS site '{1}'. Vdir - {2}.", new object[]
						{
							this.DisplayName,
							serverComment,
							(vdir == null) ? string.Empty : vdir
						});
						this.SetOperationResult(SPSolutionOperationResult.DeploymentSucceeded, SPResource.GetString("SolutionDeploymentIisSiteSucceeded", new object[] { serverComment }), webApp, 1);
					}
					else if (spdeployStatus == SPDeployStatus.Warning)
					{
						this.SetOperationResult(SPSolutionOperationResult.DeploymentWarningsOccurred, serverComment + ": " + text, webApp, 1);
					}
					else if (spdeployStatus == SPDeployStatus.Error)
					{
						ULS.SendTraceTag(947548273U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error {0} during web app provisioning to IIS site '{1}'. Vdir - {2}. Error - {3}", new object[]
						{
							this.DisplayName,
							serverComment,
							(vdir == null) ? string.Empty : vdir,
							text
						});
						this.SetOperationResult(SPSolutionOperationResult.DeploymentFailedFileCopy, serverComment + ": " + text, webApp, 1);
					}
					if (spdeployStatus != SPDeployStatus.Error)
					{
						try
						{
							this.AddDeploymentConfig(webApp, deploymentConfig.GlobalInstall);
						}
						catch
						{
						}
						this.UpdateCompatibilityLevels(num, true);
					}
				}
			}
			catch
			{
			}
			finally
			{
				this.DeleteExtractedFiles();
			}
		}

		// Token: 0x06006B3A RID: 27450 RVA: 0x00328484 File Offset: 0x00326684
		internal void OnUnextendWebApp(Guid webAppId, string[] vdirs, string[] serverComments, bool webAppUnprovision)
		{
			ULS.SendTraceTag(947217006U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Retracting solution {0} WebAppUnextend of {1}", new object[]
			{
				this.DisplayName,
				webAppId.ToString()
			});
			if (this.GlobalDeployment)
			{
				return;
			}
			bool flag;
			int num;
			int num2;
			int num3;
			if (!this.QueryDeploymentConfig(webAppId, true, out flag, out num, out num2, out num3))
			{
				ULS.SendTraceTag(947217007U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : {0} Not Deployed to {1}", new object[]
				{
					this.DisplayName,
					webAppId.ToString()
				});
				return;
			}
			try
			{
				this.EnsureSolutionPackage();
				if (webAppUnprovision)
				{
					ULS.SendTraceTag(947217008U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : WebAppUnextend - Removing config object for web app {0} for {1}", new object[]
					{
						webAppId.ToString(),
						this.DisplayName
					});
					this.RemoveDeploymentConfig(webAppId);
					if (this.IsWebPartPackage || this.LocaleId != 0U || this.DeploymentServerType == SPServerRole.Application || this.DeploymentConfigs.Count != 0)
					{
						goto IL_0233;
					}
					List<int> list = new List<int>(this.CompatibilityLevels);
					using (List<int>.Enumerator enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							int num4 = enumerator.Current;
							ULS.SendTraceTag(947548274U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Removing feature for {0} during WebAppUnextend {1} in compatibilityLevel {2}", new object[]
							{
								this.DisplayName,
								webAppId.ToString(),
								num4
							});
							try
							{
								this.m_SolutionPackage.RemoveFeatureDefinitions(num4);
								ULS.SendTraceTag(947217010U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Success : Feature definitions REMOVED for {0}", new object[] { this.DisplayName });
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(947548275U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error removing feature for {0} during WebAppUnextend {1}. Exception - {2}", new object[]
								{
									this.DisplayName,
									webAppId.ToString(),
									ex.Message
								});
								this.SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFeature, ex.Message, null, 1);
							}
						}
						goto IL_0233;
					}
				}
				num = 2;
				num2 = 2;
				num3 = 1;
				IL_0233:
				int num5 = 0;
				foreach (string text in vdirs)
				{
					SPDeployStatus spdeployStatus = SPDeployStatus.Error;
					string text2 = serverComments[num5++];
					List<int> list2 = new List<int>(this.CompatibilityLevels);
					foreach (int num6 in list2)
					{
						try
						{
							spdeployStatus = this.m_SolutionPackage.DisableWebApplication(text, flag, num, num2, num3, null, num6, this.CompatibilityLevels.Count);
							if (spdeployStatus != SPDeployStatus.Error)
							{
								this.UpdateCompatibilityLevels(num6, false);
							}
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(947548276U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error Removing files failed for {0} from IIS site {1} in WebAppUnextend. Vdir - {2}. Message - {3}", new object[] { this.DisplayName, text2, text, ex2.Message });
							this.SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFile, text2 + " : " + ex2.Message, null, 1);
						}
					}
					if (spdeployStatus == SPDeployStatus.Error)
					{
						ULS.SendTraceTag(947548277U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error : Removing files for {0} from IIS site {1} in WebAppUnextend. Vdir - {2}. ErrorMessage - {3}", new object[]
						{
							this.DisplayName,
							text2,
							text,
							this.m_SolutionPackage.ErrorMessage
						});
						this.SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFile, text2 + " : " + this.m_SolutionPackage.ErrorMessage, null, 1);
					}
					else if (spdeployStatus == SPDeployStatus.Warning)
					{
						ULS.SendTraceTag(947548278U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Warning : Removing files for {0} for IIS site {1} in WebAppUnextend. Vdir - {2}. Warning - {3}", new object[]
						{
							this.DisplayName,
							text2,
							text,
							this.m_SolutionPackage.WarningMessage
						});
						this.SetOperationResult(SPSolutionOperationResult.RetractionWarningsOccurred, text2 + " : " + this.m_SolutionPackage.WarningMessage, null, 1);
					}
					else
					{
						ULS.SendTraceTag(947548279U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Success : Removing files for {0} from IIS site {1} in WebAppUnextend. Vdir - {2}", new object[] { this.DisplayName, text2, text });
						this.SetOperationResult(SPSolutionOperationResult.RetractionSucceeded, SPResource.GetString("SolutionRetractionIisSiteSucceeded", new object[] { text2 }), null, 1);
					}
				}
			}
			finally
			{
				this.DeleteExtractedFiles();
			}
		}

		// Token: 0x06006B3B RID: 27451 RVA: 0x00328988 File Offset: 0x00326B88
		private SPDeployStatus RetractFilesRemoveFeatures(SPWebApplication webApp, int tries, int compatibilityLevel)
		{
			ULS.SendTraceTag(947217016U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Retracting {0} Target {1}", new object[]
			{
				this.DisplayName,
				(webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global"
			});
			bool flag;
			int num;
			int num2;
			int num3;
			if (webApp != null)
			{
				if (!this.QueryDeploymentConfig(webApp.Id, true, out flag, out num, out num2, out num3))
				{
					ULS.SendTraceTag(947217017U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : {0} not Deployed to this web application", new object[] { this.DisplayName });
					if (!this.IsWebPartPackage)
					{
						flag = true;
						if (this.DeploymentConfigs.Count == 0)
						{
							ULS.SendTraceTag(947287905U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : {0} not Deployed to ANY web application. Removing ALL files.", new object[] { this.DisplayName });
							num = 1;
							num2 = 1;
							num3 = 1;
						}
						else
						{
							num++;
							num2++;
							num3++;
						}
					}
					else
					{
						num2++;
						num3++;
						num++;
						flag = this.LocaleId != 0U || num <= 1;
					}
				}
			}
			else
			{
				flag = true;
				num = 1;
				num2 = 1;
				num3 = 1;
			}
			this.RemoveFeatures(webApp, compatibilityLevel);
			if (webApp != null)
			{
				this.RemoveDeploymentConfig(webApp.Id);
			}
			else
			{
				this.RemoveGlobalDeploymentConfig();
			}
			string text;
			SPDeployStatus spdeployStatus = this.RetractSolutionPackage(this.m_SolutionPackage, webApp, flag, num, num2, num3, compatibilityLevel, out text);
			if (spdeployStatus == SPDeployStatus.Error)
			{
				ULS.SendTraceTag(947548280U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error - Retraction failed for {0} Target {1}. Error - {2}", new object[]
				{
					this.DisplayName,
					(webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global",
					text
				});
				this.SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFile, text, webApp, tries + 1);
			}
			else if (spdeployStatus == SPDeployStatus.Warning)
			{
				ULS.SendTraceTag(947548281U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Warnings in retraction for {0} Target {1}. Warning - {2}", new object[]
				{
					this.DisplayName,
					(webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global",
					text
				});
				this.SetOperationResult(SPSolutionOperationResult.RetractionWarningsOccurred, text, webApp, tries + 1);
			}
			else
			{
				ULS.SendTraceTag(947217202U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Success : retraction for {0} Target {1}", new object[]
				{
					this.DisplayName,
					(webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global"
				});
				this.SetOperationResult(SPSolutionOperationResult.RetractionSucceeded, SPResource.GetString("SolutionRetractionSucceeded", new object[0]), webApp, tries + 1);
			}
			if (spdeployStatus != SPDeployStatus.Error)
			{
				this.UpdateCompatibilityLevels(compatibilityLevel, false);
			}
			return spdeployStatus;
		}

		// Token: 0x06006B3C RID: 27452 RVA: 0x00328C34 File Offset: 0x00326E34
		private void RemoveFeatures(SPWebApplication webApp, int compatibilityLevel)
		{
			if (!this.IsWebPartPackage && this.LocaleId == 0U && this.DeploymentServerType != SPServerRole.Application && (this.DeploymentConfigs.Count < 1 || webApp == null || (this.DeploymentConfigs.Count == 1 && this.DeploymentConfigs[webApp.Id.ToString()] != null)))
			{
				ULS.SendTraceTag(947217203U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Removing feature for {0} Target {1}", new object[]
				{
					this.DisplayName,
					(webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global"
				});
				try
				{
					this.m_SolutionPackage.RemoveFeatureDefinitions(compatibilityLevel);
					ULS.SendTraceTag(947217204U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Success : Feature definitions REMOVED for {0}.", new object[] { this.DisplayName });
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(947548282U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error removing feature for {0}.", new object[] { this.DisplayName });
					this.SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFeature, ex.Message, null, 1);
					throw;
				}
			}
		}

		// Token: 0x06006B3D RID: 27453 RVA: 0x00328D80 File Offset: 0x00326F80
		internal bool IsDeployedToWebApplication(Guid id)
		{
			string text = id.ToString();
			SPSolutionLanguagePack.DeploymentConfig deploymentConfig = this.DeploymentConfigs[text];
			return deploymentConfig != null && deploymentConfig.DeployedToWebApplication(id);
		}

		// Token: 0x06006B3E RID: 27454 RVA: 0x00328DBC File Offset: 0x00326FBC
		private void UpgradeCabFile(string path, bool isRestore)
		{
			if (this.IsWebPartPackage)
			{
				throw new SPException(SPResource.GetString("SolutionNoUpgradeWppack", new object[0]));
			}
			if (path != null && path.Length != 0)
			{
				if (!isRestore)
				{
					this.CheckPermissionJobScheduled();
				}
				SPFarmSolutionPackage spfarmSolutionPackage = SPSolutionLanguagePack.CreateSolutionPackageFromFile(path);
				try
				{
					if (spfarmSolutionPackage.WebPartPackage)
					{
						throw new ArgumentException(SPResource.GetString("SolutionNoUpgradeWppack", new object[0]));
					}
					this.EnsureSolutionPackageCompatibility(spfarmSolutionPackage, path);
					this.UpdateCabFile(spfarmSolutionPackage, path, isRestore);
				}
				catch
				{
					SPSolutionLanguagePack.DeleteTempDir(spfarmSolutionPackage.CabFileLocation);
					throw;
				}
				SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMUPGRADE);
				return;
			}
			if (this.ContainsPreviousVersion)
			{
				ULS.SendTraceTag(1630696297U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : No path specified for upgrade. Not updating the cab file for {0}", new object[] { this.DisplayName });
				return;
			}
			throw new ArgumentNullException("path");
		}

		// Token: 0x06006B3F RID: 27455 RVA: 0x00328E98 File Offset: 0x00327098
		internal void UpdateCabFile(SPFarmSolutionPackage solnPackage, string path)
		{
			this.UpdateCabFile(solnPackage, path, false);
		}

		// Token: 0x06006B40 RID: 27456 RVA: 0x00328EA4 File Offset: 0x003270A4
		internal void UpdateCabFile(SPFarmSolutionPackage solnPackage, string path, bool isRestore)
		{
			ULS.SendTraceTag(959473774U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Updating cab file for solution {0} with file {1}.", new object[] { this.DisplayName, path });
			string text = string.Empty;
			string text2 = string.Empty;
			if (this.SolutionFile != null)
			{
				text = this.SolutionFile.Name;
				text2 = Path.GetFileNameWithoutExtension(this.SolutionFile.Name);
				if (text2.Length > 50)
				{
					text2 = text.Substring(0, 50);
				}
				text2 = text2 + "-" + Guid.NewGuid().ToString();
				text2 += ".bak";
				ULS.SendTraceTag(959473775U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Creating backup cab file {0} for solution {1}.", new object[] { text2, this.DisplayName });
				this.SolutionFile.Name = text2;
				this.SolutionFile.Update();
				ULS.SendTraceTag(959473776U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Successfully created backup cab file {0} for solution {1}.", new object[] { text2, this.DisplayName });
				if (this.SolutionFileBackup != null)
				{
					this.SolutionFileBackup.Delete();
				}
				this.SolutionFileBackup = this.SolutionFile;
			}
			try
			{
				this.SetSolutionFile(solnPackage, path, isRestore);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(959473777U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error while upgrading solution {0} with file {1}. Exception - {2}. Going back to old cab file {3} from {4}.", new object[]
				{
					this.DisplayName,
					path,
					text,
					text2,
					ex.ToString()
				});
				try
				{
					if (text.Length > 0)
					{
						this.SolutionFile.Name = text;
						this.SolutionFile.Update();
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(959473778U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error while going back to original cab file while updating cab file for solution {0} from {1} to {2}. Exception - {3}.", new object[]
					{
						this.DisplayName,
						text2,
						text,
						ex2.ToString()
					});
				}
				throw;
			}
		}

		// Token: 0x06006B41 RID: 27457 RVA: 0x003290C8 File Offset: 0x003272C8
		private void RemoveOldDeployedFiles(List<SPWebApplication> webApps)
		{
			if (this.SolutionFileBackup == null)
			{
				throw new SPException(SPResource.GetString("SolutionNotUpgradedToRevert", new object[0]));
			}
			ULS.SendTraceTag(947217206U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Removing old deployed files for {0}", new object[] { this.DisplayName });
			SPFarmSolutionPackage spfarmSolutionPackage = this.CreateSolutionPackage(this.SolutionFileBackup);
			try
			{
				int num = this.DeploymentConfigs.Count + 1;
				List<int> list = new List<int>(this.CompatibilityLevels);
				foreach (int num2 in list)
				{
					if (this.GlobalDeployment)
					{
						this.RemoveFiles(spfarmSolutionPackage, null, 1, false, num2);
					}
					else
					{
						foreach (SPWebApplication spwebApplication in webApps)
						{
							this.RemoveFiles(spfarmSolutionPackage, spwebApplication, num, false, num2);
						}
					}
				}
			}
			finally
			{
				SPSolutionLanguagePack.DeleteTempDir(spfarmSolutionPackage.CabFileLocation);
			}
		}

		// Token: 0x06006B42 RID: 27458 RVA: 0x003291F8 File Offset: 0x003273F8
		private void RemoveFiles(SPFarmSolutionPackage solnPackage, SPWebApplication webApp, int count, bool reportStatus, int compatibilityLevel)
		{
			ULS.SendTraceTag(947548464U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : RemoveFiles for solution {0}. Target {1}", new object[]
			{
				this.DisplayName,
				(webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global"
			});
			bool flag;
			if (webApp == null)
			{
				flag = true;
			}
			else
			{
				SPSolutionLanguagePack.DeploymentConfig deploymentConfig = this.DeploymentConfigs[webApp.Id.ToString()];
				if (deploymentConfig == null)
				{
					if (this.IsWebPartPackage)
					{
						ULS.SendTraceTag(947548465U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Solution {0} not deployed to web app {1}. Not removing files.", new object[]
						{
							this.DisplayName,
							webApp.GetResponseUri(SPUrlZone.Default).ToString()
						});
						return;
					}
					flag = true;
				}
				else
				{
					flag = deploymentConfig.GlobalInstall;
				}
			}
			string text;
			SPDeployStatus spdeployStatus = this.RetractSolutionPackage(solnPackage, webApp, flag, 1, 1, 1, compatibilityLevel, out text);
			if (spdeployStatus == SPDeployStatus.Warning)
			{
				ULS.SendTraceTag(947548466U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Warning : Removing old deployed Files for {0} for Target {1}. Warning - {2}", new object[]
				{
					this.DisplayName,
					(webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global",
					text
				});
				if (reportStatus)
				{
					this.SetOperationResult(SPSolutionOperationResult.RetractionWarningsOccurred, text, webApp, count);
				}
			}
			else if (spdeployStatus == SPDeployStatus.Error)
			{
				ULS.SendTraceTag(947548467U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error : Removing old deployed files for {0} for Target {1}. Error - {2}", new object[]
				{
					this.DisplayName,
					(webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global",
					text
				});
				if (reportStatus)
				{
					this.SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFile, text, webApp, count);
				}
			}
			else
			{
				ULS.SendTraceTag(947217250U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Success : Removing old deployed files for {0} for Target {1}.", new object[]
				{
					this.DisplayName,
					(webApp != null) ? webApp.GetResponseUri(SPUrlZone.Default).ToString() : "global"
				});
				if (reportStatus)
				{
					this.SetOperationResult(SPSolutionOperationResult.RetractionSucceeded, SPResource.GetString("SolutionRetractionSucceeded", new object[0]), webApp, count);
				}
			}
			if (spdeployStatus != SPDeployStatus.Error)
			{
				this.UpdateCompatibilityLevels(compatibilityLevel, false);
			}
		}

		// Token: 0x06006B43 RID: 27459 RVA: 0x0032942C File Offset: 0x0032762C
		internal void CopySolutionFiles(List<SPWebApplication> webApps)
		{
			ULS.SendTraceTag(947548468U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : CopySolutionFiles for {0}", new object[] { this.DisplayName });
			if (this.DeploymentConfigs.Count < 1)
			{
				ULS.SendTraceTag(947217252U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : {0} has not been deployed. NOT copying files", new object[] { this.DisplayName });
				return;
			}
			try
			{
				SPDeployStatus spdeployStatus = SPDeployStatus.Success;
				this.EnsureSolutionPackage();
				List<int> list = new List<int>(this.CompatibilityLevels);
				foreach (int num in list)
				{
					if (this.GlobalDeployment)
					{
						ULS.SendTraceTag(947217253U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Copying files for {0} Globally", new object[] { this.DisplayName });
						try
						{
							spdeployStatus = this.DeployFilesInstallFeatures(null, true, false, true, 1, num);
						}
						catch
						{
							spdeployStatus = SPDeployStatus.Error;
						}
						if (spdeployStatus == SPDeployStatus.Error)
						{
							ULS.SendTraceTag(947548469U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error while copying files for {0} in compatibility level {1}. Removing global config object.", new object[] { this.DisplayName, num });
							this.RemoveGlobalDeploymentConfig();
						}
					}
					else
					{
						foreach (SPWebApplication spwebApplication in webApps)
						{
							ULS.SendTraceTag(947548470U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Copying files for solution {0} to webapp {1}", new object[]
							{
								this.DisplayName,
								spwebApplication.GetResponseUri(SPUrlZone.Default).ToString()
							});
							SPSolutionLanguagePack.DeploymentConfig deploymentConfig = this.DeploymentConfigs[spwebApplication.Id.ToString()];
							if (deploymentConfig == null)
							{
								ULS.SendTraceTag(947217256U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : DeploymentConfig object for solution {0} for webapp {1} not found. Not copying files.", new object[]
								{
									this.DisplayName,
									spwebApplication.GetResponseUri(SPUrlZone.Default).ToString()
								});
							}
							else if (!SPSolution.IsWebApplicationReady(spwebApplication))
							{
								ULS.SendTraceTag(947217257U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Iis settings for webapp {0} not found. Not copying files.", new object[] { spwebApplication.GetResponseUri(SPUrlZone.Default).ToString() });
							}
							else
							{
								try
								{
									spdeployStatus = this.DeployFilesInstallFeatures(spwebApplication, deploymentConfig.GlobalInstall, false, true, this.DeploymentConfigs.Count, num);
								}
								catch
								{
									spdeployStatus = SPDeployStatus.Error;
								}
								if (spdeployStatus == SPDeployStatus.Error)
								{
									ULS.SendTraceTag(947548471U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error while copying files for {0} in compatibility level {1}. Removing config object for webapp {2}.", new object[]
									{
										this.DisplayName,
										num,
										spwebApplication.GetResponseUri(SPUrlZone.Default).ToString()
									});
									this.RemoveDeploymentConfig(spwebApplication.Id);
								}
							}
						}
					}
				}
			}
			finally
			{
				this.DeleteExtractedFiles();
			}
		}

		// Token: 0x06006B44 RID: 27460 RVA: 0x00329780 File Offset: 0x00327980
		internal void UpgradeFilesInServer(bool useAdminService)
		{
			ULS.SendTraceTag(947287906U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Upgrading solution {0}.", new object[] { this.DisplayName });
			if (!useAdminService)
			{
				this.IsLocalDeploymentAllowed();
			}
			List<SPWebApplication> list = this.DeployedWebApplicationsInLocalServer();
			this.RemoveOldDeployedFiles(list);
			this.CopySolutionFiles(list);
		}

		// Token: 0x06006B45 RID: 27461 RVA: 0x003297D4 File Offset: 0x003279D4
		internal List<SPWebApplication> DeployedWebApplicationsInLocalServer()
		{
			if (this.GlobalDeployment)
			{
				return null;
			}
			List<SPWebApplication> list = new List<SPWebApplication>();
			SPFarm farm = base.Parent.Farm;
			SPServiceInstance spserviceInstance = SPWebServiceInstance.LocalContent;
			bool flag = spserviceInstance != null && spserviceInstance.Status == SPObjectStatus.Online;
			spserviceInstance = SPWebServiceInstance.LocalAdministration;
			bool flag2 = spserviceInstance != null && spserviceInstance.Status == SPObjectStatus.Online;
			if (!flag && !flag2)
			{
				ULS.SendTraceTag(947217259U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : The content and admin WebServices are not running in this server. Not upgrading {0}", new object[] { this.DisplayName });
				return list;
			}
			foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig in this.DeploymentConfigs)
			{
				Guid guid = new Guid(deploymentConfig.Name);
				SPWebApplication spwebApplication = farm.GetObject(guid) as SPWebApplication;
				if (spwebApplication == null || !SPSolution.IsWebApplicationReady(spwebApplication))
				{
					ULS.SendTraceTag(947217260U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : This web application {0} is deleted or not extended.", new object[] { (spwebApplication == null) ? guid.ToString() : spwebApplication.GetResponseUri(SPUrlZone.Default).ToString() });
				}
				else if (spwebApplication is SPAdministrationWebApplication)
				{
					if (flag2)
					{
						list.Add(spwebApplication);
					}
					else
					{
						ULS.SendTraceTag(947287907U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Administration WebService instance not present. Not copying files for web app {0}.", new object[] { spwebApplication.GetResponseUri(SPUrlZone.Default).ToString() });
					}
				}
				else if (flag)
				{
					list.Add(spwebApplication);
				}
				else
				{
					ULS.SendTraceTag(947287908U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Content WebService instance not present. Not copying files for web app {0}.", new object[] { spwebApplication.GetResponseUri(SPUrlZone.Default).ToString() });
				}
			}
			return list;
		}

		// Token: 0x06006B46 RID: 27462 RVA: 0x003299C4 File Offset: 0x00327BC4
		private SPSolutionLanguagePack.SolutionOperationStatus EnsureSolutionOperationStatus()
		{
			SPSolutionLanguagePack.SolutionOperationStatus solutionOperationStatus = this.GetSolutionOperationStatus();
			if (solutionOperationStatus == null)
			{
				ULS.SendTraceTag(947217261U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Creating OperationStatus object for solution {0}", new object[] { this.DisplayName });
				solutionOperationStatus = new SPSolutionLanguagePack.SolutionOperationStatus("SolutionOperationStatus", this);
			}
			return solutionOperationStatus;
		}

		// Token: 0x06006B47 RID: 27463 RVA: 0x00329A18 File Offset: 0x00327C18
		private SPSolutionLanguagePack.SolutionOperationStatus GetSolutionOperationStatus()
		{
			SPFarm farm = base.Parent.Farm;
			return (SPSolutionLanguagePack.SolutionOperationStatus)farm.GetObject("SolutionOperationStatus", base.Id, typeof(SPSolutionLanguagePack.SolutionOperationStatus));
		}

		// Token: 0x06006B48 RID: 27464 RVA: 0x00329A54 File Offset: 0x00327C54
		private void DeleteSolutionOperationStatus()
		{
			ULS.SendTraceTag(947217262U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Deleting OperationStatus object for solution {0}", new object[] { this.DisplayName });
			SPSolutionLanguagePack.SolutionOperationStatus solutionOperationStatus = this.GetSolutionOperationStatus();
			if (solutionOperationStatus != null)
			{
				solutionOperationStatus.Delete();
			}
		}

		// Token: 0x06006B49 RID: 27465 RVA: 0x00329AA0 File Offset: 0x00327CA0
		internal void SetOperationResult(SPSolutionOperationResult opResult, string msg, SPWebApplication webApp, int updatesPerServer)
		{
			SPSolutionLanguagePack.SolutionOperationStatus solutionOperationStatus = this.EnsureSolutionOperationStatus();
			int num = 0;
			int count = base.Parent.Farm.TimerService.Instances.Count;
			int num2 = updatesPerServer * count;
			for (;;)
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
					SPSolutionLanguagePack.SolutionOperationStatus solutionOperationStatus2 = solutionOperationStatus;
					solutionOperationStatus2.LastOperationDetails += text;
					solutionOperationStatus.LastOperationEndTime = DateTime.Now;
				}
				try
				{
					num++;
					solutionOperationStatus.Update();
				}
				catch (Exception ex)
				{
					if ((ex is SPUpdatedConcurrencyException || ex is SPDuplicateObjectException) && num < num2)
					{
						int num3 = 50;
						for (int i = 0; i < 9; i++)
						{
							num3 *= 2;
							Thread.Sleep(num3);
							solutionOperationStatus = this.GetSolutionOperationStatus();
							if (solutionOperationStatus != null)
							{
								break;
							}
						}
						if (solutionOperationStatus != null)
						{
							continue;
						}
						ULS.SendTraceTag(577885009U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Solution Deployment : opStatus not populated after concurrency/duplicate exception");
					}
				}
				break;
			}
		}

		// Token: 0x06006B4A RID: 27466 RVA: 0x00329BE4 File Offset: 0x00327DE4
		public void Deploy(DateTime dt, bool globalInstallWPPackDlls, bool force)
		{
			this.CreateSolutionDeployTimerJob(dt, null, SPSolutionDeploymentJobType.Deploy, globalInstallWPPackDlls, force, false, null);
		}

		// Token: 0x06006B4B RID: 27467 RVA: 0x00329BF3 File Offset: 0x00327DF3
		public void Deploy(DateTime dt, bool globalInstallWPPackDlls, Collection<SPWebApplication> webApplications, bool force)
		{
			this.Deploy(dt, globalInstallWPPackDlls, webApplications, force, false);
		}

		// Token: 0x06006B4C RID: 27468 RVA: 0x00329C01 File Offset: 0x00327E01
		internal void Deploy(DateTime dt, bool globalInstallWPPackDlls, Collection<SPWebApplication> webApplications, bool force, bool restoreMode)
		{
			this.CreateSolutionDeployTimerJob(dt, webApplications, SPSolutionDeploymentJobType.Deploy, globalInstallWPPackDlls, force, restoreMode, null);
		}

		// Token: 0x06006B4D RID: 27469 RVA: 0x00329C12 File Offset: 0x00327E12
		public void Retract(DateTime dt)
		{
			this.CreateSolutionDeployTimerJob(dt, null, SPSolutionDeploymentJobType.Retract, true, false, false, SPCompatibilityRange.AllVersions);
		}

		// Token: 0x06006B4E RID: 27470 RVA: 0x00329C25 File Offset: 0x00327E25
		public void Retract(DateTime dt, Collection<SPWebApplication> webApplications)
		{
			if (webApplications == null || webApplications.Count <= 0)
			{
				throw new ArgumentNullException("webApplications");
			}
			this.CreateSolutionDeployTimerJob(dt, webApplications, SPSolutionDeploymentJobType.Retract, true, false, false, SPCompatibilityRange.AllVersions);
		}

		// Token: 0x06006B4F RID: 27471 RVA: 0x00329C4F File Offset: 0x00327E4F
		public void DeployLocal(bool globalInstallWPPackDlls, bool force)
		{
			this.DeployLocal(globalInstallWPPackDlls, force, null);
		}

		// Token: 0x06006B50 RID: 27472 RVA: 0x00329C5A File Offset: 0x00327E5A
		public void DeployLocal(bool globalInstallWPPackDlls, bool force, SPCompatibilityRange compatibilityRange)
		{
			SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMDEPLOYFARM);
			this.DeployLocalCore(globalInstallWPPackDlls, null, false, force, true, compatibilityRange);
		}

		// Token: 0x06006B51 RID: 27473 RVA: 0x00329C72 File Offset: 0x00327E72
		public void DeployLocal(bool globalInstallWPPackDlls, Collection<SPWebApplication> webApplications, bool force)
		{
			this.DeployLocal(globalInstallWPPackDlls, webApplications, force, null);
		}

		// Token: 0x06006B52 RID: 27474 RVA: 0x00329C80 File Offset: 0x00327E80
		public void DeployLocal(bool globalInstallWPPackDlls, Collection<SPWebApplication> webApplications, bool force, SPCompatibilityRange compatibilityRange)
		{
			if (webApplications == null || webApplications.Count <= 0)
			{
				throw new ArgumentNullException("webApplications");
			}
			if (this.IsWebPartPackage)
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
			this.DeployLocalCore(globalInstallWPPackDlls, webApplications, false, force, true, compatibilityRange);
		}

		// Token: 0x06006B53 RID: 27475 RVA: 0x00329CDE File Offset: 0x00327EDE
		public void RetractLocal(Collection<SPWebApplication> webApplications)
		{
			this.RetractLocal(webApplications, SPCompatibilityRange.AllVersions);
		}

		// Token: 0x06006B54 RID: 27476 RVA: 0x00329CEC File Offset: 0x00327EEC
		internal void RetractLocal(Collection<SPWebApplication> webApplications, SPCompatibilityRange compatibilityRange)
		{
			if (webApplications == null || webApplications.Count <= 0)
			{
				throw new ArgumentNullException("webApplications");
			}
			SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMRETRACT);
			this.RetractLocalCore(webApplications, false, compatibilityRange);
		}

		// Token: 0x06006B55 RID: 27477 RVA: 0x00329D18 File Offset: 0x00327F18
		public void RetractLocal()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMRETRACT);
			this.RetractLocalCore(null, false, SPCompatibilityRange.AllVersions);
		}

		// Token: 0x06006B56 RID: 27478 RVA: 0x00329D31 File Offset: 0x00327F31
		internal void RetractLocal(SPCompatibilityRange compatibilityRange)
		{
			SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMRETRACT);
			this.RetractLocalCore(null, false, compatibilityRange);
		}

		// Token: 0x06006B57 RID: 27479 RVA: 0x00329D46 File Offset: 0x00327F46
		public void Upgrade(string path)
		{
			this.UpgradeCabFile(path, false);
			this.CheckIfDeployed();
			this.UpgradeFilesInServer(false);
		}

		// Token: 0x06006B58 RID: 27480 RVA: 0x00329D5D File Offset: 0x00327F5D
		public void Upgrade(string path, DateTime dt)
		{
			this.Upgrade(path, dt, false);
		}

		// Token: 0x06006B59 RID: 27481 RVA: 0x00329D68 File Offset: 0x00327F68
		internal void Upgrade(string path, DateTime dt, bool isRestore)
		{
			this.UpgradeCabFile(path, isRestore);
			this.DeleteExtractedFiles();
			this.CreateSolutionDeployTimerJob(dt, null, SPSolutionDeploymentJobType.Upgrade, false, true, isRestore, null);
		}

		// Token: 0x06006B5A RID: 27482 RVA: 0x00329D88 File Offset: 0x00327F88
		public void Synchronize()
		{
			SPSolution.EnsureSolutionOperationPermission();
			if (this.DeploymentConfigs.Count <= 0)
			{
				throw new InvalidOperationException(SPResource.GetString("SolutionSynchronizeNotDeployed", new object[] { this.DisplayName }));
			}
			ULS.SendTraceTag(947287909U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Synchronizing solution {0}.", new object[] { this.DisplayName });
			try
			{
				this.IsLocalDeploymentAllowed();
			}
			catch (InvalidOperationException)
			{
				return;
			}
			List<SPWebApplication> list = this.DeployedWebApplicationsInLocalServer();
			this.CopySolutionFiles(list);
		}

		// Token: 0x17001E71 RID: 7793
		// (get) Token: 0x06006B5B RID: 27483 RVA: 0x00329E1C File Offset: 0x0032801C
		bool IBackupRestoreConfiguration.CanBackupRestoreAsConfiguration
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001E72 RID: 7794
		// (get) Token: 0x06006B5C RID: 27484 RVA: 0x00329E20 File Offset: 0x00328020
		// (set) Token: 0x06006B5D RID: 27485 RVA: 0x00329E70 File Offset: 0x00328070
		string IBackupRestore.Name
		{
			get
			{
				string text = null;
				try
				{
					if (this.LocaleId != 0U)
					{
						CultureInfo cultureInfo = new CultureInfo((int)this.LocaleId);
						text = cultureInfo.Name;
					}
				}
				catch
				{
				}
				if (string.IsNullOrEmpty(text))
				{
					text = this.Name;
				}
				return text;
			}
			set
			{
			}
		}

		// Token: 0x17001E73 RID: 7795
		// (get) Token: 0x06006B5E RID: 27486 RVA: 0x00329E72 File Offset: 0x00328072
		ulong IBackupRestore.DiskSizeRequired
		{
			get
			{
				if (this.SolutionFile != null && this.SolutionFile.FileSize >= 0L)
				{
					return (ulong)this.SolutionFile.FileSize;
				}
				return 0UL;
			}
		}

		// Token: 0x17001E74 RID: 7796
		// (get) Token: 0x06006B5F RID: 27487 RVA: 0x00329E9F File Offset: 0x0032809F
		// (set) Token: 0x06006B60 RID: 27488 RVA: 0x00329EA2 File Offset: 0x003280A2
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

		// Token: 0x17001E75 RID: 7797
		// (get) Token: 0x06006B61 RID: 27489 RVA: 0x00329EA4 File Offset: 0x003280A4
		bool IBackupRestore.CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001E76 RID: 7798
		// (get) Token: 0x06006B62 RID: 27490 RVA: 0x00329EA7 File Offset: 0x003280A7
		// (set) Token: 0x06006B63 RID: 27491 RVA: 0x00329EAA File Offset: 0x003280AA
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

		// Token: 0x06006B64 RID: 27492 RVA: 0x00329EAC File Offset: 0x003280AC
		bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06006B65 RID: 27493 RVA: 0x00329EAF File Offset: 0x003280AF
		bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return true;
		}

		// Token: 0x06006B66 RID: 27494 RVA: 0x00329EC0 File Offset: 0x003280C0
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
			info.SetParameter("IsDeployed", this.DeploymentState != SPSolutionDeploymentState.NotDeployed);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig in this.DeploymentConfigs)
			{
				if (deploymentConfig.Name == "global-deployment")
				{
					info.SetParameter("GlobalDeployment", deploymentConfig.GlobalInstall);
				}
				else
				{
					try
					{
						Guid guid = new Guid(deploymentConfig.Name);
						stringBuilder.AppendFormat("{0}#{1};", guid, deploymentConfig.GlobalInstall);
					}
					catch
					{
					}
				}
			}
			if (stringBuilder.Length > 0)
			{
				info.SetParameter("WebApplicationIds", stringBuilder.ToString());
			}
			if (this.SolutionFile != null)
			{
				using (SecurityContext.RevertToSelf())
				{
					string text = Path.Combine(info.Location, info.GenerateFileMapping("solution.bak"));
					this.SolutionFile.SaveAs(text);
				}
			}
			info.CurrentProgress = 50;
			return true;
		}

		// Token: 0x06006B67 RID: 27495 RVA: 0x0032A020 File Offset: 0x00328220
		bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06006B68 RID: 27496 RVA: 0x0032A039 File Offset: 0x00328239
		bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06006B69 RID: 27497 RVA: 0x0032A03C File Offset: 0x0032823C
		bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
		{
			bool flag = true;
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 50;
			return flag;
		}

		// Token: 0x06006B6A RID: 27498 RVA: 0x0032A062 File Offset: 0x00328262
		bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06006B6B RID: 27499 RVA: 0x0032A07C File Offset: 0x0032827C
		void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("BackupSolutionLanguagePackDescription", new object[0]));
			spbackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("BackupSolutionLanguagePackTypeName", new object[0]));
		}

		// Token: 0x04003F3E RID: 16190
		private const string m_SolutionOpStatusName = "SolutionOperationStatus";

		// Token: 0x04003F3F RID: 16191
		[Persisted]
		private SPPersistedFile m_SolutionFile;

		// Token: 0x04003F40 RID: 16192
		[Persisted]
		private SPPersistedFile m_SolutionFileBackup;

		// Token: 0x04003F41 RID: 16193
		[Persisted]
		private bool m_HasGlobalAssembly;

		// Token: 0x04003F42 RID: 16194
		[Persisted]
		private bool m_HasBinAssembly;

		// Token: 0x04003F43 RID: 16195
		[Persisted]
		private bool m_HasWebAppResource;

		// Token: 0x04003F44 RID: 16196
		[Persisted]
		private bool m_HasTemplateFiles;

		// Token: 0x04003F45 RID: 16197
		[Persisted]
		private bool m_HasCasPolicies;

		// Token: 0x04003F46 RID: 16198
		private SPSolutionLanguagePack.DeploymentConfigCollection m_DeploymentConfigs;

		// Token: 0x04003F47 RID: 16199
		[Persisted]
		private bool m_WebPartPackage;

		// Token: 0x04003F48 RID: 16200
		private SPFarmSolutionPackage m_SolutionPackage;

		// Token: 0x04003F49 RID: 16201
		[Persisted]
		private uint m_Lcid;

		// Token: 0x04003F4A RID: 16202
		[Persisted]
		private Guid m_Id = Guid.Empty;

		// Token: 0x04003F4B RID: 16203
		[Persisted]
		private SPServerRole m_DeploymentServerType = SPServerRole.WebFrontEnd;

		// Token: 0x04003F4C RID: 16204
		[Persisted]
		private bool m_ResetWebServer = true;

		// Token: 0x04003F4D RID: 16205
		[Persisted]
		private SPSolutionPackage.SPResetOnUpgrade m_ResetModeOnUpgrade = SPSolutionPackage.SPResetOnUpgrade.StartStop;

		// Token: 0x04003F4E RID: 16206
		[Persisted]
		private List<int> m_CompatibilityLevels;

		// Token: 0x04003F4F RID: 16207
		private List<Guid> m_lstGlobalDeploymentServers;

		// Token: 0x02000A01 RID: 2561
		[Guid("D34FACA2-07D8-40d0-8A94-1E42B16C743F")]
		internal class SolutionOperationStatus : SPPersistedObject
		{
			// Token: 0x06006B6C RID: 27500 RVA: 0x0032A0DF File Offset: 0x003282DF
			public SolutionOperationStatus()
			{
			}

			// Token: 0x06006B6D RID: 27501 RVA: 0x0032A0FD File Offset: 0x003282FD
			public SolutionOperationStatus(string name, SPSolutionLanguagePack parent)
				: base(name, parent)
			{
			}

			// Token: 0x04003F50 RID: 16208
			[Persisted]
			internal SPSolutionOperationResult LastOperationResult;

			// Token: 0x04003F51 RID: 16209
			[Persisted]
			internal DateTime LastOperationEndTime = DateTime.Now;

			// Token: 0x04003F52 RID: 16210
			[Persisted]
			internal string LastOperationDetails = string.Empty;
		}

		// Token: 0x02000A02 RID: 2562
		[Guid("F24C0C10-BCF5-447d-8F71-94F6E631E087")]
		internal sealed class DeploymentConfig : SPPersistedObject
		{
			// Token: 0x06006B6E RID: 27502 RVA: 0x0032A11D File Offset: 0x0032831D
			public DeploymentConfig()
			{
			}

			// Token: 0x06006B6F RID: 27503 RVA: 0x0032A125 File Offset: 0x00328325
			internal DeploymentConfig(string name, SPSolutionLanguagePack parent)
				: base(name, parent)
			{
				this.GlobalInstall = true;
				this.ServerIds = new List<Guid>();
			}

			// Token: 0x06006B70 RID: 27504 RVA: 0x0032A144 File Offset: 0x00328344
			internal bool DeployedToWebApplication(Guid id)
			{
				ULS.SendTraceTag(947206500U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Checking if deployed to webapp {0}", new object[] { id.ToString() });
				SPWebApplication spwebApplication = (SPWebApplication)base.Parent.Farm.GetObject(id);
				if (spwebApplication == null)
				{
					ULS.SendTraceTag(947206501U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Web application id {0} has been deleted", new object[] { id.ToString() });
					return false;
				}
				SPWebService spwebService = (SPWebService)spwebApplication.Parent;
				ULS.SendTraceTag(947206502U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Solution deployed to {0} servers for web app {1}. Service name : {2}. Instances count {3}", new object[]
				{
					this.ServerIds.Count,
					spwebApplication.GetResponseUri(SPUrlZone.Default).ToString(),
					(spwebService.Name.Length > 0) ? spwebService.Name : "Default",
					spwebService.Instances.Count
				});
				if (spwebService.Instances.Count == 0)
				{
					ULS.SendTraceTag(947206503U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : There are no instances for this service of name {0}", new object[] { (spwebService.Name.Length > 0) ? spwebService.Name : "Default" });
					return false;
				}
				foreach (SPServiceInstance spserviceInstance in spwebService.Instances)
				{
					if (spserviceInstance.Status != SPObjectStatus.Online)
					{
						ULS.SendTraceTag(947206504U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Service instance in Server {0} not online", new object[] { spserviceInstance.Server.Name });
					}
					else if (!this.ServerIds.Contains(spserviceInstance.Server.Id))
					{
						ULS.SendTraceTag(947206505U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Solution not deployed in Server {0} for web app {1}", new object[]
						{
							spserviceInstance.Server.Name,
							spwebApplication.GetResponseUri(SPUrlZone.Default).ToString()
						});
						return false;
					}
				}
				return true;
			}

			// Token: 0x04003F53 RID: 16211
			internal const string GlobalName = "global-deployment";

			// Token: 0x04003F54 RID: 16212
			[Persisted]
			internal bool GlobalInstall;

			// Token: 0x04003F55 RID: 16213
			[Persisted]
			internal List<Guid> ServerIds;
		}

		// Token: 0x02000A03 RID: 2563
		internal class DeploymentConfigCollection : SPPersistedChildCollection<SPSolutionLanguagePack.DeploymentConfig>
		{
			// Token: 0x06006B71 RID: 27505 RVA: 0x0032A384 File Offset: 0x00328584
			internal DeploymentConfigCollection(SPSolutionLanguagePack langpack)
				: base(langpack)
			{
			}
		}
	}
}
