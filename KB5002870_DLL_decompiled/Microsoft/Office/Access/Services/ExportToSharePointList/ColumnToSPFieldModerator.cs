using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ColumnToSPFieldModerator
{
	private Dictionary<string, IColumnToSPFieldHandler> ColumnToSPFieldHandlerCache = new Dictionary<string, IColumnToSPFieldHandler>();

	internal IColumnToSPFieldHandler GetColumnToSPFieldHandler(ExportToSharePointListAppDataManager appDataManager, ExportToSharePointListSPProgressLogManager progressLogManager, DataTableIdentifier tableIdentifier, DataColumn dataColumn)
	{
		string tableSchema = tableIdentifier.TableSchema;
		string tableName = tableIdentifier.TableName;
		string columnName = dataColumn.ColumnName;
		string key = GenerateColumnToSPFieldHandlerCacheKey(tableIdentifier, columnName);
		if (!ColumnToSPFieldHandlerCache.ContainsKey(key))
		{
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.PrepareSharePointFields, "Create ColumnToSPFieldHandler");
			monitoredScopeToLogResponseData.UsageData.DatabaseName = appDataManager.AppDatabase.Name;
			monitoredScopeToLogResponseData.AppendNote("TableName", tableName);
			monitoredScopeToLogResponseData.AppendNote("ColumnName", columnName);
			monitoredScopeToLogResponseData.AppendNote("ColumnDataType", dataColumn.DataType.ToString());
			IColumnToSPFieldHandler columnToSPFieldHandler = null;
			if (appDataManager.IsComputedColumn(tableIdentifier, dataColumn))
			{
				monitoredScopeToLogResponseData.AppendNote("SkippedComputedColumn", "True");
				ColumnToSPFieldHandlerCache[key] = null;
				return null;
			}
			if (columnToSPFieldHandler == null)
			{
				Table tableAsAccessObject = appDataManager.GetTableAsAccessObject(tableIdentifier);
				if (tableAsAccessObject != null && tableAsAccessObject.Columns.ContainsKey(columnName) && tableAsAccessObject.Columns[columnName] != null)
				{
					ULS.SendTraceTag(21062657u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldModerator.GetColumnToSPFieldHandler. Trying Table and Column object for Column '{0}' for table [{1}].[{2}].", columnName, tableSchema, tableName);
					columnToSPFieldHandler = ColumnToSPFieldHandlerFactory.CreateFromTableColumn(tableIdentifier, dataColumn, tableAsAccessObject.Columns[columnName]);
					if (columnToSPFieldHandler != null)
					{
						monitoredScopeToLogResponseData.AppendNote("CreateColumnHandlerWithAccessTableObject", "True");
					}
				}
			}
			if (columnToSPFieldHandler == null)
			{
				Dictionary<string, DataRow> fieldSchemaCache = appDataManager.GetFieldSchemaCache(tableIdentifier);
				if (fieldSchemaCache.ContainsKey(columnName))
				{
					ULS.SendTraceTag(21001665u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldModerator.GetColumnToSPFieldHandler. Trying [AccessSystem].[FieldSchemaCache] for Column '{0}' for table [{1}].[{2}].", columnName, tableSchema, tableName);
					columnToSPFieldHandler = ColumnToSPFieldHandlerFactory.CreateFromFieldSchemaCache(tableIdentifier, dataColumn, fieldSchemaCache[columnName]);
					if (columnToSPFieldHandler != null)
					{
						monitoredScopeToLogResponseData.AppendNote("CreateColumnHandlerWithAccessFieldSchemaCache", "True");
					}
				}
			}
			if (columnToSPFieldHandler == null)
			{
				Dictionary<string, DataRow> columnSchema = appDataManager.GetColumnSchema(tableIdentifier);
				if (columnSchema.ContainsKey(columnName))
				{
					ULS.SendTraceTag(21001666u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldModerator.GetColumnToSPFieldHandler. Trying [INFORMATION_SCHEMA].[COLUMNS] for Column '{0}' for table [{1}].[{2}].", columnName, tableSchema, tableName);
					columnToSPFieldHandler = ColumnToSPFieldHandlerFactory.CreateFromColumnSchema(tableIdentifier, dataColumn, columnSchema[columnName]);
					if (columnToSPFieldHandler != null)
					{
						monitoredScopeToLogResponseData.AppendNote("CreateColumnHandlerWithColumnSchema", "True");
					}
				}
			}
			if (columnToSPFieldHandler == null)
			{
				ULS.SendTraceTag(21001667u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldModerator.GetColumnToSPFieldHandler. Trying default handler for Column '{0}' for table [{1}].[{2}].", columnName, tableSchema, tableName);
				columnToSPFieldHandler = ColumnToSPFieldHandlerFactory.CreateDefaultHandler(tableIdentifier, dataColumn);
				if (columnToSPFieldHandler != null)
				{
					monitoredScopeToLogResponseData.AppendNote("CreateColumnHandlerFromDefaultHandler", "True");
				}
			}
			if (columnToSPFieldHandler != null)
			{
				columnToSPFieldHandler.SetProgressLogManager(progressLogManager);
			}
			else
			{
				monitoredScopeToLogResponseData.AppendNote("NoColumnHandlerCreated", "True");
			}
			ColumnToSPFieldHandlerCache[key] = columnToSPFieldHandler;
		}
		return ColumnToSPFieldHandlerCache[key];
	}

	private static string GenerateColumnToSPFieldHandlerCacheKey(DataTableIdentifier tableIdentifier, string columnName)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}_{2}", new object[3] { tableIdentifier.TableSchema, tableIdentifier.TableName, columnName });
	}
}
