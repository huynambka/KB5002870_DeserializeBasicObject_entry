using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("5dadf271-9344-4d23-9a6a-1e909ff6339a")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageServiceInstance : SPServiceInstance
{
	private SPUsageLogImporter m_UsageLogImporter;

	public override string TypeName => SPResource.GetString("SPUsageServiceInstanceTypeName");

	internal SPUsageLogImporter UsageLogImporter
	{
		get
		{
			if (m_UsageLogImporter == null)
			{
				m_UsageLogImporter = new SPUsageLogImporter();
			}
			return m_UsageLogImporter;
		}
	}

	public SPUsageServiceInstance()
	{
	}

	public SPUsageServiceInstance(SPServer server, SPUsageService service)
		: this(SPConstants.DefaultLocalObjectName, server, service)
	{
	}

	internal SPUsageServiceInstance(string name, SPServer server, SPUsageService service)
		: base(name, server, service)
	{
	}

	public override void Provision()
	{
		ULS.SendTraceTag(943023718u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin usage service instance provisioning.");
		SPUsageService sPUsageService = base.Service as SPUsageService;
		if (sPUsageService != null && sPUsageService.Status != SPObjectStatus.Online)
		{
			ULS.SendTraceTag(943023719u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ensure usage service is provisioned.");
			sPUsageService.Provision();
			sPUsageService.Update();
		}
		base.Provision();
		SPUsageManager local = SPUsageManager.Local;
		if (local != null)
		{
			local.Provision();
		}
		ULS.SendTraceTag(943023720u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended usage service instance provisioning.");
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (SPServerRole.SingleServerFarm != serverRole && SPServerRole.Application != serverRole && SPServerRole.WebFrontEnd != serverRole && SPServerRole.DistributedCache != serverRole && SPServerRole.Search != serverRole)
		{
			return SPServerRole.Custom == serverRole;
		}
		return true;
	}

	internal static SPUsageServiceInstance GetServiceInstance()
	{
		SPServer local = SPServer.Local;
		if (null == local)
		{
			return null;
		}
		return local.ServiceInstances.GetValue<SPUsageServiceInstance>();
	}

	internal static SPUsageServiceInstance GetServiceInstance(SPServer server)
	{
		if (null == server)
		{
			return null;
		}
		return server.ServiceInstances.GetValue<SPUsageServiceInstance>();
	}

	internal bool TryGetPropertyValue<T>(string name, out T value)
	{
		return TryGetPropertyValue(name, out value, default(T));
	}

	internal bool TryGetPropertyValue<T>(string name, out T value, T defaultValue)
	{
		if (!base.Properties.ContainsKey(name))
		{
			value = defaultValue;
			return false;
		}
		value = (T)base.Properties[name];
		return true;
	}
}
