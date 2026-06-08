using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("71BE5D20-F22B-494A-8D21-4B037742B163")]
internal class SPGeneratePasswordJobDefinition : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private SPManagedAccount m_ManagedAccount;

	public override string DisplayName => SPResource.GetString("TimerJobTitlePasswordGeneration", ManagedAccount.Username);

	public override string Description => SPResource.GetString("TimerJobDescriptionPasswordGeneration");

	public SPManagedAccount ManagedAccount
	{
		get
		{
			return m_ManagedAccount;
		}
		set
		{
			m_ManagedAccount = value;
		}
	}

	public SPGeneratePasswordJobDefinition()
	{
	}

	public SPGeneratePasswordJobDefinition(SPManagedAccount acct)
		: base(acct.PasswordChangeJobName, acct.Farm.TimerService, null, SPJobLockType.Job)
	{
		base.Flags = 0;
		ManagedAccount = acct;
	}

	public override void Execute(Guid targetInstanceId)
	{
		if (ManagedAccount.AutomaticChange)
		{
			if (SPSecurity.CurrentProcessIsTimerService())
			{
				ManagedAccount.ThrowIfTimerRestartWillFail();
				SPCredentialDeployment.SetRunningInTimer();
			}
			ManagedAccount.GeneratePassword(SPManagedAccount.EventProcessingOptions.AllowResumeChange);
			if (ManagedAccount.AutomaticChange)
			{
				SPManagedAccount managedAccount = ManagedAccount;
				Delete();
				SPJobDefinition sPJobDefinition = new SPGeneratePasswordJobDefinition(managedAccount);
				DateTime changeAfterThis = DateTime.Now.AddDays(1.0);
				sPJobDefinition.Schedule = new SPOneTimeSchedule(ManagedAccount.NextChangeTimeHelper(changeAfterThis));
				sPJobDefinition.Update();
			}
		}
	}
}
