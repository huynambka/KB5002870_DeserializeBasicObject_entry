using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B62 RID: 2914
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("B2820908-7A3C-45F0-8CE8-27BD1224E1A0")]
	internal sealed class SPServiceApplicationProvisioningJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x17002421 RID: 9249
		// (get) Token: 0x06007C2E RID: 31790 RVA: 0x0038FD08 File Offset: 0x0038DF08
		public override string Description
		{
			get
			{
				return SPResource.GetString("Svc_ServiceApplicationProvisioningJobDescription", new object[0]);
			}
		}

		// Token: 0x06007C2F RID: 31791 RVA: 0x0038FD1A File Offset: 0x0038DF1A
		public SPServiceApplicationProvisioningJobDefinition()
		{
		}

		// Token: 0x06007C30 RID: 31792 RVA: 0x0038FD22 File Offset: 0x0038DF22
		public SPServiceApplicationProvisioningJobDefinition(SPServiceApplication application, SPServiceApplicationProvisioningTask task)
			: this(application, task, SPUnprovisionOptions.None)
		{
		}

		// Token: 0x06007C31 RID: 31793 RVA: 0x0038FD30 File Offset: 0x0038DF30
		public SPServiceApplicationProvisioningJobDefinition(SPServiceApplication application, SPServiceApplicationProvisioningTask task, SPUnprovisionOptions unprovisionOptions)
			: base(SPServiceApplicationProvisioningJobDefinition.GetJobName(application), SPFarm.Local.TimerService, null, SPJobLockType.Job)
		{
			if (null == application)
			{
				throw new ArgumentNullException("application");
			}
			this.m_ApplicationId = application.Id;
			this.m_Task = task;
			this.m_unprovisionOptions = unprovisionOptions;
			base.RunOnDisabledServiceInstances = true;
		}

		// Token: 0x17002422 RID: 9250
		// (get) Token: 0x06007C32 RID: 31794 RVA: 0x0038FD8A File Offset: 0x0038DF8A
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("Svc_ServiceApplicationProvisioningJobTitle", new object[0]);
			}
		}

		// Token: 0x06007C33 RID: 31795 RVA: 0x0038FD9C File Offset: 0x0038DF9C
		internal static string GetJobName(SPServiceApplication application)
		{
			return application.Id.ToString();
		}

		// Token: 0x06007C34 RID: 31796 RVA: 0x0038FDC0 File Offset: 0x0038DFC0
		public override void Execute(Guid targetInstanceId)
		{
			SPServiceApplication spserviceApplication = (SPServiceApplication)base.ConfigurationDatabase.GetObject(this.m_ApplicationId);
			if (null == spserviceApplication)
			{
				return;
			}
			switch (this.m_Task)
			{
			case SPServiceApplicationProvisioningTask.Provision:
				spserviceApplication.Provision();
				return;
			case SPServiceApplicationProvisioningTask.Unprovision:
			{
				bool flag = (this.m_unprovisionOptions & SPUnprovisionOptions.DeleteUserData) != SPUnprovisionOptions.None;
				bool flag2 = (this.m_unprovisionOptions & SPUnprovisionOptions.DeleteObject) != SPUnprovisionOptions.None;
				spserviceApplication.Unprovision(flag);
				if (flag2)
				{
					spserviceApplication.Delete();
					return;
				}
				return;
			}
			default:
				throw new InvalidOperationException();
			}
		}

		// Token: 0x040045F8 RID: 17912
		[Persisted]
		private SPServiceApplicationProvisioningTask m_Task;

		// Token: 0x040045F9 RID: 17913
		[Persisted]
		private Guid m_ApplicationId;

		// Token: 0x040045FA RID: 17914
		[Persisted]
		private SPUnprovisionOptions m_unprovisionOptions;
	}
}
