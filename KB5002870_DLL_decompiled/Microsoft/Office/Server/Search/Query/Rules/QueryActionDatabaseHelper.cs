using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.Office.Server.Search.Query.Rules;

internal static class QueryActionDatabaseHelper
{
	private static class ReadQueryActionConstants
	{
		public static class QueryActionRecord
		{
			public const int Id = 0;

			public const int QueryRuleId = 1;

			public const int Type = 2;

			public const int QueryTransformId = 3;

			public const int ResultTitle = 4;

			public const int GroupTemplateId = 5;

			public const int ItemTemplateId = 6;

			public const int Properties = 7;

			public const int ResultTitleUrl = 8;

			public const int AlwaysShow = 9;

			public const int ResultTableType = 10;

			public const int ResultTitleResourceStringName = 11;

			public const int EnableOnClickThroughOptions = 12;

			public const int LicenseRequired = 13;
		}

		public static class QueryRuleBestBetMappingRecord
		{
			public const int QueryRuleId = 0;

			public const int BestBetId = 1;
		}
	}

	private static class WriteQueryActionConstants
	{
		public static class QueryActionTable
		{
			public const string Id = "Id";

			public const string QueryRuleId = "QueryRuleId";

			public const string Type = "Type";

			public const string QueryTransformId = "QueryTransformId";

			public const string ResultTitle = "ResultTitle";

			public const string ResultTitleUrl = "ResultTitleUrl";

			public const string GroupTemplateId = "GroupTemplateId";

			public const string ItemTemplateId = "ItemTemplateId";

			public const string Properties = "Properties";

			public const string Order = "Order";

			public const string AlwaysShow = "AlwaysShow";

			public const string ResultTableType = "ResultTableType";

			public const string ResultTitleResourceStringName = "ResultTitleResourceStringName";

			public const string EnableOnClickThroughOptions = "EnableOnClickThroughOptions";

			public const string LicenseRequired = "LicenseRequired";

			public static DataTable CreateDataTable()
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("Id", System.Type.GetType("System.Guid"));
				dataTable.Columns.Add("QueryRuleId", System.Type.GetType("System.Guid"));
				dataTable.Columns.Add("Type", System.Type.GetType("System.Byte"));
				dataTable.Columns.Add("Order", System.Type.GetType("System.Byte"));
				dataTable.Columns.Add("AlwaysShow", System.Type.GetType("System.Byte"));
				dataTable.Columns.Add("QueryTransformId", System.Type.GetType("System.Guid"));
				dataTable.Columns.Add("ResultTitle", System.Type.GetType("System.String"));
				dataTable.Columns.Add("ResultTitleUrl", System.Type.GetType("System.String"));
				dataTable.Columns.Add("GroupTemplateId", System.Type.GetType("System.String"));
				dataTable.Columns.Add("ItemTemplateId", System.Type.GetType("System.String"));
				dataTable.Columns.Add("Properties", System.Type.GetType("System.Boolean"));
				dataTable.Columns.Add("ResultTableType", System.Type.GetType("System.String"));
				dataTable.Columns.Add("ResultTitleResourceStringName", System.Type.GetType("System.String"));
				dataTable.Columns.Add("EnableOnClickThroughOptions", System.Type.GetType("System.Byte"));
				dataTable.Columns.Add("LicenseRequired", System.Type.GetType("System.Byte"));
				return dataTable;
			}
		}

		public static class QueryRuleBestBetMappingTable
		{
			public const string QueryRuleId = "QueryRuleId";

			public const string BestBetId = "BestBetId";

			public const string Order = "Order";

