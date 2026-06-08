using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CustomFieldsCheckOutPostEventArgs : PostEventArgs
{
	private Guid[] _customFieldGuids;

	public Guid[] CustomFields => _customFieldGuids;

	protected CustomFieldsCheckOutPostEventArgs()
	{
	}

	public CustomFieldsCheckOutPostEventArgs(Guid[] customFields)
	{
		_customFieldGuids = customFields;
	}
}
