using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("d083c410-8f1a-4a06-ad9b-363def00d1c6")]
internal class SPServiceAutoProvisionJobDefinition : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private Guid m_ServiceId;

	internal SPService TargetService
	{
		get
		{
			if (!(m_ServiceId == Guid.Empty))
			{
				return (SPService)SPFarm.LocalOrThrow.GetObject(m_ServiceId);
			}
			return null;
		}
	}

	public override string DisplayName => SPResource.GetString(CultureInfo.CurrentUICulture, "ServiceAutoProvisionJobTitle");

	public override string Description => SPResource.GetString(CultureInfo.CurrentUICulture, "ServiceAutoProvisionJobDescription");

	public SPServiceAutoProvisionJobDefinition()
	{
	}

	public SPServiceAutoProvisionJobDefinition(SPServer server, SPService service)
		: base(GetJobname(server, service), SPFarm.Local.TimerService, server, SPJobLockType.None)
	{
		if (server == null)
		{
			throw new ArgumentNullException("server");
		}
		m_ServiceId = ((service == null) ? Guid.Empty : service.Id);
	}

	public override void Execute(Guid targetInstanceId)
	{
		ULS.SendTraceTag(8185570u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Beginning to fix service instances");
		SPServer local = SPServer.Local;
		if (null == local)
		{
			ULS.SendTraceTag(8185571u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "SPServer.Local is null.");
			return;
		}
		if (!((!(Guid.Empty == m_ServiceId)) ? ConfigureServiceInstanceOnLocalServer() : SPServerRoleManager.LocalOrThrow.ConfigureServer(throwOnFailure: false)))
		{
			ULS.SendTraceTag(8201549u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "FAILED to fix service instances. There was at least one error occured.", null);
			throw new SPException(SPResource.GetString("ServiceAutoProvisionJob_ErrorsInJob"));
		}
		ULS.SendTraceTag(8201550u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed fixing the service instances", null);
	}

	private bool ConfigureServiceInstanceOnLocalServer()
	{
		bool result = true;
		SPServer sPServer = (SPServer)SPConfigurationDatabase.Local.GetObject(SPServer.Local.Id, checkInMemoryCache: false, checkFileSystemCache: false);
		foreach (SPServiceInstance serviceInstance in sPServer.ServiceInstances)
		{
			if (m_ServiceId == serviceInstance.Service.Id)
			{
				_ = (SPService)SPConfigurationDatabase.Local.GetObject(serviceInstance.Service.Id, checkInMemoryCache: false, checkFileSystemCache: false);
				try
				{
					ULS.SendTraceTag(8185600u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Fixing the status of service instance: {0}", serviceInstance.TypeName);
					SPServerRoleManager localOrThrow = SPServerRoleManager.LocalOrThrow;
					localOrThrow.ConfigureServiceInstance(serviceInstance);
					ULS.SendTraceTag(8185601u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed fixing the status of service instance: {0}", serviceInstance.TypeName);
				}
				catch (Exception ex)
				{
					result = false;
					ULS.SendExceptionTag(8185602u, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to fix the status of service instance: {0}. Error: {1}", serviceInstance.TypeName, ex.ToString());
				}
			}
		}
		return result;
	}

	private static string GetJobname(SPServer server, SPService service)
	{
		string text = "job-autoprovision-service-instances-" + server.Name.ToLower();
		if (service != null)
		{
			text = text + "-" + service.Id.ToString().ToLower();
		}
		return text;
	}
}
