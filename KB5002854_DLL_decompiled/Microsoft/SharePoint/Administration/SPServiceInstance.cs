using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("983C4B09-FBC0-4f4b-92BC-42FABF556ED5")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPServiceInstance : SPPersistedUpgradableObject
{
	[Persisted]
	private SPService m_Service;

	[Persisted]
	private bool m_timerJobError;

	private SPActionLink m_ManageLink;

	private SPActionLink m_ProvisionLink;

	public override string TypeName => Service.TypeName;

	public SPServer Server => (SPServer)base.Parent;

	public SPService Service => m_Service;

	public string Instance
	{
		get
		{
			return Name;
		}
		set
		{
			Name = value;
		}
	}

	[Obsolete("Roles have been deprecated.")]
	public virtual ICollection<string> Roles => null;

	public virtual bool Hidden
	{
		get
		{
			if (!(Service != null))
			{
				return false;
			}
			return Service.Hidden;
		}
	}

	public virtual bool SystemService
	{
		get
		{
			if (!(Service != null))
			{
				return false;
			}
			return Service.SystemService;
		}
	}

	public virtual string Description => string.Empty;

	internal bool TimerJobError
	{
		get
		{
			return m_timerJobError;
		}
		set
		{
			m_timerJobError = value;
		}
	}

	public virtual SPActionLink ManageLink
	{
		get
		{
			if (m_ManageLink == null)
			{
				m_ManageLink = new SPActionLink(SPActionLinkType.None);
			}
			return m_ManageLink;
		}
	}

	public virtual SPActionLink ProvisionLink
	{
		get
		{
			if (m_ProvisionLink == null)
			{
				m_ProvisionLink = new SPActionLink(SPActionLinkType.ObjectModel);
			}
			return m_ProvisionLink;
		}
	}

	public virtual SPActionLink UnprovisionLink
	{
		get
		{
			string promptMessage = SPResource.GetString("UnprovisioningServiceInstancePrompt", TypeName, Server.DisplayName);
			return new SPActionLink(SPActionLinkType.ObjectModel, null, promptMessage);
		}
	}

	public virtual SPActionLink ReprovisionLink
	{
		get
		{
			string promptMessage = SPResource.GetString("ReprovisionServiceInstancePrompt", TypeName, Server.DisplayName);
			return new SPActionLink(SPActionLinkType.ObjectModel, null, promptMessage);
		}
	}

	protected virtual bool ProvisionUpdateStatus => true;

	public SPServiceInstance()
	{
	}

	protected SPServiceInstance(string name, SPServer server, SPService service)
		: base(name, server)
	{
		if (service == null)
		{
			throw new ArgumentNullException("service");
		}
		Status = SPObjectStatus.Disabled;
		m_Service = service;
	}

	public override void Provision()
	{
		if (Server.Id != SPServer.Local.Id)
		{
			throw new SPException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("ServiceInstanceProvisionMismatch"), new object[3]
			{
				TypeName,
				SPServer.Local.DisplayName,
				Server.DisplayName
			}));
		}
		base.Provision();
		RunWithConcurrencyRetries(delegate
		{
			if (ProvisionUpdateStatus)
			{
				Status = SPObjectStatus.Online;
			}
			TimerJobError = false;
			Update();
		});
	}

	public override void Unprovision()
	{
		base.Unprovision();
		RunWithConcurrencyRetries(delegate
		{
			Status = SPObjectStatus.Disabled;
			TimerJobError = false;
			Update();
		});
	}

	public virtual bool ShouldProvision(SPServerRole serverRole)
	{
		if (serverRole == SPServerRole.Invalid)
		{
			ULS.SendTraceTag(8247523u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "SPServiceInstnace.ShouldProvision is receiving SPServerRole.Invalid as parameter");
		}
		return false;
	}

	internal bool ShouldProvisionInternal(SPServerRole serverRole)
	{
		switch (serverRole)
		{
		case SPServerRole.ApplicationWithSearch:
			if (!ShouldProvision(SPServerRole.ApplicationWithSearch) && !ShouldProvision(SPServerRole.Application))
			{
				return ShouldProvision(SPServerRole.Search);
			}
			return true;
		case SPServerRole.WebFrontEndWithDistributedCache:
			if (!ShouldProvision(SPServerRole.WebFrontEndWithDistributedCache) && !ShouldProvision(SPServerRole.WebFrontEnd))
			{
				return ShouldProvision(SPServerRole.DistributedCache);
			}
			return true;
		default:
			return ShouldProvision(serverRole);
		}
	}

	public virtual bool IsReadyForRoleConversion(SPServerRole newRole, out IEnumerable<string> errorMessages)
	{
		errorMessages = new List<string>();
		return true;
	}
}
