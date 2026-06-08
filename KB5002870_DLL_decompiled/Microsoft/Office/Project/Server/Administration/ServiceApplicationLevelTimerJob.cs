using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Administration;

internal class ServiceApplicationLevelTimerJob : SPJobDefinition
{
	[Persisted]
	private Guid _psiSvcAppId;

	[Persisted]
	private Type _type;

	private PsiServiceApplication _psiSvcApp;

	public static SPSchedule DefaultDailySchedule = SPSchedule.FromString("daily between 00:00:00 and 03:00:00");

	public static SPSchedule DefaultWeeklySchedule = SPSchedule.FromString("weekly between Sat 00:00:00 and Sat 03:00:00");

	public override string Description => string.Format(CultureInfo.CurrentUICulture, GetRealTimerJobType(_type).Description, new object[1] { GetPsiSvcAppName() });

	public override string DisplayName => PrjAdminResourceManager.GetLocalizedString("timerjob_serviceapplicationleveljob_metatitle", GetRealTimerJobType(_type).DisplayName, GetPsiSvcAppName());

	private ServiceApplicationLevelTimerJob(PsiServiceApplication psiApp, Type type)
		: base(GetRealTimerJobType(type).Name, ((SPServiceApplication)psiApp).Service, (SPServer)null, (SPJobLockType)2)
	{
		_psiSvcAppId = ((SPPersistedObject)psiApp).Id;
		_type = type;
		_psiSvcApp = psiApp;
	}

