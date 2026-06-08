using System;

namespace Cobalt.Base;

public static class KillSwitch
{
	public static bool IsActive(Guid id, string lastModifiedDate, string label)
	{
		if (Context.Current == null || Context.Current.HostServices == null)
		{
			return false;
		}
		return Context.Current.HostServices.IsKillSwitchActivated(id, lastModifiedDate, label);
	}
}
