using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Microsoft.Bond;
using Microsoft.Office.Server.Search.REST;
using Microsoft.SharePoint.Internal;
using SubstrateSearch.Spo;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal static class BondResultMapper
{
	internal const string RefinementSchemaRefinerName = "RefinerName";

	internal const string RefinementSchemaRefinementName = "RefinementName";

	internal const string RefinementSchemaRefinementValue = "RefinementValue";

	internal const string RefinementSchemaRefinementToken = "RefinementToken";

	internal const string RefinementSchemaRefinementCount = "RefinementCount";

	internal const string RefinementSchemaRefinementScore = "Score";

	internal const string RefinementSchemaRefinementEntropy = "Entropy";

	internal const string RefinementSchemaTenantId = "TenantId";

	internal const string RefinementSchemaUrlZone = "UrlZone";

	internal const string RefinementSchemaRenderTemplateId = "RenderTemplateId";

	internal const string SpecialTermsSchemaTitle = "Title";

	internal const string SpecialTermsSchemaUrl = "Url";

	internal const string SpecialTermsSchemaDescription = "Description";

	internal const string SpecialTermsSchemaIsVisualBestBet = "IsVisualBestBet";

	internal const string SpecialTermsSchemaRenderTemplateId = "RenderTemplateId";

	internal const string SpecialTermsSchemaPiSearchResultId = "piSearchResultId";

	internal static byte[] Serialize(ResultTableCollection result)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SpoInnerSearchResponse val = Map(result);
		using MemoryStream memoryStream = new MemoryStream();
		CompactBinaryProtocolWriter val2 = new CompactBinaryProtocolWriter((Stream)memoryStream);
		try
		{
			val.Write((IProtocolWriter)(object)val2);
			memoryStream.Position = 0L;
			byte[] array = new byte[memoryStream.Length];
			Array.Copy(memoryStream.GetBuffer(), array, memoryStream.Length);
			return array;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	internal static SpoInnerSearchResponse Deserialize(byte[] responseBytes)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SpoInnerSearchResponse val = new SpoInnerSearchResponse();
		CompactBinaryProtocolReader val2 = new CompactBinaryProtocolReader(responseBytes);
		val.Read((IProtocolReader)(object)val2);
		return val;
	}

	private static Bonded<SpoProperty> MapProperty(string name, object value)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		Type type = value.GetType();
		if (type == typeof(int))
		{
			SpoInt32Property val = new SpoInt32Property();
			((SpoProperty)val).Name = name;
			val.Value = (int)value;
			((SpoProperty)val).ValueType = (SpoValueType)1;
			SpoInt32Property val2 = val;
			return new Bonded<SpoProperty>((SpoProperty)(object)val2);
		}
		if (type == typeof(long))
		{
			SpoInt64Property val3 = new SpoInt64Property();
			((SpoProperty)val3).Name = name;
			val3.Value = (long)value;
			((SpoProperty)val3).ValueType = (SpoValueType)2;
			SpoInt64Property val4 = val3;
			return new Bonded<SpoProperty>((SpoProperty)(object)val4);
		}
		if (type == typeof(bool))
		{
			SpoBooleanProperty val5 = new SpoBooleanProperty();
			((SpoProperty)val5).Name = name;
			val5.Value = (bool)value;
			((SpoProperty)val5).ValueType = (SpoValueType)4;
			SpoBooleanProperty val6 = val5;
			return new Bonded<SpoProperty>((SpoProperty)(object)val6);
		}
		if (type == typeof(double))
		{
			SpoDoubleProperty val7 = new SpoDoubleProperty();
			((SpoProperty)val7).Name = name;
			val7.Value = (double)value;
			((SpoProperty)val7).ValueType = (SpoValueType)3;
			SpoDoubleProperty val8 = val7;
			return new Bonded<SpoProperty>((SpoProperty)(object)val8);
		}
		if (type == typeof(DateTime))
		{
			SpoInt64Property val9 = new SpoInt64Property();
			((SpoProperty)val9).Name = name;
			val9.Value = Convert.ToDateTime(value).Ticks;
			((SpoProperty)val9).ValueType = (SpoValueType)6;
			SpoInt64Property val10 = val9;
			return new Bonded<SpoProperty>((SpoProperty)(object)val10);
		}
		if (type == typeof(byte))
		{
			SpoInt32Property val11 = new SpoInt32Property();
			((SpoProperty)val11).Name = name;
			val11.Value = Convert.ToInt32(value);
			((SpoProperty)val11).ValueType = (SpoValueType)1;
			SpoInt32Property val12 = val11;
			return new Bonded<SpoProperty>((SpoProperty)(object)val12);
		}
		SpoStringProperty val13 = new SpoStringProperty();
		((SpoProperty)val13).Name = name;
		val13.Value = value.ToString();
		((SpoProperty)val13).ValueType = (SpoValueType)0;
		SpoStringProperty val14 = val13;
		return new Bonded<SpoProperty>((SpoProperty)(object)val14);
	}

	private static List<Bonded<SpoProperty>> MapProperties(Dictionary<string, object> resultProperties)
	{
		List<Bonded<SpoProperty>> list = new List<Bonded<SpoProperty>>();
		foreach (KeyValuePair<string, object> resultProperty in resultProperties)
		{
			list.Add(MapProperty(resultProperty.Key, resultProperty.Value));
		}
		return list;
	}

	internal static SpoInnerSearchResponse Map(ResultTableCollection result)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		SpoInnerSearchResponse val = new SpoInnerSearchResponse();
		val.ElapsedTime = result.ElapsedTime;
		val.Properties = MapProperties(result.Properties_Client);
		LinkedList<string> linkedList = new LinkedList<string>();
		if (result.TriggeredRules != null)
		{
			foreach (Guid triggeredRule in result.TriggeredRules)
			{
				linkedList.AddLast(triggeredRule.ToString());
			}
		}
		val.TriggeredQueryRules = linkedList;
		val.SpellingSuggestion = result.SpellingSuggestion;
		bool firstTable = true;
		int num = 0;
		foreach (ResultTable item in result)
		{
			if (item.QueryId == null)
			{
				throw new ResultMapperException("ResultTable.QueryId is null.");
			}
			if (item.Table == null)
			{
				throw new ResultMapperException($"ResultTable.Table property is null. ResultTable.QueryId: {item.QueryId}. ResultTable.TableType: {item.TableType}");
			}
			SpoSearchResult orCreateQueryResult = GetOrCreateQueryResult(item, result, val, firstTable);
			switch (item.TableType.ToLowerInvariant())
			{
			case "relevantresults":
				MapRelevantResults(item, orCreateQueryResult, val, firstTable, num++);
				break;
			case "refinementresults":
				MapRefinementResults(item, orCreateQueryResult, num++);
				break;
			case "specialtermresults":
				MapSpecialTermResults(item, orCreateQueryResult, num++);
				break;
			}
			firstTable = false;
		}
		return val;
	}

	private static void MapRelevantResults(ResultTable table, SpoSearchResult queryResult, SpoInnerSearchResponse mappedResult, bool firstTable, int order)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		if (!firstTable)
		{
			if (mappedResult.SecondaryQueryResults == null)
			{
				mappedResult.SecondaryQueryResults = new List<SpoSearchResult>();
			}
			SpoSearchResult val = new SpoSearchResult();
			val.QueryId = table.QueryId;
			val.QueryRuleId = table.QueryRuleId.ToString();
			SpoSearchResult val2 = val;
			mappedResult.SecondaryQueryResults.Add(val2);
			queryResult = val2;
		}
		List<SpoSearchItem> list = new List<SpoSearchItem>();
		foreach (DataRow row in table.Table.Rows)
		{
			List<Bonded<SpoProperty>> list2 = new List<Bonded<SpoProperty>>();
			foreach (DataColumn column in table.Table.Columns)
			{
				list2.Add(MapProperty(column.ColumnName, row[column]));
			}
			SpoSearchItem val3 = new SpoSearchItem();
			val3.Fields = list2;
			list.Add(val3);
		}
		SpoSearchResult obj = queryResult;
		SpoRelevantResult val4 = new SpoRelevantResult();
		val4.Properties = MapProperties(table.Properties_Client);
		val4.RowCount = table.RowCount;
		val4.TotalRows = table.TotalRows;
		val4.TotalRowsIncludingDuplicates = table.TotalRowsIncludingDuplicates;
		val4.ResultTitle = table.ResultTitle;
		val4.ResultTitleUrl = table.ResultTitleUrl;
		val4.Rows = list;
		obj.RelevantResults = val4;
		if (!SPKillSwitch.IsActivated(ResultTableCollection.TableOrderTaggingKillswitch, "2017-11-21", "TableOrderTaggingKillswitch"))
		{
			queryResult.RelevantResults.Properties.Add(MapProperty("MixedTableOrder", order));
		}
	}

	private static void MapRefinementResults(ResultTable table, SpoSearchResult queryResult, int order)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		ResultValidator.ValidateRefinementDataTableSchema(table.Table);
		if (queryResult.RefinementResults != null)
		{
			throw new ResultMapperException("Two refinement result tables with same id.");
		}
		SpoRefinementResult val = new SpoRefinementResult();
		val.Properties = MapProperties(table.Properties_Client);
		queryResult.RefinementResults = val;
		if (!SPKillSwitch.IsActivated(ResultTableCollection.TableOrderTaggingKillswitch, "2017-11-21", "TableOrderTaggingKillswitch"))
		{
			queryResult.RefinementResults.Properties.Add(MapProperty("MixedTableOrder", order));
		}
		List<SpoRefiner> list = new List<SpoRefiner>(10);
		foreach (DataRow row in table.Table.Rows)
		{
			Func<SpoRefiner, bool> predicate = (SpoRefiner x) => x.Name.Equals(row["RefinerName"]);
			SpoRefiner val2 = list.Where(predicate).SingleOrDefault();
			if (val2 == null)
			{
				SpoRefiner val3 = new SpoRefiner();
				val3.Name = row["RefinerName"] as string;
				val3.Entries = new List<SpoRefinerEntry>(10);
				val2 = val3;
				list.Add(val2);
			}
			SpoRefinerEntry val4 = new SpoRefinerEntry();
			val4.RefinementName = (string)row["RefinementName"];
			val4.RefinementValue = (string)row["RefinementValue"];
			val4.RefinementToken = (string)row["RefinementToken"];
			val4.RefinementCount = Convert.ToInt64(row["RefinementCount"]);
			SpoRefinerEntry item = val4;
			val2.Entries.Add(item);
		}
		queryResult.RefinementResults.Refiners = list;
	}

	private static void MapSpecialTermResults(ResultTable table, SpoSearchResult queryResult, int order)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		ResultValidator.ValidateSpecialTermsDataTableSchema(table.Table);
		if (queryResult.SpecialTermResults != null)
		{
			throw new ResultMapperException("Two specialterm result tables with same id.");
		}
		queryResult.SpecialTermResults = new SpoSpecialTermResult();
		List<SpoTermResult> list = new List<SpoTermResult>(10);
		foreach (DataRow row in table.Table.Rows)
		{
			SpoTermResult val = new SpoTermResult();
			val.Title = row["Title"] as string;
			val.Url = row["Url"] as string;
			val.Description = row["Description"] as string;
			val.IsVisualBestBet = (bool)row["IsVisualBestBet"];
			val.RenderTemplateId = row["RenderTemplateId"] as string;
			val.PiSearchResultId = (table.ContainsColumn("piSearchResultId") ? (row["piSearchResultId"] as string) : null);
			list.Add(val);
		}
		if (!SPKillSwitch.IsActivated(ResultTableCollection.TableOrderTaggingKillswitch, "2017-11-21", "TableOrderTaggingKillswitch"))
		{
			queryResult.SpecialTermResults.Properties = new List<Bonded<SpoProperty>>();
			queryResult.SpecialTermResults.Properties.Add(MapProperty("MixedTableOrder", order));
		}
		queryResult.SpecialTermResults.Results = list;
	}

	private static SpoSearchResult GetOrCreateQueryResult(ResultTable table, ResultTableCollection result, SpoInnerSearchResponse mappedResult, bool firstTable)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		SpoSearchResult val2;
		if (firstTable || mappedResult.PrimaryQueryResult.QueryId != table.QueryId)
		{
			SpoSearchResult val = new SpoSearchResult();
			val.QueryId = table.QueryId;
			val.QueryRuleId = table.QueryRuleId.ToString();
			val2 = val;
			if (result.QueryId == null)
			{
				throw new ResultMapperException("The ResultTableCollection QueryId property is null");
			}
			if (firstTable || result.QueryId.Equals(table.QueryId, StringComparison.OrdinalIgnoreCase))
			{
				mappedResult.PrimaryQueryResult = val2;
			}
			else
			{
				if (mappedResult.SecondaryQueryResults == null)
				{
					mappedResult.SecondaryQueryResults = new List<SpoSearchResult>();
				}
				mappedResult.SecondaryQueryResults.Add(val2);
			}
		}
		else
		{
			val2 = mappedResult.PrimaryQueryResult;
		}
		return val2;
	}
}
