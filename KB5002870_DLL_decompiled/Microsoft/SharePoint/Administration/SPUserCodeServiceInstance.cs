using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceProcess;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("9EF8B26B-0C75-4475-8514-69BC61059226")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeServiceInstance : SPWindowsServiceInstance
{
	private string serviceUrl;

	internal static SPUserCodeServiceInstance Local => SPServer.Local.ServiceInstances.GetValue<SPUserCodeServiceInstance>();

	public string ServiceUrl
	{
		get
		{
			if (serviceUrl == null)
			{
				serviceUrl = "tcp://" + base.Server.Address + ":" + (base.Service as SPUserCodeService).ServicePort + "/" + SPUserCodeService.Local.ExecutionHostURI;
			}
			return serviceUrl;
		}
	}

	public SPUserCodeServiceInstance()
	{
	}

	public SPUserCodeServiceInstance(SPServer server, SPUserCodeService service)
		: base(SPConstants.DefaultLocalObjectName, server, service)
	{
	}

	internal static void EnsureServiceInstance(SPFarm farm, SPServer server, SPServerRole role)
	{
		Verify.ArgumentNotNullTag(1717908532u, ULSCat.msoulscat_WSS_Topology, farm, "farm");
		SPUserCodeService service = SPUserCodeService.GetService(farm);
		ULS.SendTraceTag(1635283506u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Creating UserCodeServiceInstance.");
		SPUserCodeServiceInstance sPUserCodeServiceInstance = new SPUserCodeServiceInstance(server, service);
		if (null == sPUserCodeServiceInstance)
		{
			ULS.SendTraceTag(1635283507u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPUserCodeService object in NULL, throwing.");
			throw new InvalidOperationException("Can't create user code service instance because there's no user code service in the farm.");
		}
		ULS.SendTraceTag(1635283508u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Created UserCodeServiceInstance.");
		ULS.SendTraceTag(1635283509u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Ensuring SPUserCodeServiceInstance.");
		server.ServiceInstances.Ensure(sPUserCodeServiceInstance);
		ULS.SendTraceTag(1635283510u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Ensured SPUserCodeServiceInstance.");
		ULS.SendTraceTag(1635283511u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Provisioning SPUserCodeServiceInstance.");
		sPUserCodeServiceInstance.Provision(start: false);
		ULS.SendTraceTag(1635283512u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Provisioned SPUserCodeServiceInstance.");
		ULS.SendTraceTag(1731492450u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Enabling FailureActions for UserCodeService Errors");
		SPAdvApi32.EnableFailureActionsForServiceErrors(sPUserCodeServiceInstance.Service.Name);
		ULS.SendTraceTag(1731492451u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Enabled FailureActions for UserCodeService Errors.");
		if (role == SPServerRole.SingleServer)
		{
			ULS.SendTraceTag(7905494u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			ULS.SendTraceTag(1635283513u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Enabling UserCodeServiceInstance.");
			SPWindowsServiceInstance.Enable(SPConstants.UserCodeServiceName, autoStart: true);
			ULS.SendTraceTag(1635283760u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Enabled UserCodeServiceInstance.");
			try
			{
				ULS.SendTraceTag(1635283761u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Starting UserCodeServiceInstance.");
				sPUserCodeServiceInstance.Start();
				ULS.SendTraceTag(1635283762u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Started UserCodeServiceInstance.");
				ULS.SendTraceTag(1635283763u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Marking UserCodeServiceInstance as Online.");
				sPUserCodeServiceInstance.Status = SPObjectStatus.Online;
				ULS.SendTraceTag(1635283764u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Marked UserCodeServiceInstance as Online.");
			}
			catch (System.ServiceProcess.TimeoutException ex)
			{
				ULS.SendTraceTag(1731425649u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "UserCodeServiceInstance failed to start with following exception: {0}.", ex.ToString());
				ULS.SendTraceTag(1731425650u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Marking UserCodeServiceInstance as Offline.");
				sPUserCodeServiceInstance.Status = SPObjectStatus.Offline;
				ULS.SendTraceTag(1731425651u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Marked UserCodeServiceInstance as Offline.");
			}
		}
		else
		{
			ULS.SendTraceTag(1718051892u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Enabling firewall rule for UserCodeServiceInstance");
			sPUserCodeServiceInstance.OpenFirewallPort();
			ULS.SendTraceTag(1718051893u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Enabled firewall rule for UserCodeServiceInstance");
			ULS.SendTraceTag(1635283765u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Disabling UserCodeServiceInstance.");
			SPWindowsServiceInstance.Disable(SPConstants.UserCodeServiceName);
			ULS.SendTraceTag(1635283766u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Disabled UserCodeServiceInstance.");
			ULS.SendTraceTag(1635283767u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Marking UserCodeServiceInstance as Disabled.");
			sPUserCodeServiceInstance.Status = SPObjectStatus.Disabled;
			ULS.SendTraceTag(1635283768u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Marked UserCodeServiceInstance as Disabled.");
		}
		ULS.SendTraceTag(1635283769u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Updating UserCodeServiceInstance.");
		sPUserCodeServiceInstance.Update();
		ULS.SendTraceTag(1635284016u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Updated UserCodeServiceInstance.");
	}

	public void AutoStart()
	{
		SPAdvApi32.SetServiceStartupType(base.Service.Name, 2);
	}

	private void OpenFirewallPort()
	{
		if (SPServer.LocalServerRole != SPServerRole.SingleServer)
		{
			List<string> addresses = new List<string>();
			List<int> list = new List<int>();
			list.Add((base.Service as SPUserCodeService).ServicePort);
			SPFirewallAssistant.CreateOpenTcpPortRule(base.Service.Name, addresses, list, edgeTraversal: false);
		}
	}

	private void CloseFirewallPort()
	{
		if (SPServer.LocalServerRole != SPServerRole.SingleServer)
		{
			SPFirewallAssistant.DeleteRule(base.Service.Name);
		}
	}

	public override void Provision()
	{
		base.Provision();
		OpenFirewallPort();
	}

	public override void Unprovision()
	{
		CloseFirewallPort();
		base.Unprovision();
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (SPServerRole.SingleServerFarm != serverRole)
		{
			return SPServerRole.WebFrontEnd == serverRole;
		}
		return true;
	}
}
