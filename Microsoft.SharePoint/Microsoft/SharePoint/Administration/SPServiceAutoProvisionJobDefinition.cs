using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009BF RID: 2495
	[Guid("d083c410-8f1a-4a06-ad9b-363def00d1c6")]
	internal class SPServiceAutoProvisionJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x17001D54 RID: 7508
		// (get) Token: 0x06006750 RID: 26448 RVA: 0x0030A71D File Offset: 0x0030891D
		internal SPService TargetService
		{
			get
			{
				if (!(this.m_ServiceId == Guid.Empty))
				{
					return (SPService)SPFarm.LocalOrThrow.GetObject(this.m_ServiceId);
				}
				return null;
			}
		}

		// Token: 0x06006751 RID: 26449 RVA: 0x0030A748 File Offset: 0x00308948
		public SPServiceAutoProvisionJobDefinition()
		{
		}

		// Token: 0x06006752 RID: 26450 RVA: 0x0030A750 File Offset: 0x00308950
		public SPServiceAutoProvisionJobDefinition(SPServer server, SPService service)
			: base(SPServiceAutoProvisionJobDefinition.GetJobname(server, service), SPFarm.Local.TimerService, server, SPJobLockType.None)
		{
			if (server == null)
			{
				throw new ArgumentNullException("server");
			}
			this.m_ServiceId = ((service == null) ? Guid.Empty : service.Id);
		}

		// Token: 0x17001D55 RID: 7509
		// (get) Token: 0x06006753 RID: 26451 RVA: 0x0030A7A6 File Offset: 0x003089A6
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "ServiceAutoProvisionJobTitle", new object[0]);
			}
		}

		// Token: 0x17001D56 RID: 7510
		// (get) Token: 0x06006754 RID: 26452 RVA: 0x0030A7BD File Offset: 0x003089BD
		public override string Description
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "ServiceAutoProvisionJobDescription", new object[0]);
			}
		}

		// Token: 0x06006755 RID: 26453 RVA: 0x0030A7D4 File Offset: 0x003089D4
		public override void Execute(Guid targetInstanceId)
		{
			ULS.SendTraceTag(8185570U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Beginning to fix service instances");
			SPServer local = SPServer.Local;
			if (null == local)
			{
				ULS.SendTraceTag(8185571U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "SPServer.Local is null.");
				return;
			}
			bool flag;
			if (Guid.Empty == this.m_ServiceId)
			{
				flag = SPServerRoleManager.LocalOrThrow.ConfigureServer(false);
			}
			else
			{
				flag = this.ConfigureServiceInstanceOnLocalServer();
			}
			if (!flag)
			{
				ULS.SendTraceTag(8201549U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "FAILED to fix service instances. There was at least one error occured.", null);
				throw new SPException(SPResource.GetString("ServiceAutoProvisionJob_ErrorsInJob", new object[0]));
			}
			ULS.SendTraceTag(8201550U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed fixing the service instances", null);
		}

		// Token: 0x06006756 RID: 26454 RVA: 0x0030A88C File Offset: 0x00308A8C
		private bool ConfigureServiceInstanceOnLocalServer()
		{
			bool flag = true;
			SPServer spserver = (SPServer)SPConfigurationDatabase.Local.GetObject(SPServer.Local.Id, false, false);
			foreach (SPServiceInstance spserviceInstance in spserver.ServiceInstances)
			{
				if (this.m_ServiceId == spserviceInstance.Service.Id)
				{
					SPService spservice = (SPService)SPConfigurationDatabase.Local.GetObject(spserviceInstance.Service.Id, false, false);
					try
					{
						ULS.SendTraceTag(8185600U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Fixing the status of service instance: {0}", new object[] { spserviceInstance.TypeName });
						SPServerRoleManager localOrThrow = SPServerRoleManager.LocalOrThrow;
						localOrThrow.ConfigureServiceInstance(spserviceInstance);
						ULS.SendTraceTag(8185601U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed fixing the status of service instance: {0}", new object[] { spserviceInstance.TypeName });
					}
					catch (Exception ex)
					{
						flag = false;
						ULS.SendExceptionTag(8185602U, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to fix the status of service instance: {0}. Error: {1}", new object[]
						{
							spserviceInstance.TypeName,
							ex.ToString()
						});
					}
				}
			}
			return flag;
		}

		// Token: 0x06006757 RID: 26455 RVA: 0x0030A9E0 File Offset: 0x00308BE0
		private static string GetJobname(SPServer server, SPService service)
		{
			string text = "job-autoprovision-service-instances-" + server.Name.ToLower();
			if (service != null)
			{
				text = text + "-" + service.Id.ToString().ToLower();
			}
			return text;
		}

		// Token: 0x04003D7E RID: 15742
		[Persisted]
		private Guid m_ServiceId;
	}
}
