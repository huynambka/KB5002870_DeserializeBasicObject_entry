using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Microsoft.Office.Server.Search.Query.Rules;

internal static class QueryConditionDatabaseHelper
{
	private static class ReadQueryConditionsConstants
	{
		public static class QueryConditionRecord
		{
			public const int Id = 0;

			public const int QueryRuleId = 1;

			public const int Type = 2;

			public const int Order = 3;

			public const int SubjectTermsOrigin = 4;

			public const int MatchingOptions = 5;

			public const int CreatedWithSimpleUI = 6;

			public const int Keyword_LCID = 7;

			public const int Keyword_ResourceStringName = 8;

			public const int CommonQuery_SourceId = 9;

			public const int CommonQuery_Threshold = 10;

			public const int CommonQuery_Additions = 11;

			public const int CommonlyClickedProperty_PropertyName = 12;

			public const int CommonlyClickedProperty_PropertyValues = 13;

			public const int CommonlyClickedProperty_Threshold = 14;

			public const int RegularExpression_Pattern = 15;

			public const int TaxonomyDictionary_DisplayName = 16;

			public const int TaxonomyDictionary_TermStoreId = 17;

			public const int TaxonomyDictionary_TermSetId = 18;

			public const int TaxonomyDictionary_TermId = 19;

			public const int TaxonomyDictionary_ServiceTermStoreId = 20;

			public const int TaxonomyDictionary_SiteSubscriptionId = 21;

			public const int TaxonomyDictionary_CompiledTermsCount = 22;

			public const int TaxonomyDictionary_DictionaryId = 23;

			public const int CommonQuery_SourceName = 24;
		}

		public static class KeywordRecord
		{
			public const int QueryConditionId = 0;

			public const int Term = 1;
		}
	}

	private static class WriteQueryConditionsConstants
	{
		public static class QueryConditionsTable
		{
			public const string Id = "Id";

			public const string QueryRuleId = "QueryRuleId";

			public const string Type = "Type";

			public const string Order = "Order";

			public const string SubjectTermsOrigin = "SubjectTermsOrigin";

			public const string MatchingOptions = "MatchingOptions";

			public const string CreatedWithSimpleUI = "CreatedWithSimpleUI";

			public const string Keyword_LCID = "Keyword_LCID";

			public const string Keyword_ResourceStringName = "Keyword_ResourceStringName";

			public const string CommonQuery_SourceId = "CommonQuery_SourceId";

			public const string CommonQuery_Threshold = "CommonQuery_Threshold";

			public const string CommonQuery_Additions = "CommonQuery_Additions";

			public const string CommonlyClickedProperty_PropertyName = "CommonlyClickedProperty_PropertyName";

			public const string CommonlyClickedProperty_PropertyValues = "CommonlyClickedProperty_PropertyValues";

			public const string CommonlyClickedProperty_Threshold = "CommonlyClickedProperty_Threshold";

			public const string RegularExpression_Pattern = "RegularExpression_Pattern";

			public const string TaxonomyDictionary_DisplayName = "TaxonomyDictionary_DisplayName";

			public const string TaxonomyDictionary_TermStoreId = "TaxonomyDictionary_TermStoreId";

			public const string TaxonomyDictionary_TermSetId = "TaxonomyDictionary_TermSetId";

			public const string TaxonomyDictionary_TermId = "TaxonomyDictionary_TermId";

			public const string TaxonomyDictionary_ServiceTermStoreId = "TaxonomyDictionary_ServiceTermStoreId";

			public const string TaxonomyDictionary_SiteSubscriptionId = "TaxonomyDictionary_SiteSubscriptionId";

			public const string TaxonomyDictionary_DictionaryId = "TaxonomyDictionary_DictionaryId";

			public const string CommonQuery_SourceName = "CommonQuery_SourceName";

