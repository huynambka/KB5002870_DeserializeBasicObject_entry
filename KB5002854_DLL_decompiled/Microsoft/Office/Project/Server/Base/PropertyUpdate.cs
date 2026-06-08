using System;

namespace Microsoft.Office.Project.Server.Base;

[Serializable]
public class PropertyUpdate : TrackedUpdate
{
	public string PropertyName { get; set; }
}
[Serializable]
public class PropertyUpdate<TPropType> : PropertyUpdate
{
	public TPropType NewValue { get; set; }
}
