using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class LookupTableDeletePostEventArgs : PostEventArgs
{
	private Guid[] _lookupTableGuids;

	public Guid[] LookupTables => _lookupTableGuids;

	protected LookupTableDeletePostEventArgs()
	{
	}

	public LookupTableDeletePostEventArgs(Guid[] lookupTables)
	{
		_lookupTableGuids = lookupTables;
	}
}