			public static DataTable CreateDataTable()
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("Id", System.Type.GetType("System.Guid"));
				dataTable.Columns.Add("QueryRuleId", System.Type.GetType("System.Guid"));
				dataTable.Columns.Add("Type", System.Type.GetType("System.Byte"));
				dataTable.Columns.Add("Order", System.Type.GetType("System.Byte"));
				dataTable.Columns.Add("SubjectTermsOrigin", System.Type.GetType("System.Byte"));
				dataTable.Columns.Add("MatchingOptions", System.Type.GetType("System.Byte"));
				dataTable.Columns.Add("CreatedWithSimpleUI", System.Type.GetType("System.Boolean"));
				dataTable.Columns.Add("Keyword_LCID", System.Type.GetType("System.Int32"));
				dataTable.Columns.Add("Keyword_ResourceStringName", System.Type.GetType("System.String"));
				dataTable.Columns.Add("CommonQuery_SourceId", System.Type.GetType("System.Guid"));
				dataTable.Columns.Add("CommonQuery_Threshold", System.Type.GetType("System.Double"));
				dataTable.Columns.Add("CommonQuery_Additions", System.Type.GetType("System.String"));
				dataTable.Columns.Add("CommonlyClickedProperty_PropertyName", System.Type.GetType("System.String"));
				dataTable.Columns.Add("CommonlyClickedProperty_PropertyValues", System.Type.GetType("System.String"));
				dataTable.Columns.Add("CommonlyClickedProperty_Threshold", System.Type.GetType("System.Double"));
				dataTable.Columns.Add("RegularExpression_Pattern", System.Type.GetType("System.String"));
				dataTable.Columns.Add("TaxonomyDictionary_DisplayName", System.Type.GetType("System.String"));
				dataTable.Columns.Add("TaxonomyDictionary_TermStoreId", System.Type.GetType("System.Guid"));
				dataTable.Columns.Add("TaxonomyDictionary_TermSetId", System.Type.GetType("System.Guid"));
				dataTable.Columns.Add("TaxonomyDictionary_TermId", System.Type.GetType("System.Guid"));
				dataTable.Columns.Add("TaxonomyDictionary_ServiceTermStoreId", System.Type.GetType("System.Guid"));
				dataTable.Columns.Add("TaxonomyDictionary_SiteSubscriptionId", System.Type.GetType("System.Guid"));
				dataTable.Columns.Add("TaxonomyDictionary_DictionaryId", System.Type.GetType("System.Int32"));
				return dataTable;
			}
		}

		public static class KeywordsTable
		{
			public const string QueryConditionId = "QueryConditionId";

			public const string Term = "Term";

