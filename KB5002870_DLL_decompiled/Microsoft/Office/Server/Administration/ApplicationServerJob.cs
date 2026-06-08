using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

[Guid("AACFD83E-8A36-4FF5-B201-9C10FF59BD67")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = false)]
internal sealed class ApplicationServerJob : SPJobDefinition
{
	internal const string DefaultName = "job-application-server";

	private static bool SqmHandlerRegistered;

	public override string DisplayName => StringResourceManager.GetString("ApplicationServerJobTitle");

	public override string Description => StringResourceManager.GetString("ApplicationServerJobDescription");

	public ApplicationServerJob()
	{
	}

	internal ApplicationServerJob(SPService service)
		: base("job-application-server", service, (SPServer)null, (SPJobLockType)0)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		ULS.SendTraceTag(913336625u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Begin ApplicationServerJob.Execute.");
		try
		{
			if (!SqmHandlerRegistered)
			{
				try
				{
					ULS.SendTraceTag(913336626u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Registering Office Server SQM session handler");
					ULS.NewSQMSession += OfficeServerSqm.OfficeServerSqmSessionHandler;
					SqmHandlerRegistered = true;
					ULS.SendTraceTag(913336627u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Office Server SQM session handler registered");
					ULS.SendTraceTag(913336628u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Invoking Office Server SQM session handler once");
					OfficeServerSqm.OfficeServerSqmSessionHandler(this, null);
					ULS.SendTraceTag(913336629u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Office Server SQM data points recorded");
					ULS.SendTraceTag(913336630u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Office Server SQM session handler registered");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(913336631u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Exception thrown while registering Office Server SQM session handler. Exception details: {0}", ex.ToString());
					ULSEvent.eventOSrvSqmSessionHandlerRegistrationFailed_ss.Send(ex.Message, ex.ToString());
				}
			}
			ProvisionLocalSharedServiceInstances(isAdministrationServiceJob: false);
		}
		finally
		{
			ULS.SendTraceTag(913336673u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "End ApplicationServerJob.Execute");
		}
	}

	internal static void ProvisionLocalSharedServiceInstances(bool isAdministrationServiceJob)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPServer local = SPServer.Local;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)local)
			{
				foreach (SPServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)local.ServiceInstances)
				{
					if (item is ISharedServiceInstance { RequiresAdministrationService: var requiresAdministrationService } sharedServiceInstance && requiresAdministrationService == isAdministrationServiceJob)
					{
						try
						{
							if ((int)((SPPersistedObject)item).Status == 0)
							{
								sharedServiceInstance.Synchronize();
							}
						}
						catch (Exception ex)
						{
							if (isAdministrationServiceJob)
							{
								if (ex is RemotingException)
								{
									ULSEvent.eventOSrvSPAdminStopCauseServiceProvisioningFailure_ss.Send(ex.Message, ex.ToString());
								}
								else
								{
									ULSEvent.eventOSrvApplicationServerAdministrationServiceJobFailure_ssss.Send(((object)item).GetType().FullName, ((SPPersistedObject)item).Id.ToString(), ex.Message, ex.ToString());
								}
							}
							else
							{
								ULSEvent.eventOSrvApplicationServerJobFailure_ssss.Send(((object)item).GetType().FullName, ((SPPersistedObject)item).Id.ToString(), ex.Message, ex.ToString());
							}
						}
					}
				}
				return;
			}
			ULS.SendTraceTag(929462068u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "SPServer.Local is null. Skipping local service instance provisioning.");
		}
		catch (Exception ex2)
		{
			if (isAdministrationServiceJob)
			{
				ULSEvent.eventOSrvApplicationServerAdministrationServiceJobFailure_ss.Send(ex2.Message, ex2.ToString());
			}
			else
			{
				ULSEvent.eventOSrvApplicationServerJobFailure_ss.Send(ex2.Message, ex2.ToString());
			}
			throw;
		}
	}

	internal static ApplicationServerJob GetInstance(SPFarm farm)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)farm)
		{
			return null;
		}
		ApplicationServerJob result = null;
		SPService value = (SPService)(object)((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<OfficeServerService>();
		if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
		{
			result = ((SPPersistedObjectCollection<SPJobDefinition>)(object)value.JobDefinitions).GetValue<ApplicationServerJob>("job-application-server");
		}
		return result;
	}

	internal static void Register()
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)local)
		{
			SPService value = (SPService)(object)((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<OfficeServerService>();
			if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
			{
				ApplicationServerJob value2 = ((SPPersistedObjectCollection<SPJobDefinition>)(object)value.JobDefinitions).GetValue<ApplicationServerJob>("job-application-server");
				if ((SPPersistedObject)null == (SPPersistedObject)(object)value2)
				{
					ULS.SendTraceTag(913336674u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Registering Office application server timer job.");
					SPSchedule schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
					value2 = new ApplicationServerJob(value);
					((SPJobDefinition)value2).Schedule = schedule;
					((SPPersistedObject)value2).Update();
					ULS.SendTraceTag(913336675u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Registered Office application server job.");
				}
				return;
			}
			ULS.SendTraceTag(926447927u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Office Server service not found in farm.");
			throw new InvalidOperationException(StringResourceManager.GetString("OfficeServerServiceNotFound"));
		}
		ULS.SendTraceTag(913336677u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Local farm not found.");
		throw new InvalidOperationException(StringResourceManager.GetString("LocalFarmNotFound"));
	}

	internal static void Unregister()
	{
		SPFarm local = SPFarm.Local;
		if (!((SPPersistedObject)null != (SPPersistedObject)(object)local))
		{
			return;
		}
		SPService value = (SPService)(object)((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<OfficeServerService>();
		if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
		{
			ApplicationServerJob value2 = ((SPPersistedObjectCollection<SPJobDefinition>)(object)value.JobDefinitions).GetValue<ApplicationServerJob>("job-application-server");
			if ((SPPersistedObject)null != (SPPersistedObject)(object)value2)
			{
				ULS.SendTraceTag(913336678u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Unregistering Office application server timer job '{0}'.", ((SPPersistedObject)value2).Name);
				((SPPersistedObject)value2).Delete();
				ULS.SendTraceTag(913336679u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Unregistered Office application server timer job.");
			}
		}
	}
}
