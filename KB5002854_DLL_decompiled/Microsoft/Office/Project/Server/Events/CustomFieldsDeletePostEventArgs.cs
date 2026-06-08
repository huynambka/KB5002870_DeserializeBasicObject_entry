using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CustomFieldsDeletePostEventArgs : PostEventArgs
{
	private Guid[] _customFieldGuids;

	public Guid[] CustomFields => _customFieldGuids;

	protected CustomFieldsDeletePostEventArgs()
	{
	}

	public CustomFieldsDeletePostEventArgs(Guid[] customFields)
	{
		_customFieldGuids = customFields;
	}
}
