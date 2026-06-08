using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class LookupTableCheckOutPostEventArgs : PostEventArgs
{
	private Guid[] _lookupTableGuids;

	public Guid[] LookupTables => _lookupTableGuids;

	protected LookupTableCheckOutPostEventArgs()
	{
	}

	public LookupTableCheckOutPostEventArgs(Guid[] lookupTables)
	{
		_lookupTableGuids = lookupTables;
	}
}
