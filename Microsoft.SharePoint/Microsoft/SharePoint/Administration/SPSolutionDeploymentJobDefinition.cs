using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Threading;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A06 RID: 2566
	[Guid("6D23A2DF-C01F-4228-B32A-7E2EDFDD4D30")]
	internal sealed class SPSolutionDeploymentJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x06006B94 RID: 27540 RVA: 0x0032A904 File Offset: 0x00328B04
		public SPSolutionDeploymentJobDefinition()
		{
		}

		// Token: 0x06006B95 RID: 27541 RVA: 0x0032A96C File Offset: 0x00328B6C
		public SPSolutionDeploymentJobDefinition(string solutionName, Guid solutionId, uint lcid, SPTimerService service, SPCompatibilityRange compatibilityRange = null)
			: base(SPSolutionDeploymentJobDefinition.GenerateJobName(solutionName, solutionId, lcid), service, null, SPJobLockType.None)
		{
			this.m_SolutionName = solutionName;
			this.m_strCompatibilityRange = ((compatibilityRange == null) ? string.Empty : compatibilityRange.Serialize());
		}

		// Token: 0x17001E7E RID: 7806
		// (get) Token: 0x06006B96 RID: 27542 RVA: 0x0032A9FC File Offset: 0x00328BFC
		public override string DisplayName
		{
			get
			{
				if (this.m_jobType == SPSolutionDeploymentJobType.Retract)
				{
					return SPResource.GetString("SolutionRetractionTimerJobTitle", new object[] { this.SolutionName });
				}
				return SPResource.GetString("SolutionDeploymentTimerJobTitle", new object[] { this.SolutionName });
			}
		}

		// Token: 0x17001E7F RID: 7807
		// (get) Token: 0x06006B97 RID: 27543 RVA: 0x0032AA49 File Offset: 0x00328C49
		public override string Description
		{
			get
			{
				return SPResource.GetString("SolutionDeploymentJobDescription", new object[0]);
			}
		}

		// Token: 0x17001E80 RID: 7808
		// (get) Token: 0x06006B98 RID: 27544 RVA: 0x0032AA5B File Offset: 0x00328C5B
		public string SolutionName
		{
			get
			{
				return this.m_SolutionName;
			}
		}

		// Token: 0x17001E81 RID: 7809
		// (get) Token: 0x06006B99 RID: 27545 RVA: 0x0032AA63 File Offset: 0x00328C63
		public Collection<SPWebApplication> WebApplications
		{
			get
			{
				return this.m_WebApplications;
			}
		}

		// Token: 0x17001E82 RID: 7810
		// (get) Token: 0x06006B9A RID: 27546 RVA: 0x0032AA6B File Offset: 0x00328C6B
		// (set) Token: 0x06006B9B RID: 27547 RVA: 0x0032AA73 File Offset: 0x00328C73
		public uint LocaleId
		{
			get
			{
				return this.m_Lcid;
			}
			set
			{
				this.m_Lcid = value;
			}
		}

		// Token: 0x17001E83 RID: 7811
		// (get) Token: 0x06006B9C RID: 27548 RVA: 0x0032AA7C File Offset: 0x00328C7C
		// (set) Token: 0x06006B9D RID: 27549 RVA: 0x0032AA84 File Offset: 0x00328C84
		public SPSolutionDeploymentJobType DeploymentType
		{
			get
			{
				return this.m_jobType;
			}
			set
			{
				this.m_jobType = value;
			}
		}

		// Token: 0x17001E84 RID: 7812
		// (get) Token: 0x06006B9E RID: 27550 RVA: 0x0032AA8D File Offset: 0x00328C8D
		internal string DeploymentTypeDescription
		{
			get
			{
				return this.s_DeploymentTypeDescription[(int)this.DeploymentType];
			}
		}

		// Token: 0x17001E85 RID: 7813
		// (get) Token: 0x06006B9F RID: 27551 RVA: 0x0032AA9C File Offset: 0x00328C9C
		// (set) Token: 0x06006BA0 RID: 27552 RVA: 0x0032AAA4 File Offset: 0x00328CA4
		public bool ForceDeployment
		{
			get
			{
				return this.m_force;
			}
			set
			{
				this.m_force = value;
			}
		}

		// Token: 0x17001E86 RID: 7814
		// (get) Token: 0x06006BA1 RID: 27553 RVA: 0x0032AAAD File Offset: 0x00328CAD
		// (set) Token: 0x06006BA2 RID: 27554 RVA: 0x0032AAB5 File Offset: 0x00328CB5
		public bool GlobalInstallDlls
		{
			get
			{
				return this.m_globalInstallDlls;
			}
			set
			{
				this.m_globalInstallDlls = value;
			}
		}

		// Token: 0x17001E87 RID: 7815
		// (get) Token: 0x06006BA3 RID: 27555 RVA: 0x0032AAC0 File Offset: 0x00328CC0
		private string EncryptionString
		{
			get
			{
				return string.Concat(new string[]
				{
					this.SolutionName,
					"-",
					this.LocaleId.ToString(NumberFormatInfo.InvariantInfo),
					"-",
					base.Id.ToString()
				});
			}
		}

		// Token: 0x06006BA4 RID: 27556 RVA: 0x0032AB20 File Offset: 0x00328D20
		public override void Update()
		{
			if (!base.WasCreated)
			{
				string text = this.Name + "-" + base.Id.ToString();
				if (text.Length > SPConstants.PersistedObjectNameMaxLength)
				{
					text = text.Substring(0, SPConstants.PersistedObjectNameMaxLength - 1);
				}
				this.m_EncryptedId = new SPEncryptedString(this.Name + "-" + base.Id.ToString(), this);
				this.m_EncryptedId.UpdateSecureStringValue(SPSecureString.FromString(this.EncryptionString));
			}
			try
			{
				base.Update();
				if (this.DeploymentType == SPSolutionDeploymentJobType.Retract)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMRETRACT);
				}
				else if (this.DeploymentType == SPSolutionDeploymentJobType.Deploy)
				{
					if (this.WebApplications.Count == 0)
					{
						SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMDEPLOYFARM);
					}
					else if (base.Farm.Solutions[this.m_SolutionName].IsWebPartPackage)
					{
						if (this.GlobalInstallDlls)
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
				}
			}
			catch
			{
				if (!base.WasCreated)
				{
					ULS.SendTraceTag(947548472U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { "Solution Deployment : Error - SPSolutionDeploymentJobDefintion update failed.Deleting encrypted object" });
					if (this.m_EncryptedId != null)
					{
						this.m_EncryptedId.Delete();
					}
				}
				throw;
			}
		}

		// Token: 0x06006BA5 RID: 27557 RVA: 0x0032ACA0 File Offset: 0x00328EA0
		public override void Delete()
		{
			ULS.SendTraceTag(947217263U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : SPSolutionDeploymentJobDefintion {0} being deleted.", new object[] { this.Name });
			foreach (SPServer spserver in base.Farm.Servers)
			{
				SPSolutionDeploymentJobDefinition.SolutionDeploymentJobLock solutionDeploymentJobLock;
				if ((solutionDeploymentJobLock = (SPSolutionDeploymentJobDefinition.SolutionDeploymentJobLock)base.Farm.GetObject("Solution Deployment Job Lock", SPServer.Local.Id, typeof(SPSolutionDeploymentJobDefinition.SolutionDeploymentJobLock))) != null && solutionDeploymentJobLock.JobId == base.Id)
				{
					ULS.SendTraceTag(947217264U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deployment job lock for server {0} is still present for this job. Deleting it", new object[] { spserver.Name });
					solutionDeploymentJobLock.Delete();
				}
			}
			base.Delete();
			if (this.m_EncryptedId != null)
			{
				ULS.SendTraceTag(947217265U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : SPSolutionDeploymentJobDefintion encrypted object {0} being deleted.", new object[] { this.m_EncryptedId.Name });
				this.m_EncryptedId.Delete();
				this.m_EncryptedId = null;
			}
		}

		// Token: 0x06006BA6 RID: 27558 RVA: 0x0032ADE0 File Offset: 0x00328FE0
		internal static bool Exists(string solutionName, Guid solutionId, uint lcid, SPFarm farm)
		{
			return SPSolutionDeploymentJobDefinition.RetrieveJob(solutionName, solutionId, lcid, farm) != null;
		}

		// Token: 0x06006BA7 RID: 27559 RVA: 0x0032ADF4 File Offset: 0x00328FF4
		internal static SPSolutionDeploymentJobDefinition RetrieveJob(string solutionName, Guid solutionId, uint lcid, SPFarm farm)
		{
			SPService timerService = farm.TimerService;
			SPSolutionDeploymentJobDefinition value = timerService.JobDefinitions.GetValue<SPSolutionDeploymentJobDefinition>(SPSolutionDeploymentJobDefinition.GenerateJobName(solutionName, solutionId, lcid));
			if (value != null && value.SolutionName == solutionName)
			{
				return value;
			}
			return null;
		}

		// Token: 0x17001E88 RID: 7816
		// (get) Token: 0x06006BA8 RID: 27560 RVA: 0x0032AE38 File Offset: 0x00329038
		internal SPRunningJobStatus JobStatus
		{
			get
			{
				SPRunningJobStatus sprunningJobStatus = SPRunningJobStatus.Scheduled;
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				SPService spservice = (SPService)base.Parent;
				SPRunningJobCollection runningJobs = spservice.RunningJobs;
				foreach (object obj in runningJobs)
				{
					SPRunningJob sprunningJob = (SPRunningJob)obj;
					if (sprunningJob.JobDefinitionId.Equals(base.Id))
					{
						switch (sprunningJob.Status)
						{
						case SPRunningJobStatus.Initialized:
							flag2 = true;
							break;
						case SPRunningJobStatus.Succeeded:
							flag3 = true;
							break;
						case SPRunningJobStatus.Failed:
						case SPRunningJobStatus.Aborted:
							flag = true;
							break;
						}
					}
					if (flag2)
					{
						break;
					}
				}
				if (flag2)
				{
					sprunningJobStatus = SPRunningJobStatus.Initialized;
				}
				else if (flag)
				{
					sprunningJobStatus = SPRunningJobStatus.Failed;
				}
				else if (flag3)
				{
					sprunningJobStatus = SPRunningJobStatus.Succeeded;
				}
				return sprunningJobStatus;
			}
		}

		// Token: 0x06006BA9 RID: 27561 RVA: 0x0032AF10 File Offset: 0x00329110
		internal bool AnotherSolutionDeploymentJobRunning(out string runningJobSolutionName)
		{
			runningJobSolutionName = string.Empty;
			SPRunningJobCollection runningJobs = base.Service.RunningJobs;
			foreach (object obj in runningJobs)
			{
				SPRunningJob sprunningJob = (SPRunningJob)obj;
				SPSolutionDeploymentJobDefinition spsolutionDeploymentJobDefinition = sprunningJob.JobDefinition as SPSolutionDeploymentJobDefinition;
				if (spsolutionDeploymentJobDefinition != null && !sprunningJob.JobDefinitionId.Equals(base.Id) && sprunningJob.Status == SPRunningJobStatus.Initialized)
				{
					runningJobSolutionName = spsolutionDeploymentJobDefinition.SolutionName;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06006BAA RID: 27562 RVA: 0x0032AFBC File Offset: 0x003291BC
		internal static void ReleaseDeploymentJobLock(SPServer server)
		{
			ULS.SendTraceTag(947217266U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Releasing Solution deployment job lock for server {0}", new object[] { server.Name });
			SPSolutionDeploymentJobDefinition.SolutionDeploymentJobLock solutionDeploymentJobLock = (SPSolutionDeploymentJobDefinition.SolutionDeploymentJobLock)server.Farm.GetObject("Solution Deployment Job Lock", server.Id, typeof(SPSolutionDeploymentJobDefinition.SolutionDeploymentJobLock));
			if (solutionDeploymentJobLock != null)
			{
				SPJobDefinition spjobDefinition = (SPJobDefinition)server.Farm.GetObject(solutionDeploymentJobLock.JobId);
				ULS.SendTraceTag(947217267U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Forcibly deleting deployment job lock for server {0}. Currently LOCKED by job '{1}' with Id {2}", new object[]
				{
					SPServer.Local.Name,
					(spjobDefinition == null) ? "Deleted job" : spjobDefinition.Name,
					solutionDeploymentJobLock.Id.ToString()
				});
				solutionDeploymentJobLock.Delete();
				return;
			}
			ULS.SendTraceTag(947217268U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Solution deployment job lock NOT FOUND for this server");
		}

		// Token: 0x06006BAB RID: 27563 RVA: 0x0032B0B0 File Offset: 0x003292B0
		private static string GenerateJobName(string solutionName, Guid solutionId, uint lcid)
		{
			return "solution-deployment-" + ((solutionName.Length < 50 || solutionId == Guid.Empty) ? solutionName : (solutionName.Substring(0, 25) + "-" + solutionId.ToString("D"))) + "-" + lcid.ToString(NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06006BAC RID: 27564 RVA: 0x0032B114 File Offset: 0x00329314
		private bool AcquireLock()
		{
			bool flag;
			for (;;)
			{
				SPSolutionDeploymentJobDefinition.SolutionDeploymentJobLock solutionDeploymentJobLock = new SPSolutionDeploymentJobDefinition.SolutionDeploymentJobLock("Solution Deployment Job Lock", SPServer.Local, base.Id);
				ULS.SendTraceTag(947217269U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Acquiring deployment job lock for server {0} for job {1} with id {2}.", new object[]
				{
					SPServer.Local.Name,
					this.Name,
					base.Id.ToString()
				});
				try
				{
					solutionDeploymentJobLock.Update();
					ULS.SendTraceTag(947217270U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Successfull ACQUIRED deployment job lock for server {0} for job {1} with id {2}.", new object[]
					{
						SPServer.Local.Name,
						this.Name,
						base.Id.ToString()
					});
					flag = true;
					break;
				}
				catch (SPDuplicateObjectException)
				{
					ULS.SendTraceTag(947217271U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : DuplicateObjectException : Deployment job lock for server {0} for job {1}.", new object[]
					{
						SPServer.Local.Name,
						this.Name
					});
					solutionDeploymentJobLock = (SPSolutionDeploymentJobDefinition.SolutionDeploymentJobLock)base.Farm.GetObject("Solution Deployment Job Lock", SPServer.Local.Id, typeof(SPSolutionDeploymentJobDefinition.SolutionDeploymentJobLock));
					if (solutionDeploymentJobLock != null)
					{
						if (solutionDeploymentJobLock.JobId == base.Id)
						{
							ULS.SendTraceTag(947217272U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deployment job lock for server {0} for job {1} with id {2} already EXISTS", new object[]
							{
								SPServer.Local.Name,
								this.Name,
								base.Id.ToString()
							});
							flag = true;
							break;
						}
						SPJobDefinition spjobDefinition = (SPJobDefinition)base.Farm.GetObject(solutionDeploymentJobLock.JobId);
						if (!(spjobDefinition == null))
						{
							ULS.SendTraceTag(947217274U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deployment job LOCKED for server {0} by job {1} with id {2}.", new object[]
							{
								SPServer.Local.Name,
								spjobDefinition.Name,
								base.Id.ToString()
							});
							flag = false;
							break;
						}
						ULS.SendTraceTag(947217273U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deployment job LOCKED for server {0} by non-existant job {1}. Deleting the object.", new object[]
						{
							SPServer.Local.Name,
							solutionDeploymentJobLock.JobId.ToString()
						});
						solutionDeploymentJobLock.Delete();
					}
					else
					{
						ULS.SendTraceTag(947217456U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deployment job lock is null after duplicate object exception.Trying again to acquire solution deployment job for job {0} with id {1}", new object[]
						{
							this.Name,
							base.Id.ToString()
						});
					}
				}
				ULS.SendTraceTag(947217457U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Trying again to acquire deployment job lock for job {0} with id {1}", new object[]
				{
					this.Name,
					base.Id.ToString()
				});
			}
			return flag;
		}

		// Token: 0x06006BAD RID: 27565 RVA: 0x0032B430 File Offset: 0x00329630
		private void ReleaseLock()
		{
			SPSolutionDeploymentJobDefinition.SolutionDeploymentJobLock solutionDeploymentJobLock = (SPSolutionDeploymentJobDefinition.SolutionDeploymentJobLock)base.Farm.GetObject("Solution Deployment Job Lock", SPServer.Local.Id, typeof(SPSolutionDeploymentJobDefinition.SolutionDeploymentJobLock));
			if (solutionDeploymentJobLock != null && solutionDeploymentJobLock.JobId == base.Id)
			{
				ULS.SendTraceTag(947217458U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Releasing the deployment job lock for server {0} for job {1} with id {2}", new object[]
				{
					SPServer.Local.Name,
					this.Name,
					base.Id.ToString()
				});
				solutionDeploymentJobLock.Delete();
			}
		}

		// Token: 0x06006BAE RID: 27566 RVA: 0x0032B4D4 File Offset: 0x003296D4
		private StringCollection StopApplicationPools()
		{
			if (this.m_WebApplications.Count > 0)
			{
				return SPSolutionDeploymentJobDefinition.StopWebApplications(this.m_WebApplications);
			}
			return SPSolutionDeploymentJobDefinition.StopWebServices();
		}

		// Token: 0x06006BAF RID: 27567 RVA: 0x0032B4F5 File Offset: 0x003296F5
		private void RecycleApplicationPools()
		{
			if (this.m_WebApplications.Count > 0)
			{
				SPSolutionDeploymentJobDefinition.RecycleWebApplications(this.m_WebApplications);
				return;
			}
			SPSolutionDeploymentJobDefinition.RecycleWebServices();
		}

		// Token: 0x06006BB0 RID: 27568 RVA: 0x0032B518 File Offset: 0x00329718
		private static void RecycleApplicationPools(StringCollection appPoolIds)
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			foreach (string text in appPoolIds)
			{
				try
				{
					using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(text))
					{
						if (!spiisApplicationPool.Exists)
						{
							ULS.SendTraceTag(947217459U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Application pool {0} does not exist to recycle", new object[] { text });
						}
						else
						{
							ULS.SendTraceTag(947217460U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Checking state for application pool {0}", new object[] { text });
							SPIisApplicationPool.SPIisApplicationPoolState state = spiisApplicationPool.State;
							if (state == SPIisApplicationPool.SPIisApplicationPoolState.Starting || state == SPIisApplicationPool.SPIisApplicationPoolState.Started)
							{
								ULS.SendTraceTag(947217461U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Application pool {0} has been started. Need to recycle it.", new object[] { text });
								try
								{
									ULS.SendTraceTag(947217462U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Recycling application pool {0}", new object[] { text });
									if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
									{
										bool flag = spiisApplicationPool.Recycle();
									}
									else
									{
										try
										{
											bool flag = administrationOperation.DoRecycleIisApplicationPool(text);
										}
										catch (RemotingException)
										{
											throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
										}
									}
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(947548473U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error recycling application pool {0}. Exception Information : {1}", new object[] { text, ex.Message });
								}
							}
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(947548513U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error getting state of application pool during recycling {0}. Exception  : {1}", new object[] { text, ex2.Message });
					ULS.SendTraceTag(947217465U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Stack trace for app-pool error  : {0}. Continuing with other app pools", new object[] { ex2.StackTrace });
				}
			}
		}

		// Token: 0x06006BB1 RID: 27569 RVA: 0x0032B778 File Offset: 0x00329978
		private static StringCollection StopApplicationPools(StringCollection appPoolIds)
		{
			StringCollection stringCollection = new StringCollection();
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			foreach (string text in appPoolIds)
			{
				ULS.SendTraceTag(947217505U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Trying to stop Application pool {0}", new object[] { text });
				try
				{
					using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(text))
					{
						if (!spiisApplicationPool.Exists)
						{
							ULS.SendTraceTag(947217506U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Application pool {0} does not exist", new object[] { text });
						}
						else
						{
							int i = 0;
							while (i < 5)
							{
								ULS.SendTraceTag(947217507U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Checking state for application pool {0}", new object[] { text });
								SPIisApplicationPool.SPIisApplicationPoolState state = spiisApplicationPool.State;
								if (state == SPIisApplicationPool.SPIisApplicationPoolState.Stopping)
								{
									Thread.Sleep((i + 1) * 1000);
									i++;
								}
								else
								{
									if (state == SPIisApplicationPool.SPIisApplicationPoolState.Stopped)
									{
										stringCollection.Add(text);
										break;
									}
									ULS.SendTraceTag(947217508U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Application pool {0} has been started. Need to stop it.", new object[] { text });
									for (int j = 0; j < 3; j++)
									{
										try
										{
											ULS.SendTraceTag(947217509U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Stopping application pool {0}", new object[] { text });
											bool flag = false;
											if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
											{
												flag = spiisApplicationPool.Stop(60000);
											}
											else
											{
												try
												{
													flag = administrationOperation.DoStopIisApplicationPool(text);
												}
												catch (RemotingException)
												{
													throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
												}
											}
											if (flag)
											{
												ULS.SendTraceTag(525091654U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Stopped application pool {0}", new object[] { text });
												stringCollection.Add(text);
												break;
											}
											ULS.SendTraceTag(525091655U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Error stopping application pool {0}. Will retry.", new object[] { text });
										}
										catch (Exception ex)
										{
											if (j >= 2)
											{
												ULS.SendTraceTag(947548514U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error stopping application pool {0}. Giving up. Exception Information : {1}", new object[] { text, ex.Message });
												throw;
											}
											ULS.SendTraceTag(2364313U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error stopping application pool {0}. Will retry. Exception Information : {1}", new object[] { text, ex.Message });
											Thread.Sleep(60000);
										}
									}
									break;
								}
							}
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(947548515U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error getting state of application pool when stopping {0}. Exception  : {1}", new object[] { text, ex2.Message });
					ULS.SendTraceTag(947217512U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Stack trace for app-pool error  : {0}. Continuing with other app pools", new object[] { ex2.StackTrace });
				}
			}
			return stringCollection;
		}

		// Token: 0x06006BB2 RID: 27570 RVA: 0x0032BAF0 File Offset: 0x00329CF0
		private static StringCollection ApplicationPoolsWebApps(Collection<SPWebApplication> webApplications)
		{
			StringCollection stringCollection = new StringCollection();
			foreach (SPWebApplication spwebApplication in webApplications)
			{
				if (!SPSolution.IsWebApplicationReady(spwebApplication))
				{
					ULS.SendTraceTag(947217513U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Web Application {0} is not extended for stopping app pool", new object[] { spwebApplication.GetResponseUri(SPUrlZone.Default).ToString() });
				}
				else
				{
					string name = spwebApplication.ApplicationPool.Name;
					if (!stringCollection.Contains(name))
					{
						ULS.SendTraceTag(947217514U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Adding {0} to the list of app pools to stop", new object[] { name });
						stringCollection.Add(name);
					}
				}
			}
			return stringCollection;
		}

		// Token: 0x06006BB3 RID: 27571 RVA: 0x0032BBBC File Offset: 0x00329DBC
		private static StringCollection ApplicationPoolsWebService(SPWebService svc)
		{
			Collection<SPWebApplication> collection = new Collection<SPWebApplication>();
			foreach (SPWebApplication spwebApplication in svc.WebApplications)
			{
				collection.Add(spwebApplication);
			}
			return SPSolutionDeploymentJobDefinition.ApplicationPoolsWebApps(collection);
		}

		// Token: 0x06006BB4 RID: 27572 RVA: 0x0032BC18 File Offset: 0x00329E18
		private static StringCollection ApplicationPoolsAllWebServices()
		{
			StringCollection stringCollection = new StringCollection();
			SPServiceInstance spserviceInstance = SPWebServiceInstance.LocalContent;
			if (spserviceInstance != null && spserviceInstance.Status == SPObjectStatus.Online)
			{
				ULS.SendTraceTag(946109029U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Gathering content app pools");
				stringCollection = SPSolutionDeploymentJobDefinition.ApplicationPoolsWebService(SPWebService.ContentService);
			}
			spserviceInstance = SPWebServiceInstance.LocalAdministration;
			if (spserviceInstance != null && spserviceInstance.Status == SPObjectStatus.Online)
			{
				ULS.SendTraceTag(947548516U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment :Gathering admin app pools");
				StringCollection stringCollection2 = SPSolutionDeploymentJobDefinition.ApplicationPoolsWebService(SPWebService.AdministrationService);
				foreach (string text in stringCollection2)
				{
					if (!stringCollection.Contains(text))
					{
						stringCollection.Add(text);
					}
				}
			}
			return stringCollection;
		}

		// Token: 0x06006BB5 RID: 27573 RVA: 0x0032BCF0 File Offset: 0x00329EF0
		internal static StringCollection StopWebApplications(Collection<SPWebApplication> webApplications)
		{
			StringCollection stringCollection = SPSolutionDeploymentJobDefinition.ApplicationPoolsWebApps(webApplications);
			return SPSolutionDeploymentJobDefinition.StopApplicationPools(stringCollection);
		}

		// Token: 0x06006BB6 RID: 27574 RVA: 0x0032BD0C File Offset: 0x00329F0C
		internal static void RecycleWebApplications(Collection<SPWebApplication> webApplications)
		{
			StringCollection stringCollection = SPSolutionDeploymentJobDefinition.ApplicationPoolsWebApps(webApplications);
			SPSolutionDeploymentJobDefinition.RecycleApplicationPools(stringCollection);
		}

		// Token: 0x06006BB7 RID: 27575 RVA: 0x0032BD28 File Offset: 0x00329F28
		internal static StringCollection StopWebServices()
		{
			StringCollection stringCollection = SPSolutionDeploymentJobDefinition.ApplicationPoolsAllWebServices();
			return SPSolutionDeploymentJobDefinition.StopApplicationPools(stringCollection);
		}

		// Token: 0x06006BB8 RID: 27576 RVA: 0x0032BD44 File Offset: 0x00329F44
		internal static void RecycleWebServices()
		{
			StringCollection stringCollection = SPSolutionDeploymentJobDefinition.ApplicationPoolsAllWebServices();
			SPSolutionDeploymentJobDefinition.RecycleApplicationPools(stringCollection);
		}

		// Token: 0x06006BB9 RID: 27577 RVA: 0x0032BD60 File Offset: 0x00329F60
		internal static void StartApplicationPools(StringCollection appPoolIds)
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			foreach (string text in appPoolIds)
			{
				ULS.SendTraceTag(947548517U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Starting application pool {0}", new object[] { text });
				try
				{
					using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(text))
					{
						if (!spiisApplicationPool.Exists)
						{
							ULS.SendTraceTag(573617240U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Application pool {0} doesn't exist", new object[] { text });
						}
						else
						{
							int i = 0;
							while (i < 5)
							{
								SPIisApplicationPool.SPIisApplicationPoolState state = spiisApplicationPool.State;
								ULS.SendTraceTag(573617239U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Checking state for application pool {0}, state is {1}", new object[] { text, state });
								if (state == SPIisApplicationPool.SPIisApplicationPoolState.Starting)
								{
									Thread.Sleep((i + 1) * 1000);
									i++;
								}
								else
								{
									if (state != SPIisApplicationPool.SPIisApplicationPoolState.Started)
									{
										ULS.SendTraceTag(573617238U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Application pool {0} has been stopped. Need to start it.", new object[] { text });
										for (int j = 0; j < 3; j++)
										{
											try
											{
												ULS.SendTraceTag(573617237U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Starting application pool {0}", new object[] { text });
												bool flag = false;
												if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
												{
													flag = SPIisApplicationPool.Start(text, 60000);
												}
												else
												{
													try
													{
														flag = administrationOperation.DoStartIisApplicationPool(text);
													}
													catch (RemotingException)
													{
														throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
													}
												}
												if (flag)
												{
													ULS.SendTraceTag(573617236U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Started application pool {0}", new object[] { text });
													break;
												}
												ULS.SendTraceTag(947548518U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Error starting application pool {0}. Will retry.", new object[] { text });
											}
											catch (Exception ex)
											{
												if (j >= 2)
												{
													ULS.SendTraceTag(573617235U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error starting application pool {0}. Giving up. Exception Info: {1}", new object[] { text, ex.Message });
													throw;
												}
												ULS.SendTraceTag(573617234U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error starting application pool {0}. Will retry. Exception Info: {1}", new object[] { text, ex.Message });
												Thread.Sleep(10000);
											}
										}
										break;
									}
									break;
								}
							}
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(947548519U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error starting application pool {0}. Exception Info : {1}", new object[] { text, ex2.Message });
				}
			}
		}

		// Token: 0x06006BBA RID: 27578 RVA: 0x0032C09C File Offset: 0x0032A29C
		private bool ShouldRunJobInServer(SPSolutionLanguagePack lp)
		{
			SPServerRole spserverRole = SPServer.LocalServerRole;
			if (base.Server != null)
			{
				spserverRole = base.Server.Role;
			}
			else if (SPServer.Local != null)
			{
				spserverRole = SPServer.Local.Role;
			}
			if (lp.DeploymentServerType != SPServerRole.Application)
			{
				return this.WebServiceInstancePresent();
			}
			if (!SPSolution.IsApplicationServer(spserverRole))
			{
				ULS.SendTraceTag(947217515U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Local server is not an app or single server. Job '{0}' not run in this server.", new object[] { this.Name });
				return false;
			}
			return true;
		}

		// Token: 0x06006BBB RID: 27579 RVA: 0x0032C128 File Offset: 0x0032A328
		private bool WebServiceInstancePresent()
		{
			SPServiceInstance spserviceInstance = SPWebServiceInstance.LocalContent;
			bool flag = spserviceInstance != null && spserviceInstance.Status == SPObjectStatus.Online;
			spserviceInstance = SPWebServiceInstance.LocalAdministration;
			bool flag2 = spserviceInstance != null && spserviceInstance.Status == SPObjectStatus.Online;
			ULS.SendTraceTag(947217516U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Checking for SharePoint Foundation service instances to run job {0}", new object[] { this.Name });
			if (!flag && !flag2)
			{
				ULS.SendTraceTag(947217517U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : The content and admin WebServices are not running in this server. Not running job {0}", new object[] { this.Name });
				return false;
			}
			int count = this.WebApplications.Count;
			if (count > 0)
			{
				for (int i = count - 1; i >= 0; i--)
				{
					SPWebApplication spwebApplication = this.m_WebApplications[i];
					if (!SPSolution.IsWebApplicationReady(spwebApplication))
					{
						ULS.SendTraceTag(947217518U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : This web application {0} is not ready or not extended. Removing it for timer job", new object[] { spwebApplication.GetResponseUri(SPUrlZone.Default).ToString() });
						this.m_WebApplications.RemoveAt(i);
					}
					else if (spwebApplication is SPAdministrationWebApplication)
					{
						if (!flag2)
						{
							ULS.SendTraceTag(947548520U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : The admin WebService is not running in this server. Removing web application {0} for timer job", new object[] { spwebApplication.GetResponseUri(SPUrlZone.Default).ToString() });
							this.m_WebApplications.RemoveAt(i);
						}
					}
					else if (!flag)
					{
						ULS.SendTraceTag(947548521U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : The content WebService is not running in this server. Removing web application {0} for timer job", new object[] { spwebApplication.GetResponseUri(SPUrlZone.Default).ToString() });
						this.m_WebApplications.RemoveAt(i);
					}
				}
				if (this.m_WebApplications.Count <= 0)
				{
					ULS.SendTraceTag(947217521U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : The server does not have the required WebService for any web applications. Not running job {0}", new object[] { this.Name });
					return false;
				}
			}
			return true;
		}

		// Token: 0x06006BBC RID: 27580 RVA: 0x0032C31A File Offset: 0x0032A51A
		private bool ShouldStopApplicationPools(SPSolutionLanguagePack lp)
		{
			if (lp.DeploymentServerType == SPServerRole.Application)
			{
				return false;
			}
			if (this.DeploymentType == SPSolutionDeploymentJobType.Deploy)
			{
				return this.ForceDeployment;
			}
			return this.DeploymentType != SPSolutionDeploymentJobType.Upgrade || lp.ResetModeOnUpgrade == SPSolutionPackage.SPResetOnUpgrade.StartStop;
		}

		// Token: 0x06006BBD RID: 27581 RVA: 0x0032C350 File Offset: 0x0032A550
		private bool ShouldRecycleApplicationPools(SPSolutionLanguagePack lp)
		{
			return lp.DeploymentServerType != SPServerRole.Application && ((lp.ResetWebServer && this.DeploymentType == SPSolutionDeploymentJobType.Deploy && !this.ForceDeployment && !lp.IsWebPartPackage) || (this.DeploymentType == SPSolutionDeploymentJobType.Upgrade && lp.ResetModeOnUpgrade == SPSolutionPackage.SPResetOnUpgrade.Recycle));
		}

		// Token: 0x06006BBE RID: 27582 RVA: 0x0032C3A0 File Offset: 0x0032A5A0
		public override void Execute(Guid targetInstanceId)
		{
			bool flag = true;
			bool flag2 = false;
			StringCollection stringCollection = null;
			if (this.m_EncryptedId == null || SPSecureString.ToString(this.m_EncryptedId.SecureStringValue) != this.EncryptionString)
			{
				ULS.SendTraceTag(947548522U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : The decryption of the encrypted job id failed for {0}", new object[] { this.Name });
				throw new SPException(SPResource.GetString("SolutionJobSecurityValidationFailed", new object[] { this.DisplayName }));
			}
			SPFarm spfarm = (SPFarm)base.Service.Parent;
			SPSolution spsolution = spfarm.Solutions[this.SolutionName];
			if (spsolution == null)
			{
				throw new SPException(SPResource.GetString("SolutionNotInStore", new object[] { this.SolutionName }));
			}
			SPSolutionLanguagePack spsolutionLanguagePack = spsolution.EnsureLanguagePack(this.LocaleId);
			try
			{
				if (this.ShouldRunJobInServer(spsolutionLanguagePack))
				{
					while (!this.AcquireLock())
					{
						Thread.Sleep(this.LOCK_RETRY_PERIOD);
					}
					flag2 = true;
					try
					{
						if (this.ShouldStopApplicationPools(spsolutionLanguagePack))
						{
							flag = false;
							stringCollection = this.StopApplicationPools();
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(947548523U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Exception stopping application pools {0}. Callstack : {1}", new object[] { ex.Message, ex.StackTrace });
						if (this.DeploymentType == SPSolutionDeploymentJobType.Retract)
						{
							spsolutionLanguagePack.SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFile, ex.Message, null, spfarm.Servers.Count);
						}
						else
						{
							spsolutionLanguagePack.SetOperationResult(SPSolutionOperationResult.DeploymentFailedFileCopy, ex.Message, null, spfarm.Servers.Count);
						}
						return;
					}
					List<int> list = new List<int>(spsolutionLanguagePack.CompatibilityLevels);
					list.Sort();
					if (this.DeploymentType == SPSolutionDeploymentJobType.Deploy)
					{
						spsolutionLanguagePack.DeployLocalCore(this.GlobalInstallDlls, (this.WebApplications.Count > 0) ? this.WebApplications : null, true, this.ForceDeployment, false, string.IsNullOrEmpty(this.m_strCompatibilityRange) ? new SPCompatibilityRange(list[0], list[list.Count - 1]) : new SPCompatibilityRange(this.m_strCompatibilityRange));
					}
					else if (this.DeploymentType == SPSolutionDeploymentJobType.Retract)
					{
						spsolutionLanguagePack.RetractLocalCore((this.WebApplications.Count > 0) ? this.WebApplications : null, true, string.IsNullOrEmpty(this.m_strCompatibilityRange) ? new SPCompatibilityRange(list[0], list[list.Count - 1]) : new SPCompatibilityRange(this.m_strCompatibilityRange));
					}
					else
					{
						spsolutionLanguagePack.UpgradeFilesInServer(true);
					}
				}
			}
			catch (Exception ex2)
			{
				flag = false;
				ULSEvent.eventULS6759.Send(SPResource.GetString("JobExecuteException", new object[]
				{
					"SPSolutionDeploymentJobDefinition",
					base.Id.ToString()
				}), ex2.Message);
				ULS.SendTraceTag(947217524U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Solution Deployment : Exception stack trace: {0}", new object[] { ex2.StackTrace });
				try
				{
					if (this.DeploymentType == SPSolutionDeploymentJobType.Retract)
					{
						spsolutionLanguagePack.SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFile, ex2.Message, null, SPFarm.Local.Servers.Count);
					}
					else
					{
						spsolutionLanguagePack.SetOperationResult(SPSolutionOperationResult.DeploymentFailedFileCopy, ex2.Message, null, SPFarm.Local.Servers.Count);
					}
				}
				catch
				{
					ULS.SendTraceTag(1701716U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Solution Deployment : Exception while handling exception; stack trace: {0}", new object[] { ex2.StackTrace });
				}
			}
			finally
			{
				if (stringCollection != null)
				{
					try
					{
						SPSolutionDeploymentJobDefinition.StartApplicationPools(stringCollection);
						goto IL_03CE;
					}
					catch
					{
						goto IL_03CE;
					}
				}
				if (flag)
				{
					try
					{
						if (this.ShouldRecycleApplicationPools(spsolutionLanguagePack))
						{
							this.RecycleApplicationPools();
						}
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(947548524U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error recycling application pools", new object[] { ex3.Message });
					}
				}
				IL_03CE:
				if (flag2)
				{
					this.ReleaseLock();
				}
			}
		}

		// Token: 0x04003F58 RID: 16216
		private const string JobName = "solution-deployment";

		// Token: 0x04003F59 RID: 16217
		private const string m_LockName = "Solution Deployment Job Lock";

		// Token: 0x04003F5A RID: 16218
		[Persisted]
		private string m_SolutionName = string.Empty;

		// Token: 0x04003F5B RID: 16219
		[Persisted]
		private string m_strCompatibilityRange = string.Empty;

		// Token: 0x04003F5C RID: 16220
		[Persisted]
		private Collection<SPWebApplication> m_WebApplications = new Collection<SPWebApplication>();

		// Token: 0x04003F5D RID: 16221
		[Persisted]
		private uint m_Lcid;

		// Token: 0x04003F5E RID: 16222
		[Persisted]
		private SPSolutionDeploymentJobType m_jobType;

		// Token: 0x04003F5F RID: 16223
		[Persisted]
		private bool m_globalInstallDlls;

		// Token: 0x04003F60 RID: 16224
		[Persisted]
		private bool m_force;

		// Token: 0x04003F61 RID: 16225
		[Persisted]
		private SPEncryptedString m_EncryptedId;

		// Token: 0x04003F62 RID: 16226
		private string[] s_DeploymentTypeDescription = new string[] { "Deployment", "Retraction", "Upgrade" };

		// Token: 0x04003F63 RID: 16227
		private int LOCK_RETRY_PERIOD = 60000;

		// Token: 0x02000A07 RID: 2567
		[Guid("C3581D2E-ED66-4ade-877F-D16DAC6B1CF6")]
		internal class SolutionDeploymentJobLock : SPPersistedObject
		{
			// Token: 0x17001E89 RID: 7817
			// (get) Token: 0x06006BBF RID: 27583 RVA: 0x0032C81C File Offset: 0x0032AA1C
			// (set) Token: 0x06006BC0 RID: 27584 RVA: 0x0032C824 File Offset: 0x0032AA24
			internal Guid JobId
			{
				get
				{
					return this.m_jobid;
				}
				set
				{
					this.m_jobid = value;
				}
			}

			// Token: 0x06006BC1 RID: 27585 RVA: 0x0032C82D File Offset: 0x0032AA2D
			public SolutionDeploymentJobLock()
			{
			}

			// Token: 0x06006BC2 RID: 27586 RVA: 0x0032C840 File Offset: 0x0032AA40
			internal SolutionDeploymentJobLock(string name, SPServer parent, Guid jobid)
				: base(name, parent)
			{
				this.m_jobid = jobid;
			}

			// Token: 0x04003F64 RID: 16228
			[Persisted]
			private Guid m_jobid = Guid.Empty;
		}
	}
}
