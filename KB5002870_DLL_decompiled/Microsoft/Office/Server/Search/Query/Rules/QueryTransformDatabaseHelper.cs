using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

namespace Microsoft.Office.Server.Search.Query.Rules;

internal static class QueryTransformDatabaseHelper
{
	private static class ReadQueryTransformConstants
	{
		public static class QueryTransformRecord
		{
			public const int Id = 0;

			public const int SourceId = 1;

			public const int QueryLanguage = 2;

			public const int QueryTemplate = 3;

			public const int Properties = 4;

			public const int IsSystem = 5;

			public const int ParentId = 6;

			public const int ParentType = 7;

			public const int OwnerId = 8;
		}

		public static class QueryPropertyExpressionRecord
		{
			public const int Id = 0;

			public const int ParentId = 1;

			public const int PropertyName = 2;

			public const int Expression = 3;

			public const int ExpressionFields = 4;
		}

		public static class QueryParameterRecord
		{
			public const int OwnerId = 0;

			public const int ParentId = 1;

			public const int ParameterName = 2;
		}
	}

	private static class WriteQueryTransformConstants
	{
		public static class QueryTransformTable
		{
			public const string Id = "Id";

			public const string ParentId = "ParentId";

			public const string SourceId = "SourceId";

			public const string QueryLanguage = "QueryLanguage";

			public const string QueryTemplate = "QueryTemplate";

			public const string Properties = "Properties";

			public static DataTable CreateDataTable()
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("Id", Type.GetType("System.Guid"));
				dataTable.Columns.Add("ParentId", Type.GetType("System.Guid"));
				DataColumn dataColumn = dataTable.Columns.Add("SourceId", Type.GetType("System.Guid"));
				dataColumn.AllowDBNull = true;
				dataTable.Columns.Add("QueryLanguage", Type.GetType("System.Byte"));
				dataTable.Columns.Add("QueryTemplate", Type.GetType("System.String"));
				dataTable.Columns.Add("Properties", Type.GetType("System.String"));
				return dataTable;
			}
		}

		public static class QueryPropertyExpressionTable
		{
			public const string Id = "Id";

			public const string ParentId = "ParentId";

			public const string PropertyName = "PropertyName";

			public const string Expression = "Expression";

			public const string ExpressionFields = "ExpressionFields";

			public const string Order = "Order";

