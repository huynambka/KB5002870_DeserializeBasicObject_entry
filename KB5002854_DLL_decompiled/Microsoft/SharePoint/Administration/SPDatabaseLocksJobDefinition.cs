using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("28920453-30BA-4B87-B0A4-782A8958E425")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDatabaseLocksJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-timer-locks";

	public override string DisplayName => SPResource.GetString("TimerLockManagerJobTitle");

	public SPDatabaseLocksJobDefinition()
	{
	}

	public SPDatabaseLocksJobDefinition(SPTimerService timerService)
		: base("job-timer-locks", timerService, null, SPJobLockType.None)
	{
		base.Flags |= 16;
		base.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPContentDatabaseLockManager.AcquireLocks();
	}

	protected override void Validate()
	{
		if (base.IsDisabled)
		{
			throw new SPException(SPResource.GetString("JobCannotBeDisabled", DisplayName));
		}
		if (!(base.Schedule is SPMinuteSchedule))
		{
			throw new SPException(SPResource.GetString("ScheduleNotAllowed"));
		}
		base.Validate();
	}
}
