using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("EE62DD8D-071F-4378-BFC0-D395126C66B7")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServiceInstanceJobDefinition : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private SPServiceInstance m_serviceInstance;

	[Persisted]
	private SPServiceInstanceJobKind m_jobKind;

	[Persisted]
	private SPObjectStatus m_previousStatus;

	public override string DisplayName => string.Format(format: SPResource.GetString(m_jobKind switch
	{
		SPServiceInstanceJobKind.Provision => "ProvisioningServiceInstance", 
		SPServiceInstanceJobKind.Unprovision => "UnprovisioningServiceInstance", 
		SPServiceInstanceJobKind.Reprovision => "ReprovisioningServiceInstance", 
		_ => throw new Exception("Invalid m_task value"), 
	}), provider: CultureInfo.InvariantCulture, args: new object[2]
	{
		m_serviceInstance.TypeName,
		m_serviceInstance.Server.Name
	});

	public override string Description => SPResource.GetString("ServiceInstanceJobDescription");

	public SPServiceInstanceJobDefinition()
	{
	}

	public SPServiceInstanceJobDefinition(SPServiceInstance serviceInstance, bool provision)
		: this(serviceInstance, (!provision) ? SPServiceInstanceJobKind.Unprovision : SPServiceInstanceJobKind.Provision)
	{
	}

	public SPServiceInstanceJobDefinition(SPServiceInstance serviceInstance, SPServiceInstanceJobKind jobKind)
		: base(string.Format(CultureInfo.InvariantCulture, "job-service-instance-{0}", new object[1] { serviceInstance.Id.ToString() }), serviceInstance.Farm.TimerService, serviceInstance.Server, SPJobLockType.None)
	{
		m_serviceInstance = serviceInstance;
		m_jobKind = jobKind;
	}

	public override void Update()
	{
		if (!base.WasCreated)
		{
			m_previousStatus = m_serviceInstance.Status;
			if (m_jobKind == SPServiceInstanceJobKind.Provision)
			{
				SetStatus(SPObjectStatus.Provisioning);
			}
			else
			{
				SetStatus(SPObjectStatus.Unprovisioning);
			}
		}
		base.Update();
	}

	private void SetStatus(SPObjectStatus status)
	{
		m_serviceInstance.Status = status;
		m_serviceInstance.Update();
	}

	public override void Execute(Guid targetInstanceId)
	{
		try
		{
			m_serviceInstance.RunWithConcurrencyRetries(delegate
			{
				switch (m_jobKind)
				{
				case SPServiceInstanceJobKind.Provision:
					m_serviceInstance.Provision();
					break;
				case SPServiceInstanceJobKind.Unprovision:
					m_serviceInstance.Unprovision();
					break;
				case SPServiceInstanceJobKind.Reprovision:
					m_serviceInstance.Unprovision();
					m_serviceInstance.Provision();
					break;
				default:
					throw new Exception("Invalid job kind");
				}
			});
		}
		catch (Exception ex)
		{
			ULSEvent.eventWSSServiceProvisionFailed.Send(m_serviceInstance.Name, m_serviceInstance.Service.TypeName, SPServer.Local.Address, ex.Message);
			ULSEvent.eventULS3899.Send(SPResource.GetString("ServiceInstanceJobError", m_serviceInstance.TypeName, m_serviceInstance.Id.ToString(), ex.Message));
			ULS.SendExceptionTag(1664381543u, ULSCat.msoulscat_WSS_Topology, ex);
			m_serviceInstance.TimerJobError = true;
			SetStatus(m_previousStatus);
			throw;
		}
	}
}
