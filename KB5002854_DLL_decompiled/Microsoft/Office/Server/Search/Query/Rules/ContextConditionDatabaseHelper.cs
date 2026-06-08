using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

namespace Microsoft.Office.Server.Search.Query.Rules;

internal static class ContextConditionDatabaseHelper
{
	private static class ReadContextConditionsConstants
	{
		public static class ContextConditionRecord
		{
			public const int Id = 0;

			public const int QueryRuleId = 1;

			public const int Expression = 2;

			public const int ExpressionFields = 3;

			public const int Type = 4;

			public const int ExtId1 = 5;

			public const int ExtId2 = 6;

			public const int ExtId3 = 7;
		}
	}

	private static class WriteContextConditionsConstants
	{
		public static class ContextConditionsTable
		{
			public const string Id = "Id";

			public const string QueryRuleId = "QueryRuleId";

			public const string Order = "Order";

			public const string Expression = "Expression";

			public const string ExpressionFields = "ExpressionFields";

			public const string Type = "Type";

			public const string ExtId1 = "ExtId1";

			public const string ExtId2 = "ExtId2";

			public const string ExtId3 = "ExtId3";

			public static DataTable CreateDataTable()
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("Id", System.Type.GetType("System.Guid"));
				dataTable.Columns.Add("QueryRuleId", System.Type.GetType("System.Guid"));
				dataTable.Columns.Add("Order", System.Type.GetType("System.Byte"));
				dataTable.Columns.Add("Expression", System.Type.GetType("System.String"));
				dataTable.Columns.Add("ExpressionFields", System.Type.GetType("System.String"));
				dataTable.Columns.Add("Type", System.Type.GetType("System.Byte"));
				dataTable.Columns.Add("ExtId1", System.Type.GetType("System.Guid"));
				dataTable.Columns.Add("ExtId2", System.Type.GetType("System.Guid"));
				dataTable.Columns.Add("ExtId3", System.Type.GetType("System.Guid"));
				return dataTable;
			}
		}
	}

	public static void ReadContextConditions(Dictionary<Guid, QueryRule> qrs, IDataReader reader)
	{
		new Dictionary<Guid, KeywordCondition>();
		while (reader.Read())
		{
			Guid guid = reader.GetGuid(0);
			Guid guid2 = reader.GetGuid(1);
			string expression = (reader.IsDBNull(2) ? null : reader.GetString(2));
			string serializedFields = (reader.IsDBNull(3) ? null : reader.GetString(3));
			ContextConditionType contextConditionType = (ContextConditionType)reader.GetByte(4);
			Guid guid3 = (reader.IsDBNull(5) ? Guid.Empty : reader.GetGuid(5));
			Guid termSetId = (reader.IsDBNull(6) ? Guid.Empty : reader.GetGuid(6));
			Guid termStoreId = (reader.IsDBNull(7) ? Guid.Empty : reader.GetGuid(7));
			if (qrs.TryGetValue(guid2, out var value))
			{
				Dictionary<string, Type> inputParameters = PropertyBasedExpressionHelper.DeserializeExpressionFields(serializedFields);
				ContextCondition contextCondition = null;
				contextCondition = contextConditionType switch
				{
					ContextConditionType.Generic => new GenericContextCondition(null, guid, expression, inputParameters), 
					ContextConditionType.Source => new SourceContextCondition(null, guid, guid3), 
					ContextConditionType.Category => new CategoryContextCondition(null, guid, guid3, termSetId, termStoreId), 
					ContextConditionType.UserSegment => new UserSegmentContextCondition(null, guid, guid3), 
					_ => throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "Unknown context condition type: {0}", new object[1] { contextConditionType })), 
				};
				contextCondition.Parent = value;
				value.ContextConditions.AddInternal(contextCondition);
			}
		}
	}

	public static void WriteContextConditions(QueryRule qbr, DataTable queryParameters, out DataTable ContextConditionsTable)
	{
		ContextConditionsTable = WriteContextConditionsConstants.ContextConditionsTable.CreateDataTable();
		byte b = 0;
		foreach (ContextCondition contextCondition in qbr.ContextConditions)
		{
			DataRow dataRow = ContextConditionsTable.NewRow();
			dataRow["Id"] = contextCondition.Id;
			dataRow["QueryRuleId"] = qbr.Id;
			dataRow["Order"] = b;
			dataRow["Type"] = contextCondition.Type;
			switch (contextCondition.Type)
			{
			case ContextConditionType.Generic:
			{
				GenericContextCondition genericContextCondition = contextCondition as GenericContextCondition;
				dataRow["Expression"] = genericContextCondition.Expression;
				string value = PropertyBasedExpressionHelper.SerializeExpressionFields(genericContextCondition._InputParameters);
				if (!string.IsNullOrEmpty(value))
				{
					dataRow["ExpressionFields"] = value;
					QueryTransformDatabaseHelper.WriteQueryParameters(contextCondition.Id, genericContextCondition._InputParameters.Keys, queryParameters);
				}
				break;
			}
			case ContextConditionType.Source:
			{
				SourceContextCondition sourceContextCondition = contextCondition as SourceContextCondition;
				dataRow["ExtId1"] = sourceContextCondition.SourceId;
				break;
			}
			case ContextConditionType.Category:
			{
				CategoryContextCondition categoryContextCondition = contextCondition as CategoryContextCondition;
				dataRow["ExtId1"] = categoryContextCondition.TermId;
				dataRow["ExtId2"] = categoryContextCondition.TermSetId;
				dataRow["ExtId3"] = categoryContextCondition.TermStoreId;
				break;
			}
			case ContextConditionType.UserSegment:
			{
				UserSegmentContextCondition userSegmentContextCondition = contextCondition as UserSegmentContextCondition;
				dataRow["ExtId1"] = userSegmentContextCondition.UserSegmentId;
				break;
			}
			default:
				throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "Unknown context condition type: {0}", new object[1] { contextCondition.Type }));
			}
			ContextConditionsTable.Rows.Add(dataRow);
			b++;
		}
	}
}
