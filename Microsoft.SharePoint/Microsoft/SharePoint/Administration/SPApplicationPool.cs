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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200072F RID: 1839
	[Guid("B8369089-08AD-4978-B1CB-C597B5E90F64")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPApplicationPool : SPProcessIdentity
	{
		// Token: 0x060047DC RID: 18396 RVA: 0x002357B4 File Offset: 0x002339B4
		public SPApplicationPool()
		{
		}

		// Token: 0x060047DD RID: 18397 RVA: 0x002357BC File Offset: 0x002339BC
		public SPApplicationPool(string name, SPWebService service)
			: base(name, service)
		{
			using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(name))
			{
				if (spiisApplicationPool.Exists)
				{
					base.CurrentIdentityType = spiisApplicationPool.CurrentIdentityType;
					base.Username = spiisApplicationPool.Username;
					base.SetPassword(spiisApplicationPool.Password);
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

		// Token: 0x060047DE RID: 18398 RVA: 0x0023584C File Offset: 0x00233A4C
		public override void Provision()
		{
			if (null == base.ManagedAccount)
			{
				this.ProvisionInternal(null);
				return;
			}
			base.ManagedAccount.Deploy(this);
		}

		// Token: 0x060047DF RID: 18399 RVA: 0x00235870 File Offset: 0x00233A70
		public override void Unprovision()
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPProvisioningAssistant.UnprovisionApplicationPool(this.Name);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			try
			{
				administrationOperation.DoUnprovisionApplicationPool(this.Name);
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
		}

		// Token: 0x060047E0 RID: 18400 RVA: 0x002358CC File Offset: 0x00233ACC
		public void UnprovisionGlobally()
		{
			this.Unprovision();
			if (SPFarm.Local.TimerService.Instances.Count > 1)
			{
				new SPApplicationPoolUnprovisioningJobDefinition(this)
				{
					Schedule = new SPOneTimeSchedule(DateTime.Now)
				}.Update();
				return;
			}
			this.Delete();
		}

		// Token: 0x060047E1 RID: 18401 RVA: 0x0023591A File Offset: 0x00233B1A
		protected internal virtual void OnPasswordChange(SPManagedAccount.EventType eventType)
		{
		}

		// Token: 0x060047E2 RID: 18402 RVA: 0x0023591C File Offset: 0x00233B1C
		public virtual void UpdateCredentials(string formerUsername)
		{
			SPWebService spwebService = base.Parent as SPWebService;
			if (spwebService == null)
			{
				return;
			}
			if (spwebService.Name == SPConstants.AdminObjectName)
			{
				SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
				if (local != null)
				{
					local.UpdateCredentials(formerUsername);
				}
			}
			SPServiceApplication.RaiseDependentProcessIdentityChangedEvent(base.Farm);
		}

		// Token: 0x060047E3 RID: 18403 RVA: 0x00235974 File Offset: 0x00233B74
		public override void Update()
		{
			base.Update();
			if (!SPManager.PeekIsUpgradeRunning())
			{
				SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(base.Farm);
				if (instanceLocalToFarm != null)
				{
					using (SPSite helpSiteCollection = HelpCollectionManager.GetHelpSiteCollection())
					{
						if (helpSiteCollection != null)
						{
							bool administratorOperationMode = helpSiteCollection.AdministratorOperationMode;
							helpSiteCollection.AdministratorOperationMode = true;
							SPWeb rootWeb = helpSiteCollection.RootWeb;
							HelpCollectionManager.RefreshHelpGroupMembership(rootWeb);
							SPList helpLibrary = HelpCollectionManager.GetHelpLibrary(rootWeb);
							if (helpLibrary != null)
							{
								HelpCollectionManager.SetHelpLibraryPermissions(helpLibrary);
							}
							helpSiteCollection.AdministratorOperationMode = administratorOperationMode;
						}
					}
				}
			}
		}

		// Token: 0x060047E4 RID: 18404 RVA: 0x00235A00 File Offset: 0x00233C00
		internal void ProvisionInternal(SecureString sstrPassword)
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPProvisioningAssistant.ProvisionApplicationPool(this.Name, (int)base.CurrentIdentityType, base.Username, sstrPassword);
			}
			else
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				try
				{
					int currentIdentityType = (int)base.CurrentIdentityType;
					administrationOperation.DoProvisionApplicationPool(this.Name, currentIdentityType, base.Username, SPSecureString.ToString(sstrPassword));
				}
				catch (RemotingException ex)
				{
					throw new InvalidOperationException(SPResource.GetString("CannotContactAdminService", new object[] { ex.Message }));
				}
				catch (Exception ex2)
				{
					ULSEvent.eventULS7038.Send(SPResource.GetString("ApplicationPoolProvisionEvent", new object[]
					{
						this.Name,
						Microsoft.SharePoint.Utilities.SPUtilityInternal.CurrentUserIdentity.Name
					}), ex2.Message);
					throw;
				}
			}
			ULSEvent.eventULS7039.Send(SPResource.GetString("ApplicationPoolProvisionEvent", new object[]
			{
				this.Name,
				Microsoft.SharePoint.Utilities.SPUtilityInternal.CurrentUserIdentity.Name
			}));
			base.ProvisionInternal(sstrPassword, false);
		}

		// Token: 0x060047E5 RID: 18405 RVA: 0x00235B18 File Offset: 0x00233D18
		internal void Recycle()
		{
			using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(this.Name))
			{
				spiisApplicationPool.Recycle();
			}
		}
	}
}
