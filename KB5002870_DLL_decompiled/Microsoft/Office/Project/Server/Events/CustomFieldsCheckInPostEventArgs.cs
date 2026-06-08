using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CustomFieldsCheckInPostEventArgs : PostEventArgs
{
	private Guid[] _customFieldGuids;

	private bool _force;

	public Guid[] CustomFields => _customFieldGuids;

	public bool Force => _force;

	protected CustomFieldsCheckInPostEventArgs()
	{
	}

	public CustomFieldsCheckInPostEventArgs(Guid[] customFields, bool force)
	{
		_customFieldGuids = customFields;
		_force = force;
	}
}
