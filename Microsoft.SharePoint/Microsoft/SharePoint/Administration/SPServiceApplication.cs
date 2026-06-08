using System;
using System.Collections.Generic;
using System.Configuration;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B33 RID: 2867
	[Guid("077F24BA-28F8-4B4C-B981-DD68A02CA479")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPServiceApplication : SPPersistedUpgradableObject, IServiceApplicationAdministration
	{
		// Token: 0x170023AA RID: 9130
		// (get) Token: 0x06007A95 RID: 31381 RVA: 0x00387C05 File Offset: 0x00385E05
		protected Dictionary<string, string> Details
		{
			get
			{
				return this.m_Details.Value;
			}
		}

		// Token: 0x170023AB RID: 9131
		// (get) Token: 0x06007A96 RID: 31382 RVA: 0x00387C14 File Offset: 0x00385E14
		internal static SPServiceApplication Current
		{
			get
			{
				SPServiceApplication spserviceApplication = null;
				SPServiceApplicationConfigurationSection spserviceApplicationConfigurationSection = (SPServiceApplicationConfigurationSection)ConfigurationManager.GetSection("microsoft.sharepoint/serviceApplications");
				if (spserviceApplicationConfigurationSection != null)
				{
					Guid applicationId = spserviceApplicationConfigurationSection.ApplicationId;
					if (Guid.Empty != applicationId)
					{
						SPFarm local = SPFarm.Local;
						if (null != local)
						{
							spserviceApplication = local.GetObject(applicationId) as SPServiceApplication;
						}
					}
				}
				return spserviceApplication;
			}
		}

		// Token: 0x06007A97 RID: 31383 RVA: 0x00387C6E File Offset: 0x00385E6E
		protected SPServiceApplication()
		{
		}

		// Token: 0x06007A98 RID: 31384 RVA: 0x00387CAC File Offset: 0x00385EAC
		protected SPServiceApplication(string name, SPService service)
			: base(name, service)
		{
			this.Status = SPObjectStatus.Disabled;
			if (service != null)
			{
				this.Details["Service"] = service.TypeName;
			}
			this.m_IsUpdate = false;
		}

		// Token: 0x170023AC RID: 9132
		// (get) Token: 0x06007A99 RID: 31385 RVA: 0x00387D1D File Offset: 0x00385F1D
		public SPService Service
		{
			get
			{
				return (SPService)base.Parent;
			}
		}

		// Token: 0x170023AD RID: 9133
		// (get) Token: 0x06007A9A RID: 31386 RVA: 0x00387D2A File Offset: 0x00385F2A
		// (set) Token: 0x06007A9B RID: 31387 RVA: 0x00387D32 File Offset: 0x00385F32
		public override string Name
		{
			get
			{
				return base.Name;
			}
			set
			{
				if (base.Name != value)
				{
					base.Name = value;
					this.Details["Name"] = value;
				}
			}
		}

		// Token: 0x170023AE RID: 9134
		// (get) Token: 0x06007A9C RID: 31388 RVA: 0x00387D5A File Offset: 0x00385F5A
		public virtual SPPersistedObjectCollection<SPServiceInstance> ServiceInstances
		{
			get
			{
				return ((SPService)base.Parent).Instances;
			}
		}

		// Token: 0x170023AF RID: 9135
		// (get) Token: 0x06007A9D RID: 31389 RVA: 0x00387D6C File Offset: 0x00385F6C
		internal virtual IEnumerable<SPServiceInstance> LocalServiceInstances
		{
			get
			{
				return this.GetServiceInstances(SPServer.Local);
			}
		}

		// Token: 0x06007A9E RID: 31390 RVA: 0x00387F3C File Offset: 0x0038613C
		internal virtual IEnumerable<SPServiceInstance> GetServiceInstances(SPServer server)
		{
			if (null != server)
			{
				foreach (SPServiceInstance serviceInstance in this.ServiceInstances)
				{
					if (serviceInstance.Server == server)
					{
						yield return serviceInstance;
					}
				}
			}
			yield break;
		}

		// Token: 0x06007A9F RID: 31391 RVA: 0x00387F60 File Offset: 0x00386160
		public override void Update()
		{
			base.Update();
			if (this.m_IsUpdate)
			{
				if (this.Details.Count != 0)
				{
					SPAdministratorActionProvider.LogAdministratorAction("Administration.ServiceApplication.Edit", this.DisplayName, this.Details);
					return;
				}
			}
			else
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.ServiceApplication.New", this.DisplayName, this.Details);
				this.m_IsUpdate = true;
			}
		}

		// Token: 0x06007AA0 RID: 31392 RVA: 0x00387FBC File Offset: 0x003861BC
		public override void Delete()
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.ServiceApplication.Remove", this.DisplayName, null);
			base.Delete();
		}

		// Token: 0x170023B0 RID: 9136
		// (get) Token: 0x06007AA1 RID: 31393 RVA: 0x00387FD8 File Offset: 0x003861D8
		// (set) Token: 0x06007AA2 RID: 31394 RVA: 0x00388004 File Offset: 0x00386204
		public SPServiceApplicationProxyGroup ServiceApplicationProxyGroup
		{
			get
			{
				SPServiceApplicationProxyGroup serviceApplicationProxyGroup = this.m_ServiceApplicationProxyGroup;
				if (null == serviceApplicationProxyGroup)
				{
					return SPServiceApplicationProxyGroup.GetDefault(base.Farm);
				}
				return serviceApplicationProxyGroup;
			}
			set
			{
				if (this.ServiceApplicationProxyGroup != value)
				{
					this.Details["ServiceApplicationProxyGroup"] = ((value != null) ? value.DisplayName : "");
				}
				if (value == SPServiceApplicationProxyGroup.GetDefault(base.Farm))
				{
					this.m_ServiceApplicationProxyGroup = null;
					return;
				}
				this.m_ServiceApplicationProxyGroup = value;
			}
		}

		// Token: 0x06007AA3 RID: 31395 RVA: 0x00388068 File Offset: 0x00386268
		public IAsyncResult BeginProvision(AsyncCallback callback, object state)
		{
			ULS.SendTraceTag(1718039671U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Beginning asynchronous provisioning for service application with name '{0}' and type '{1}'.", new object[]
			{
				this.Name,
				base.GetType().FullName
			});
			IAsyncResult asyncResult;
			if (SPServerRole.SingleServerFarm == SPServer.LocalServerRole || SPServerRole.SingleServer == SPServer.LocalServerRole)
			{
				if (SPServerRole.SingleServer == SPServer.LocalServerRole)
				{
					ULS.SendTraceTag(7905500U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				}
				SPServiceProvisioningDelegate spserviceProvisioningDelegate = new SPServiceProvisioningDelegate(SPServiceApplicationProvisioningAssistant.ExecuteProvisioningTask);
				asyncResult = spserviceProvisioningDelegate.BeginInvoke(SPServiceApplicationProvisioningTask.Provision, this, WindowsIdentity.GetCurrent(), ULS.CorrelationGet(), callback, state);
			}
			else
			{
				SPServiceApplicationProvisioningJobDefinition spserviceApplicationProvisioningJobDefinition = new SPServiceApplicationProvisioningJobDefinition(this, SPServiceApplicationProvisioningTask.Provision);
				asyncResult = SPTimerJobUtility.RunOneTimeJob(spserviceApplicationProvisioningJobDefinition, SPConstants.DefaultAsynchronousJobTimeout, callback, state);
			}
			return asyncResult;
		}

		// Token: 0x06007AA4 RID: 31396 RVA: 0x00388118 File Offset: 0x00386318
		public void EndProvision(IAsyncResult asyncResult)
		{
			ULS.SendTraceTag(1718039672U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ending asynchronous provisioning for service application with name '{0}' and type '{1}'.", new object[]
			{
				this.Name,
				base.GetType().FullName
			});
			if (SPServerRole.SingleServerFarm == SPServer.LocalServerRole || SPServerRole.SingleServer == SPServer.LocalServerRole)
			{
				if (SPServerRole.SingleServer == SPServer.LocalServerRole)
				{
					ULS.SendTraceTag(7905501U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				}
				AsyncResult asyncResult2 = asyncResult as AsyncResult;
				if (asyncResult2 == null)
				{
					throw new InvalidOperationException();
				}
				SPServiceProvisioningDelegate spserviceProvisioningDelegate = asyncResult2.AsyncDelegate as SPServiceProvisioningDelegate;
				if (spserviceProvisioningDelegate == null)
				{
					throw new InvalidOperationException();
				}
				spserviceProvisioningDelegate.EndInvoke(asyncResult);
			}
			else
			{
				SPTimerJobAsyncResult sptimerJobAsyncResult = asyncResult as SPTimerJobAsyncResult;
				if (sptimerJobAsyncResult == null)
				{
					throw new InvalidOperationException();
				}
				sptimerJobAsyncResult.End();
			}
			ULS.SendTraceTag(1718039673U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed waiting for asynchronous provisioning for service application with name '{0}' and type '{1}'.", new object[]
			{
				this.Name,
				base.GetType().FullName
			});
		}

		// Token: 0x06007AA5 RID: 31397 RVA: 0x00388208 File Offset: 0x00386408
		public override void Provision()
		{
			if (!base.WasCreated)
			{
				throw new InvalidOperationException("Object must be updated before it can be provisioned.");
			}
			base.Provision();
			ULS.SendTraceTag(1718039674U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Raising the OnDependentProcessIdentityChanged event for service application with name '{0}' and type '{1}'.", new object[]
			{
				this.Name,
				base.GetType().FullName
			});
			this.OnDependentProcessIdentityChanged();
			this.Status = SPObjectStatus.Online;
			this.Update();
		}

		// Token: 0x06007AA6 RID: 31398 RVA: 0x00388278 File Offset: 0x00386478
		public IAsyncResult BeginUnprovision(AsyncCallback callback, object state)
		{
			ULS.SendTraceTag(1718039856U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Beginning asynchronous unprovisioning for service application with name '{0}' and type '{1}'.", new object[]
			{
				this.Name,
				base.GetType().FullName
			});
			IAsyncResult asyncResult;
			if (SPServerRole.SingleServerFarm == SPServer.LocalServerRole || SPServerRole.SingleServer == SPServer.LocalServerRole)
			{
				if (SPServerRole.SingleServer == SPServer.LocalServerRole)
				{
					ULS.SendTraceTag(7905502U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				}
				SPServiceProvisioningDelegate spserviceProvisioningDelegate = new SPServiceProvisioningDelegate(SPServiceApplicationProvisioningAssistant.ExecuteProvisioningTask);
				asyncResult = spserviceProvisioningDelegate.BeginInvoke(SPServiceApplicationProvisioningTask.Unprovision, this, WindowsIdentity.GetCurrent(), ULS.CorrelationGet(), callback, state);
			}
			else
			{
				SPServiceApplicationProvisioningJobDefinition spserviceApplicationProvisioningJobDefinition = new SPServiceApplicationProvisioningJobDefinition(this, SPServiceApplicationProvisioningTask.Unprovision);
				asyncResult = SPTimerJobUtility.RunOneTimeJob(spserviceApplicationProvisioningJobDefinition, SPConstants.DefaultAsynchronousJobTimeout, callback, state);
			}
			return asyncResult;
		}

		// Token: 0x06007AA7 RID: 31399 RVA: 0x00388328 File Offset: 0x00386528
		public void EndUnprovision(IAsyncResult asyncResult)
		{
			ULS.SendTraceTag(1718039857U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ending asynchronous unprovisioning for service application with name '{0}' and type '{1}'.", new object[]
			{
				this.Name,
				base.GetType().FullName
			});
			if (SPServerRole.SingleServerFarm == SPServer.LocalServerRole || SPServerRole.SingleServer == SPServer.LocalServerRole)
			{
				if (SPServerRole.SingleServer == SPServer.LocalServerRole)
				{
					ULS.SendTraceTag(7905503U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				}
				AsyncResult asyncResult2 = asyncResult as AsyncResult;
				if (asyncResult2 == null)
				{
					throw new InvalidOperationException();
				}
				SPServiceProvisioningDelegate spserviceProvisioningDelegate = asyncResult2.AsyncDelegate as SPServiceProvisioningDelegate;
				if (spserviceProvisioningDelegate == null)
				{
					throw new InvalidOperationException();
				}
				spserviceProvisioningDelegate.EndInvoke(asyncResult);
			}
			else
			{
				SPTimerJobAsyncResult sptimerJobAsyncResult = asyncResult as SPTimerJobAsyncResult;
				if (sptimerJobAsyncResult == null)
				{
					throw new InvalidOperationException();
				}
				sptimerJobAsyncResult.End();
			}
			ULS.SendTraceTag(1718039858U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed waiting for asynchronous unprovisioning for service application with name '{0}' and type '{1}'.", new object[]
			{
				this.Name,
				base.GetType().FullName
			});
		}

		// Token: 0x06007AA8 RID: 31400 RVA: 0x00388415 File Offset: 0x00386615
		public sealed override void Unprovision()
		{
			this.Unprovision(false);
		}

		// Token: 0x06007AA9 RID: 31401 RVA: 0x00388420 File Offset: 0x00386620
		public virtual void Unprovision(bool deleteData)
		{
			ULS.SendTraceTag(1718039859U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning the service application with name '{0}' and type '{1}'.", new object[]
			{
				this.Name,
				base.GetType().FullName
			});
			base.Unprovision();
			this.Status = SPObjectStatus.Disabled;
			this.Update();
		}

		// Token: 0x06007AAA RID: 31402 RVA: 0x00388478 File Offset: 0x00386678
		protected virtual void ProvisionInstances()
		{
			if (SPServer.LocalServerRole == SPServerRole.SingleServerFarm || SPServer.LocalServerRole == SPServerRole.SingleServer)
			{
				if (SPServer.LocalServerRole == SPServerRole.SingleServer)
				{
					ULS.SendTraceTag(7905504U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				}
				SPServer local = SPServer.Local;
				if (!(null != local))
				{
					return;
				}
				using (IEnumerator<SPServiceInstance> enumerator = this.ServiceInstances.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPServiceInstance spserviceInstance = enumerator.Current;
						if (null != spserviceInstance && spserviceInstance.Server == local)
						{
							ULS.SendTraceTag(1718039860U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning the local service instance for service application with name '{0}' and type '{1}'.", new object[]
							{
								this.Name,
								base.GetType().FullName
							});
							if (SPServerRoleManager.IsMinRoleFeatureEnabled() && spserviceInstance.Service.AutoProvision)
							{
								SPServerRoleManager.LocalOrThrow.ProvisionServiceInstance(spserviceInstance);
							}
							if (spserviceInstance.Status == SPObjectStatus.Online)
							{
								this.ProvisionLocal(spserviceInstance);
							}
							ULS.SendTraceTag(1718039861U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned the local service instance for service application with name '{0}' and type '{1}'.", new object[]
							{
								this.Name,
								base.GetType().FullName
							});
						}
					}
					return;
				}
			}
			if (!SPServerRoleManager.IsMinRoleFeatureEnabled() && !this.ExistsOnlineServiceInstance())
			{
				ULS.SendTraceTag(8185605U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "No service instances exist for service application with name '{0}' and type '{1}'.", new object[]
				{
					this.Name,
					base.GetType().FullName
				});
				return;
			}
			ULS.SendTraceTag(1718039863U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Scheduling service application instance provisioning job for service application with name '{0}' and type '{1}'.", new object[]
			{
				this.Name,
				base.GetType().FullName
			});
			SPServiceApplicationInstanceProvisioningJobDefinition spserviceApplicationInstanceProvisioningJobDefinition = new SPServiceApplicationInstanceProvisioningJobDefinition(this, SPServiceApplicationInstanceProvisioningTask.ProvisionLocal);
			SPTimerJobAsyncResult sptimerJobAsyncResult = SPTimerJobUtility.RunOneTimeJob(spserviceApplicationInstanceProvisioningJobDefinition, SPConstants.DefaultAsynchronousJobTimeout, null, null);
			if (!SPManager.PeekIsUpgradeRunning() && SPFarm.Joined)
			{
				ULS.SendTraceTag(1718039864U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Waiting for service application instance provisioning job to complete for service application with name '{0}' and type '{1}'.", new object[]
				{
					this.Name,
					base.GetType().FullName
				});
				sptimerJobAsyncResult.End();
				ULS.SendTraceTag(1718039865U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed waiting for the service application instance provisioning job for service application with name '{0}' and type '{1}'.", new object[]
				{
					this.Name,
					base.GetType().FullName
				});
			}
		}

		// Token: 0x06007AAB RID: 31403 RVA: 0x003886EC File Offset: 0x003868EC
		protected virtual void UnprovisionInstances()
		{
			if (SPServer.LocalServerRole == SPServerRole.SingleServerFarm || SPServer.LocalServerRole == SPServerRole.SingleServer)
			{
				if (SPServer.LocalServerRole == SPServerRole.SingleServer)
				{
					ULS.SendTraceTag(7905505U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				}
				SPServer local = SPServer.Local;
				if (!(null != local))
				{
					return;
				}
				using (IEnumerator<SPServiceInstance> enumerator = local.ServiceInstances.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPServiceInstance spserviceInstance = enumerator.Current;
						if (null != spserviceInstance && spserviceInstance.Status == SPObjectStatus.Online)
						{
							ULS.SendTraceTag(1718039905U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning the local service instance for service application with name '{0}' and type '{1}'.", new object[]
							{
								this.Name,
								base.GetType().FullName
							});
							this.UnprovisionLocal(spserviceInstance);
							if (SPServerRoleManager.IsMinRoleFeatureEnabled() && !this.Service.AutoProvision)
							{
								SPServerRoleManager.LocalOrThrow.UnprovisionServiceInstance(spserviceInstance);
							}
							ULS.SendTraceTag(1718039906U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully unprovisioned the local service instance for service application with name '{0}' and type '{1}'.", new object[]
							{
								this.Name,
								base.GetType().FullName
							});
						}
					}
					return;
				}
			}
			if (!SPServerRoleManager.IsMinRoleFeatureEnabled() && !this.ExistsOnlineServiceInstance())
			{
				ULS.SendTraceTag(1718039907U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "No online service instances exist for service application with name '{0}' and type '{1}'.", new object[]
				{
					this.Name,
					base.GetType().FullName
				});
				return;
			}
			ULS.SendTraceTag(1718039908U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Scheduling service application instance unprovisioning job for service application with name '{0}' and type '{1}'.", new object[]
			{
				this.Name,
				base.GetType().FullName
			});
			SPServiceApplicationInstanceProvisioningJobDefinition spserviceApplicationInstanceProvisioningJobDefinition = new SPServiceApplicationInstanceProvisioningJobDefinition(this, SPServiceApplicationInstanceProvisioningTask.UnprovisionLocal);
			SPTimerJobAsyncResult sptimerJobAsyncResult = SPTimerJobUtility.RunOneTimeJob(spserviceApplicationInstanceProvisioningJobDefinition, SPConstants.DefaultAsynchronousJobTimeout, null, null);
			if (!SPManager.PeekIsUpgradeRunning())
			{
				ULS.SendTraceTag(1718039909U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Waiting for service application instance unprovisioning job to complete for service application with name '{0}' and type '{1}'.", new object[]
				{
					this.Name,
					base.GetType().FullName
				});
				sptimerJobAsyncResult.End();
				ULS.SendTraceTag(1718039910U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The service application instance unprovisioning job has completed for service application with name '{0}' and type '{1}'.", new object[]
				{
					this.Name,
					base.GetType().FullName
				});
			}
		}

		// Token: 0x06007AAC RID: 31404 RVA: 0x0038894C File Offset: 0x00386B4C
		protected virtual void ProvisionLocal(SPServiceInstance serviceInstance)
		{
			if (null == serviceInstance)
			{
				throw new ArgumentNullException("serviceInstance");
			}
			if (serviceInstance.Server != SPServer.Local)
			{
				throw new InvalidOperationException(SPResource.GetString("ProvisionServiceApplicationNotLocalException", new object[0]));
			}
		}

		// Token: 0x06007AAD RID: 31405 RVA: 0x0038898A File Offset: 0x00386B8A
		protected virtual void UnprovisionLocal(SPServiceInstance serviceInstance)
		{
			if (null == serviceInstance)
			{
				throw new ArgumentNullException("serviceInstance");
			}
		}

		// Token: 0x170023B1 RID: 9137
		// (get) Token: 0x06007AAE RID: 31406 RVA: 0x003889A0 File Offset: 0x00386BA0
		protected virtual SPNamedCentralAdministrationRights[] AdministrationAccessRights
		{
			get
			{
				return new SPNamedCentralAdministrationRights[] { SPNamedCentralAdministrationRights.FullControl };
			}
		}

		// Token: 0x06007AAF RID: 31407 RVA: 0x003889C0 File Offset: 0x00386BC0
		public virtual SPCentralAdministrationSecurity GetAdministrationAccessControl()
		{
			SPCentralAdministrationAcl spcentralAdministrationAcl = new SPCentralAdministrationAcl(this.m_SerializedAdministrationAcl);
			return new SPCentralAdministrationSecurity(this.AdministrationAccessRights, spcentralAdministrationAcl);
		}

		// Token: 0x06007AB0 RID: 31408 RVA: 0x003889E8 File Offset: 0x00386BE8
		public virtual void SetAdministrationAccessControl(SPCentralAdministrationSecurity security)
		{
			if (base.PersistedStoreProvider != null && !base.PersistedStoreProvider.DoesCurrentUserHaveWritePermission(this))
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (security == null)
			{
				throw new ArgumentNullException("security");
			}
			string text = null;
			SPCentralAdministrationAcl spcentralAdministrationAcl = (SPCentralAdministrationAcl)security.ToAcl();
			if (spcentralAdministrationAcl != null)
			{
				text = spcentralAdministrationAcl.Serialize();
			}
			string serializedAdministrationAcl = this.m_SerializedAdministrationAcl;
			try
			{
				spcentralAdministrationAcl.OnUpdate();
				this.m_SerializedAdministrationAcl = text;
				this.Update();
			}
			catch
			{
				this.m_SerializedAdministrationAcl = serializedAdministrationAcl;
				throw;
			}
			this.m_AdministrationAcl = spcentralAdministrationAcl;
		}

		// Token: 0x06007AB1 RID: 31409 RVA: 0x00388A84 File Offset: 0x00386C84
		internal bool InternalCheckAdministrationAccess(SPCentralAdministrationRights rights)
		{
			return this.CheckAdministrationAccess(rights);
		}

		// Token: 0x06007AB2 RID: 31410 RVA: 0x00388A8D File Offset: 0x00386C8D
		protected virtual bool CheckAdministrationAccess(SPCentralAdministrationRights rights)
		{
			return base.Farm.CurrentUserIsAdministrator() || (this.m_AdministrationAcl != null && this.m_AdministrationAcl.DoesUserHavePermissions(rights));
		}

		// Token: 0x06007AB3 RID: 31411 RVA: 0x00388AB4 File Offset: 0x00386CB4
		protected virtual void DemandAdministrationAccess(SPCentralAdministrationRights accessRights)
		{
			if (!this.CheckAdministrationAccess(accessRights))
			{
				throw new SecurityException();
			}
		}

		// Token: 0x170023B2 RID: 9138
		// (get) Token: 0x06007AB4 RID: 31412 RVA: 0x00388AC5 File Offset: 0x00386CC5
		public virtual Guid ApplicationClassId
		{
			get
			{
				return base.GetType().GUID;
			}
		}

		// Token: 0x170023B3 RID: 9139
		// (get) Token: 0x06007AB5 RID: 31413 RVA: 0x00388AD2 File Offset: 0x00386CD2
		public virtual Version ApplicationVersion
		{
			get
			{
				return new Version("1.0.0.0");
			}
		}

		// Token: 0x06007AB6 RID: 31414 RVA: 0x00388ADE File Offset: 0x00386CDE
		public virtual bool IsConnected(SPServiceApplicationProxy proxy)
		{
			return false;
		}

		// Token: 0x170023B4 RID: 9140
		// (get) Token: 0x06007AB7 RID: 31415 RVA: 0x00388AE1 File Offset: 0x00386CE1
		public virtual SPAdministrationLink ManageLink
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170023B5 RID: 9141
		// (get) Token: 0x06007AB8 RID: 31416 RVA: 0x00388AE4 File Offset: 0x00386CE4
		public virtual SPAdministrationLink PropertiesLink
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170023B6 RID: 9142
		// (get) Token: 0x06007AB9 RID: 31417 RVA: 0x00388AE7 File Offset: 0x00386CE7
		public virtual SPAdministrationLink PermissionsLink
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007ABA RID: 31418 RVA: 0x00388D20 File Offset: 0x00386F20
		internal IEnumerable<SPServiceApplicationProxy> GetLocalConnectedProxies()
		{
			foreach (SPServiceProxy serviceProxy in base.Farm.ServiceProxies)
			{
				foreach (SPServiceApplicationProxy proxy in serviceProxy.ApplicationProxies)
				{
					if (this.IsConnected(proxy))
					{
						yield return proxy;
					}
				}
			}
			yield break;
		}

		// Token: 0x06007ABB RID: 31419 RVA: 0x00388D3D File Offset: 0x00386F3D
		protected internal virtual bool MigrateUserAccount(Guid subscriptionId, string oldPrincipalName, string newPrincipalName, IEnumerable<byte[]> allowedOldBinaryIds, byte[] newBinaryId)
		{
			return this.MigrateAccount(oldPrincipalName, newPrincipalName, allowedOldBinaryIds);
		}

		// Token: 0x06007ABC RID: 31420 RVA: 0x00388D49 File Offset: 0x00386F49
		protected internal virtual bool MigrateGroupAccount(Guid subscriptionId, string oldPrincipalName, string newPrincipalName, IEnumerable<byte[]> allowedOldBinaryIds, byte[] newBinaryId)
		{
			return this.MigrateAccount(oldPrincipalName, newPrincipalName, allowedOldBinaryIds);
		}

		// Token: 0x06007ABD RID: 31421 RVA: 0x00388D58 File Offset: 0x00386F58
		private bool MigrateAccount(string oldPrincipalName, string newPrincipalName, IEnumerable<byte[]> allowedOldBinaryIds)
		{
			SPCentralAdministrationAcl spcentralAdministrationAcl = (SPCentralAdministrationAcl)this.GetAdministrationAccessControl().ToAcl();
			bool flag = spcentralAdministrationAcl.MigrateUserAccount(oldPrincipalName, newPrincipalName, allowedOldBinaryIds);
			if (flag)
			{
				SPCentralAdministrationSecurity spcentralAdministrationSecurity = new SPCentralAdministrationSecurity(this.AdministrationAccessRights, spcentralAdministrationAcl);
				this.SetAdministrationAccessControl(spcentralAdministrationSecurity);
			}
			return flag;
		}

		// Token: 0x06007ABE RID: 31422 RVA: 0x003890B8 File Offset: 0x003872B8
		protected virtual IEnumerable<SecurityIdentifier> GetDependentProcessIdentities()
		{
			HashSet<SecurityIdentifier> dependentProcessIdentities = new HashSet<SecurityIdentifier>();
			foreach (SPServiceApplicationProxy spserviceApplicationProxy in this.GetLocalConnectedProxies())
			{
				foreach (SPServiceApplicationProxyGroup spserviceApplicationProxyGroup in base.Farm.ServiceApplicationProxyGroups)
				{
					if (spserviceApplicationProxyGroup.Contains(spserviceApplicationProxy))
					{
						SPWebService contentService = SPWebService.ContentService;
						if (null != contentService)
						{
							foreach (SPWebApplication spwebApplication in contentService.WebApplications)
							{
								if (spwebApplication.ServiceApplicationProxyGroup == spserviceApplicationProxyGroup)
								{
									SPApplicationPool applicationPool = spwebApplication.ApplicationPool;
									if (null != applicationPool)
									{
										dependentProcessIdentities.Add(applicationPool.GetCurrentSecurityIdentifier());
									}
								}
							}
						}
					}
				}
			}
			SPTimerService timerService = base.Farm.TimerService;
			if (null != timerService)
			{
				SPProcessIdentity processIdentity = timerService.ProcessIdentity;
				if (null != processIdentity)
				{
					dependentProcessIdentities.Add(processIdentity.CurrentSecurityIdentifier);
				}
			}
			foreach (SecurityIdentifier sid in dependentProcessIdentities)
			{
				yield return sid;
			}
			yield break;
		}

		// Token: 0x06007ABF RID: 31423 RVA: 0x003890D5 File Offset: 0x003872D5
		protected virtual void OnDependentProcessIdentityChanged()
		{
		}

		// Token: 0x06007AC0 RID: 31424 RVA: 0x003890D7 File Offset: 0x003872D7
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			if (string.IsNullOrEmpty(this.m_SerializedAdministrationAcl))
			{
				this.m_AdministrationAcl = null;
				return;
			}
			this.m_AdministrationAcl = new SPCentralAdministrationAcl(this.m_SerializedAdministrationAcl);
		}

		// Token: 0x06007AC1 RID: 31425 RVA: 0x00389108 File Offset: 0x00387308
		protected override bool HasAdditionalUpdateAccess()
		{
			bool flag = false;
			try
			{
				flag = this.CheckAdministrationAccess(SPCentralAdministrationRights.Write);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1651341110U, ULSCat.msoulscat_WSS_Topology, ex);
			}
			return flag;
		}

		// Token: 0x06007AC2 RID: 31426 RVA: 0x00389150 File Offset: 0x00387350
		private bool ExistsOnlineServiceInstance()
		{
			bool flag = false;
			foreach (SPServiceInstance spserviceInstance in this.ServiceInstances)
			{
				if (spserviceInstance.Status == SPObjectStatus.Online)
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x06007AC3 RID: 31427 RVA: 0x003891A8 File Offset: 0x003873A8
		internal static void RaiseDependentProcessIdentityChangedEvent(SPFarm farm)
		{
			if (null == farm)
			{
				return;
			}
			SPServiceApplication.UpdateApplicationsOnDependantProcessIdentityChanged(farm);
		}

		// Token: 0x06007AC4 RID: 31428 RVA: 0x003891BC File Offset: 0x003873BC
		internal static void UpdateApplicationsOnDependantProcessIdentityChanged(SPFarm farm)
		{
			if (null == farm)
			{
				throw new ArgumentNullException("farm");
			}
			if (SPServiceBackupRestoreUtilities.ShouldSuppressEventsForRestore())
			{
				return;
			}
			lock (SPServiceApplication.s_SynchronizationLock)
			{
				foreach (SPService spservice in farm.Services)
				{
					foreach (SPServiceApplication spserviceApplication in spservice.Applications)
					{
						IServiceApplicationAdministration serviceApplicationAdministration = spserviceApplication;
						if (serviceApplicationAdministration != null)
						{
							try
							{
								serviceApplicationAdministration.OnDependentProcessIdentityChanged();
							}
							catch (Exception ex)
							{
								ULSEvent.eventWSS_OnDependentProcessIdentityChangedEventFailure.Send(spserviceApplication.DisplayName, ex.Message);
								ULS.SendExceptionTag(1702311540U, ULSCat.msoulscat_WSS_Topology, ex);
							}
						}
					}
				}
			}
		}

		// Token: 0x06007AC5 RID: 31429 RVA: 0x003892CC File Offset: 0x003874CC
		void IServiceApplicationAdministration.ProvisionLocal(SPServiceInstance serviceInstance)
		{
			this.ProvisionLocal(serviceInstance);
		}

		// Token: 0x06007AC6 RID: 31430 RVA: 0x003892D5 File Offset: 0x003874D5
		void IServiceApplicationAdministration.UnprovisionLocal(SPServiceInstance serviceInstance)
		{
			this.UnprovisionLocal(serviceInstance);
		}

		// Token: 0x06007AC7 RID: 31431 RVA: 0x003892DE File Offset: 0x003874DE
		void IServiceApplicationAdministration.OnDependentProcessIdentityChanged()
		{
			this.OnDependentProcessIdentityChanged();
		}

		// Token: 0x04004567 RID: 17767
		internal const string BaseIdentityUriString = "urn:schemas-microsoft-com:sharepoint:service:";

		// Token: 0x04004568 RID: 17768
		internal const string AudienceUriString = "urn:schemas-microsoft-com:sharepoint:service";

		// Token: 0x04004569 RID: 17769
		private static object s_SynchronizationLock = new object();

		// Token: 0x0400456A RID: 17770
		[Persisted]
		private SPServiceApplicationProxyGroup m_ServiceApplicationProxyGroup;

		// Token: 0x0400456B RID: 17771
		[Persisted]
		private string m_SerializedAdministrationAcl;

		// Token: 0x0400456C RID: 17772
		private SPCentralAdministrationAcl m_AdministrationAcl;

		// Token: 0x0400456D RID: 17773
		private bool m_IsUpdate = true;

		// Token: 0x0400456E RID: 17774
		private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());
	}
}