			public static DataTable CreateDataTable()
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("QueryConditionId", Type.GetType("System.Guid"));
				dataTable.Columns.Add("Term", Type.GetType("System.String"));
				return dataTable;
			}
		}
	}

	private static Guid GetGuidOrNull(IDataReader reader, int column)
	{
		if (reader.IsDBNull(column))
		{
			return Guid.Empty;
		}
		return reader.GetGuid(column);
	}

	public static void ReadQueryConditions(Dictionary<Guid, QueryRule> qrs, IDataReader reader)
	{
		Dictionary<Guid, KeywordCondition> dictionary = new Dictionary<Guid, KeywordCondition>();
		while (reader.Read())
		{
			Guid guid = reader.GetGuid(0);
			Guid guid2 = reader.GetGuid(1);
			QueryConditionType queryConditionType = (QueryConditionType)reader.GetByte(2);
			reader.GetByte(3);
			BoundVariableOrigin subjectTermsOrigin = (BoundVariableOrigin)reader.GetByte(4);
			MatchingOptions matchingOptions = (MatchingOptions)reader.GetByte(5);
			bool boolean = reader.GetBoolean(6);
			if (qrs.TryGetValue(guid2, out var value))
			{
				QueryCondition queryCondition = null;
				switch (queryConditionType)
				{
				case QueryConditionType.PeopleName:
				{
					PeopleNameCondition peopleNameCondition = new PeopleNameCondition(null, guid, boolean);
					peopleNameCondition.MatchingOptions = matchingOptions;
					peopleNameCondition.SubjectTermsOrigin = subjectTermsOrigin;
					queryCondition = peopleNameCondition;
					break;
				}
				case QueryConditionType.CommonQuery:
				{
					CommonQueryCondition commonQueryCondition = new CommonQueryCondition(null, guid, reader.GetGuid(9), reader.IsDBNull(24) ? "" : reader.GetString(24), boolean);
					commonQueryCondition.MatchingOptions = matchingOptions;
					commonQueryCondition.SubjectTermsOrigin = subjectTermsOrigin;
					commonQueryCondition.Threshold = reader.GetDouble(10);
					commonQueryCondition.Additions = SplitValues(reader.GetString(11));
					queryCondition = commonQueryCondition;
					break;
				}
				case QueryConditionType.CommonlyClickedProperty:
				{
					CommonlyClickedPropertyCondition commonlyClickedPropertyCondition = new CommonlyClickedPropertyCondition(null, guid, reader.GetString(12), SplitValues(reader.GetString(13)), boolean);
					commonlyClickedPropertyCondition.MatchingOptions = matchingOptions;
					commonlyClickedPropertyCondition.SubjectTermsOrigin = subjectTermsOrigin;
					commonlyClickedPropertyCondition.Threshold = reader.GetDouble(14);
					queryCondition = commonlyClickedPropertyCondition;
					break;
				}
				case QueryConditionType.RegularExpression:
				{
					RegularExpressionCondition regularExpressionCondition = new RegularExpressionCondition(null, guid, reader.GetString(15), boolean);
					regularExpressionCondition.MatchingOptions = matchingOptions;
					queryCondition = regularExpressionCondition;
					break;
				}
				case QueryConditionType.Keyword:
				{
					KeywordCondition keywordCondition = new KeywordCondition(null, guid, reader.GetInt32(7), boolean);
					keywordCondition.MatchingOptions = matchingOptions;
					keywordCondition.SubjectTermsOrigin = subjectTermsOrigin;
					keywordCondition.ResourceStringName = (reader.IsDBNull(8) ? null : reader.GetString(8));
					KeywordCondition keywordCondition2 = keywordCondition;
					dictionary.Add(keywordCondition2.Id, keywordCondition2);
					queryCondition = keywordCondition2;
					break;
				}
				case QueryConditionType.TaxonomyDictionary:
				{
					TaxonomyDictionaryCondition taxonomyDictionaryCondition = new TaxonomyDictionaryCondition(null, guid, reader.GetString(16), GetGuidOrNull(reader, 17), GetGuidOrNull(reader, 18), GetGuidOrNull(reader, 19), GetGuidOrNull(reader, 20), GetGuidOrNull(reader, 21), reader.GetInt32(23), boolean);
					taxonomyDictionaryCondition.MatchingOptions = matchingOptions;
					taxonomyDictionaryCondition.SubjectTermsOrigin = subjectTermsOrigin;
					taxonomyDictionaryCondition.CompiledTermsCount = ((!reader.IsDBNull(22)) ? reader.GetInt32(22) : 0);
					TaxonomyDictionaryCondition taxonomyDictionaryCondition2 = taxonomyDictionaryCondition;
					queryCondition = taxonomyDictionaryCondition2;
					break;
				}
				default:
					throw new NotImplementedException($"Unknown query condition type: {queryConditionType}");
				}
				queryCondition.Parent = value;
				value.QueryConditions.AddInternal(queryCondition);
			}
		}
		reader.NextResult();
		while (reader.Read())
		{
			Guid guid3 = reader.GetGuid(0);
			string term = reader.GetString(1);
			if (dictionary.TryGetValue(guid3, out var value2))
			{
				value2.AddTermInternal(term);
			}
		}
	}

	public static void WriteQueryConditions(QueryRule qbr, out DataTable queryConditionsTable, out DataTable keywordsTable)
	{
		queryConditionsTable = WriteQueryConditionsConstants.QueryConditionsTable.CreateDataTable();
		keywordsTable = WriteQueryConditionsConstants.KeywordsTable.CreateDataTable();
		byte b = 0;
		foreach (QueryCondition queryCondition in qbr.QueryConditions)
		{
			DataRow dataRow = queryConditionsTable.NewRow();
			dataRow["Id"] = queryCondition.Id;
			dataRow["QueryRuleId"] = qbr.Id;
			dataRow["Type"] = (byte)queryCondition.Type;
			dataRow["Order"] = b;
			dataRow["SubjectTermsOrigin"] = (byte)queryCondition.SubjectTermsOrigin;
			dataRow["MatchingOptions"] = (byte)queryCondition.MatchingOptions;
			dataRow["CreatedWithSimpleUI"] = queryCondition.CreatedWithSimpleUI;
			if (!(queryCondition is PeopleNameCondition))
			{
				if (queryCondition is CommonQueryCondition)
				{
					CommonQueryCondition commonQueryCondition = queryCondition as CommonQueryCondition;
					dataRow["CommonQuery_SourceId"] = commonQueryCondition.SourceId;
					dataRow["CommonQuery_Threshold"] = commonQueryCondition.Threshold;
					dataRow["CommonQuery_Additions"] = JoinValues(commonQueryCondition.Additions);
				}
				else if (queryCondition is CommonlyClickedPropertyCondition)
				{
					CommonlyClickedPropertyCondition commonlyClickedPropertyCondition = queryCondition as CommonlyClickedPropertyCondition;
					dataRow["CommonlyClickedProperty_PropertyName"] = commonlyClickedPropertyCondition.PropertyName;
					dataRow["CommonlyClickedProperty_PropertyValues"] = JoinValues(commonlyClickedPropertyCondition.PropertyValues);
					dataRow["CommonlyClickedProperty_Threshold"] = commonlyClickedPropertyCondition.Threshold;
				}
				else if (queryCondition is RegularExpressionCondition)
				{
					RegularExpressionCondition regularExpressionCondition = queryCondition as RegularExpressionCondition;
					dataRow["RegularExpression_Pattern"] = regularExpressionCondition.Pattern;
				}
				else if (queryCondition is KeywordCondition)
				{
					KeywordCondition keywordCondition = queryCondition as KeywordCondition;
					dataRow["Keyword_LCID"] = keywordCondition.LCID;
					dataRow["Keyword_ResourceStringName"] = keywordCondition.ResourceStringName;
					if (keywordCondition.ResourceStringName == null)
					{
						foreach (string term in keywordCondition.Terms)
						{
							DataRow dataRow2 = keywordsTable.NewRow();
							dataRow2["QueryConditionId"] = keywordCondition.Id;
							dataRow2["Term"] = term;
							keywordsTable.Rows.Add(dataRow2);
						}
					}
				}
				else
				{
					if (!(queryCondition is TaxonomyDictionaryCondition))
					{
						throw new NotImplementedException($"Unknown query condition type: {queryCondition.Type}");
					}
					TaxonomyDictionaryCondition taxonomyDictionaryCondition = queryCondition as TaxonomyDictionaryCondition;
					dataRow["TaxonomyDictionary_DictionaryId"] = ((taxonomyDictionaryCondition.DictionaryId < 0) ? (-b - 1) : taxonomyDictionaryCondition.DictionaryId);
					dataRow["TaxonomyDictionary_DisplayName"] = taxonomyDictionaryCondition.DisplayName;
					dataRow["TaxonomyDictionary_ServiceTermStoreId"] = taxonomyDictionaryCondition.ServiceTermStoreId;
					dataRow["TaxonomyDictionary_SiteSubscriptionId"] = taxonomyDictionaryCondition.SiteSubscriptionId;
					dataRow["TaxonomyDictionary_TermId"] = taxonomyDictionaryCondition.TermId;
					dataRow["TaxonomyDictionary_TermSetId"] = taxonomyDictionaryCondition.TermSetId;
					dataRow["TaxonomyDictionary_TermStoreId"] = taxonomyDictionaryCondition.TermStoreId;
				}
			}
			queryConditionsTable.Rows.Add(dataRow);
			b++;
		}
	}

	private static string JoinValues(IEnumerable<string> values)
	{
		return string.Join(";", values.ToArray());
	}

	private static IEnumerable<string> SplitValues(string joined)
	{
		return joined.Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
	}
}
