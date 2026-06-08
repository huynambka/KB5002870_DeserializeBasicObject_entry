using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("E95533A6-81B7-4b59-981D-E94F801818A7")]
internal sealed class SPPasswordChangeEventJobDefinition : SPJobDefinition
{
	[Persisted]
	private SPManagedAccount m_Account;

	[Persisted]
	private SPManagedAccount.EventType m_EventType;

	public override string DisplayName => SPResource.GetString("PasswordChangeEventJobTitle", m_Account.Username);

	public override string Description => SPResource.GetString("PasswordChangeEventJobDescription");

	public SPPasswordChangeEventJobDefinition()
	{
	}

	public SPPasswordChangeEventJobDefinition(SPManagedAccount acct, SPManagedAccount.EventType etype)
		: base(NameFromUserAndType(acct.Username, etype), acct.Farm.TimerService, null, SPJobLockType.None)
	{
		m_Account = acct;
		m_EventType = etype;
		base.SkipOriginatingServer = true;
	}

	public static string NameFromUserAndType(string username, SPManagedAccount.EventType etype)
	{
		return "job-password-event" + username + etype;
	}

	protected override void Validate()
	{
		if (!(base.Schedule is SPOneTimeSchedule))
		{
			throw new SPException(SPResource.GetString("ScheduleNotAllowed"));
		}
		base.Validate();
	}

	public override void Update()
	{
		if (!base.WasCreated)
		{
			SPTimerService timerService = base.Farm.TimerService;
			if (null != timerService)
			{
				SPPasswordChangeEventJobDefinition value = timerService.JobDefinitions.GetValue<SPPasswordChangeEventJobDefinition>(NameFromUserAndType(m_Account.Username, m_EventType));
				if (null != value)
				{
					value.Delete();
				}
			}
		}
		base.Update();
	}

	public override void Execute(Guid targetInstanceId)
	{
		m_Account.OnPasswordChange(m_EventType);
	}
}
