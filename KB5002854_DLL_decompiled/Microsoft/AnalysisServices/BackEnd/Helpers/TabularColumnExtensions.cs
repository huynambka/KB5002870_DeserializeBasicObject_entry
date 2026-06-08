using System;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd.Helpers;

internal static class TabularColumnExtensions
{
	public static void SetColumnIsInferredDataType(this Column tomColumn, bool isInferredValue)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if ((int)tomColumn.Type == 2)
		{
			CalculatedColumn val = (CalculatedColumn)(object)((tomColumn is CalculatedColumn) ? tomColumn : null);
			val.IsDataTypeInferred = isInferredValue;
			return;
		}
		if ((int)tomColumn.Type == 4)
		{
			CalculatedTableColumn val2 = (CalculatedTableColumn)(object)((tomColumn is CalculatedTableColumn) ? tomColumn : null);
			val2.IsDataTypeInferred = isInferredValue;
			return;
		}
		throw new InvalidOperationException("Cannot set the data type inferred value on this column type.");
	}

	public static bool GetColumnIsInferredDataType(this Column tomColumn)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if ((int)tomColumn.Type == 2)
		{
			CalculatedColumn val = (CalculatedColumn)(object)((tomColumn is CalculatedColumn) ? tomColumn : null);
			return val.IsDataTypeInferred;
		}
		if ((int)tomColumn.Type == 4)
		{
			CalculatedTableColumn val2 = (CalculatedTableColumn)(object)((tomColumn is CalculatedTableColumn) ? tomColumn : null);
			return val2.IsDataTypeInferred;
		}
		throw new InvalidOperationException("Cannot set the data type inferred value on this column type.");
	}
}
