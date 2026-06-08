using System;
using System.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal static class ColumnToSPFieldHandlerFactory
{
	private const string FieldSchemaColumnAccessProperties = "AccessProperties";

	private const string FieldSchemaColumnType = "Type";

	private const string ColumnSchemaColumnDataType = "DATA_TYPE";

	internal static IColumnToSPFieldHandler CreateDefaultHandler(DataTableIdentifier tableIdentifier, DataColumn dataColumn)
	{
		return new ColumnToSPFieldHandlerDefault(tableIdentifier, dataColumn);
	}

	private static IColumnToSPFieldHandler CreateHandler(DataTableIdentifier tableIdentifier, DataColumn dataColumn, string columnDataType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType sPFieldType = ColumnToSPFieldMapping.GetSPFieldType(columnDataType);
		return CreateHandler(tableIdentifier, dataColumn, sPFieldType);
	}

	private static IColumnToSPFieldHandler CreateHandler(DataTableIdentifier tableIdentifier, DataColumn dataColumn, SPFieldType fieldType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return new ColumnToSPFieldHandlerBase(tableIdentifier, dataColumn, fieldType);
	}

	internal static IColumnToSPFieldHandler CreateFromColumnSchema(DataTableIdentifier tableIdentifier, DataColumn dataColumn, DataRow columnSchema)
	{
		if (columnSchema.IsNull("DATA_TYPE"))
		{
			return null;
		}
		string columnDataType = columnSchema.Field<string>("DATA_TYPE");
		return CreateHandler(tableIdentifier, dataColumn, columnDataType);
	}

	internal static IColumnToSPFieldHandler CreateFromFieldSchemaCache(DataTableIdentifier tableIdentifier, DataColumn dataColumn, DataRow fieldSchemaCache)
	{
		IColumnToSPFieldHandler columnToSPFieldHandler = CreateFromFieldSchemaCacheWithAccessProperties(tableIdentifier, dataColumn, fieldSchemaCache);
		if (columnToSPFieldHandler == null)
		{
			columnToSPFieldHandler = CreateFromFieldSchemaCacheWithoutAccessProperties(tableIdentifier, dataColumn, fieldSchemaCache);
		}
		return columnToSPFieldHandler;
	}

	private static IColumnToSPFieldHandler CreateFromFieldSchemaCacheWithAccessProperties(DataTableIdentifier tableIdentifier, DataColumn dataColumn, DataRow fieldSchemaCache)
	{
		try
		{
			if (!fieldSchemaCache.IsNull("AccessProperties"))
			{
				AccessProperties accessProperties = new AccessProperties();
				accessProperties.SetAccessPropertiesFromXml(fieldSchemaCache.Field<string>("AccessProperties"));
				if (accessProperties.HasProperties)
				{
					return CreateWithAccessProperties(tableIdentifier, dataColumn, fieldSchemaCache, accessProperties);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21079891u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ColumnToSPFieldHandlerFactory.CreateFromFieldSchemaCacheWithAccessProperties: Failed to create handler for column '{0}' of table '{1}' using AccessProperties with Exception.", dataColumn.ColumnName, tableIdentifier.TableName);
		}
		return null;
	}

	private static IColumnToSPFieldHandler CreateFromFieldSchemaCacheWithoutAccessProperties(DataTableIdentifier tableIdentifier, DataColumn dataColumn, DataRow fieldSchemaCache)
	{
		try
		{
			if (!fieldSchemaCache.IsNull("Type"))
			{
				string columnDataType = fieldSchemaCache.Field<string>("Type");
				return CreateHandler(tableIdentifier, dataColumn, columnDataType);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21079892u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ColumnToSPFieldHandlerFactory.CreateFromFieldSchemaCacheWithoutAccessProperties: Failed to create handler for column '{0}' of table '{1}' using AccessProperties with Exception.", dataColumn.ColumnName, tableIdentifier.TableName);
		}
		return null;
	}

	internal static IColumnToSPFieldHandler CreateFromTableColumn(DataTableIdentifier tableIdentifier, DataColumn dataColumn, Column column)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		IColumnToSPFieldHandler columnToSPFieldHandler = CreatePerAccessProperties(tableIdentifier, dataColumn, column.Properties);
		if (columnToSPFieldHandler == null)
		{
			SPFieldType sPFieldType = ColumnToSPFieldMapping.GetSPFieldType(column.SqlType);
			columnToSPFieldHandler = CreatePerAccessPropertiesAndSPFieldType(tableIdentifier, dataColumn, sPFieldType, column.Properties);
		}
		return columnToSPFieldHandler;
	}

	private static IColumnToSPFieldHandler CreateWithAccessProperties(DataTableIdentifier tableIdentifier, DataColumn dataColumn, DataRow fieldSchemaCache, AccessProperties accessProperties)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		IColumnToSPFieldHandler columnToSPFieldHandler = CreatePerAccessProperties(tableIdentifier, dataColumn, accessProperties);
		if (columnToSPFieldHandler == null && !fieldSchemaCache.IsNull("Type"))
		{
			string columnDataType = fieldSchemaCache.Field<string>("Type");
			SPFieldType sPFieldType = ColumnToSPFieldMapping.GetSPFieldType(columnDataType);
			columnToSPFieldHandler = CreatePerAccessPropertiesAndSPFieldType(tableIdentifier, dataColumn, sPFieldType, accessProperties);
		}
		return columnToSPFieldHandler;
	}

	private static IColumnToSPFieldHandler CreatePerAccessProperties(DataTableIdentifier tableIdentifier, DataColumn dataColumn, AccessProperties accessProperties)
	{
		IColumnToSPFieldHandler result = null;
		if (accessProperties == null || !accessProperties.HasProperties)
		{
			return null;
		}
		if (accessProperties.Image)
		{
			result = new ColumnToSPFieldHandlerImage(tableIdentifier, dataColumn, accessProperties);
		}
		else if (accessProperties.IsCurrency)
		{
			if (ColumnToSPFieldHandlerCurrency.IsCurrencySymbolSupported(accessProperties))
			{
				result = new ColumnToSPFieldHandlerCurrency(tableIdentifier, dataColumn, accessProperties);
			}
			else
			{
				ULS.SendTraceTag(21079894u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerFactory.CreateWithAccessProperties: Falling back to Number datatype handler for currency since Currency symbol cannot be supported correctly. Currency Symbol='{0}', Locale='{1}'", accessProperties.CurrencySymbol, accessProperties.CurrencyLocale);
				result = new ColumnToSPFieldHandlerNumber(tableIdentifier, dataColumn, accessProperties);
			}
		}
		else if (accessProperties.Lookup.LookupType == LookupType.ValueList)
		{
			result = new ColumnToSPFieldHandlerChoice(tableIdentifier, dataColumn, accessProperties);
		}
		else if (accessProperties.Lookup.LookupType == LookupType.TableOrQuery)
		{
			result = new ColumnToSPFieldHandlerLookup(tableIdentifier, dataColumn, accessProperties);
		}
		else if (accessProperties.IsPropertySet(AccessPropertiesEnum.TextType))
		{
			result = ((!ColumnToSPFieldHandlerHyperlink.IsTextTypeHyperlink(accessProperties.TextType)) ? ((ColumnToSPFieldHandlerWithAccessObject)new ColumnToSPFieldHandlerText(tableIdentifier, dataColumn, accessProperties)) : ((ColumnToSPFieldHandlerWithAccessObject)new ColumnToSPFieldHandlerHyperlink(tableIdentifier, dataColumn, accessProperties)));
		}
		return result;
	}

	private static IColumnToSPFieldHandler CreatePerAccessPropertiesAndSPFieldType(DataTableIdentifier tableIdentifier, DataColumn dataColumn, SPFieldType spFieldType, AccessProperties accessProperties)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		IColumnToSPFieldHandler result = null;
		if ((int)spFieldType != 4)
		{
			switch (spFieldType - 8)
			{
			case 1:
				result = new ColumnToSPFieldHandlerNumber(tableIdentifier, dataColumn, accessProperties);
				break;
			case 0:
				result = new ColumnToSPFieldHandlerBoolean(tableIdentifier, dataColumn, accessProperties);
				break;
			}
		}
		else
		{
			result = new ColumnToSPFieldHandlerDateTime(tableIdentifier, dataColumn, accessProperties);
		}
		return result;
	}
}
