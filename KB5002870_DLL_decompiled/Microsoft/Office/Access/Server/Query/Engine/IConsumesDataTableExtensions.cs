using System;
using System.Data;
using Microsoft.Office.Access.Server.Data;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal static class IConsumesDataTableExtensions
{
	public static DataTable PrepareDataTable(this IConsumesDataTable dataTableConsumer, ExecutionContext executionContext, BranchContext branchContext, BaseOperator rowProducer)
	{
		return GetDataTableFromOperator(executionContext, branchContext, rowProducer);
	}

	public static DataTable GetDataTableFromOperator(ExecutionContext executionContext, BranchContext branchContext, BaseOperator rowProducer)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		branchContext.NeedsStableTuple = false;
		DataTable dataTable;
		if (rowProducer is IProvidesDataTable providesDataTable)
		{
			dataTable = providesDataTable.GetDataTable(executionContext, branchContext);
		}
		else
		{
			FieldDescription[] providedFields = rowProducer.ProvidedFields;
			dataTable = new DataTable();
			dataTable.Locale = executionContext.DataAccessLayer.CollationLocale;
			FieldDescription[] array = providedFields;
			for (int i = 0; i < array.Length; i++)
			{
				FieldDescription fieldDescription = array[i];
				SchemaField schemaField = fieldDescription.PeekOriginalSchemaField();
				Type type = (((int)schemaField.Type == 17) ? typeof(object) : ((!schemaField.AllowMultipleValues) ? fieldDescription.Type : typeof(string)));
				DataColumn dataColumn = dataTable.Columns.Add(fieldDescription.Name, type);
				if (fieldDescription.IsUrl)
				{
					dataColumn.ExtendedProperties.Add("URL", true);
				}
				if (fieldDescription.IsKey)
				{
					dataTable.PrimaryKey = new DataColumn[1] { dataColumn };
				}
			}
			dataTable.BeginLoadData();
			foreach (object[] row in rowProducer.GetRows(executionContext, branchContext))
			{
				dataTable.LoadDataRow(row, fAcceptChanges: true);
			}
			dataTable.EndLoadData();
		}
		return dataTable;
	}
}
