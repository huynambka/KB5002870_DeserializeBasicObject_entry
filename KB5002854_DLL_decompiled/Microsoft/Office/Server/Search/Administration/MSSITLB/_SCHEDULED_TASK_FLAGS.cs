namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

public enum _SCHEDULED_TASK_FLAGS
{
	TaskFlagInteractive = 1,
	TaskFlagDeleteWhenDone = 2,
	TaskFlagDisabled = 4,
	TaskFlagStartOnlyIfIdle = 0x10,
	TaskFlagKillOnIdleEnd = 0x20,
	TaskFlagDontStartIfOnBatteries = 0x40,
	TaskFlagKillIfGoingOnBatteries = 0x80,
	TaskFlagRunOnlyIfDocked = 0x100,
	TaskFlagHidden = 0x200,
	TaskFlagRunIfConnectedToInternet = 0x400,
	TaskFlagRestartOnIdleResume = 0x800,
	TaskFlagSystemRequired = 0x1000,
	TaskFlagRunOnlyIfLoggedOn = 0x2000
}
