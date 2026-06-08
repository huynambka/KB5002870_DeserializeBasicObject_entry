using System.Reflection;

namespace Microsoft.Office.Server.Upgrade;

internal class CloneableFieldInfo
{
	public FieldInfo FieldInfo { get; private set; }

	public CloneBehavior CloneBehavior { get; private set; }

	internal CloneableFieldInfo(FieldInfo fieldInfo, CloneBehavior cloneBehavior)
	{
		FieldInfo = fieldInfo;
		CloneBehavior = cloneBehavior;
	}
}