			public static DataTable CreateDataTable()
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("Id", Type.GetType("System.Guid"));
				dataTable.Columns.Add("ParentId", Type.GetType("System.Guid"));
				dataTable.Columns.Add("PropertyName", Type.GetType("System.String"));
				dataTable.Columns.Add("Expression", Type.GetType("System.String"));
				DataColumn dataColumn = dataTable.Columns.Add("ExpressionFields", Type.GetType("System.String"));
				dataColumn.AllowDBNull = true;
				dataTable.Columns.Add("Order", Type.GetType("System.Byte"));
				return dataTable;
			}
		}

		public static class QueryParametersTable
		{
			public const string ParentId = "ParentId";

			public const string ParameterName = "ParameterName";

			public static DataTable CreateDataTable()
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("ParentId", Type.GetType("System.Guid"));
				dataTable.Columns.Add("ParameterName", Type.GetType("System.String"));
				return dataTable;
			}
		}
	}

	public static DataTable CreateQueryTransformDataTable()
	{
		return WriteQueryTransformConstants.QueryTransformTable.CreateDataTable();
	}

	public static DataTable CreateQueryPropertyExpressionDataTable()
	{
		return WriteQueryTransformConstants.QueryPropertyExpressionTable.CreateDataTable();
	}

	public static DataTable CreateQueryParametersDataTable()
	{
		return WriteQueryTransformConstants.QueryParametersTable.CreateDataTable();
	}

	public static void ReadQueryTransformTable(IDataReader reader, Dictionary<Guid, QueryAction> queryTransformToActionMap)
	{
		Dictionary<Guid, QueryTransform> dictionary = new Dictionary<Guid, QueryTransform>();
		if (queryTransformToActionMap == null)
		{
			return;
		}
		while (reader.Read())
		{
			Guid guid = reader.GetGuid(0);
			Guid? sourceId = null;
			if (!reader.IsDBNull(1))
			{
				sourceId = reader.GetGuid(1);
			}
			reader.GetByte(2);
			string queryTemplate = (reader.IsDBNull(3) ? null : reader.GetString(3));
			string properties = (reader.IsDBNull(4) ? null : reader.GetString(4));
			if (!queryTransformToActionMap.TryGetValue(guid, out var value))
			{
				continue;
			}
			QueryTransform queryTransform = new QueryTransform(value, guid, sourceId, queryTemplate);
			queryTransform.DeSeralizeQueryProperties(properties);
			switch (value.Type)
			{
			case QueryActionType.ChangeQuery:
				if (value is ChangeQueryAction changeQueryAction)
				{
					changeQueryAction.QueryTransform = queryTransform;
				}
				break;
			case QueryActionType.CreateResultBlock:
				if (value is CreateResultBlockAction createResultBlockAction)
				{
					createResultBlockAction.QueryTransform = queryTransform;
				}
				break;
			}
			dictionary.Add(queryTransform.Id, queryTransform);
		}
		reader.NextResult();
		ReadQueryPropertyExpressionTable(reader, dictionary);
	}

	public static IEnumerable<QueryTransform> ReadQueryTransformTable(IDataReader reader)
	{
		List<QueryTransform> list = new List<QueryTransform>();
		Dictionary<Guid, QueryTransform> queryTransformMap = new Dictionary<Guid, QueryTransform>();
		while (reader.Read())
		{
			Guid guid = reader.GetGuid(0);
			if (!reader.IsDBNull(1))
			{
				new Guid?(reader.GetGuid(1));
			}
			reader.GetByte(2);
			string queryTemplate = (reader.IsDBNull(3) ? null : reader.GetString(3));
			string properties = (reader.IsDBNull(4) ? null : reader.GetString(4));
			bool boolean = reader.GetBoolean(5);
			QueryTransformParentType parentType = (QueryTransformParentType)reader.GetByte(7);
			Guid? parentId = null;
			if (!reader.IsDBNull(6))
			{
				parentId = reader.GetGuid(6);
			}
			Guid? ownerId = null;
			if (!reader.IsDBNull(8))
			{
				parentId = reader.GetGuid(8);
			}
			QueryTransform queryTransform = new QueryTransform(isReadOnlly: true, guid, queryTemplate);
			queryTransform.IsSystem = boolean;
			queryTransform.ParentType = parentType;
			queryTransform.ParentId = parentId;
			queryTransform.OwnerId = ownerId;
			QueryTransform queryTransform2 = queryTransform;
			queryTransform2.DeSeralizeQueryProperties(properties);
			list.Add(queryTransform2);
		}
		reader.NextResult();
		ReadQueryPropertyExpressionTable(reader, queryTransformMap);
		return list;
	}

	public static void ReadQueryTransformTable(IDataReader reader, Dictionary<Guid, SourceRecord> sources, bool readOnlyMode)
	{
		Dictionary<Guid, QueryTransform> queryTransformMap = new Dictionary<Guid, QueryTransform>();
		if (sources == null)
		{
			return;
		}
		while (reader.Read())
		{
			if (!reader.IsDBNull(6))
			{
				Guid guid = reader.GetGuid(6);
				Guid guid2 = reader.GetGuid(0);
				if (!reader.IsDBNull(1))
				{
					new Guid?(reader.GetGuid(1));
				}
				reader.GetByte(2);
				string queryTemplate = (reader.IsDBNull(3) ? null : reader.GetString(3));
				string properties = (reader.IsDBNull(4) ? null : reader.GetString(4));
				bool boolean = reader.GetBoolean(5);
				QueryTransformParentType parentType = (QueryTransformParentType)reader.GetByte(7);
				Guid? ownerId = null;
				if (!reader.IsDBNull(8))
				{
					ownerId = reader.GetGuid(8);
				}
				SourceRecord value = null;
				if (sources.TryGetValue(guid, out value))
				{
					QueryTransform queryTransform = new QueryTransform(readOnlyMode, guid2, queryTemplate);
					queryTransform.IsSystem = boolean;
					queryTransform.ParentType = parentType;
					queryTransform.ParentId = guid;
					queryTransform.OwnerId = ownerId;
					QueryTransform queryTransform2 = queryTransform;
					queryTransform2.DeSeralizeQueryProperties(properties);
					value.QueryTransform = queryTransform2;
				}
			}
		}
		reader.NextResult();
		ReadQueryPropertyExpressionTable(reader, queryTransformMap);
	}

	public static void ReadQueryPropertyExpressionTable(IDataReader reader, Dictionary<Guid, QueryTransform> queryTransformMap)
	{
		if (queryTransformMap == null)
		{
			return;
		}
		while (reader.Read())
		{
			Guid guid = reader.GetGuid(0);
			Guid guid2 = reader.GetGuid(1);
			if (queryTransformMap.TryGetValue(guid2, out var value))
			{
				string propertyName = reader.GetString(2);
				string expression = reader.GetString(3);
				string serializedFields = (reader.IsDBNull(4) ? null : reader.GetString(4));
				Dictionary<string, Type> inputParameters = PropertyBasedExpressionHelper.DeserializeExpressionFields(serializedFields);
				QueryPropertyExpression item = new QueryPropertyExpression(value, guid, propertyName, expression, inputParameters);
				value.QueryPropertyExpressions.AddInternal(item);
			}
		}
	}

	public static void WriteQueryTransform(Guid parentId, QueryTransform queryTransform, DataTable queryTransformsTable, DataTable queryPropertyExpressionsTable, DataTable queryParameters)
	{
		if (queryTransform == null)
		{
			return;
		}
		DataRow dataRow = queryTransformsTable.NewRow();
		dataRow["Id"] = queryTransform.Id;
		dataRow["ParentId"] = parentId;
		if (queryTransform.SourceId.HasValue)
		{
			dataRow["SourceId"] = queryTransform.SourceId;
		}
		dataRow["QueryTemplate"] = queryTransform.QueryTemplate;
		dataRow["QueryLanguage"] = ((queryTransform.OverrideProperties != null) ? QueryTransform.GetQueryLanguage() : QueryTransform.QueryLanguage.KeywordQueryLanguage);
		dataRow["Properties"] = ((queryTransform.OverrideProperties == null) ? null : QueryTransform.SeralizeQueryProperties(queryTransform.OverrideProperties));
		queryTransformsTable.Rows.Add(dataRow);
		WriteQueryPropertyExpressions(queryTransform, queryPropertyExpressionsTable, queryParameters);
		if (!string.IsNullOrEmpty(queryTransform.QueryTemplate))
		{
			Dictionary<string, bool> templateParameters = QueryTemplateHelper.GetTemplateParameters(queryTransform.QueryTemplate);
			if (templateParameters != null)
			{
				WriteQueryParameters(queryTransform.Id, templateParameters.Keys, queryParameters, ignoreBuiltInParameters: true);
			}
		}
	}

	public static void WriteQueryPropertyExpressions(QueryTransform queryTransform, DataTable queryPropertyExpressionsTable, DataTable queryParameters)
	{
		if (queryTransform == null)
		{
			return;
		}
		byte b = 0;
		foreach (QueryPropertyExpression queryPropertyExpression in queryTransform.QueryPropertyExpressions)
		{
			DataRow dataRow = queryPropertyExpressionsTable.NewRow();
			dataRow["Id"] = queryPropertyExpression.Id;
			dataRow["ParentId"] = queryTransform.Id;
			dataRow["PropertyName"] = queryPropertyExpression.PropertyName;
			dataRow["Expression"] = queryPropertyExpression.Expression;
			string value = PropertyBasedExpressionHelper.SerializeExpressionFields(queryPropertyExpression._InputParameters);
			if (!string.IsNullOrEmpty(value))
			{
				dataRow["ExpressionFields"] = value;
				WriteQueryParameters(queryPropertyExpression.Id, queryPropertyExpression._InputParameters.Keys, queryParameters);
			}
			dataRow["Order"] = b;
			queryPropertyExpressionsTable.Rows.Add(dataRow);
			b++;
		}
	}

	public static void WriteQueryParameters(Guid parentId, IEnumerable<string> queryParameters, DataTable queryParametersTable, bool ignoreBuiltInParameters = false)
	{
		if (queryParameters == null)
		{
			return;
		}
		foreach (string queryParameter in queryParameters)
		{
			if (!ignoreBuiltInParameters || !QueryTemplateHelper.IsBuiltInParameter(queryParameter))
			{
				DataRow dataRow = queryParametersTable.NewRow();
				dataRow["ParentId"] = parentId;
				dataRow["ParameterName"] = queryParameter;
				queryParametersTable.Rows.Add(dataRow);
			}
		}
	}
}
