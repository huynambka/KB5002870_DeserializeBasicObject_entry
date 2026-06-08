using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class LookupTableCheckInPostEventArgs : PostEventArgs
{
	private Guid[] _lookupTableGuids;

	private bool _force;

	public Guid[] LookupTables => _lookupTableGuids;

	public bool Force => _force;

	protected LookupTableCheckInPostEventArgs()
	{
	}

	public LookupTableCheckInPostEventArgs(Guid[] lookupTables, bool force)
	{
		_lookupTableGuids = lookupTables;
		_force = force;
	}
}