	public ServiceApplicationLevelTimerJob()
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		PsiServiceApplication psiServiceApplication = SPFarm.Local.GetObject(_psiSvcAppId) as PsiServiceApplication;
		if ((SPPersistedObject)(object)psiServiceApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(5810393u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, "psi service application object with id {0} was not found in the farm, returning from ServiceApplicationLevelTimerJob.Execute method.", _psiSvcAppId);
			return;
		}
		IProjectServerTimerJob boTimerJob = GetRealTimerJobType(_type);
		try
		{
			ULS.SendTraceTag(5810394u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Starting Timer Job {0} for service app {1}", boTimerJob.Name, _psiSvcAppId);
			if (boTimerJob is IProjectFarmLevelTimerJob projectFarmLevelTimerJob)
			{
				projectFarmLevelTimerJob.Execute(psiServiceApplication);
				return;
			}
			IProjectInstanceLevelTimerJob instanceLevelJob = boTimerJob as IProjectInstanceLevelTimerJob;
			if (instanceLevelJob == null)
			{
				return;
			}
			List<object> results = null;
			new List<Exception>();
			ProjectInstanceManager.RunForAllInstances(psiServiceApplication, inParallelPerDatabaseServer: false, delegate(Guid siteId)
			{
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Expected O, but got Unknown
				//IL_017a: Unknown result type (might be due to invalid IL or missing references)
				//IL_017f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0181: Unknown result type (might be due to invalid IL or missing references)
				//IL_0184: Invalid comparison between Unknown and I4
				//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_0186: Unknown result type (might be due to invalid IL or missing references)
				//IL_0189: Invalid comparison between Unknown and I4
				try
				{
					ULS.CorrelationStart();
					SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Executing timer job {0} for instance siteID={1}", new object[2] { boTimerJob.Name, siteId }), (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
					try
					{
						IPlatformContext disposable = null;
						try
						{
							try
							{
								disposable = ContextFactory.CreatePlatformContextAsFarmAdmin(siteId, (SPUrlZone)0);
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(5810397u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Monitorable, "Failed get IPlatformContext for the SPSite with id {0}. Exception: {1}", siteId, ex2);
								if (!(ex2 is FileNotFoundException))
								{
									throw;
								}
							}
							if (disposable == null)
							{
								return (object)null;
							}
							ProjectInstance projectInstance = disposable.GetProjectInstance();
							if (!projectInstance.IsOnline)
							{
								ULS.SendTraceTag(5810395u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "project web instance [siteId={0}] is not online, timer job will not be run.", siteId);
								return (object)null;
							}
							IProjectDataStorage projectServiceDatabase = projectInstance.ProjectServiceDatabase;
							if (projectServiceDatabase == null)
							{
								ULS.SendTraceTag(5810396u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.High, "Could not get ProjectServiceDatabase for site with siteId={0}", siteId);
								return (object)null;
							}
							if (!instanceLevelJob.IsReadOnlySafe && disposable.IsReadOnly)
							{
								ULS.SendTraceTag(5810398u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.VerboseEx, "Site {0} is in readonly mode and {1} is not read-only safe. Skipping.", siteId, boTimerJob.Name);
								return (object)null;
							}
							SPObjectStatus projectServerDatabaseStatus = ProjectServerStorageState.GetProjectServerDatabaseStatus(disposable);
							if ((int)projectServerDatabaseStatus == 5 || (int)projectServerDatabaseStatus == 2)
							{
								ULS.SendTraceTag(5810399u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Project Service Database for Site {0} is in {1} status. Skipping.", siteId, projectServerDatabaseStatus);
								return (object)null;
							}
							instanceLevelJob.Execute(disposable);
							ULS.SendTraceTag(8008578u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "Timer job {0} for instance siteID={1} finished successfully.", boTimerJob.Name, siteId);
						}
						finally
						{
							PSUtility.SafeDispose(ref disposable);
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (Exception ex3)
				{
					GeneralExceptionHandler.SendExceptionTag(5810400u, ULSCat.msoulscat_PS_Administration, ex3, "Timer job {0} for instance siteID={1} failed with exception:{2}", boTimerJob.Name, siteId, ex3);
				}
				finally
				{
					ULS.CorrelationEnd();
				}
				return (object)null;
			}, out results);
			ULS.SendTraceTag(8008579u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Timer job {0} finished successfully.", boTimerJob.Name);
		}
		catch (Exception ex)
		{
			GeneralExceptionHandler.SendExceptionTag(8008580u, ULSCat.msoulscat_PS_Administration, ex, "Timer job {0} failed with exception:{1}", boTimerJob.Name, ex);
			throw;
		}
		finally
		{
			ULS.SendTraceTag(5810401u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Exiting Timer Job {0} for service app {1}", boTimerJob.Name, _psiSvcAppId);
		}
	}

	private string GetPsiSvcAppName()
	{
		if ((SPPersistedObject)(object)_psiSvcApp != (SPPersistedObject)null)
		{
			return ((SPPersistedObject)_psiSvcApp).Name;
		}
		PsiServiceApplication psiServiceApplication = (PsiServiceApplication)(object)SPFarm.Local.GetObject(_psiSvcAppId);
		if ((SPPersistedObject)(object)psiServiceApplication != (SPPersistedObject)null)
		{
			return ((SPPersistedObject)psiServiceApplication).Name;
		}
		return PrjAdminResourceManager.GetLocalizedString("timerjob_site_unavailable");
	}

	private static IProjectServerTimerJob GetRealTimerJobType(Type type)
	{
		return Activator.CreateInstance(type) as IProjectServerTimerJob;
	}

	public static void RegisterAll(PsiServiceApplication psi)
	{
		foreach (Type item in GetInstantiableTypesImplementingTimerInterface())
		{
			IProjectServerTimerJob projectServerTimerJob = Activator.CreateInstance(item) as IProjectServerTimerJob;
			if ((SPPersistedObject)(object)GetTimerJob(psi, projectServerTimerJob) == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(5810403u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Creating new timer job for SA {0}, and backing job type {1}.", ((SPPersistedObject)psi).Id, projectServerTimerJob.Name);
				ServiceApplicationLevelTimerJob serviceApplicationLevelTimerJob = new ServiceApplicationLevelTimerJob(psi, item);
				((SPJobDefinition)serviceApplicationLevelTimerJob).Schedule = projectServerTimerJob.Schedule;
				((SPPersistedObject)serviceApplicationLevelTimerJob).Update();
			}
		}
	}

	public static void UnregisterAll(PsiServiceApplication psi)
	{
		foreach (Type item in GetInstantiableTypesImplementingTimerInterface())
		{
			IProjectServerTimerJob boTimerJob = Activator.CreateInstance(item) as IProjectServerTimerJob;
			ServiceApplicationLevelTimerJob timerJob = GetTimerJob(psi, boTimerJob);
			if ((SPPersistedObject)(object)timerJob != (SPPersistedObject)null)
			{
				((SPPersistedObject)timerJob).Delete();
			}
		}
	}

	private static ServiceApplicationLevelTimerJob GetTimerJob(PsiServiceApplication psi, IProjectServerTimerJob boTimerJob)
	{
		string name = boTimerJob.Name;
		ServiceApplicationLevelTimerJob serviceApplicationLevelTimerJob = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)PsiService.Local).JobDefinitions).GetValue<ServiceApplicationLevelTimerJob>(name);
		if ((SPPersistedObject)(object)serviceApplicationLevelTimerJob == (SPPersistedObject)null)
		{
			foreach (SPJobDefinition item in (SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)PsiService.Local).JobDefinitions)
			{
				if (((SPPersistedObject)item).Name == name)
				{
					serviceApplicationLevelTimerJob = (ServiceApplicationLevelTimerJob)(object)item;
					break;
				}
			}
		}
		return serviceApplicationLevelTimerJob;
	}

	private static IEnumerable<Type> GetInstantiableTypesImplementingTimerInterface()
	{
		Type[] array = null;
		IEnumerable<Type> enumerable = null;
		try
		{
			array = typeof(ContextFactory).Assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			array = ex.Types;
		}
		Type[] array2 = null;
		try
		{
			ULS.SendTraceTag(7435733u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Getting online jobs");
			AssemblyName name = Assembly.GetExecutingAssembly().GetName();
			AssemblyName assemblyName = new AssemblyName();
			assemblyName.Name = "Microsoft.Online.Project.Server.TimerJobs";
			assemblyName.Version = name.Version;
			assemblyName.SetPublicKey(name.GetPublicKey());
			assemblyName.CultureInfo = CultureInfo.InvariantCulture;
			Assembly assembly = Assembly.Load(assemblyName);
			array2 = assembly.GetTypes();
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendTraceTag(7435734u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Failed to find assembly Microsoft.Online.Project.Server.TimerJobs. Exception: {0}", ex2);
		}
		catch (ReflectionTypeLoadException ex3)
		{
			ULS.SendTraceTag(7435735u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "ReflectionTypeLoadException");
			array2 = ex3.Types;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(7435736u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "Failed to load types from assembly Microsoft.Online.Project.Server.TimerJobs. Exception: {0}", ex4);
		}
		if (array2 != null)
		{
			ULS.SendTraceTag(7435737u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Appending types from online assembly Microsoft.Online.Project.Server.TimerJobs");
			enumerable = array.Concat(array2);
		}
		else
		{
			enumerable = array;
		}
		return enumerable.Where((Type item) => item != null && !item.IsAbstract && (item.GetInterface(typeof(IProjectInstanceLevelTimerJob).FullName) != null || item.GetInterface(typeof(IProjectFarmLevelTimerJob).FullName) != null));
	}
}
