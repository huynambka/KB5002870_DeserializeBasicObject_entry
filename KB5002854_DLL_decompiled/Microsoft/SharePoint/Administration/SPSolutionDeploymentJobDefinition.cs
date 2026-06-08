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

namespace Microsoft.SharePoint.Administration;

[Guid("6D23A2DF-C01F-4228-B32A-7E2EDFDD4D30")]
internal sealed class SPSolutionDeploymentJobDefinition : SPAdministrationServiceJobDefinition
{
	[Guid("C3581D2E-ED66-4ade-877F-D16DAC6B1CF6")]
	internal class SolutionDeploymentJobLock : SPPersistedObject
	{
		[Persisted]
		private Guid m_jobid = Guid.Empty;

		internal Guid JobId
		{
			get
			{
				return m_jobid;
			}
			set
			{
				m_jobid = value;
			}
		}

		public SolutionDeploymentJobLock()
		{
		}

		internal SolutionDeploymentJobLock(string name, SPServer parent, Guid jobid)
			: base(name, parent)
		{
			m_jobid = jobid;
		}
	}

	private const string JobName = "solution-deployment";

	private const string m_LockName = "Solution Deployment Job Lock";

	[Persisted]
	private string m_SolutionName = string.Empty;

	[Persisted]
	private string m_strCompatibilityRange = string.Empty;

	[Persisted]
	private Collection<SPWebApplication> m_WebApplications = new Collection<SPWebApplication>();

	[Persisted]
	private uint m_Lcid;

	[Persisted]
	private SPSolutionDeploymentJobType m_jobType;

	[Persisted]
	private bool m_globalInstallDlls;

	[Persisted]
	private bool m_force;

	[Persisted]
	private SPEncryptedString m_EncryptedId;

	private string[] s_DeploymentTypeDescription = new string[3] { "Deployment", "Retraction", "Upgrade" };

	private int LOCK_RETRY_PERIOD = 60000;

	public override string DisplayName
	{
		get
		{
			if (m_jobType == SPSolutionDeploymentJobType.Retract)
			{
				return SPResource.GetString("SolutionRetractionTimerJobTitle", SolutionName);
			}
			return SPResource.GetString("SolutionDeploymentTimerJobTitle", SolutionName);
		}
	}

	public override string Description => SPResource.GetString("SolutionDeploymentJobDescription");

	public string SolutionName => m_SolutionName;

	public Collection<SPWebApplication> WebApplications => m_WebApplications;

	public uint LocaleId
	{
		get
		{
			return m_Lcid;
		}
		set
		{
			m_Lcid = value;
		}
	}

	public SPSolutionDeploymentJobType DeploymentType
	{
		get
		{
			return m_jobType;
		}
		set
		{
			m_jobType = value;
		}
	}

	internal string DeploymentTypeDescription => s_DeploymentTypeDescription[(int)DeploymentType];

	public bool ForceDeployment
	{
		get
		{
			return m_force;
		}
		set
		{
			m_force = value;
		}
	}

	public bool GlobalInstallDlls
	{
		get
		{
			return m_globalInstallDlls;
		}
		set
		{
			m_globalInstallDlls = value;
		}
	}

	private string EncryptionString => SolutionName + "-" + LocaleId.ToString(NumberFormatInfo.InvariantInfo) + "-" + base.Id.ToString();

