namespace Cobalt.Base;

public static class DebugFlag
{
	public static bool IsActive(int id)
	{
		if (Context.Current == null || Context.Current.HostServices == null)
		{
			return false;
		}
		return Context.Current.HostServices.IsDebugFlagSet(id);
	}
}
