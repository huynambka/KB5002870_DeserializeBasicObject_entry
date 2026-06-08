using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceProcess;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A41 RID: 2625
	[Guid("9EF8B26B-0C75-4475-8514-69BC61059226")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUserCodeServiceInstance : SPWindowsServiceInstance
	{
		// Token: 0x06006D9F RID: 28063 RVA: 0x00335528 File Offset: 0x00333728
		public SPUserCodeServiceInstance()
		{
		}

		// Token: 0x06006DA0 RID: 28064 RVA: 0x00335530 File Offset: 0x00333730
		public SPUserCodeServiceInstance(SPServer server, SPUserCodeService service)
			: base(SPConstants.DefaultLocalObjectName, server, service)
		{
		}

		// Token: 0x17001F13 RID: 7955
		// (get) Token: 0x06006DA1 RID: 28065 RVA: 0x0033553F File Offset: 0x0033373F
		internal static SPUserCodeServiceInstance Local
		{
			get
			{
				return SPServer.Local.ServiceInstances.GetValue<SPUserCodeServiceInstance>();
			}
		}

		// Token: 0x06006DA2 RID: 28066 RVA: 0x00335550 File Offset: 0x00333750
		internal static void EnsureServiceInstance(SPFarm farm, SPServer server, SPServerRole role)
		{
			Verify.ArgumentNotNullTag(1717908532U, ULSCat.msoulscat_WSS_Topology, farm, "farm");
			SPUserCodeService service = SPUserCodeService.GetService(farm);
			ULS.SendTraceTag(1635283506U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Creating UserCodeServiceInstance.");
			SPUserCodeServiceInstance spuserCodeServiceInstance = new SPUserCodeServiceInstance(server, service);
			if (null == spuserCodeServiceInstance)
			{
				ULS.SendTraceTag(1635283507U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPUserCodeService object in NULL, throwing.");
				throw new InvalidOperationException("Can't create user code service instance because there's no user code service in the farm.");
			}
			ULS.SendTraceTag(1635283508U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Created UserCodeServiceInstance.");
			ULS.SendTraceTag(1635283509U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Ensuring SPUserCodeServiceInstance.");
			server.ServiceInstances.Ensure(spuserCodeServiceInstance);
			ULS.SendTraceTag(1635283510U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Ensured SPUserCodeServiceInstance.");
			ULS.SendTraceTag(1635283511U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Provisioning SPUserCodeServiceInstance.");
			spuserCodeServiceInstance.Provision(false);
			ULS.SendTraceTag(1635283512U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Provisioned SPUserCodeServiceInstance.");
			ULS.SendTraceTag(1731492450U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Enabling FailureActions for UserCodeService Errors");
			SPAdvApi32.EnableFailureActionsForServiceErrors(spuserCodeServiceInstance.Service.Name);
			ULS.SendTraceTag(1731492451U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Enabled FailureActions for UserCodeService Errors.");
			if (role == SPServerRole.SingleServer)
			{
				ULS.SendTraceTag(7905494U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				ULS.SendTraceTag(1635283513U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Enabling UserCodeServiceInstance.");
				SPWindowsServiceInstance.Enable(SPConstants.UserCodeServiceName, true);
				ULS.SendTraceTag(1635283760U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Enabled UserCodeServiceInstance.");
				try
				{
					ULS.SendTraceTag(1635283761U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Starting UserCodeServiceInstance.");
					spuserCodeServiceInstance.Start();
					ULS.SendTraceTag(1635283762U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Started UserCodeServiceInstance.");
					ULS.SendTraceTag(1635283763U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Marking UserCodeServiceInstance as Online.");
					spuserCodeServiceInstance.Status = SPObjectStatus.Online;
					ULS.SendTraceTag(1635283764U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Marked UserCodeServiceInstance as Online.");
					goto IL_02DB;
				}
				catch (global::System.ServiceProcess.TimeoutException ex)
				{
					ULS.SendTraceTag(1731425649U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "UserCodeServiceInstance failed to start with following exception: {0}.", new object[] { ex.ToString() });
					ULS.SendTraceTag(1731425650U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Marking UserCodeServiceInstance as Offline.");
					spuserCodeServiceInstance.Status = SPObjectStatus.Offline;
					ULS.SendTraceTag(1731425651U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Marked UserCodeServiceInstance as Offline.");
					goto IL_02DB;
				}
			}
			ULS.SendTraceTag(1718051892U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Enabling firewall rule for UserCodeServiceInstance");
			spuserCodeServiceInstance.OpenFirewallPort();
			ULS.SendTraceTag(1718051893U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Enabled firewall rule for UserCodeServiceInstance");
			ULS.SendTraceTag(1635283765U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Disabling UserCodeServiceInstance.");
			SPWindowsServiceInstance.Disable(SPConstants.UserCodeServiceName);
			ULS.SendTraceTag(1635283766U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Disabled UserCodeServiceInstance.");
			ULS.SendTraceTag(1635283767U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Marking UserCodeServiceInstance as Disabled.");
			spuserCodeServiceInstance.Status = SPObjectStatus.Disabled;
			ULS.SendTraceTag(1635283768U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Marked UserCodeServiceInstance as Disabled.");
			IL_02DB:
			ULS.SendTraceTag(1635283769U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Updating UserCodeServiceInstance.");
			spuserCodeServiceInstance.Update();
			ULS.SendTraceTag(1635284016U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Updated UserCodeServiceInstance.");
		}

		// Token: 0x06006DA3 RID: 28067 RVA: 0x0033587C File Offset: 0x00333A7C
		public void AutoStart()
		{
			SPAdvApi32.SetServiceStartupType(base.Service.Name, 2);
		}

		// Token: 0x17001F14 RID: 7956
		// (get) Token: 0x06006DA4 RID: 28068 RVA: 0x00335890 File Offset: 0x00333A90
		public string ServiceUrl
		{
			get
			{
				if (this.serviceUrl == null)
				{
					this.serviceUrl = string.Concat(new object[]
					{
						"tcp://",
						base.Server.Address,
						":",
						(base.Service as SPUserCodeService).ServicePort,
						"/",
						SPUserCodeService.Local.ExecutionHostURI
					});
				}
				return this.serviceUrl;
			}
		}

		// Token: 0x06006DA5 RID: 28069 RVA: 0x0033590C File Offset: 0x00333B0C
		private void OpenFirewallPort()
		{
			if (SPServer.LocalServerRole != SPServerRole.SingleServer)
			{
				List<string> list = new List<string>();
				List<int> list2 = new List<int>();
				list2.Add((base.Service as SPUserCodeService).ServicePort);
				SPFirewallAssistant.CreateOpenTcpPortRule(base.Service.Name, list, list2, false);
			}
		}

		// Token: 0x06006DA6 RID: 28070 RVA: 0x00335956 File Offset: 0x00333B56
		private void CloseFirewallPort()
		{
			if (SPServer.LocalServerRole != SPServerRole.SingleServer)
			{
				SPFirewallAssistant.DeleteRule(base.Service.Name);
			}
		}

		// Token: 0x06006DA7 RID: 28071 RVA: 0x00335970 File Offset: 0x00333B70
		public override void Provision()
		{
			base.Provision();
			this.OpenFirewallPort();
		}

		// Token: 0x06006DA8 RID: 28072 RVA: 0x0033597E File Offset: 0x00333B7E
		public override void Unprovision()
		{
			this.CloseFirewallPort();
			base.Unprovision();
		}

		// Token: 0x06006DA9 RID: 28073 RVA: 0x0033598C File Offset: 0x00333B8C
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return SPServerRole.SingleServerFarm == serverRole || SPServerRole.WebFrontEnd == serverRole;
		}

		// Token: 0x0400403F RID: 16447
		private string serviceUrl;
	}
}