	internal SPRunningJobStatus JobStatus
	{
		get
		{
			SPRunningJobStatus result = SPRunningJobStatus.Scheduled;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			SPService sPService = (SPService)base.Parent;
			SPRunningJobCollection runningJobs = sPService.RunningJobs;
			foreach (SPRunningJob item in runningJobs)
			{
				if (item.JobDefinitionId.Equals(base.Id))
				{
					switch (item.Status)
					{
					case SPRunningJobStatus.Initialized:
						flag2 = true;
						break;
					case SPRunningJobStatus.Failed:
					case SPRunningJobStatus.Aborted:
						flag = true;
						break;
					case SPRunningJobStatus.Succeeded:
						flag3 = true;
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
				result = SPRunningJobStatus.Initialized;
			}
			else if (flag)
			{
				result = SPRunningJobStatus.Failed;
			}
			else if (flag3)
			{
				result = SPRunningJobStatus.Succeeded;
			}
			return result;
		}
	}

	public SPSolutionDeploymentJobDefinition()
	{
	}

	public SPSolutionDeploymentJobDefinition(string solutionName, Guid solutionId, uint lcid, SPTimerService service, SPCompatibilityRange compatibilityRange = null)
		: base(GenerateJobName(solutionName, solutionId, lcid), service, null, SPJobLockType.None)
	{
		m_SolutionName = solutionName;
		m_strCompatibilityRange = ((compatibilityRange == null) ? string.Empty : compatibilityRange.Serialize());
	}

	public override void Update()
	{
		if (!base.WasCreated)
		{
			string text = Name + "-" + base.Id.ToString();
			if (text.Length > SPConstants.PersistedObjectNameMaxLength)
			{
				text = text.Substring(0, SPConstants.PersistedObjectNameMaxLength - 1);
			}
			m_EncryptedId = new SPEncryptedString(Name + "-" + base.Id.ToString(), this);
			m_EncryptedId.UpdateSecureStringValue(SPSecureString.FromString(EncryptionString));
		}
		try
		{
			base.Update();
			if (DeploymentType == SPSolutionDeploymentJobType.Retract)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMRETRACT);
			}
			else
			{
				if (DeploymentType != SPSolutionDeploymentJobType.Deploy)
				{
					return;
				}
				if (WebApplications.Count == 0)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMDEPLOYFARM);
				}
				else if (base.Farm.Solutions[m_SolutionName].IsWebPartPackage)
				{
					if (GlobalInstallDlls)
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
				ULS.SendTraceTag(947548472u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", "Solution Deployment : Error - SPSolutionDeploymentJobDefintion update failed.Deleting encrypted object");
				if (m_EncryptedId != null)
				{
					m_EncryptedId.Delete();
				}
			}
			throw;
		}
	}

