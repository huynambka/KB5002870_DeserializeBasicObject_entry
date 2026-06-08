using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B5E RID: 2910
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("BD974662-5B9A-4841-9C59-7168D07B2D90")]
	internal sealed class SPServiceApplicationInstanceProvisioningJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x1700241F RID: 9247
		// (get) Token: 0x06007C23 RID: 31779 RVA: 0x0038F9A8 File Offset: 0x0038DBA8
		public override string Description
		{
			get
			{
				return SPResource.GetString("ServiceApplicationInstanceProvisioningJobDescription", new object[0]);
			}
		}

		// Token: 0x06007C24 RID: 31780 RVA: 0x0038F9BA File Offset: 0x0038DBBA
		public SPServiceApplicationInstanceProvisioningJobDefinition()
		{
		}

		// Token: 0x06007C25 RID: 31781 RVA: 0x0038F9C4 File Offset: 0x0038DBC4
		public SPServiceApplicationInstanceProvisioningJobDefinition(SPServiceApplication application, SPServiceApplicationInstanceProvisioningTask task)
			: base(SPServiceApplicationInstanceProvisioningJobDefinition.GetJobName(application), application.Service, null, SPJobLockType.None)
		{
			if (null == application)
			{
				throw new ArgumentNullException("application");
			}
			this.m_ApplicationId = application.Id;
			this.m_Task = task;
			base.RunOnDisabledServiceInstances = true;
		}

		// Token: 0x17002420 RID: 9248
		// (get) Token: 0x06007C26 RID: 31782 RVA: 0x0038FA13 File Offset: 0x0038DC13
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("ServiceApplicationInstanceProvisioningJobTitle", new object[0]);
			}
		}

		// Token: 0x06007C27 RID: 31783 RVA: 0x0038FA25 File Offset: 0x0038DC25
		internal static string GetJobName(SPServiceApplication application)
		{
			return application.Name;
		}

		// Token: 0x06007C28 RID: 31784 RVA: 0x0038FA30 File Offset: 0x0038DC30
		public override void Execute(Guid targetInstanceId)
		{
			SPServer local = SPServer.Local;
			if (null == local)
			{
				return;
			}
			SPServiceApplication spserviceApplication = (SPServiceApplication)base.Farm.GetObject(this.m_ApplicationId);
			if (null == spserviceApplication)
			{
				return;
			}
			IServiceApplicationAdministration serviceApplicationAdministration = spserviceApplication;
			if (serviceApplicationAdministration == null)
			{
				throw new InvalidOperationException();
			}
			foreach (SPServiceInstance spserviceInstance in spserviceApplication.ServiceInstances)
			{
				if (null != spserviceInstance && spserviceInstance.Server == local)
				{
					SPService spservice = spserviceInstance.Service;
					if (SPServerRoleManager.IsMinRoleFeatureEnabled())
					{
						spservice = (SPService)SPConfigurationDatabase.Local.GetObject(spserviceInstance.Service.Id, false, false);
					}
					switch (this.m_Task)
					{
					case SPServiceApplicationInstanceProvisioningTask.ProvisionLocal:
						if (SPServerRoleManager.IsMinRoleFeatureEnabled() && spservice.AutoProvision)
						{
							SPServerRoleManager.LocalOrThrow.ProvisionServiceInstance(spserviceInstance);
						}
						if (spserviceInstance.Status == SPObjectStatus.Online)
						{
							serviceApplicationAdministration.ProvisionLocal(spserviceInstance);
						}
						break;
					case SPServiceApplicationInstanceProvisioningTask.UnprovisionLocal:
						if (spserviceInstance.Status == SPObjectStatus.Online)
						{
							serviceApplicationAdministration.UnprovisionLocal(spserviceInstance);
							if (SPServerRoleManager.IsMinRoleFeatureEnabled() && !spservice.AutoProvision)
							{
								SPServerRoleManager.LocalOrThrow.UnprovisionServiceInstance(spserviceInstance);
							}
						}
						break;
					default:
						throw new InvalidOperationException();
					}
				}
			}
		}

		// Token: 0x040045F3 RID: 17907
		[Persisted]
		private SPServiceApplicationInstanceProvisioningTask m_Task;

		// Token: 0x040045F4 RID: 17908
		[Persisted]
		private Guid m_ApplicationId;
	}
}
