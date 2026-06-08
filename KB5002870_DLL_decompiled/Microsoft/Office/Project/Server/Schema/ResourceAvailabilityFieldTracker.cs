using System;

namespace Microsoft.Office.Project.Server.Schema;

public class ResourceAvailabilityFieldTracker : FieldTracker
{
	private int fieldsUsed;

	private string[] qualifiedFieldNames = new string[4] { "ResourceAvailabilitiesRES_AVAIL_FROM", "ResourceAvailabilitiesRES_AVAIL_TO", "ResourceAvailabilitiesRES_AVAIL_UNITS", "ResourceAvailabilitiesRES_UID" };

	public bool CheckForFieldInResourceDataSetResourceAvailabilities => (fieldsUsed & 0xF) != 0;

	public bool AddField(string tableName, string fieldName)
	{
		int num = Array.BinarySearch(qualifiedFieldNames, tableName + fieldName);
		if (num < 0)
		{
			return false;
		}
		AddField((ResourceAvailabilityFields)num);
		return true;
	}

	public void AddField(ResourceAvailabilityFields field)
	{
		fieldsUsed |= 1 << (int)field;
	}

	public override bool CheckForField(string tableName, string fieldName)
	{
		int num = Array.BinarySearch(qualifiedFieldNames, tableName + fieldName);
		if (num < 0)
		{
			return false;
		}
		CheckForField((ResourceAvailabilityFields)num);
		return true;
	}

	public bool CheckForField(ResourceAvailabilityFields field)
	{
		return (fieldsUsed & (1 << (int)field)) != 0;
	}

	public void AddAllFieldsInResourceDataSetResourceAvailabilities()
	{
		fieldsUsed |= 15;
	}
}