	public override void Delete()
	{
		ULS.SendTraceTag(947217263u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : SPSolutionDeploymentJobDefintion {0} being deleted.", Name);
		foreach (SPServer server in base.Farm.Servers)
		{
			SolutionDeploymentJobLock solutionDeploymentJobLock;
			if ((solutionDeploymentJobLock = (SolutionDeploymentJobLock)base.Farm.GetObject("Solution Deployment Job Lock", SPServer.Local.Id, typeof(SolutionDeploymentJobLock))) != null && solutionDeploymentJobLock.JobId == base.Id)
			{
				ULS.SendTraceTag(947217264u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deployment job lock for server {0} is still present for this job. Deleting it", server.Name);
				solutionDeploymentJobLock.Delete();
			}
		}
		base.Delete();
		if (m_EncryptedId != null)
		{
			ULS.SendTraceTag(947217265u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : SPSolutionDeploymentJobDefintion encrypted object {0} being deleted.", m_EncryptedId.Name);
			m_EncryptedId.Delete();
			m_EncryptedId = null;
		}
	}

	internal static bool Exists(string solutionName, Guid solutionId, uint lcid, SPFarm farm)
	{
		return RetrieveJob(solutionName, solutionId, lcid, farm) != null;
	}

	internal static SPSolutionDeploymentJobDefinition RetrieveJob(string solutionName, Guid solutionId, uint lcid, SPFarm farm)
	{
		SPService timerService = farm.TimerService;
		SPSolutionDeploymentJobDefinition value = timerService.JobDefinitions.GetValue<SPSolutionDeploymentJobDefinition>(GenerateJobName(solutionName, solutionId, lcid));
		if (value != null && value.SolutionName == solutionName)
		{
			return value;
		}
		return null;
	}

	internal bool AnotherSolutionDeploymentJobRunning(out string runningJobSolutionName)
	{
		runningJobSolutionName = string.Empty;
		SPRunningJobCollection runningJobs = base.Service.RunningJobs;
		foreach (SPRunningJob item in runningJobs)
		{
			SPSolutionDeploymentJobDefinition sPSolutionDeploymentJobDefinition = item.JobDefinition as SPSolutionDeploymentJobDefinition;
			if (sPSolutionDeploymentJobDefinition != null && !item.JobDefinitionId.Equals(base.Id) && item.Status == SPRunningJobStatus.Initialized)
			{
				runningJobSolutionName = sPSolutionDeploymentJobDefinition.SolutionName;
				return true;
			}
		}
		return false;
	}

	internal static void ReleaseDeploymentJobLock(SPServer server)
	{
		ULS.SendTraceTag(947217266u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Releasing Solution deployment job lock for server {0}", server.Name);
		SolutionDeploymentJobLock solutionDeploymentJobLock = (SolutionDeploymentJobLock)server.Farm.GetObject("Solution Deployment Job Lock", server.Id, typeof(SolutionDeploymentJobLock));
		if (solutionDeploymentJobLock != null)
		{
			SPJobDefinition sPJobDefinition = (SPJobDefinition)server.Farm.GetObject(solutionDeploymentJobLock.JobId);
			ULS.SendTraceTag(947217267u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Forcibly deleting deployment job lock for server {0}. Currently LOCKED by job '{1}' with Id {2}", SPServer.Local.Name, (sPJobDefinition == null) ? "Deleted job" : sPJobDefinition.Name, solutionDeploymentJobLock.Id.ToString());
			solutionDeploymentJobLock.Delete();
		}
		else
		{
			ULS.SendTraceTag(947217268u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Solution deployment job lock NOT FOUND for this server");
		}
	}

	private static string GenerateJobName(string solutionName, Guid solutionId, uint lcid)
	{
		return "solution-deployment-" + ((solutionName.Length < 50 || solutionId == Guid.Empty) ? solutionName : (solutionName.Substring(0, 25) + "-" + solutionId.ToString("D"))) + "-" + lcid.ToString(NumberFormatInfo.InvariantInfo);
	}

	private bool AcquireLock()
	{
		while (true)
		{
			SolutionDeploymentJobLock solutionDeploymentJobLock = new SolutionDeploymentJobLock("Solution Deployment Job Lock", SPServer.Local, base.Id);
			ULS.SendTraceTag(947217269u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Acquiring deployment job lock for server {0} for job {1} with id {2}.", SPServer.Local.Name, Name, base.Id.ToString());
			try
			{
				solutionDeploymentJobLock.Update();
				ULS.SendTraceTag(947217270u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Successfull ACQUIRED deployment job lock for server {0} for job {1} with id {2}.", SPServer.Local.Name, Name, base.Id.ToString());
				return true;
			}
			catch (SPDuplicateObjectException)
			{
				ULS.SendTraceTag(947217271u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : DuplicateObjectException : Deployment job lock for server {0} for job {1}.", SPServer.Local.Name, Name);
				solutionDeploymentJobLock = (SolutionDeploymentJobLock)base.Farm.GetObject("Solution Deployment Job Lock", SPServer.Local.Id, typeof(SolutionDeploymentJobLock));
				if (solutionDeploymentJobLock != null)
				{
					if (solutionDeploymentJobLock.JobId == base.Id)
					{
						ULS.SendTraceTag(947217272u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deployment job lock for server {0} for job {1} with id {2} already EXISTS", SPServer.Local.Name, Name, base.Id.ToString());
						return true;
					}
					SPJobDefinition sPJobDefinition = (SPJobDefinition)base.Farm.GetObject(solutionDeploymentJobLock.JobId);
					if (!(sPJobDefinition == null))
					{
						ULS.SendTraceTag(947217274u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deployment job LOCKED for server {0} by job {1} with id {2}.", SPServer.Local.Name, sPJobDefinition.Name, base.Id.ToString());
						return false;
					}
					ULS.SendTraceTag(947217273u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deployment job LOCKED for server {0} by non-existant job {1}. Deleting the object.", SPServer.Local.Name, solutionDeploymentJobLock.JobId.ToString());
					solutionDeploymentJobLock.Delete();
				}
				else
				{
					ULS.SendTraceTag(947217456u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Deployment job lock is null after duplicate object exception.Trying again to acquire solution deployment job for job {0} with id {1}", Name, base.Id.ToString());
				}
			}
			ULS.SendTraceTag(947217457u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Trying again to acquire deployment job lock for job {0} with id {1}", Name, base.Id.ToString());
		}
	}

	private void ReleaseLock()
	{
		SolutionDeploymentJobLock solutionDeploymentJobLock = (SolutionDeploymentJobLock)base.Farm.GetObject("Solution Deployment Job Lock", SPServer.Local.Id, typeof(SolutionDeploymentJobLock));
		if (solutionDeploymentJobLock != null && solutionDeploymentJobLock.JobId == base.Id)
		{
			ULS.SendTraceTag(947217458u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Releasing the deployment job lock for server {0} for job {1} with id {2}", SPServer.Local.Name, Name, base.Id.ToString());
			solutionDeploymentJobLock.Delete();
		}
	}

	private StringCollection StopApplicationPools()
	{
		if (m_WebApplications.Count > 0)
		{
			return StopWebApplications(m_WebApplications);
		}
		return StopWebServices();
	}

	private void RecycleApplicationPools()
	{
		if (m_WebApplications.Count > 0)
		{
			RecycleWebApplications(m_WebApplications);
		}
		else
		{
			RecycleWebServices();
		}
	}

	private static void RecycleApplicationPools(StringCollection appPoolIds)
	{
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		StringEnumerator enumerator = appPoolIds.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				try
				{
					using SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(current);
					if (!sPIisApplicationPool.Exists)
					{
						ULS.SendTraceTag(947217459u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Application pool {0} does not exist to recycle", current);
						continue;
					}
					ULS.SendTraceTag(947217460u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Checking state for application pool {0}", current);
					SPIisApplicationPool.SPIisApplicationPoolState state = sPIisApplicationPool.State;
					if (state != SPIisApplicationPool.SPIisApplicationPoolState.Starting && state != SPIisApplicationPool.SPIisApplicationPoolState.Started)
					{
						continue;
					}
					ULS.SendTraceTag(947217461u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Application pool {0} has been started. Need to recycle it.", current);
					try
					{
						ULS.SendTraceTag(947217462u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Recycling application pool {0}", current);
						bool flag = false;
						if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
						{
							flag = sPIisApplicationPool.Recycle();
							continue;
						}
						try
						{
							flag = administrationOperation.DoRecycleIisApplicationPool(current);
						}
						catch (RemotingException)
						{
							throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(947548473u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error recycling application pool {0}. Exception Information : {1}", current, ex2.Message);
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(947548513u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error getting state of application pool during recycling {0}. Exception  : {1}", current, ex3.Message);
					ULS.SendTraceTag(947217465u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Stack trace for app-pool error  : {0}. Continuing with other app pools", ex3.StackTrace);
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private static StringCollection StopApplicationPools(StringCollection appPoolIds)
	{
		StringCollection stringCollection = new StringCollection();
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		StringEnumerator enumerator = appPoolIds.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				ULS.SendTraceTag(947217505u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Trying to stop Application pool {0}", current);
				try
				{
					using SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(current);
					if (!sPIisApplicationPool.Exists)
					{
						ULS.SendTraceTag(947217506u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Application pool {0} does not exist", current);
						continue;
					}
					for (int i = 0; i < 5; i++)
					{
						ULS.SendTraceTag(947217507u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Checking state for application pool {0}", current);
						switch (sPIisApplicationPool.State)
						{
						case SPIisApplicationPool.SPIisApplicationPoolState.Stopping:
							break;
						case SPIisApplicationPool.SPIisApplicationPoolState.Stopped:
							stringCollection.Add(current);
							goto end_IL_0256;
						default:
						{
							ULS.SendTraceTag(947217508u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Application pool {0} has been started. Need to stop it.", current);
							for (int j = 0; j < 3; j++)
							{
								try
								{
									ULS.SendTraceTag(947217509u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Stopping application pool {0}", current);
									bool flag = false;
									if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
									{
										flag = sPIisApplicationPool.Stop(60000);
									}
									else
									{
										try
										{
											flag = administrationOperation.DoStopIisApplicationPool(current);
										}
										catch (RemotingException)
										{
											throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
										}
									}
									if (!flag)
									{
										ULS.SendTraceTag(525091655u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Error stopping application pool {0}. Will retry.", current);
										continue;
									}
									ULS.SendTraceTag(525091654u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Stopped application pool {0}", current);
									stringCollection.Add(current);
								}
								catch (Exception ex2)
								{
									if (j >= 2)
									{
										ULS.SendTraceTag(947548514u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error stopping application pool {0}. Giving up. Exception Information : {1}", current, ex2.Message);
										throw;
									}
									ULS.SendTraceTag(2364313u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error stopping application pool {0}. Will retry. Exception Information : {1}", current, ex2.Message);
									Thread.Sleep(60000);
									continue;
								}
								break;
							}
							goto end_IL_0256;
						}
						}
						Thread.Sleep((i + 1) * 1000);
						continue;
						end_IL_0256:
						break;
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(947548515u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error getting state of application pool when stopping {0}. Exception  : {1}", current, ex3.Message);
					ULS.SendTraceTag(947217512u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Stack trace for app-pool error  : {0}. Continuing with other app pools", ex3.StackTrace);
				}
			}
			return stringCollection;
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private static StringCollection ApplicationPoolsWebApps(Collection<SPWebApplication> webApplications)
	{
		StringCollection stringCollection = new StringCollection();
		foreach (SPWebApplication webApplication in webApplications)
		{
			if (!SPSolution.IsWebApplicationReady(webApplication))
			{
				ULS.SendTraceTag(947217513u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Web Application {0} is not extended for stopping app pool", webApplication.GetResponseUri(SPUrlZone.Default).ToString());
				continue;
			}
			string name = webApplication.ApplicationPool.Name;
			if (!stringCollection.Contains(name))
			{
				ULS.SendTraceTag(947217514u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Adding {0} to the list of app pools to stop", name);
				stringCollection.Add(name);
			}
		}
		return stringCollection;
	}

	private static StringCollection ApplicationPoolsWebService(SPWebService svc)
	{
		Collection<SPWebApplication> collection = new Collection<SPWebApplication>();
		foreach (SPWebApplication webApplication in svc.WebApplications)
		{
			collection.Add(webApplication);
		}
		return ApplicationPoolsWebApps(collection);
	}

	private static StringCollection ApplicationPoolsAllWebServices()
	{
		StringCollection stringCollection = new StringCollection();
		SPServiceInstance localContent = SPWebServiceInstance.LocalContent;
		if (localContent != null && localContent.Status == SPObjectStatus.Online)
		{
			ULS.SendTraceTag(946109029u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Gathering content app pools");
			stringCollection = ApplicationPoolsWebService(SPWebService.ContentService);
		}
		localContent = SPWebServiceInstance.LocalAdministration;
		if (localContent != null && localContent.Status == SPObjectStatus.Online)
		{
			ULS.SendTraceTag(947548516u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment :Gathering admin app pools");
			StringCollection stringCollection2 = ApplicationPoolsWebService(SPWebService.AdministrationService);
			StringEnumerator enumerator = stringCollection2.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					if (!stringCollection.Contains(current))
					{
						stringCollection.Add(current);
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		return stringCollection;
	}

	internal static StringCollection StopWebApplications(Collection<SPWebApplication> webApplications)
	{
		StringCollection appPoolIds = ApplicationPoolsWebApps(webApplications);
		return StopApplicationPools(appPoolIds);
	}

	internal static void RecycleWebApplications(Collection<SPWebApplication> webApplications)
	{
		StringCollection appPoolIds = ApplicationPoolsWebApps(webApplications);
		RecycleApplicationPools(appPoolIds);
	}

	internal static StringCollection StopWebServices()
	{
		StringCollection appPoolIds = ApplicationPoolsAllWebServices();
		return StopApplicationPools(appPoolIds);
	}

	internal static void RecycleWebServices()
	{
		StringCollection appPoolIds = ApplicationPoolsAllWebServices();
		RecycleApplicationPools(appPoolIds);
	}

	internal static void StartApplicationPools(StringCollection appPoolIds)
	{
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		StringEnumerator enumerator = appPoolIds.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				ULS.SendTraceTag(947548517u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Starting application pool {0}", current);
				try
				{
					using SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(current);
					if (!sPIisApplicationPool.Exists)
					{
						ULS.SendTraceTag(573617240u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Application pool {0} doesn't exist", current);
						continue;
					}
					for (int i = 0; i < 5; i++)
					{
						SPIisApplicationPool.SPIisApplicationPoolState state = sPIisApplicationPool.State;
						ULS.SendTraceTag(573617239u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : Checking state for application pool {0}, state is {1}", current, state);
						switch (state)
						{
						case SPIisApplicationPool.SPIisApplicationPoolState.Starting:
							break;
						default:
						{
							ULS.SendTraceTag(573617238u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Solution Deployment : Application pool {0} has been stopped. Need to start it.", current);
							for (int j = 0; j < 3; j++)
							{
								try
								{
									ULS.SendTraceTag(573617237u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Starting application pool {0}", current);
									bool flag = false;
									if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
									{
										flag = SPIisApplicationPool.Start(current, 60000);
									}
									else
									{
										try
										{
											flag = administrationOperation.DoStartIisApplicationPool(current);
										}
										catch (RemotingException)
										{
											throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
										}
									}
									if (!flag)
									{
										ULS.SendTraceTag(947548518u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Error starting application pool {0}. Will retry.", current);
										continue;
									}
									ULS.SendTraceTag(573617236u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : Started application pool {0}", current);
								}
								catch (Exception ex2)
								{
									if (j >= 2)
									{
										ULS.SendTraceTag(573617235u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : Error starting application pool {0}. Giving up. Exception Info: {1}", current, ex2.Message);
										throw;
									}
									ULS.SendTraceTag(573617234u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error starting application pool {0}. Will retry. Exception Info: {1}", current, ex2.Message);
									Thread.Sleep(10000);
									continue;
								}
								break;
							}
							goto end_IL_0245;
						}
						case SPIisApplicationPool.SPIisApplicationPoolState.Started:
							goto end_IL_0245;
						}
						Thread.Sleep((i + 1) * 1000);
						continue;
						end_IL_0245:
						break;
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(947548519u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error starting application pool {0}. Exception Info : {1}", current, ex3.Message);
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private bool ShouldRunJobInServer(SPSolutionLanguagePack lp)
	{
		SPServerRole role = SPServer.LocalServerRole;
		if (base.Server != null)
		{
			role = base.Server.Role;
		}
		else if (SPServer.Local != null)
		{
			role = SPServer.Local.Role;
		}
		if (lp.DeploymentServerType == SPServerRole.Application)
		{
			if (!SPSolution.IsApplicationServer(role))
			{
				ULS.SendTraceTag(947217515u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Local server is not an app or single server. Job '{0}' not run in this server.", Name);
				return false;
			}
			return true;
		}
		return WebServiceInstancePresent();
	}

	private bool WebServiceInstancePresent()
	{
		SPServiceInstance localContent = SPWebServiceInstance.LocalContent;
		bool flag = localContent != null && localContent.Status == SPObjectStatus.Online;
		localContent = SPWebServiceInstance.LocalAdministration;
		bool flag2 = localContent != null && localContent.Status == SPObjectStatus.Online;
		ULS.SendTraceTag(947217516u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : Checking for SharePoint Foundation service instances to run job {0}", Name);
		if (!flag && !flag2)
		{
			ULS.SendTraceTag(947217517u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : The content and admin WebServices are not running in this server. Not running job {0}", Name);
			return false;
		}
		int count = WebApplications.Count;
		if (count > 0)
		{
			for (int num = count - 1; num >= 0; num--)
			{
				SPWebApplication sPWebApplication = m_WebApplications[num];
				if (!SPSolution.IsWebApplicationReady(sPWebApplication))
				{
					ULS.SendTraceTag(947217518u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Solution Deployment : This web application {0} is not ready or not extended. Removing it for timer job", sPWebApplication.GetResponseUri(SPUrlZone.Default).ToString());
					m_WebApplications.RemoveAt(num);
				}
				else if (sPWebApplication is SPAdministrationWebApplication)
				{
					if (!flag2)
					{
						ULS.SendTraceTag(947548520u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : The admin WebService is not running in this server. Removing web application {0} for timer job", sPWebApplication.GetResponseUri(SPUrlZone.Default).ToString());
						m_WebApplications.RemoveAt(num);
					}
				}
				else if (!flag)
				{
					ULS.SendTraceTag(947548521u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Solution Deployment : The content WebService is not running in this server. Removing web application {0} for timer job", sPWebApplication.GetResponseUri(SPUrlZone.Default).ToString());
					m_WebApplications.RemoveAt(num);
				}
			}
			if (m_WebApplications.Count <= 0)
			{
				ULS.SendTraceTag(947217521u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Solution Deployment : The server does not have the required WebService for any web applications. Not running job {0}", Name);
				return false;
			}
		}
		return true;
	}

	private bool ShouldStopApplicationPools(SPSolutionLanguagePack lp)
	{
		if (lp.DeploymentServerType == SPServerRole.Application)
		{
			return false;
		}
		if (DeploymentType == SPSolutionDeploymentJobType.Deploy)
		{
			if (ForceDeployment)
			{
				return true;
			}
			return false;
		}
		if (DeploymentType == SPSolutionDeploymentJobType.Upgrade)
		{
			return lp.ResetModeOnUpgrade == SPSolutionPackage.SPResetOnUpgrade.StartStop;
		}
		return true;
	}

	private bool ShouldRecycleApplicationPools(SPSolutionLanguagePack lp)
	{
		if (lp.DeploymentServerType == SPServerRole.Application)
		{
			return false;
		}
		if (lp.ResetWebServer && DeploymentType == SPSolutionDeploymentJobType.Deploy && !ForceDeployment && !lp.IsWebPartPackage)
		{
			return true;
		}
		if (DeploymentType == SPSolutionDeploymentJobType.Upgrade)
		{
			return lp.ResetModeOnUpgrade == SPSolutionPackage.SPResetOnUpgrade.Recycle;
		}
		return false;
	}

	public override void Execute(Guid targetInstanceId)
	{
		bool flag = true;
		bool flag2 = false;
		StringCollection stringCollection = null;
		if (m_EncryptedId == null || SPSecureString.ToString(m_EncryptedId.SecureStringValue) != EncryptionString)
		{
			ULS.SendTraceTag(947548522u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution Deployment : The decryption of the encrypted job id failed for {0}", Name);
			throw new SPException(SPResource.GetString("SolutionJobSecurityValidationFailed", DisplayName));
		}
		SPFarm sPFarm = (SPFarm)base.Service.Parent;
		SPSolution sPSolution = sPFarm.Solutions[SolutionName];
		if (sPSolution == null)
		{
			throw new SPException(SPResource.GetString("SolutionNotInStore", SolutionName));
		}
		SPSolutionLanguagePack sPSolutionLanguagePack = sPSolution.EnsureLanguagePack(LocaleId);
		try
		{
			if (!ShouldRunJobInServer(sPSolutionLanguagePack))
			{
				return;
			}
			while (!AcquireLock())
			{
				Thread.Sleep(LOCK_RETRY_PERIOD);
			}
			flag2 = true;
			try
			{
				if (ShouldStopApplicationPools(sPSolutionLanguagePack))
				{
					flag = false;
					stringCollection = StopApplicationPools();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947548523u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Exception stopping application pools {0}. Callstack : {1}", ex.Message, ex.StackTrace);
				if (DeploymentType == SPSolutionDeploymentJobType.Retract)
				{
					sPSolutionLanguagePack.SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFile, ex.Message, null, sPFarm.Servers.Count);
				}
				else
				{
					sPSolutionLanguagePack.SetOperationResult(SPSolutionOperationResult.DeploymentFailedFileCopy, ex.Message, null, sPFarm.Servers.Count);
				}
				return;
			}
			List<int> list = new List<int>(sPSolutionLanguagePack.CompatibilityLevels);
			list.Sort();
			if (DeploymentType == SPSolutionDeploymentJobType.Deploy)
			{
				sPSolutionLanguagePack.DeployLocalCore(GlobalInstallDlls, (WebApplications.Count > 0) ? WebApplications : null, useAdminService: true, ForceDeployment, checkIfDeployed: false, string.IsNullOrEmpty(m_strCompatibilityRange) ? new SPCompatibilityRange(list[0], list[list.Count - 1]) : new SPCompatibilityRange(m_strCompatibilityRange));
			}
			else if (DeploymentType == SPSolutionDeploymentJobType.Retract)
			{
				sPSolutionLanguagePack.RetractLocalCore((WebApplications.Count > 0) ? WebApplications : null, useAdminService: true, string.IsNullOrEmpty(m_strCompatibilityRange) ? new SPCompatibilityRange(list[0], list[list.Count - 1]) : new SPCompatibilityRange(m_strCompatibilityRange));
			}
			else
			{
				sPSolutionLanguagePack.UpgradeFilesInServer(useAdminService: true);
			}
		}
		catch (Exception ex2)
		{
			flag = false;
			ULSEvent.eventULS6759.Send(SPResource.GetString("JobExecuteException", "SPSolutionDeploymentJobDefinition", base.Id.ToString()), ex2.Message);
			ULS.SendTraceTag(947217524u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Solution Deployment : Exception stack trace: {0}", ex2.StackTrace);
			try
			{
				if (DeploymentType == SPSolutionDeploymentJobType.Retract)
				{
					sPSolutionLanguagePack.SetOperationResult(SPSolutionOperationResult.RetractionFailedCouldNotRemoveFile, ex2.Message, null, SPFarm.Local.Servers.Count);
				}
				else
				{
					sPSolutionLanguagePack.SetOperationResult(SPSolutionOperationResult.DeploymentFailedFileCopy, ex2.Message, null, SPFarm.Local.Servers.Count);
				}
			}
			catch
			{
				ULS.SendTraceTag(1701716u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Solution Deployment : Exception while handling exception; stack trace: {0}", ex2.StackTrace);
			}
		}
		finally
		{
			if (stringCollection != null)
			{
				try
				{
					StartApplicationPools(stringCollection);
				}
				catch
				{
				}
			}
			else if (flag)
			{
				try
				{
					if (ShouldRecycleApplicationPools(sPSolutionLanguagePack))
					{
						RecycleApplicationPools();
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(947548524u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Solution Deployment : Error recycling application pools", ex3.Message);
				}
			}
			if (flag2)
			{
				ReleaseLock();
			}
		}
	}
}
