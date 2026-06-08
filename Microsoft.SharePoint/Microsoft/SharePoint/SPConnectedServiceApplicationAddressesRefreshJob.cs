using System;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B2F RID: 2863
	[Guid("15266D7C-7219-4530-9DCF-A6AB6C4171EF")]
	internal class SPConnectedServiceApplicationAddressesRefreshJob : SPJobDefinition
	{
		// Token: 0x06007A7F RID: 31359 RVA: 0x00387141 File Offset: 0x00385341
		public SPConnectedServiceApplicationAddressesRefreshJob()
		{
		}

		// Token: 0x06007A80 RID: 31360 RVA: 0x00387149 File Offset: 0x00385349
		private SPConnectedServiceApplicationAddressesRefreshJob(SPService service)
			: base("job-spconnectedserviceapplication-addressesrefresh", service, null, SPJobLockType.Job)
		{
		}

		// Token: 0x170023A5 RID: 9125
		// (get) Token: 0x06007A81 RID: 31361 RVA: 0x00387159 File Offset: 0x00385359
		public override string Description
		{
			get
			{
				return SPResource.GetString("ConnectedServiceApplicationAddressesRefreshJobDescription", new object[0]);
			}
		}

		// Token: 0x170023A6 RID: 9126
		// (get) Token: 0x06007A82 RID: 31362 RVA: 0x0038716B File Offset: 0x0038536B
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("ConnectedServiceApplicationAddressesRefreshJobTitle", new object[0]);
			}
		}

		// Token: 0x06007A83 RID: 31363 RVA: 0x00387180 File Offset: 0x00385380
		internal static void Register()
		{
			ULS.SendTraceTag(862745459U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Registering address refresh job for connected service applications.");
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				ULS.SendTraceTag(862745649U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPFarm.Local is null.");
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			SPService timerService = local.TimerService;
			SPConnectedServiceApplicationAddressesRefreshJob value = timerService.JobDefinitions.GetValue<SPConnectedServiceApplicationAddressesRefreshJob>(SPConstants.DefaultLocalObjectName);
			if (null == value)
			{
				new SPConnectedServiceApplicationAddressesRefreshJob(timerService)
				{
					Schedule = new SPMinuteSchedule
					{
						Interval = 15
					}
				}.Update(true);
				ULS.SendTraceTag(862745905U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Address refresh job for connected service applications successfully registered");
				return;
			}
			ULS.SendTraceTag(862745911U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Address refresh job for connected service applications already exists in the farm. Schedule: {0}", new object[] { value.Schedule.ToString() });
		}

		// Token: 0x06007A84 RID: 31364 RVA: 0x00387268 File Offset: 0x00385468
		public override void Execute(Guid targetInstanceId)
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				ULS.SendTraceTag(862745912U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPFarm.Local is null.");
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			SPTopologyWebServiceProxy value = local.ServiceProxies.GetValue<SPTopologyWebServiceProxy>(SPConstants.DefaultLocalObjectName);
			if (null == value)
			{
				throw new InvalidOperationException(SPResource.GetString("NoTopologyServiceProxyObject", new object[0]));
			}
			foreach (SPServiceApplicationProxy spserviceApplicationProxy in value.ApplicationProxies)
			{
				SPTopologyWebServiceApplicationProxy sptopologyWebServiceApplicationProxy = (SPTopologyWebServiceApplicationProxy)spserviceApplicationProxy;
				SPConnectedServiceApplicationCollection spconnectedServiceApplicationCollection = new SPConnectedServiceApplicationCollection(sptopologyWebServiceApplicationProxy);
				foreach (SPConnectedServiceApplication spconnectedServiceApplication in spconnectedServiceApplicationCollection)
				{
					try
					{
						ReadOnlyCollection<Uri> endPoints = sptopologyWebServiceApplicationProxy.GetEndPoints(spconnectedServiceApplication.ApplicationId);
						spconnectedServiceApplication.UpdateAddresses(endPoints);
					}
					catch (Exception ex)
					{
						ULSEvent.eventWSSFailedConnectedApplicationAddressRefreshJob.Send(spconnectedServiceApplication.Name, ex.ToString());
						if (null != spconnectedServiceApplication)
						{
							try
							{
								spconnectedServiceApplication.UpdateAddressesState(SPConnectedServiceApplicationAddressesState.UpdateFailed);
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(6141955U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Address refresh job for connected service applications failed to update connected aplplication endpoints state. Error: {0}", new object[] { ex2.ToString() });
							}
						}
					}
				}
			}
		}

		// Token: 0x04004562 RID: 17762
		private const int RefreshIntervalInMinutes = 15;

		// Token: 0x04004563 RID: 17763
		private const string JobName = "job-spconnectedserviceapplication-addressesrefresh";
	}
}
