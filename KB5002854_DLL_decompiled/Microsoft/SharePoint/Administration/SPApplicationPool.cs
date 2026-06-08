using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("B8369089-08AD-4978-B1CB-C597B5E90F64")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPApplicationPool : SPProcessIdentity
{
	public SPApplicationPool()
	{
	}

	public SPApplicationPool(string name, SPWebService service)
		: base(name, service)
	{
		using (SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(name))
		{
			if (sPIisApplicationPool.Exists)
			{
				base.CurrentIdentityType = sPIisApplicationPool.CurrentIdentityType;
				base.Username = sPIisApplicationPool.Username;
				SetPassword(sPIisApplicationPool.Password);
			}
			else
			{
				base.CurrentIdentityType = IdentityType.NetworkService;
			}
		}
		if (service.Name == SPConstants.AdminObjectName)
		{
			base.IsCredentialUpdateEnabled = false;
			base.IsCredentialDeploymentEnabled = false;
		}
	}

	public override void Provision()
	{
		if (null == base.ManagedAccount)
		{
			ProvisionInternal(null);
		}
		else
		{
			base.ManagedAccount.Deploy(this);
		}
	}

	public override void Unprovision()
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPProvisioningAssistant.UnprovisionApplicationPool(Name);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		try
		{
			administrationOperation.DoUnprovisionApplicationPool(Name);
		}
		catch (RemotingException)
		{
			throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
		}
	}

	public void UnprovisionGlobally()
	{
		Unprovision();
		if (SPFarm.Local.TimerService.Instances.Count > 1)
		{
			SPApplicationPoolUnprovisioningJobDefinition sPApplicationPoolUnprovisioningJobDefinition = new SPApplicationPoolUnprovisioningJobDefinition(this);
			sPApplicationPoolUnprovisioningJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			sPApplicationPoolUnprovisioningJobDefinition.Update();
		}
		else
		{
			Delete();
		}
	}

	protected internal virtual void OnPasswordChange(SPManagedAccount.EventType eventType)
	{
	}

	public virtual void UpdateCredentials(string formerUsername)
	{
		SPWebService sPWebService = base.Parent as SPWebService;
		if (sPWebService == null)
		{
			return;
		}
		if (sPWebService.Name == SPConstants.AdminObjectName)
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			if (local != null)
			{
				local.UpdateCredentials(formerUsername);
			}
		}
		SPServiceApplication.RaiseDependentProcessIdentityChangedEvent(base.Farm);
	}

	public override void Update()
	{
		base.Update();
		if (SPManager.PeekIsUpgradeRunning())
		{
			return;
		}
		SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(base.Farm);
		if (!(instanceLocalToFarm != null))
		{
			return;
		}
		using SPSite sPSite = HelpCollectionManager.GetHelpSiteCollection();
		if (sPSite != null)
		{
			bool administratorOperationMode = sPSite.AdministratorOperationMode;
			sPSite.AdministratorOperationMode = true;
			SPWeb rootWeb = sPSite.RootWeb;
			HelpCollectionManager.RefreshHelpGroupMembership(rootWeb);
			SPList helpLibrary = HelpCollectionManager.GetHelpLibrary(rootWeb);
			if (helpLibrary != null)
			{
				HelpCollectionManager.SetHelpLibraryPermissions(helpLibrary);
			}
			sPSite.AdministratorOperationMode = administratorOperationMode;
		}
	}

	internal void ProvisionInternal(SecureString sstrPassword)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPProvisioningAssistant.ProvisionApplicationPool(Name, (int)base.CurrentIdentityType, base.Username, sstrPassword);
		}
		else
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			try
			{
				int currentIdentityType = (int)base.CurrentIdentityType;
				administrationOperation.DoProvisionApplicationPool(Name, currentIdentityType, base.Username, SPSecureString.ToString(sstrPassword));
			}
			catch (RemotingException ex)
			{
				throw new InvalidOperationException(SPResource.GetString("CannotContactAdminService", ex.Message));
			}
			catch (Exception ex2)
			{
				ULSEvent.eventULS7038.Send(SPResource.GetString("ApplicationPoolProvisionEvent", Name, SPUtilityInternal.CurrentUserIdentity.Name), ex2.Message);
				throw;
			}
		}
		ULSEvent.eventULS7039.Send(SPResource.GetString("ApplicationPoolProvisionEvent", Name, SPUtilityInternal.CurrentUserIdentity.Name));
		ProvisionInternal(sstrPassword, isRunningInTimer: false);
	}

	internal void Recycle()
	{
		using SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(Name);
		sPIisApplicationPool.Recycle();
	}
}
