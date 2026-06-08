using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000829 RID: 2089
	[Guid("E95533A6-81B7-4b59-981D-E94F801818A7")]
	internal sealed class SPPasswordChangeEventJobDefinition : SPJobDefinition
	{
		// Token: 0x060055F3 RID: 22003 RVA: 0x002999DC File Offset: 0x00297BDC
		public SPPasswordChangeEventJobDefinition()
		{
		}

		// Token: 0x060055F4 RID: 22004 RVA: 0x002999E4 File Offset: 0x00297BE4
		public SPPasswordChangeEventJobDefinition(SPManagedAccount acct, SPManagedAccount.EventType etype)
			: base(SPPasswordChangeEventJobDefinition.NameFromUserAndType(acct.Username, etype), acct.Farm.TimerService, null, SPJobLockType.None)
		{
			this.m_Account = acct;
			this.m_EventType = etype;
			base.SkipOriginatingServer = true;
		}

		// Token: 0x17001801 RID: 6145
		// (get) Token: 0x060055F5 RID: 22005 RVA: 0x00299A1C File Offset: 0x00297C1C
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("PasswordChangeEventJobTitle", new object[] { this.m_Account.Username });
			}
		}

		// Token: 0x17001802 RID: 6146
		// (get) Token: 0x060055F6 RID: 22006 RVA: 0x00299A49 File Offset: 0x00297C49
		public override string Description
		{
			get
			{
				return SPResource.GetString("PasswordChangeEventJobDescription", new object[0]);
			}
		}

		// Token: 0x060055F7 RID: 22007 RVA: 0x00299A5B File Offset: 0x00297C5B
		public static string NameFromUserAndType(string username, SPManagedAccount.EventType etype)
		{
			return "job-password-event" + username + etype.ToString();
		}

		// Token: 0x060055F8 RID: 22008 RVA: 0x00299A73 File Offset: 0x00297C73
		protected override void Validate()
		{
			if (!(base.Schedule is SPOneTimeSchedule))
			{
				throw new SPException(SPResource.GetString("ScheduleNotAllowed", new object[0]));
			}
			base.Validate();
		}

		// Token: 0x060055F9 RID: 22009 RVA: 0x00299AA0 File Offset: 0x00297CA0
		public override void Update()
		{
			if (!base.WasCreated)
			{
				SPTimerService timerService = base.Farm.TimerService;
				if (null != timerService)
				{
					SPPasswordChangeEventJobDefinition value = timerService.JobDefinitions.GetValue<SPPasswordChangeEventJobDefinition>(SPPasswordChangeEventJobDefinition.NameFromUserAndType(this.m_Account.Username, this.m_EventType));
					if (null != value)
					{
						value.Delete();
					}
				}
			}
			base.Update();
		}

		// Token: 0x060055FA RID: 22010 RVA: 0x00299B01 File Offset: 0x00297D01
		public override void Execute(Guid targetInstanceId)
		{
			this.m_Account.OnPasswordChange(this.m_EventType);
		}

		// Token: 0x04003486 RID: 13446
		[Persisted]
		private SPManagedAccount m_Account;

		// Token: 0x04003487 RID: 13447
		[Persisted]
		private SPManagedAccount.EventType m_EventType;
	}
}
