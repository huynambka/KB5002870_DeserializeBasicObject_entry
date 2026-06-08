using System;
using System.Collections;
using System.Data;
using System.Text;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal static class CustomFieldData
{
	public static void GetCustomFieldData(Guid customFieldUid, TextConverter textConv, ConversionType convType, ProjectCenterDataSet.ProjectSummaryCustomFieldsDataTable projectSummaryCustomFields, out Hashtable htValues, out ProjectCenterDataSet.ProjectSummaryCustomFieldsRow cfRow2, out string originalDataValue)
	{
		DataRowView[] array = projectSummaryCustomFields.DefaultView.FindRows(customFieldUid);
		DataRow[] array2 = new DataRow[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = array[i].Row;
		}
		htValues = CustomFieldUtil.CreateCfValueHashTable(array2);
		cfRow2 = null;
		originalDataValue = null;
		if (array2.Length <= 0)
		{
			return;
		}
		cfRow2 = (ProjectCenterDataSet.ProjectSummaryCustomFieldsRow)array2[0];
		if (!cfRow2.IsCODE_VALUENull())
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(cfRow2.CODE_VALUE);
			for (int j = 1; j < array2.Length; j++)
			{
				stringBuilder.AppendFormat(";{0}", ((ProjectCenterDataSet.ProjectSummaryCustomFieldsRow)array2[j]).CODE_VALUE);
			}
			originalDataValue = stringBuilder.ToString();
			return;
		}
		switch (convType)
		{
		case ConversionType.String:
			if (!cfRow2.IsTEXT_VALUENull())
			{
				originalDataValue = cfRow2.TEXT_VALUE;
			}
			break;
		case ConversionType.Date:
			if (!cfRow2.IsDATE_VALUENull())
			{
				originalDataValue = textConv.Date.ToString(cfRow2.DATE_VALUE, DateFormatType.SmartShortDateTime);
			}
			break;
		case ConversionType.Duration:
			if (!cfRow2.IsDUR_VALUENull())
			{
				originalDataValue = textConv.Duration.ToString(cfRow2.DUR_VALUE);
			}
			break;
		case ConversionType.Cost:
			if (!cfRow2.IsNUM_VALUENull())
			{
				originalDataValue = textConv.Cost.ToString(cfRow2.NUM_VALUE);
			}
			break;
		case ConversionType.Percent:
		case ConversionType.Number:
		case ConversionType.PercentWithDecimals:
			if (!cfRow2.IsNUM_VALUENull())
			{
				originalDataValue = textConv.Number.ToString(cfRow2.NUM_VALUE);
			}
			break;
		}
	}
}
