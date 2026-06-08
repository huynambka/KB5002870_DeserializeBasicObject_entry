using System;

namespace Microsoft.Office.Project.Server.Base;

[Serializable]
public class PropertyDeltaUpdate<TPropType> : PropertyUpdate<TPropType>
{
	public TPropType OldValue { get; set; }
}
