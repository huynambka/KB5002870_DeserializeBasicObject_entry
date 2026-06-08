using System;
using System.Configuration;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("CF95E84F-06C4-4983-BB4F-86DD7B45D1F4")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPServiceApplicationProxy : SPPersistedUpgradableObject
{
	private static Guid KillSwitchServiceApplicationProxyLogDeletion = new Guid("15A88B73-B726-4638-AF37-2DCA988C4B2C");

	public virtual SPAdministrationLink ManageLink => null;

	public virtual SPAdministrationLink PropertiesLink => null;

	protected SPServiceApplicationProxy()
	{
	}

	protected SPServiceApplicationProxy(string name, SPServiceProxy serviceProxy)
		: base(name, serviceProxy)
	{
		Status = SPObjectStatus.Disabled;
	}

	public override void Provision()
	{
		base.Provision();
		Status = SPObjectStatus.Online;
		Update();
	}

	public override void Delete()
	{
		if (!SPKillSwitch.IsActivated(KillSwitchServiceApplicationProxyLogDeletion, "8/3/2016", "Log service application proxy deletion."))
		{
			ULS.SendTraceTag(19776666u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Deleting service application proxy. Id: '{0}'. Name: '{1}'. Display name: '{2}'. Type: '{3}'.", base.Id, Name, DisplayName, TypeName);
		}
		base.Farm.ServiceApplicationProxyGroups.Remove(this);
		base.Delete();
	}

	public sealed override void Unprovision()
	{
		Unprovision(deleteData: false);
	}

	public virtual void Unprovision(bool deleteData)
	{
		if (!SPKillSwitch.IsActivated(KillSwitchServiceApplicationProxyLogDeletion, "8/3/2016", "Log service application proxy deletion."))
		{
			ULS.SendTraceTag(19776667u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning service application proxy. Id: '{0}'. Name: '{1}'. Display name: '{2}'. Type: '{3}'.", base.Id, Name, DisplayName, TypeName);
		}
		base.Unprovision();
		Status = SPObjectStatus.Disabled;
		Update();
	}

	protected virtual Configuration OpenClientConfiguration(string filePath)
	{
		return ClientConfigurationManager.OpenClientConfiguration(filePath, Name);
	}
}
