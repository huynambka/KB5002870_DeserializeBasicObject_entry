using System;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

[Guid("15266D7C-7219-4530-9DCF-A6AB6C4171EF")]
internal class SPConnectedServiceApplicationAddressesRefreshJob : SPJobDefinition
{
	private const int RefreshIntervalInMinutes = 15;

	private const string JobName = "job-spconnectedserviceapplication-addressesrefresh";

	public override string Description => SPResource.GetString("ConnectedServiceApplicationAddressesRefreshJobDescription");

	public override string DisplayName => SPResource.GetString("ConnectedServiceApplicationAddressesRefreshJobTitle");

	public SPConnectedServiceApplicationAddressesRefreshJob()
	{
	}

	private SPConnectedServiceApplicationAddressesRefreshJob(SPService service)
		: base("job-spconnectedserviceapplication-addressesrefresh", service, null, SPJobLockType.Job)
	{
	}

	internal static void Register()
	{
		ULS.SendTraceTag(862745459u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Registering address refresh job for connected service applications.");
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			ULS.SendTraceTag(862745649u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPFarm.Local is null.");
			throw new InvalidOperationException(SPResource.GetString("NoFarmObject"));
		}
		SPService timerService = local.TimerService;
		SPConnectedServiceApplicationAddressesRefreshJob value = timerService.JobDefinitions.GetValue<SPConnectedServiceApplicationAddressesRefreshJob>(SPConstants.DefaultLocalObjectName);
		if (null == value)
		{
			value = new SPConnectedServiceApplicationAddressesRefreshJob(timerService);
			SPMinuteSchedule sPMinuteSchedule = new SPMinuteSchedule();
			sPMinuteSchedule.Interval = 15;
			value.Schedule = sPMinuteSchedule;
			value.Update(ensure: true);
			ULS.SendTraceTag(862745905u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Address refresh job for connected service applications successfully registered");
		}
		else
		{
			ULS.SendTraceTag(862745911u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Address refresh job for connected service applications already exists in the farm. Schedule: {0}", value.Schedule.ToString());
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			ULS.SendTraceTag(862745912u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPFarm.Local is null.");
			throw new InvalidOperationException(SPResource.GetString("NoFarmObject"));
		}
		SPTopologyWebServiceProxy value = local.ServiceProxies.GetValue<SPTopologyWebServiceProxy>(SPConstants.DefaultLocalObjectName);
		if (null == value)
		{
			throw new InvalidOperationException(SPResource.GetString("NoTopologyServiceProxyObject"));
		}
		foreach (SPTopologyWebServiceApplicationProxy applicationProxy in value.ApplicationProxies)
		{
			SPConnectedServiceApplicationCollection sPConnectedServiceApplicationCollection = new SPConnectedServiceApplicationCollection(applicationProxy);
			foreach (SPConnectedServiceApplication item in sPConnectedServiceApplicationCollection)
			{
				try
				{
					ReadOnlyCollection<Uri> endPoints = applicationProxy.GetEndPoints(item.ApplicationId);
					item.UpdateAddresses(endPoints);
				}
				catch (Exception ex)
				{
					ULSEvent.eventWSSFailedConnectedApplicationAddressRefreshJob.Send(item.Name, ex.ToString());
					if (null != item)
					{
						try
						{
							item.UpdateAddressesState(SPConnectedServiceApplicationAddressesState.UpdateFailed);
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(6141955u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Address refresh job for connected service applications failed to update connected aplplication endpoints state. Error: {0}", ex2.ToString());
						}
					}
				}
			}
		}
	}
}
