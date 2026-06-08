using System;

namespace Microsoft.Office.Server.Upgrade;

internal sealed class CloneAttribute : Attribute
{
	private CloneBehavior _behavior;

	private string _mappedFieldName;

	internal CloneBehavior Behavior => _behavior;

	public string MappedFieldName => _mappedFieldName;

	public CloneAttribute(CloneBehavior behavior, string mappedFieldName)
	{
		_behavior = behavior;
		_mappedFieldName = mappedFieldName;
	}
}
