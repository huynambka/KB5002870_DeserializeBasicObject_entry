using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class CustomFieldData
{
	public readonly Guid PropUid;

	public readonly string Name;

	public readonly string Description;

	public readonly byte FieldType;

	public readonly int? MaxValues;

	public readonly Guid? LookupTableUid;

	internal static CustomFieldData GetInstance(Guid propUid, string name, string description, byte fieldType, int? maxValues, Guid? lookupTableUid)
	{
		return new CustomFieldData(propUid, name, description, fieldType, maxValues, lookupTableUid);
	}

	protected CustomFieldData(Guid propUid, string name, string description, byte fieldType, int? maxValues, Guid? lookupTableUid)
	{
		PropUid = propUid;
		Name = name;
		Description = description;
		FieldType = fieldType;
		MaxValues = maxValues;
		LookupTableUid = lookupTableUid;
	}
}
