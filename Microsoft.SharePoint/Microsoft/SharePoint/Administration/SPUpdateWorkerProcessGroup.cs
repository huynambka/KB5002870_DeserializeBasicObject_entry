using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A9D RID: 2717
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("37A28482-9BAE-4f83-AB96-F53E0094BD6F")]
	internal class SPUpdateWorkerProcessGroup : SPAdministrationServiceJobDefinition
	{
		// Token: 0x060073A1 RID: 29601 RVA: 0x0035430C File Offset: 0x0035250C
		public SPUpdateWorkerProcessGroup()
		{
		}

		// Token: 0x060073A2 RID: 29602 RVA: 0x0035431C File Offset: 0x0035251C
		public SPUpdateWorkerProcessGroup(SPTimerService timerService, string[] loginsToAdd, string[] loginsToRemove)
			: base(SPResource.GetString("UpdateWorkerProcessGroupJobTitle", new object[0]) + Guid.NewGuid().ToString(), timerService, null, SPJobLockType.None)
		{
			this.m_LoginsToAdd = loginsToAdd;
			this.m_LoginsToRemove = loginsToRemove;
			base.Retry = true;
		}

		// Token: 0x17002179 RID: 8569
		// (get) Token: 0x060073A3 RID: 29603 RVA: 0x00354376 File Offset: 0x00352576
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("UpdateWorkerProcessGroupJobTitle", new object[0]);
			}
		}

		// Token: 0x1700217A RID: 8570
		// (get) Token: 0x060073A4 RID: 29604 RVA: 0x00354388 File Offset: 0x00352588
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPUpdateWorkerProcessGroupJobDescription", new object[0]);
			}
		}

		// Token: 0x1700217B RID: 8571
		// (get) Token: 0x060073A5 RID: 29605 RVA: 0x0035439A File Offset: 0x0035259A
		// (set) Token: 0x060073A6 RID: 29606 RVA: 0x003543A2 File Offset: 0x003525A2
		internal SPProvisioningAssistant.SPGroupsEnum GroupToUpdate
		{
			get
			{
				return this.m_GroupToUpdate;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_GroupToUpdate = value;
			}
		}

		// Token: 0x060073A7 RID: 29607 RVA: 0x003543D0 File Offset: 0x003525D0
		public override void Execute(Guid targetInstanceId)
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPProvisioningAssistant.UpdateGroupMembers(this.m_LoginsToAdd, this.m_LoginsToRemove, this.GroupToUpdate);
			}
			else
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				administrationOperation.DoUpdateGroupMembers(this.m_LoginsToAdd, this.m_LoginsToRemove, (int)this.GroupToUpdate);
			}
			SPFarm.ClearAdministratorsCache();
		}

		// Token: 0x040042DF RID: 17119
		[Persisted]
		private string[] m_LoginsToAdd;

		// Token: 0x040042E0 RID: 17120
		[Persisted]
		private string[] m_LoginsToRemove;

		// Token: 0x040042E1 RID: 17121
		[Persisted]
		private SPProvisioningAssistant.SPGroupsEnum m_GroupToUpdate = SPProvisioningAssistant.SPGroupsEnum.WSS_ADMIN_WPG;
	}
}
