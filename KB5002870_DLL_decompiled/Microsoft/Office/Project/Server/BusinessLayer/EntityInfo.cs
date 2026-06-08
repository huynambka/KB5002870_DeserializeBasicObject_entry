using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal struct EntityInfo
{
	public string ColumnName;

	public bool AddDynamically;

	public bool ReadOnlyOnUpdate;

	public Type Type;

	public object DefaultValue;

	public uint Pid;

	internal ValidationType ValidationType;

	internal EntityInfo(string columnName, bool addDynamically, bool readOnlyOnUpdate, Type type, object defaultValue, uint pid, ValidationType validationType)
	{
		ColumnName = columnName;
		AddDynamically = addDynamically;
		ReadOnlyOnUpdate = readOnlyOnUpdate;
		Type = type;
		DefaultValue = defaultValue;
		Pid = pid;
		ValidationType = validationType;
	}
}
