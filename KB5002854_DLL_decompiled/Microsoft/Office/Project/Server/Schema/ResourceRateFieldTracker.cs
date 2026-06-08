using System;

namespace Microsoft.Office.Project.Server.Schema;

public class ResourceRateFieldTracker : FieldTracker
{
	private int fieldsUsed;

	private string[] qualifiedFieldNames = new string[6] { "ResourceRatesRES_COST_PER_USE", "ResourceRatesRES_OVT_RATE", "ResourceRatesRES_RATE_EFFECTIVE_DATE", "ResourceRatesRES_RATE_TABLE", "ResourceRatesRES_STD_RATE", "ResourceRatesRES_UID" };

	public bool CheckForFieldInResourceDataSetResourceRates => (fieldsUsed & 0x3F) != 0;

	public bool AddField(string tableName, string fieldName)
	{
		int num = Array.BinarySearch(qualifiedFieldNames, tableName + fieldName);
		if (num < 0)
		{
			return false;
		}
		AddField((ResourceRateFields)num);
		return true;
	}

	public void AddField(ResourceRateFields field)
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
		CheckForField((ResourceRateFields)num);
		return true;
	}

	public bool CheckForField(ResourceRateFields field)
	{
		return (fieldsUsed & (1 << (int)field)) != 0;
	}

	public void AddAllFieldsInResourceDataSetResourceRates()
	{
		fieldsUsed |= 63;
	}
}
