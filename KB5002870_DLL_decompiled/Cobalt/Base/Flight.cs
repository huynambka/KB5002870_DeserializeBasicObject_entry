namespace Cobalt.Base;

public static class Flight
{
	public static bool IsActive(int id, bool useContext = true)
	{
		if (Context.Current == null || Context.Current.HostServices == null)
		{
			return false;
		}
		return Context.Current.HostServices.IsFlightActive(id, useContext);
	}
}
