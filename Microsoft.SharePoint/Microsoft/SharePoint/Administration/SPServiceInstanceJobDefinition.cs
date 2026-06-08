using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AA4 RID: 2724
	[Guid("EE62DD8D-071F-4378-BFC0-D395126C66B7")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPServiceInstanceJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x060073C6 RID: 29638 RVA: 0x003548B0 File Offset: 0x00352AB0
		public SPServiceInstanceJobDefinition()
		{
		}

		// Token: 0x060073C7 RID: 29639 RVA: 0x003548B8 File Offset: 0x00352AB8
		public SPServiceInstanceJobDefinition(SPServiceInstance serviceInstance, bool provision)
			: this(serviceInstance, provision ? SPServiceInstanceJobKind.Provision : SPServiceInstanceJobKind.Unprovision)
		{
		}

		// Token: 0x060073C8 RID: 29640 RVA: 0x003548C8 File Offset: 0x00352AC8
		public SPServiceInstanceJobDefinition(SPServiceInstance serviceInstance, SPServiceInstanceJobKind jobKind)
			: base(string.Format(CultureInfo.InvariantCulture, "job-service-instance-{0}", new object[] { serviceInstance.Id.ToString() }), serviceInstance.Farm.TimerService, serviceInstance.Server, SPJobLockType.None)
		{
			this.m_serviceInstance = serviceInstance;
			this.m_jobKind = jobKind;
		}

		// Token: 0x17002186 RID: 8582
		// (get) Token: 0x060073C9 RID: 29641 RVA: 0x0035492C File Offset: 0x00352B2C
		public override string DisplayName
		{
			get
			{
				string text;
				switch (this.m_jobKind)
				{
				case SPServiceInstanceJobKind.Provision:
					text = "ProvisioningServiceInstance";
					break;
				case SPServiceInstanceJobKind.Unprovision:
					text = "UnprovisioningServiceInstance";
					break;
				case SPServiceInstanceJobKind.Reprovision:
					text = "ReprovisioningServiceInstance";
					break;
				default:
					throw new Exception("Invalid m_task value");
				}
				return string.Format(CultureInfo.InvariantCulture, SPResource.GetString(text, new object[0]), new object[]
				{
					this.m_serviceInstance.TypeName,
					this.m_serviceInstance.Server.Name
				});
			}
		}

		// Token: 0x060073CA RID: 29642 RVA: 0x003549B6 File Offset: 0x00352BB6
		public override void Update()
		{
			if (!base.WasCreated)
			{
				this.m_previousStatus = this.m_serviceInstance.Status;
				if (this.m_jobKind == SPServiceInstanceJobKind.Provision)
				{
					this.SetStatus(SPObjectStatus.Provisioning);
				}
				else
				{
					this.SetStatus(SPObjectStatus.Unprovisioning);
				}
			}
			base.Update();
		}

		// Token: 0x060073CB RID: 29643 RVA: 0x003549EF File Offset: 0x00352BEF
		private void SetStatus(SPObjectStatus status)
		{
			this.m_serviceInstance.Status = status;
			this.m_serviceInstance.Update();
		}

		// Token: 0x060073CC RID: 29644 RVA: 0x00354A6C File Offset: 0x00352C6C
		public override void Execute(Guid targetInstanceId)
		{
			try
			{
				this.m_serviceInstance.RunWithConcurrencyRetries(delegate
				{
					switch (this.m_jobKind)
					{
					case SPServiceInstanceJobKind.Provision:
						this.m_serviceInstance.Provision();
						return;
					case SPServiceInstanceJobKind.Unprovision:
						this.m_serviceInstance.Unprovision();
						return;
					case SPServiceInstanceJobKind.Reprovision:
						this.m_serviceInstance.Unprovision();
						this.m_serviceInstance.Provision();
						return;
					default:
						throw new Exception("Invalid job kind");
					}
				});
			}
			catch (Exception ex)
			{
				ULSEvent.eventWSSServiceProvisionFailed.Send(this.m_serviceInstance.Name, this.m_serviceInstance.Service.TypeName, SPServer.Local.Address, ex.Message);
				ULSEvent.eventULS3899.Send(SPResource.GetString("ServiceInstanceJobError", new object[]
				{
					this.m_serviceInstance.TypeName,
					this.m_serviceInstance.Id.ToString(),
					ex.Message
				}));
				ULS.SendExceptionTag(1664381543U, ULSCat.msoulscat_WSS_Topology, ex);
				this.m_serviceInstance.TimerJobError = true;
				this.SetStatus(this.m_previousStatus);
				throw;
			}
		}

		// Token: 0x17002187 RID: 8583
		// (get) Token: 0x060073CD RID: 29645 RVA: 0x00354B5C File Offset: 0x00352D5C
		public override string Description
		{
			get
			{
				return SPResource.GetString("ServiceInstanceJobDescription", new object[0]);
			}
		}

		// Token: 0x040042F5 RID: 17141
		[Persisted]
		private SPServiceInstance m_serviceInstance;

		// Token: 0x040042F6 RID: 17142
		[Persisted]
		private SPServiceInstanceJobKind m_jobKind;

		// Token: 0x040042F7 RID: 17143
		[Persisted]
		private SPObjectStatus m_previousStatus;
	}
}
