using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.LookupTableUtility;

internal class Const
{
	public const string Level = "Level";

	public const string LookupTableUID = "LT_UID";

	public const string CumulativeLength = "CumulativeLength";

	public const string MaxSortOrder = "MaxSortOrder";

	public static void AddLookupTableMultiLangDataSetWorkingColumns(LookupTableMultiLangDataSet ltSchema)
	{
		ltSchema.LookupTableStructures.Columns.Add("Level", typeof(int));
		ltSchema.LookupTableMaskValues.Columns.Add("CumulativeLength", typeof(int));
		ltSchema.LookupTableValues.Columns.Add("MaxSortOrder", typeof(decimal));
	}

	public static CustomField.LocalType GetCustomFieldTypeFromMaskType(LookupTables.LocalMaskSequence maskType)
	{
		switch (maskType)
		{
		case LookupTables.LocalMaskSequence.Digits:
		case LookupTables.LocalMaskSequence.UpperCase:
		case LookupTables.LocalMaskSequence.LowerCase:
		case LookupTables.LocalMaskSequence.Characters:
			return CustomField.LocalType.Text;
		case LookupTables.LocalMaskSequence.Date:
			return CustomField.LocalType.Date;
		case LookupTables.LocalMaskSequence.FinishDate:
			return CustomField.LocalType.FinishDate;
		case LookupTables.LocalMaskSequence.Cost:
			return CustomField.LocalType.Cost;
		case LookupTables.LocalMaskSequence.Duration:
			return CustomField.LocalType.Duration;
		case LookupTables.LocalMaskSequence.Number:
			return CustomField.LocalType.Number;
		case LookupTables.LocalMaskSequence.StartDate:
			return CustomField.LocalType.StartDate;
		default:
			throw new ArgumentException("Unknown lookup table mask type: " + maskType);
		}
	}
}