			public static DataTable CreateDataTable()
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("QueryRuleId", Type.GetType("System.Guid"));
				dataTable.Columns.Add("BestBetId", Type.GetType("System.Guid"));
				dataTable.Columns.Add("Order", Type.GetType("System.Byte"));
				return dataTable;
			}
		}
	}

	public static void ReadQueryActions(Dictionary<Guid, QueryRule> queryRules, IDataReader reader)
	{
		Dictionary<Guid, QueryAction> queryTransformToActionMap = new Dictionary<Guid, QueryAction>();
		ReadQueryActionTable(queryRules, reader, queryTransformToActionMap);
		reader.NextResult();
		QueryTransformDatabaseHelper.ReadQueryTransformTable(reader, queryTransformToActionMap);
		reader.NextResult();
		ReadBestBetsTable(queryRules, reader);
	}

	public static void ReadQueryActionTable(Dictionary<Guid, QueryRule> queryRules, IDataReader reader, Dictionary<Guid, QueryAction> queryTransformToActionMap)
	{
		while (reader.Read())
		{
			Guid guid = reader.GetGuid(0);
			Guid guid2 = reader.GetGuid(1);
			QueryActionType queryActionType = (QueryActionType)reader.GetByte(2);
			Guid key = (reader.IsDBNull(3) ? Guid.Empty : reader.GetGuid(3));
			string text = (reader.IsDBNull(4) ? null : reader.GetString(4));
			string resultTitleUrl = (reader.IsDBNull(8) ? null : reader.GetString(8));
			string groupTemplateId = (reader.IsDBNull(5) ? null : reader.GetString(5));
			string itemTemplateId = (reader.IsDBNull(6) ? null : reader.GetString(6));
			if (!reader.IsDBNull(7))
			{
				reader.GetString(7);
			}
			bool boolean = reader.GetBoolean(9);
			string resultTableType = (reader.IsDBNull(10) ? null : reader.GetString(10));
			string text2 = (reader.IsDBNull(11) ? null : reader.GetString(11));
			QueryActionEnableOnClickThroughOptions enableOnClickThroughOptions = (QueryActionEnableOnClickThroughOptions)reader.GetByte(12);
			LicenseType licenseRequired = (LicenseType)reader.GetByte(13);
			if (!queryRules.TryGetValue(guid2, out var value))
			{
				continue;
			}
			switch (queryActionType)
			{
			case QueryActionType.AssignBestBet:
			{
				AssignBestBetsAction assignBestBetsAction = new AssignBestBetsAction(value);
				assignBestBetsAction.Id = guid;
				assignBestBetsAction._ResultTableType = resultTableType;
				assignBestBetsAction._EnableOnClickThroughOptions = enableOnClickThroughOptions;
				assignBestBetsAction.LicenseRequired = licenseRequired;
				value.AssignBestBetsAction = assignBestBetsAction;
				break;
			}
			case QueryActionType.ChangeQuery:
			{
				ChangeQueryAction changeQueryAction = new ChangeQueryAction(value);
				changeQueryAction.Id = guid;
				changeQueryAction._ResultTableType = resultTableType;
				changeQueryAction._EnableOnClickThroughOptions = enableOnClickThroughOptions;
				changeQueryAction.LicenseRequired = licenseRequired;
				value.ChangeQueryAction = changeQueryAction;
				queryTransformToActionMap.Add(key, value.ChangeQueryAction);
				break;
			}
			case QueryActionType.CreateResultBlock:
			{
				CreateResultBlockAction createResultBlockAction = new CreateResultBlockAction(value);
				createResultBlockAction.Id = guid;
				createResultBlockAction._ResultTableType = resultTableType;
				if (!string.IsNullOrEmpty(text2))
				{
					createResultBlockAction._ResultTitle.ResourceStringName = text2;
					createResultBlockAction._ResultTitle.PopulateMultiLingualStringFromResource();
				}
				else if (!string.IsNullOrEmpty(text))
				{
					createResultBlockAction._ResultTitle.PopulateMultiLingualStringFromDatabaseString(text);
				}
				createResultBlockAction._ResultTitleUrl = resultTitleUrl;
				createResultBlockAction._GroupTemplateId = groupTemplateId;
				createResultBlockAction._ItemTemplateId = itemTemplateId;
				createResultBlockAction._AlwaysShow = boolean;
				createResultBlockAction._EnableOnClickThroughOptions = enableOnClickThroughOptions;
				createResultBlockAction.LicenseRequired = licenseRequired;
				value.CreateResultBlockActions.AddInternal(createResultBlockAction);
				queryTransformToActionMap.Add(key, createResultBlockAction);
				break;
			}
			}
		}
	}

	public static void ReadBestBetsTable(Dictionary<Guid, QueryRule> queryRules, IDataReader reader)
	{
		while (reader.Read())
		{
			Guid guid = reader.GetGuid(1);
			Guid guid2 = reader.GetGuid(0);
			QueryRule value = null;
			queryRules.TryGetValue(guid2, out value);
			if (value != null && value.AssignBestBetsAction != null)
			{
				if (value.AssignBestBetsAction.BestBetIdCollection == null)
				{
					BestBetIdCollection bestBetIdCollection = new BestBetIdCollection();
					bestBetIdCollection.Parent = value.AssignBestBetsAction;
					value.AssignBestBetsAction.BestBetIdCollection = bestBetIdCollection;
				}
				value.AssignBestBetsAction.BestBetIdCollection.AddInternal(guid);
			}
		}
	}

	public static void WriteQueryActions(QueryRule queryRule, DataTable queryParameters, out DataTable queryActionsTable, out DataTable queryTransformsTable, out DataTable queryPropertyExpressionsTable, out DataTable queryRuleBestBetMappingTable)
	{
		queryActionsTable = WriteQueryActionConstants.QueryActionTable.CreateDataTable();
		queryTransformsTable = QueryTransformDatabaseHelper.CreateQueryTransformDataTable();
		queryPropertyExpressionsTable = QueryTransformDatabaseHelper.CreateQueryPropertyExpressionDataTable();
		queryRuleBestBetMappingTable = WriteQueryActionConstants.QueryRuleBestBetMappingTable.CreateDataTable();
		byte b = 1;
		if (queryRule.AssignBestBetsAction != null && queryRule.AssignBestBetsAction.BestBetIdCollection.Count > 0)
		{
			WriteAssignBestBetAction(queryRule, queryRule.AssignBestBetsAction, queryActionsTable, queryRuleBestBetMappingTable);
		}
		if (queryRule.ChangeQueryAction != null)
		{
			WriteChangeQueryAction(queryRule, queryRule.ChangeQueryAction, queryActionsTable, queryTransformsTable, queryPropertyExpressionsTable, queryParameters);
		}
		foreach (CreateResultBlockAction createResultBlockAction in queryRule.CreateResultBlockActions)
		{
			WriteCreateResultBlockAction(queryRule, createResultBlockAction, queryActionsTable, queryTransformsTable, queryPropertyExpressionsTable, b, queryParameters);
			b++;
		}
	}

	public static void WriteAssignBestBetAction(QueryRule queryRule, AssignBestBetsAction queryAction, DataTable queryActionsTable, DataTable queryRuleBestBetMappingTable)
	{
		DataRow dataRow = queryActionsTable.NewRow();
		dataRow["Id"] = queryAction.Id;
		dataRow["QueryRuleId"] = queryRule.Id;
		dataRow["Type"] = (byte)queryAction.Type;
		dataRow["Order"] = 0;
		dataRow["AlwaysShow"] = false;
		dataRow["ResultTableType"] = queryAction.ResultTableType;
		dataRow["EnableOnClickThroughOptions"] = queryAction._EnableOnClickThroughOptions;
		dataRow["LicenseRequired"] = queryAction.LicenseRequired;
		queryActionsTable.Rows.Add(dataRow);
		byte b = 0;
		foreach (Guid item in queryAction.BestBetIdCollection)
		{
			DataRow dataRow2 = queryRuleBestBetMappingTable.NewRow();
			dataRow2["QueryRuleId"] = queryRule.Id;
			dataRow2["BestBetId"] = item;
			dataRow2["Order"] = b;
			queryRuleBestBetMappingTable.Rows.Add(dataRow2);
			b++;
		}
	}

	public static void WriteChangeQueryAction(QueryRule queryRule, ChangeQueryAction queryAction, DataTable queryActionsTable, DataTable queryTransformsTable, DataTable queryPropertyExpressionsTable, DataTable queryParameters)
	{
		DataRow dataRow = queryActionsTable.NewRow();
		dataRow["Id"] = queryAction.Id;
		dataRow["QueryRuleId"] = queryRule.Id;
		dataRow["Type"] = (byte)queryAction.Type;
		dataRow["QueryTransformId"] = queryAction.QueryTransform.Id;
		dataRow["Order"] = 0;
		dataRow["AlwaysShow"] = false;
		dataRow["ResultTableType"] = queryAction.ResultTableType;
		dataRow["EnableOnClickThroughOptions"] = queryAction._EnableOnClickThroughOptions;
		dataRow["LicenseRequired"] = queryAction.LicenseRequired;
		queryActionsTable.Rows.Add(dataRow);
		QueryTransformDatabaseHelper.WriteQueryTransform(queryAction.Id, queryAction.QueryTransform, queryTransformsTable, queryPropertyExpressionsTable, queryParameters);
	}

	public static void WriteCreateResultBlockAction(QueryRule queryRule, CreateResultBlockAction queryAction, DataTable queryActionsTable, DataTable queryTransformsTable, DataTable queryPropertyExpressionsTable, int order, DataTable queryParameters)
	{
		DataRow dataRow = queryActionsTable.NewRow();
		dataRow["Id"] = queryAction.Id;
		dataRow["QueryRuleId"] = queryRule.Id;
		dataRow["Type"] = (byte)queryAction.Type;
		dataRow["QueryTransformId"] = queryAction.QueryTransform.Id;
		dataRow["ResultTitle"] = (string.IsNullOrEmpty(queryAction.ResultTitle.ResourceStringName) ? queryAction.ResultTitle.ToDatabaseString() : null);
		dataRow["ResultTitleUrl"] = queryAction.ResultTitleUrl;
		dataRow["GroupTemplateId"] = queryAction.GroupTemplateId;
		dataRow["ItemTemplateId"] = queryAction.ItemTemplateId;
		dataRow["Order"] = order;
		dataRow["AlwaysShow"] = queryAction.AlwaysShow;
		dataRow["ResultTableType"] = queryAction.ResultTableType;
		dataRow["ResultTitleResourceStringName"] = queryAction.ResultTitle.ResourceStringName;
		dataRow["EnableOnClickThroughOptions"] = queryAction._EnableOnClickThroughOptions;
		dataRow["LicenseRequired"] = queryAction.LicenseRequired;
		queryActionsTable.Rows.Add(dataRow);
		QueryTransformDatabaseHelper.WriteQueryTransform(queryAction.Id, queryAction.QueryTransform, queryTransformsTable, queryPropertyExpressionsTable, queryParameters);
		if (string.IsNullOrEmpty(queryAction.ResultTitle.ResourceStringName))
		{
			HashSet<string> hashSet = new HashSet<string>();
			foreach (KeyValuePair<int, string> item in (IEnumerable<KeyValuePair<int, string>>)queryAction.ResultTitle)
			{
				Dictionary<string, bool> templateParameters = QueryTemplateHelper.GetTemplateParameters(item.Value);
				if (templateParameters != null)
				{
					hashSet.UnionWith(templateParameters.Keys);
				}
			}
			QueryTransformDatabaseHelper.WriteQueryParameters(queryAction.Id, hashSet, queryParameters, ignoreBuiltInParameters: true);
		}
		else
		{
			Dictionary<string, bool> templateParameters2 = QueryTemplateHelper.GetTemplateParameters(queryAction.ResultTitle.DefaultLanguageString);
			QueryTransformDatabaseHelper.WriteQueryParameters(queryAction.Id, templateParameters2.Keys, queryParameters, ignoreBuiltInParameters: true);
		}
		if (!string.IsNullOrEmpty(queryAction.ResultTitleUrl))
		{
			Dictionary<string, bool> templateParameters3 = QueryTemplateHelper.GetTemplateParameters(queryAction.ResultTitleUrl, BuiltInQueryParameters.ResultTitleUrlTemplateParametersToIgnore);
			QueryTransformDatabaseHelper.WriteQueryParameters(queryAction.Id, templateParameters3.Keys, queryParameters, ignoreBuiltInParameters: true);
		}
	}
}
