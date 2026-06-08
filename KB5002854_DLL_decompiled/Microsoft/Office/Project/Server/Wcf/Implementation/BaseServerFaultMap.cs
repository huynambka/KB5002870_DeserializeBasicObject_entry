namespace Microsoft.Office.Project.Server.Wcf.Implementation;

internal abstract class BaseServerFaultMap
{
	protected FaultMapEntry[] faultMapEntries;

	protected BaseServerFaultMap(FaultMapEntry[] faultMapEntries)
	{
		this.faultMapEntries = faultMapEntries;
	}

	internal FaultMapEntry[] GetFaultMapEntries()
	{
		return faultMapEntries;
	}

	internal ExceptionMap[] GetServerFaults(string action)
	{
		if (faultMapEntries == null || faultMapEntries.Length == 0)
		{
			return null;
		}
		FaultMapEntry[] array = faultMapEntries;
		foreach (FaultMapEntry faultMapEntry in array)
		{
			if (faultMapEntry.Action == action)
			{
				return faultMapEntry.MappedExceptions;
			}
		}
		return null;
	}
}
