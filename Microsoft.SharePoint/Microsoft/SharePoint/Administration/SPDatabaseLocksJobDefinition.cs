using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000816 RID: 2070
	[Guid("28920453-30BA-4B87-B0A4-782A8958E425")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPDatabaseLocksJobDefinition : SPJobDefinition
	{
		// Token: 0x06005511 RID: 21777 RVA: 0x00291039 File Offset: 0x0028F239
		public SPDatabaseLocksJobDefinition()
		{
		}

		// Token: 0x06005512 RID: 21778 RVA: 0x00291041 File Offset: 0x0028F241
		public SPDatabaseLocksJobDefinition(SPTimerService timerService)
			: base("job-timer-locks", timerService, null, SPJobLockType.None)
		{
			base.Flags |= 16;
			base.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
		}

		// Token: 0x170017D7 RID: 6103
		// (get) Token: 0x06005513 RID: 21779 RVA: 0x00291070 File Offset: 0x0028F270
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerLockManagerJobTitle", new object[0]);
			}
		}

		// Token: 0x06005514 RID: 21780 RVA: 0x00291082 File Offset: 0x0028F282
		public override void Execute(Guid targetInstanceId)
		{
			SPContentDatabaseLockManager.AcquireLocks();
		}

		// Token: 0x06005515 RID: 21781 RVA: 0x0029108C File Offset: 0x0028F28C
		protected override void Validate()
		{
			if (base.IsDisabled)
			{
				throw new SPException(SPResource.GetString("JobCannotBeDisabled", new object[] { this.DisplayName }));
			}
			if (!(base.Schedule is SPMinuteSchedule))
			{
				throw new SPException(SPResource.GetString("ScheduleNotAllowed", new object[0]));
			}
			base.Validate();
		}

		// Token: 0x0400342A RID: 13354
		internal const string DefaultName = "job-timer-locks";
	}
}
