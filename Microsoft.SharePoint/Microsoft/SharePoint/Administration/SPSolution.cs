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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009FF RID: 2559
	[Guid("9425AD4C-E595-42f9-92BF-B33AE4EF3C68")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSolution : SPPersistedObject, IBackupRestoreConfiguration, IBackupRestore
	{
		// Token: 0x17001E3A RID: 7738
		// (get) Token: 0x06006A9D RID: 27293 RVA: 0x00322D87 File Offset: 0x00320F87
		public new SPFarm Farm
		{
			get
			{
				return (SPFarm)base.Parent;
			}
		}

		// Token: 0x17001E3B RID: 7739
		// (get) Token: 0x06006A9E RID: 27294 RVA: 0x00322D94 File Offset: 0x00320F94
		public new string Name
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x17001E3C RID: 7740
		// (get) Token: 0x06006A9F RID: 27295 RVA: 0x00322D9C File Offset: 0x00320F9C
		// (set) Token: 0x06006AA0 RID: 27296 RVA: 0x00322DA4 File Offset: 0x00320FA4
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

		// Token: 0x17001E3D RID: 7741
		// (get) Token: 0x06006AA1 RID: 27297 RVA: 0x00322DAD File Offset: 0x00320FAD
		public bool Deployed
		{
			get
			{
				this.EnsureLangNeutralSolution();
				return this.m_LangNeutralSolution.Deployed;
			}
		}

		// Token: 0x17001E3E RID: 7742
		// (get) Token: 0x06006AA2 RID: 27298 RVA: 0x00322DC0 File Offset: 0x00320FC0
		public Collection<SPWebApplication> DeployedWebApplications
		{
			get
			{
				this.EnsureLangNeutralSolution();
				return this.m_LangNeutralSolution.DeployedWebApplications;
			}
		}

		// Token: 0x17001E3F RID: 7743
		// (get) Token: 0x06006AA3 RID: 27299 RVA: 0x00322DD3 File Offset: 0x00320FD3
		public Collection<SPServer> DeployedServers
		{
			get
			{
				this.EnsureLangNeutralSolution();
				return this.m_LangNeutralSolution.DeployedServers;
			}
		}

		// Token: 0x17001E40 RID: 7744
		// (get) Token: 0x06006AA4 RID: 27300 RVA: 0x00322DE6 File Offset: 0x00320FE6
		public SPSolutionDeploymentState DeploymentState
		{
			get
			{
				this.EnsureLangNeutralSolution();
				return this.m_LangNeutralSolution.DeploymentState;
			}
		}

		// Token: 0x17001E41 RID: 7745
		// (get) Token: 0x06006AA5 RID: 27301 RVA: 0x00322DF9 File Offset: 0x00320FF9
		public SPPersistedFile SolutionFile
		{
			get
			{
				this.EnsureLangNeutralSolution();
				return this.m_LangNeutralSolution.SolutionFile;
			}
		}

		// Token: 0x17001E42 RID: 7746
		// (get) Token: 0x06006AA6 RID: 27302 RVA: 0x00322E0C File Offset: 0x0032100C
		public bool ContainsGlobalAssembly
		{
			get
			{
				this.EnsureLangNeutralSolution();
				return this.m_LangNeutralSolution.ContainsGlobalAssembly;
			}
		}

		// Token: 0x17001E43 RID: 7747
		// (get) Token: 0x06006AA7 RID: 27303 RVA: 0x00322E1F File Offset: 0x0032101F
		public bool ContainsCasPolicy
		{
			get
			{
				this.EnsureLangNeutralSolution();
				return this.m_LangNeutralSolution.ContainsCasPolicy;
			}
		}

		// Token: 0x17001E44 RID: 7748
		// (get) Token: 0x06006AA8 RID: 27304 RVA: 0x00322E32 File Offset: 0x00321032
		public bool ContainsWebApplicationResource
		{
			get
			{
				return this.m_HasWebAppResource;
			}
		}

		// Token: 0x17001E45 RID: 7749
		// (get) Token: 0x06006AA9 RID: 27305 RVA: 0x00322E3A File Offset: 0x0032103A
		internal SPServerRole DeploymentServerType
		{
			get
			{
				return this.m_DeploymentServerType;
			}
		}

		// Token: 0x17001E46 RID: 7750
		// (get) Token: 0x06006AAA RID: 27306 RVA: 0x00322E42 File Offset: 0x00321042
		public Guid SolutionId
		{
			get
			{
				return this.m_Id;
			}
		}

		// Token: 0x17001E47 RID: 7751
		// (get) Token: 0x06006AAB RID: 27307 RVA: 0x00322E4A File Offset: 0x0032104A
		public bool IsWebPartPackage
		{
			get
			{
				return this.m_WebPartPackage;
			}
		}

		// Token: 0x17001E48 RID: 7752
		// (get) Token: 0x06006AAC RID: 27308 RVA: 0x00322E54 File Offset: 0x00321054
		public SPSolutionLanguagePackCollection LanguagePacks
		{
			get
			{
				SPSolutionLanguagePackCollection spsolutionLanguagePackCollection = this.m_LanguagePacks;
				if (spsolutionLanguagePackCollection == null)
				{
					spsolutionLanguagePackCollection = new SPSolutionLanguagePackCollection(this);
					this.m_LanguagePacks = spsolutionLanguagePackCollection;
				}
				return spsolutionLanguagePackCollection;
			}
		}

		// Token: 0x17001E49 RID: 7753
		// (get) Token: 0x06006AAD RID: 27309 RVA: 0x00322E7A File Offset: 0x0032107A
		public bool Added
		{
			get
			{
				if (this.m_LangNeutralSolution == null)
				{
					this.m_LangNeutralSolution = this.GetLanguagePack(0U);
				}
				return this.m_LangNeutralSolution != null;
			}
		}

		// Token: 0x17001E4A RID: 7754
		// (get) Token: 0x06006AAE RID: 27310 RVA: 0x00322EA3 File Offset: 0x003210A3
		public SPSolutionOperationResult LastOperationResult
		{
			get
			{
				this.EnsureLangNeutralSolution();
				return this.m_LangNeutralSolution.LastOperationResult;
			}
		}

		// Token: 0x17001E4B RID: 7755
		// (get) Token: 0x06006AAF RID: 27311 RVA: 0x00322EB6 File Offset: 0x003210B6
		public DateTime LastOperationEndTime
		{
			get
			{
				this.EnsureLangNeutralSolution();
				return this.m_LangNeutralSolution.LastOperationEndTime;
			}
		}

		// Token: 0x17001E4C RID: 7756
		// (get) Token: 0x06006AB0 RID: 27312 RVA: 0x00322EC9 File Offset: 0x003210C9
		public string LastOperationDetails
		{
			get
			{
				this.EnsureLangNeutralSolution();
				return this.m_LangNeutralSolution.LastOperationDetails;
			}
		}

		// Token: 0x17001E4D RID: 7757
		// (get) Token: 0x06006AB1 RID: 27313 RVA: 0x00322EDC File Offset: 0x003210DC
		public SPRunningJobStatus JobStatus
		{
			get
			{
				this.EnsureLangNeutralSolution();
				return this.m_LangNeutralSolution.JobStatus;
			}
		}

		// Token: 0x17001E4E RID: 7758
		// (get) Token: 0x06006AB2 RID: 27314 RVA: 0x00322EEF File Offset: 0x003210EF
		public bool JobExists
		{
			get
			{
				this.EnsureLangNeutralSolution();
				return this.m_LangNeutralSolution.JobExists;
			}
		}

		// Token: 0x06006AB3 RID: 27315 RVA: 0x00322F02 File Offset: 0x00321102
		public SPSolution()
		{
		}

		// Token: 0x06006AB4 RID: 27316 RVA: 0x00322F2E File Offset: 0x0032112E
		internal SPSolutionLanguagePack AddLanguagePack(SPFarmSolutionPackage solnPackage, string path, uint lcid)
		{
			return this.AddLanguagePack(solnPackage, path, lcid, false);
		}

		// Token: 0x06006AB5 RID: 27317 RVA: 0x00322F3A File Offset: 0x0032113A
		internal SPSolutionLanguagePack AddLanguagePack(SPFarmSolutionPackage solnPackage, string path, uint lcid, bool isRestore)
		{
			return this.AddLanguagePack(solnPackage, path, lcid, null, isRestore);
		}

		// Token: 0x06006AB6 RID: 27318 RVA: 0x00322F48 File Offset: 0x00321148
		internal SPSolutionLanguagePack AddLanguagePack(SPFarmSolutionPackage solnPackage, string path, uint lcid, string name, bool isRestore)
		{
			if (string.IsNullOrEmpty(name))
			{
				name = Path.GetFileName(path);
			}
			SPSolutionLanguagePack spsolutionLanguagePack;
			try
			{
				spsolutionLanguagePack = new SPSolutionLanguagePack(lcid, this);
				spsolutionLanguagePack.Update();
			}
			catch (Exception ex)
			{
				if (!(ex is SPDuplicateObjectException))
				{
					throw;
				}
				ULS.SendTraceTag(947206453U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Language pack for lcid {0} already present for solution {1}", new object[] { lcid, this.Name });
				if (lcid != 0U)
				{
					throw new ArgumentException(SPResource.GetString("SolutionLangPackAlreadyExists", new object[] { lcid.ToString(NumberFormatInfo.InvariantInfo) }));
				}
				if (this.IsWebPartPackage)
				{
					throw new ArgumentException(SPResource.GetString("PackageAlreadyInstalled", new object[0]));
				}
				throw new ArgumentException(SPResource.GetString("SolutionAlreadyExists", new object[]
				{
					this.Name,
					base.Id.ToString()
				}));
			}
			try
			{
				spsolutionLanguagePack.SetSolutionFile(solnPackage, path, name, isRestore);
				if (this.LanguagePacks.Count == 1)
				{
					this.InitSolutionProperties(spsolutionLanguagePack);
					if (this.IsWebPartPackage)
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
					this.VerifyLangPack(spsolutionLanguagePack);
					if (this.IsWebPartPackage)
					{
						SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMADDWEBPARTPACKAGELANGUAGEPACK);
					}
					else
					{
						SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMADDLANGUAGEPACK);
					}
				}
				if (spsolutionLanguagePack.ContainsCasPolicy)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONHASCASPOLICY);
				}
			}
			catch (Exception)
			{
				this.RemoveLanguagePack(lcid, isRestore);
				throw;
			}
			spsolutionLanguagePack.DeleteExtractedFiles();
			if (lcid == 0U)
			{
				this.m_LangNeutralSolution = spsolutionLanguagePack;
			}
			return spsolutionLanguagePack;
		}

		// Token: 0x06006AB7 RID: 27319 RVA: 0x003230F0 File Offset: 0x003212F0
		internal void RemoveLanguagePack(uint lcid)
		{
			this.RemoveLanguagePack(lcid, false);
		}

		// Token: 0x06006AB8 RID: 27320 RVA: 0x003230FA File Offset: 0x003212FA
		internal static void EnsureSolutionOperationPermission()
		{
			if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin() && !SPAdministrationServiceJobDefinition.AllowTimerUpdate)
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
		}

		// Token: 0x06006AB9 RID: 27321 RVA: 0x00323120 File Offset: 0x00321320
		private void RemoveLanguagePack(uint lcid, bool isRestore)
		{
			if (!isRestore)
			{
				SPSolution.EnsureSolutionOperationPermission();
			}
			SPSolutionLanguagePack spsolutionLanguagePack = this.EnsureLanguagePack(lcid);
			SPSolutionDeploymentJobDefinition spsolutionDeploymentJobDefinition = SPSolutionDeploymentJobDefinition.RetrieveJob(this.Name, this.SolutionId, lcid, this.Farm);
			if (spsolutionDeploymentJobDefinition != null && spsolutionDeploymentJobDefinition.LocaleId == lcid)
			{
				throw new InvalidOperationException(SPResource.GetString("SolutionRemovalJobPending", new object[0]));
			}
			if (lcid == 0U && !this.IsWebPartPackage && this.LanguagePacks.Count > 1)
			{
				throw new InvalidOperationException(SPResource.GetString("SolutionRemoveLangPacksFirst", new object[0]));
			}
			SPPersistedFile solutionFile = spsolutionLanguagePack.SolutionFile;
			if (solutionFile != null)
			{
				solutionFile.Delete();
			}
			spsolutionLanguagePack.DeleteExtractedFiles();
			foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig in spsolutionLanguagePack.DeploymentConfigs)
			{
				deploymentConfig.Delete();
			}
			spsolutionLanguagePack.Delete();
			SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMREMOVE);
			if (lcid == 0U)
			{
				this.m_LangNeutralSolution = null;
			}
		}

		// Token: 0x06006ABA RID: 27322 RVA: 0x00323228 File Offset: 0x00321428
		internal SPSolution(string name, SPFarm farm)
			: this(name, farm, Guid.NewGuid())
		{
		}

		// Token: 0x06006ABB RID: 27323 RVA: 0x00323237 File Offset: 0x00321437
		internal SPSolution(string name, SPFarm farm, Guid id)
			: base(name.ToLower(CultureInfo.CurrentCulture), farm, id)
		{
		}

		// Token: 0x06006ABC RID: 27324 RVA: 0x00323270 File Offset: 0x00321470
		internal SPSolutionLanguagePack EnsureLanguagePack(uint lcid)
		{
			SPSolutionLanguagePack languagePack = this.GetLanguagePack(lcid);
			if (!(languagePack == null))
			{
				return languagePack;
			}
			if (lcid == 0U)
			{
				throw new SPException(SPResource.GetString("SolutionLangNeutralNotFound", new object[0]));
			}
			string text = lcid.ToString(NumberFormatInfo.InvariantInfo);
			throw new SPException(SPResource.GetString("SolutionLangPackNotFound", new object[] { text }));
		}

		// Token: 0x06006ABD RID: 27325 RVA: 0x003232D1 File Offset: 0x003214D1
		internal static bool IsOperationResultError(SPSolutionOperationResult result)
		{
			return result > SPSolutionOperationResult.DeploymentWarningsOccurred;
		}

		// Token: 0x06006ABE RID: 27326 RVA: 0x003232D7 File Offset: 0x003214D7
		internal static bool IsApplicationServer(SPServerRole role)
		{
			return role != SPServerRole.Invalid;
		}

		// Token: 0x06006ABF RID: 27327 RVA: 0x003232DF File Offset: 0x003214DF
		internal static bool IsWebApplicationReady(SPWebApplication webApp)
		{
			return webApp.IisSettings.Count > 0;
		}

		// Token: 0x06006AC0 RID: 27328 RVA: 0x003232F0 File Offset: 0x003214F0
		internal static void RemoveServerReference(SPFarm farm, Guid serverid)
		{
			ULS.SendTraceTag(959983969U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Removing server id {0} from DeploymentConfigs in solutions when restoring old farm.", new object[] { serverid.ToString() });
			foreach (SPSolution spsolution in farm.Solutions)
			{
				foreach (SPSolutionLanguagePack spsolutionLanguagePack in spsolution.LanguagePacks)
				{
					foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig in spsolutionLanguagePack.DeploymentConfigs)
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
							ULS.SendTraceTag(959983970U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Error removing serverId {0} from config object {1} for solution {2} when restoring old farm.", new object[]
							{
								serverid.ToString(),
								deploymentConfig.Name,
								spsolutionLanguagePack.DisplayName
							});
						}
					}
				}
			}
		}

		// Token: 0x06006AC1 RID: 27329 RVA: 0x00323460 File Offset: 0x00321660
		internal static void RemoveAllServerReferences(SPFarm farm)
		{
			ULS.SendTraceTag(959983971U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Removing server ids from DeploymentConfigs in solutions when creating new farm.");
			foreach (SPSolution spsolution in farm.Solutions)
			{
				foreach (SPSolutionLanguagePack spsolutionLanguagePack in spsolution.LanguagePacks)
				{
					foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig in spsolutionLanguagePack.DeploymentConfigs)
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
							ULS.SendTraceTag(959983972U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Error removing serverIds from config object {0} for solution {1} when creating new farm.", new object[] { deploymentConfig.Name, spsolutionLanguagePack.DisplayName });
						}
					}
				}
			}
		}

		// Token: 0x06006AC2 RID: 27330 RVA: 0x003235A0 File Offset: 0x003217A0
		internal static void RetractSolutions(SPFarm farm, Guid webAppId, string[] vdirs, string[] serverComments, bool lastVdir)
		{
			foreach (SPSolution spsolution in farm.Solutions)
			{
				foreach (SPSolutionLanguagePack spsolutionLanguagePack in spsolution.LanguagePacks)
				{
					if (!spsolutionLanguagePack.GlobalDeployment && spsolutionLanguagePack.DeploymentConfigs.Count > 0)
					{
						try
						{
							spsolutionLanguagePack.OnUnextendWebApp(webAppId, vdirs, serverComments, lastVdir);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(947548012U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error removing {0} during webapp unprovisioning {1}. Exception - {2}", new object[]
							{
								spsolutionLanguagePack.DisplayName,
								webAppId.ToString(),
								ex.Message
							});
						}
					}
				}
			}
		}

		// Token: 0x06006AC3 RID: 27331 RVA: 0x003236A0 File Offset: 0x003218A0
		internal static void RetractSolutions(SPFarm farm)
		{
			using (new SPMonitoredScope("Retracting Solutions"))
			{
				foreach (SPSolution spsolution in farm.Solutions)
				{
					foreach (SPSolutionLanguagePack spsolutionLanguagePack in spsolution.LanguagePacks)
					{
						if (spsolutionLanguagePack.GlobalDeployment && spsolutionLanguagePack.DeploymentConfigs.Count > 0)
						{
							try
							{
								spsolutionLanguagePack.OnFarmUnjoin();
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(947548013U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error removing {0} during farm Unjoin. Exception - {1}", new object[] { spsolutionLanguagePack.DisplayName, ex.Message });
							}
						}
					}
				}
			}
		}

		// Token: 0x06006AC4 RID: 27332 RVA: 0x003237B0 File Offset: 0x003219B0
		internal static void DeployApplicationServerSolutions(SPFarm farm, SPServerRole role)
		{
			if (farm == null || !SPSolution.IsApplicationServer(role))
			{
				return;
			}
			foreach (SPSolution spsolution in farm.Solutions)
			{
				foreach (SPSolutionLanguagePack spsolutionLanguagePack in spsolution.LanguagePacks)
				{
					if (spsolutionLanguagePack.ApplicationServerDeployment && spsolutionLanguagePack.DeploymentConfigs.Count > 0 && !spsolutionLanguagePack.IsDeployedToServer(SPServer.Local.Id))
					{
						try
						{
							ULS.SendTraceTag(947206456U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Synchronizing app server solution {0} during Farm join.", new object[] { spsolutionLanguagePack.DisplayName });
							spsolutionLanguagePack.CopySolutionFiles(null);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(947548014U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error synchronizing App Server solution {0} during Farm Join. Exception - {1}", new object[] { spsolutionLanguagePack.DisplayName, ex.Message });
						}
					}
				}
			}
		}

		// Token: 0x06006AC5 RID: 27333 RVA: 0x003238F0 File Offset: 0x00321AF0
		internal static void DeployGlobalWfeSolutions(SPFarm farm)
		{
			foreach (SPSolution spsolution in farm.Solutions)
			{
				foreach (SPSolutionLanguagePack spsolutionLanguagePack in spsolution.LanguagePacks)
				{
					if (spsolutionLanguagePack.WfeGlobalDeployment && spsolutionLanguagePack.DeploymentConfigs.Count > 0 && !spsolutionLanguagePack.IsDeployedToServer(SPServer.Local.Id))
					{
						try
						{
							ULS.SendTraceTag(947206497U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Synchronizing global WFE solution {0} during Web serviceinstance provisioning.", new object[] { spsolutionLanguagePack.DisplayName });
							spsolutionLanguagePack.CopySolutionFiles(null);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(947548015U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error synchronizing global WFE solution {0} during Web serviceinstance provisioning. Exception - {1}", new object[] { spsolutionLanguagePack.DisplayName, ex.Message });
						}
					}
				}
			}
		}

		// Token: 0x06006AC6 RID: 27334 RVA: 0x00323A20 File Offset: 0x00321C20
		internal static void DeployWebAppSolutions(SPFarm farm, SPWebApplication webApp, string vdir, string serverComment)
		{
			foreach (SPSolution spsolution in farm.Solutions)
			{
				foreach (SPSolutionLanguagePack spsolutionLanguagePack in spsolution.LanguagePacks)
				{
					if (!spsolutionLanguagePack.GlobalDeployment)
					{
						try
						{
							spsolutionLanguagePack.OnWebAppProvision(webApp, vdir, serverComment);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(947548016U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error synchronizing solution {0} during webapp provisioning to '{1}'. Exception - {2}", new object[] { spsolutionLanguagePack.DisplayName, serverComment, ex.Message });
						}
					}
				}
			}
		}

		// Token: 0x06006AC7 RID: 27335 RVA: 0x00323B04 File Offset: 0x00321D04
		public SPSolutionLanguagePack GetLanguagePack(uint lcid)
		{
			string text = lcid.ToString(NumberFormatInfo.InvariantInfo);
			return this.LanguagePacks[text];
		}

		// Token: 0x06006AC8 RID: 27336 RVA: 0x00323B2C File Offset: 0x00321D2C
		public void Deploy(DateTime dt, bool globalInstallWPPackDlls, bool force)
		{
			SPSolutionLanguagePack spsolutionLanguagePack = this.EnsureLanguagePack(0U);
			spsolutionLanguagePack.Deploy(dt, globalInstallWPPackDlls, force);
		}

		// Token: 0x06006AC9 RID: 27337 RVA: 0x00323B4C File Offset: 0x00321D4C
		public void Deploy(DateTime dt, bool globalInstallWPPackDlls, Collection<SPWebApplication> webApplications, bool force)
		{
			SPSolutionLanguagePack spsolutionLanguagePack = this.EnsureLanguagePack(0U);
			spsolutionLanguagePack.Deploy(dt, globalInstallWPPackDlls, webApplications, force);
		}

		// Token: 0x06006ACA RID: 27338 RVA: 0x00323B6C File Offset: 0x00321D6C
		public void Retract(DateTime dt)
		{
			SPSolutionLanguagePack spsolutionLanguagePack = this.EnsureLanguagePack(0U);
			spsolutionLanguagePack.Retract(dt);
		}

		// Token: 0x06006ACB RID: 27339 RVA: 0x00323B88 File Offset: 0x00321D88
		public void Retract(DateTime dt, Collection<SPWebApplication> webApplications)
		{
			SPSolutionLanguagePack spsolutionLanguagePack = this.EnsureLanguagePack(0U);
			spsolutionLanguagePack.Retract(dt, webApplications);
		}

		// Token: 0x06006ACC RID: 27340 RVA: 0x00323BA8 File Offset: 0x00321DA8
		public void DeployLocal(bool globalInstallWPPackDlls, bool force)
		{
			SPSolutionLanguagePack spsolutionLanguagePack = this.EnsureLanguagePack(0U);
			spsolutionLanguagePack.DeployLocal(globalInstallWPPackDlls, force);
		}

		// Token: 0x06006ACD RID: 27341 RVA: 0x00323BC8 File Offset: 0x00321DC8
		public void DeployLocal(bool globalInstallWPPackDlls, Collection<SPWebApplication> webApplications, bool force)
		{
			SPSolutionLanguagePack spsolutionLanguagePack = this.EnsureLanguagePack(0U);
			spsolutionLanguagePack.DeployLocal(globalInstallWPPackDlls, webApplications, force);
		}

		// Token: 0x06006ACE RID: 27342 RVA: 0x00323BE8 File Offset: 0x00321DE8
		public void RetractLocal(Collection<SPWebApplication> webApplications)
		{
			SPSolutionLanguagePack spsolutionLanguagePack = this.EnsureLanguagePack(0U);
			spsolutionLanguagePack.RetractLocal(webApplications);
		}

		// Token: 0x06006ACF RID: 27343 RVA: 0x00323C04 File Offset: 0x00321E04
		public void RetractLocal()
		{
			SPSolutionLanguagePack spsolutionLanguagePack = this.EnsureLanguagePack(0U);
			spsolutionLanguagePack.RetractLocal();
		}

		// Token: 0x06006AD0 RID: 27344 RVA: 0x00323C20 File Offset: 0x00321E20
		public void Upgrade(string path)
		{
			SPSolutionLanguagePack spsolutionLanguagePack = this.EnsureLanguagePack(0U);
			spsolutionLanguagePack.Upgrade(path);
		}

		// Token: 0x06006AD1 RID: 27345 RVA: 0x00323C3C File Offset: 0x00321E3C
		public void Upgrade(string path, DateTime dt)
		{
			SPSolutionLanguagePack spsolutionLanguagePack = this.EnsureLanguagePack(0U);
			spsolutionLanguagePack.Upgrade(path, dt);
		}

		// Token: 0x06006AD2 RID: 27346 RVA: 0x00323C5C File Offset: 0x00321E5C
		public void Synchronize()
		{
			SPSolutionLanguagePack spsolutionLanguagePack = this.EnsureLanguagePack(0U);
			spsolutionLanguagePack.Synchronize();
		}

		// Token: 0x06006AD3 RID: 27347 RVA: 0x00323C78 File Offset: 0x00321E78
		private void VerifyLangPack(SPSolutionLanguagePack langpack)
		{
			if (this.m_WebPartPackage != langpack.IsWebPartPackage)
			{
				throw new ArgumentException(SPResource.GetString("SolutionLangPackMismatchedFileFormat", new object[0]));
			}
			if (!langpack.IsWebPartPackage && this.SolutionId != langpack.SolutionId)
			{
				throw new ArgumentException(SPResource.GetString("SolutionLangPackMismatchedId", new object[0]));
			}
			if (this.DeploymentServerType != langpack.DeploymentServerType)
			{
				throw new ArgumentException(SPResource.GetString("SolutionLangPackMismatchedDeploymentServer", new object[0]));
			}
		}

		// Token: 0x06006AD4 RID: 27348 RVA: 0x00323D00 File Offset: 0x00321F00
		private void InitSolutionProperties(SPSolutionLanguagePack langpack)
		{
			if (!langpack.IsWebPartPackage && langpack.LocaleId != 0U)
			{
				throw new ArgumentException(SPResource.GetString("SolutionLangPackWithoutMain", new object[] { this.Name }));
			}
			this.m_Id = langpack.SolutionId;
			this.m_WebPartPackage = langpack.IsWebPartPackage;
			if (this.m_WebPartPackage)
			{
				this.m_Wppid = Guid.NewGuid();
			}
			this.m_HasWebAppResource = langpack.ContainsWebApplicationResource;
			this.m_DeploymentServerType = langpack.DeploymentServerType;
			this.Update();
		}

		// Token: 0x06006AD5 RID: 27349 RVA: 0x00323D88 File Offset: 0x00321F88
		private void EnsureLangNeutralSolution()
		{
			if (this.m_LangNeutralSolution == null)
			{
				this.m_LangNeutralSolution = this.GetLanguagePack(0U);
				if (this.m_LangNeutralSolution == null)
				{
					throw new InvalidOperationException(SPResource.GetString("SolutionNoLangNeutral", new object[0]));
				}
			}
		}

		// Token: 0x17001E4F RID: 7759
		// (get) Token: 0x06006AD6 RID: 27350 RVA: 0x00323DD4 File Offset: 0x00321FD4
		bool IBackupRestoreConfiguration.CanBackupRestoreAsConfiguration
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001E50 RID: 7760
		// (get) Token: 0x06006AD7 RID: 27351 RVA: 0x00323DD7 File Offset: 0x00321FD7
		ulong IBackupRestore.DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x17001E51 RID: 7761
		// (get) Token: 0x06006AD8 RID: 27352 RVA: 0x00323DDB File Offset: 0x00321FDB
		// (set) Token: 0x06006AD9 RID: 27353 RVA: 0x00323DE3 File Offset: 0x00321FE3
		public bool CanSelectForBackup
		{
			get
			{
				return this.m_CanSelectForBackupAndRestore;
			}
			set
			{
				this.m_CanSelectForBackupAndRestore = value;
			}
		}

		// Token: 0x17001E52 RID: 7762
		// (get) Token: 0x06006ADA RID: 27354 RVA: 0x00323DEC File Offset: 0x00321FEC
		bool IBackupRestore.CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001E53 RID: 7763
		// (get) Token: 0x06006ADB RID: 27355 RVA: 0x00323DEF File Offset: 0x00321FEF
		// (set) Token: 0x06006ADC RID: 27356 RVA: 0x00323DF7 File Offset: 0x00321FF7
		public bool CanSelectForRestore
		{
			get
			{
				return this.m_CanSelectForBackupAndRestore;
			}
			set
			{
				this.m_CanSelectForBackupAndRestore = value;
			}
		}

		// Token: 0x06006ADD RID: 27357 RVA: 0x00323E00 File Offset: 0x00322000
		bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06006ADE RID: 27358 RVA: 0x00323E03 File Offset: 0x00322003
		bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return true;
		}

		// Token: 0x06006ADF RID: 27359 RVA: 0x00323E14 File Offset: 0x00322014
		bool IBackupRestore.OnBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			foreach (object obj in info.Children)
			{
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)obj;
				if (spbackupRestoreObject.IBackupRestore is SPSolutionLanguagePack)
				{
					spbackupRestoreObject.IBackupRestore.OnBackup(this, (SPBackupInformation)spbackupRestoreObject.Information);
				}
			}
			info.CurrentProgress = 50;
			return true;
		}

		// Token: 0x06006AE0 RID: 27360 RVA: 0x00323EA4 File Offset: 0x003220A4
		bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06006AE1 RID: 27361 RVA: 0x00323EBD File Offset: 0x003220BD
		bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06006AE2 RID: 27362 RVA: 0x00323EC0 File Offset: 0x003220C0
		bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
		{
			bool flag = true;
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 50;
			SPSolution spsolution = SPFarm.Local.Solutions[this.Name];
			if (spsolution != null)
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreSolutionExists", new object[0]));
			}
			foreach (object obj in info.Children)
			{
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)obj;
				try
				{
					SPSolutionLanguagePack spsolutionLanguagePack = spbackupRestoreObject.IBackupRestore as SPSolutionLanguagePack;
					if (!(spsolutionLanguagePack == null))
					{
						string text = Path.Combine(info.Location, spbackupRestoreObject.Information.ReverseFileMapping("solution.bak"));
						SPSolutionLanguagePack spsolutionLanguagePack2 = null;
						if (spsolution != null)
						{
							spsolutionLanguagePack2 = spsolution.LanguagePacks[spsolutionLanguagePack.LocaleId.ToString(NumberFormatInfo.InvariantInfo)];
						}
						if (spsolution != null && spsolutionLanguagePack2 != null)
						{
							info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SolutionLangPackAlreadyExists", new object[] { spsolutionLanguagePack.LocaleId }));
							if (!spsolutionLanguagePack.IsWebPartPackage && !spsolutionLanguagePack2.IsWebPartPackage && info.RestoreMethod == SPRestoreMethodType.Overwrite)
							{
								info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreUpgradingSolutionLangPack", new object[] { spsolutionLanguagePack.LocaleId }));
								spsolutionLanguagePack2.Upgrade(text, DateTime.Now, true);
								Thread.Sleep(5000);
							}
							else
							{
								info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SolutionLangPackIsSkipped", new object[] { spsolutionLanguagePack.LocaleId }));
							}
						}
						else
						{
							info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoringSolutionLangPack", new object[] { spsolutionLanguagePack.LocaleId }));
							SPFarm.Local.Solutions.Add(text, this.Name, spsolutionLanguagePack.LocaleId, true);
						}
					}
				}
				catch (Exception ex)
				{
					spbackupRestoreObject.Information.Log(SPBackupRestoreLogSeverity.Error, ex.Message);
					spbackupRestoreObject.Information.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
					spbackupRestoreObject.Information.FailureMessage = ex.Message;
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06006AE3 RID: 27363 RVA: 0x00324154 File Offset: 0x00322354
		bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
		{
			bool flag = true;
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			SPSolution spsolution = SPFarm.Local.Solutions[this.Name];
			if (spsolution == null)
			{
				throw new SPException(SPResource.GetString("RestoredSolutionNotFound", new object[0]));
			}
			foreach (object obj in info.Children)
			{
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)obj;
				if (!spbackupRestoreObject.Information.IsFailure)
				{
					try
					{
						SPSolutionLanguagePack spsolutionLanguagePack = spbackupRestoreObject.IBackupRestore as SPSolutionLanguagePack;
						if (!(spsolutionLanguagePack == null))
						{
							if (spbackupRestoreObject.Information.GetParameterAsBool("IsDeployed", false))
							{
								SPSolutionLanguagePack spsolutionLanguagePack2 = spsolution.LanguagePacks[spsolutionLanguagePack.LocaleId.ToString(NumberFormatInfo.InvariantInfo)];
								if (spsolutionLanguagePack2.DeploymentState == SPSolutionDeploymentState.NotDeployed)
								{
									SPBackupRestoreParameter spbackupRestoreParameter = spbackupRestoreObject.Information.GetParameterObject("GlobalDeployment");
									if (spbackupRestoreParameter != null)
									{
										bool flag2 = false;
										if (!string.IsNullOrEmpty(spbackupRestoreParameter.Value))
										{
											flag2 = bool.Parse(spbackupRestoreParameter.Value);
										}
										if (flag2)
										{
											info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreSolutionDeployToGac", new object[0]));
										}
										spsolutionLanguagePack2.WaitForJobCompletion();
										spsolutionLanguagePack2.CreateSolutionDeployTimerJob(DateTime.Now, null, SPSolutionDeploymentJobType.Deploy, flag2, true, true, null);
										Thread.Sleep(5000);
									}
									spbackupRestoreParameter = spbackupRestoreObject.Information.GetParameterObject("WebApplicationIds");
									if (spbackupRestoreParameter != null && !string.IsNullOrEmpty(spbackupRestoreParameter.Value))
									{
										Collection<SPWebApplication> collection = new Collection<SPWebApplication>();
										bool flag3 = false;
										string[] array = spbackupRestoreParameter.Value.Split(new char[] { ';' });
										foreach (string text in array)
										{
											string[] array3 = text.Split(new char[] { '#' });
											if (array3.Length == 2)
											{
												Guid guid = new Guid(array3[0]);
												Guid empty = Guid.Empty;
												bool flag4 = bool.Parse(array3[1]);
												if (flag4)
												{
													flag3 = true;
												}
												SPWebApplication spwebApplication = info.FindRestoredWebApplication(guid);
												if (spwebApplication == null && info.RestoreMethod == SPRestoreMethodType.Overwrite)
												{
													spwebApplication = SPFarm.Local.GetObject(guid) as SPWebApplication;
												}
												if (spwebApplication != null)
												{
													collection.Add(spwebApplication);
													info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreSolutionWebApplicationDeployed", new object[] { spwebApplication.Name }));
												}
											}
										}
										if (flag3)
										{
											info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreSolutionDeployToGac", new object[0]));
										}
										spsolutionLanguagePack2.Deploy(DateTime.Now, flag3, collection, true, true);
										Thread.Sleep(5000);
									}
								}
							}
						}
					}
					catch (Exception ex)
					{
						spbackupRestoreObject.Information.Log(SPBackupRestoreLogSeverity.Error, ex.Message);
						spbackupRestoreObject.Information.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
						spbackupRestoreObject.Information.FailureMessage = ex.Message;
						flag = false;
					}
				}
			}
			info.CurrentProgress = 100;
			return flag;
		}

		// Token: 0x06006AE4 RID: 27364 RVA: 0x003244AC File Offset: 0x003226AC
		void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			if (parent.IBackupRestore is SPFarm)
			{
				return;
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("BackupSolutionDescription", new object[0]));
			spbackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("BackupSolutionTypeName", new object[0]));
			spbackupRestoreObject.AddSPPersistedChildren();
		}

		// Token: 0x04003F36 RID: 16182
		[Persisted]
		private Guid m_Id = Guid.Empty;

		// Token: 0x04003F37 RID: 16183
		[Persisted]
		private bool m_WebPartPackage;

		// Token: 0x04003F38 RID: 16184
		[Persisted]
		internal Guid m_Wppid = Guid.Empty;

		// Token: 0x04003F39 RID: 16185
		[Persisted]
		private SPServerRole m_DeploymentServerType = SPServerRole.WebFrontEnd;

		// Token: 0x04003F3A RID: 16186
		[Persisted]
		private bool m_HasWebAppResource;

		// Token: 0x04003F3B RID: 16187
		internal SPSolutionLanguagePack m_LangNeutralSolution;

		// Token: 0x04003F3C RID: 16188
		private SPSolutionLanguagePackCollection m_LanguagePacks;

		// Token: 0x04003F3D RID: 16189
		private bool m_CanSelectForBackupAndRestore = true;
	}
}
