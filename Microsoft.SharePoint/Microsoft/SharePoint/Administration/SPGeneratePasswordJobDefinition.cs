using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000828 RID: 2088
	[Guid("71BE5D20-F22B-494A-8D21-4B037742B163")]
	internal class SPGeneratePasswordJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x060055EC RID: 21996 RVA: 0x002998C0 File Offset: 0x00297AC0
		public SPGeneratePasswordJobDefinition()
		{
		}

		// Token: 0x060055ED RID: 21997 RVA: 0x002998C8 File Offset: 0x00297AC8
		public SPGeneratePasswordJobDefinition(SPManagedAccount acct)
			: base(acct.PasswordChangeJobName, acct.Farm.TimerService, null, SPJobLockType.Job)
		{
			base.Flags = 0;
			this.ManagedAccount = acct;
		}

		// Token: 0x170017FE RID: 6142
		// (get) Token: 0x060055EE RID: 21998 RVA: 0x002998F4 File Offset: 0x00297AF4
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitlePasswordGeneration", new object[] { this.ManagedAccount.Username });
			}
		}

		// Token: 0x170017FF RID: 6143
		// (get) Token: 0x060055EF RID: 21999 RVA: 0x00299921 File Offset: 0x00297B21
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionPasswordGeneration", new object[0]);
			}
		}

		// Token: 0x17001800 RID: 6144
		// (get) Token: 0x060055F0 RID: 22000 RVA: 0x00299933 File Offset: 0x00297B33
		// (set) Token: 0x060055F1 RID: 22001 RVA: 0x0029993B File Offset: 0x00297B3B
		public SPManagedAccount ManagedAccount
		{
			get
			{
				return this.m_ManagedAccount;
			}
			set
			{
				this.m_ManagedAccount = value;
			}
		}

		// Token: 0x060055F2 RID: 22002 RVA: 0x00299944 File Offset: 0x00297B44
		public override void Execute(Guid targetInstanceId)
		{
			if (!this.ManagedAccount.AutomaticChange)
			{
				return;
			}
			bool flag = SPSecurity.CurrentProcessIsTimerService();
			if (flag)
			{
				this.ManagedAccount.ThrowIfTimerRestartWillFail();
				SPCredentialDeployment.SetRunningInTimer();
			}
			this.ManagedAccount.GeneratePassword(SPManagedAccount.EventProcessingOptions.AllowResumeChange);
			if (!this.ManagedAccount.AutomaticChange)
			{
				return;
			}
			SPManagedAccount managedAccount = this.ManagedAccount;
			this.Delete();
			SPJobDefinition spjobDefinition = new SPGeneratePasswordJobDefinition(managedAccount);
			DateTime dateTime = DateTime.Now.AddDays(1.0);
			spjobDefinition.Schedule = new SPOneTimeSchedule(this.ManagedAccount.NextChangeTimeHelper(dateTime));
			spjobDefinition.Update();
		}

		// Token: 0x04003485 RID: 13445
		[Persisted]
		private SPManagedAccount m_ManagedAccount;
	}
}
