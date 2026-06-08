using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("38293FA6-22D3-4BAC-8EAD-7E3D6B7CF927")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPIisWebServiceInstance : SPServiceInstance
{
	private SPIisWebServiceSettings ServiceSettings => ((SPIisWebService)base.Service).Settings;

	protected SPIisWebServiceInstance()
	{
	}

	protected SPIisWebServiceInstance(SPServer server, SPIisWebService service)
		: base(SPConstants.DefaultLocalObjectName, server, service)
	{
	}

	public override void Provision()
	{
		VerifyLocalMachine();
		ServiceSettings.ProvisionLocal();
		foreach (SPServiceApplication application in (base.Service as SPIisWebService).Applications)
		{
			((IServiceApplicationAdministration)application)?.ProvisionLocal((SPServiceInstance)this);
		}
		base.Provision();
	}

	public override void Unprovision()
	{
		VerifyLocalMachine();
		foreach (SPServiceApplication application in (base.Service as SPIisWebService).Applications)
		{
			((IServiceApplicationAdministration)application)?.UnprovisionLocal((SPServiceInstance)this);
		}
		base.Unprovision();
	}

	private void VerifyLocalMachine()
	{
		SPServer local = SPServer.Local;
		if (null == local || local.Id != base.Server.Id)
		{
			throw new InvalidOperationException();
		}
	}
}
