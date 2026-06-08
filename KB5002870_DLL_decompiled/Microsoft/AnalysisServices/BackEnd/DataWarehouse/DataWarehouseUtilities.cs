using System;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse;

internal static class DataWarehouseUtilities
{
	internal enum ExtendedProperty
	{
		DataSourceID,
		DbTableName,
		DbSchemaName,
		DbColumnName,
		FriendlyName,
		Description,
		BatchID,
		IsError,
		IsLogical,
		TableType,
		QueryDefinition,
		QueryBuilder,
		GenericQueryBuilder,
		SpecificQueryBuilder,
		ComputedColumnExpression,
		ImportMeasuresAsText,
		DataSize,
		NewName,
		Regenerating,
		AllowGen,
		Project,
		DSVTable,
		DSVColumn,
		DSVRelation
	}

	internal static class ExtendedPropertyValues
	{
		public const string True = "True";

		public const string False = "False";

		public const string ViewType = "View";

		public const string TableType = "Table";
	}

	internal class ExtendedProperties
	{
		public const string DataSourceID = "DataSourceID";

		public const string DBTableName = "DbTableName";

		public const string DBSchemaName = "DbSchemaName";

		public const string DBColumnName = "DbColumnName";

		public const string FriendlyName = "FriendlyName";

		public const string Description = "Description";

		public const string BatchID = "BatchID";

		public const string IsError = "IsError";

		public const string IsLogical = "IsLogical";

		public const string TableType = "TableType";

		public const string QueryDefinition = "QueryDefinition";

		public const string QueryBuilder = "QueryBuilder";

		public const string GenericQueryBuilderValue = "GenericQueryBuilder";

		public const string SpecificQueryBuilderValue = "SpecificQueryBuilder";

		public const string ComputedColumnExpression = "ComputedColumnExpression";

		public const string ImportMeasuresAsText = "ImportMeasuresAsText";

		public const string DataSize = "DataSize";

		public const string NewName = "NewName";

		public const string Regenerating = "Regenerating";

		public const string AllowGen = "AllowGen";

		public const string Project = "Project";

		public const string DSVTable = "DSVTable";

		public const string DSVColumn = "DSVColumn";

		public const string DSVRelation = "DSVRelation";

		public const string TrueValue = "True";

		public const string FalseValue = "False";

		public const string ViewTypeValue = "View";

		public const string TableTypeValue = "Table";

		private ExtendedProperties()
		{
		}
	}

	internal static string GetProperty(DataTable table, ExtendedProperty property)
	{
		if (table != null)
		{
			return GetProperty(table.ExtendedProperties, property);
		}
		return string.Empty;
	}

	internal static string GetProperty(DataColumn column, ExtendedProperty property)
	{
		if (column != null)
		{
			return GetProperty(column.ExtendedProperties, property);
		}
		return string.Empty;
	}

	internal static string GetProperty(PropertyCollection coll, ExtendedProperty property)
	{
		string key = property.ToString();
		if (coll.ContainsKey(key))
		{
			return Convert.ToString(coll[key], CultureInfo.InvariantCulture);
		}
		return string.Empty;
	}

	internal static void SetProperty(DataTable table, ExtendedProperty property, string value)
	{
		SetProperty(table.ExtendedProperties, property, value);
	}

	internal static void SetProperty(DataColumn column, ExtendedProperty property, string value)
	{
		SetProperty(column.ExtendedProperties, property, value);
	}

	internal static void SetProperty(PropertyCollection coll, ExtendedProperty property, string value)
	{
		string key = property.ToString();
		if (value != null)
		{
			if (coll.ContainsKey(key))
			{
				coll[key] = value;
			}
			else
			{
				coll.Add(key, value);
			}
		}
		else if (coll.ContainsKey(key))
		{
			coll.Remove(key);
		}
	}

	internal static void RemoveProperty(DataTable table, ExtendedProperty property)
	{
		SetProperty(table, property, null);
	}

	internal static void RemoveProperty(DataColumn column, ExtendedProperty property)
	{
		SetProperty(column, property, null);
	}
}
