using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.GraphModel;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal sealed class GloMloMerger
{
	private const string DocIdColName = "DocId";

	private const string RankColName = "Rank";

	private const string QueryIdColName = "QueryId";

	private const string EdgesColName = "Edges";

	private static readonly LogContext log = GloMloMergerOperator.LogContext;

	public static ResultTableCollection Merge(byte[] fastIndexEdges, byte[] selfContainedEdges, IList<double> selfContainedEdgeRanks, ResultTableCollection marsResults, IList<string> selectProperties, int rowLimit)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		ResultTable resultTable = FilterResultTable(marsResults);
		bool flag = HasMarsResults(resultTable);
		bool flag2 = HasSelfContainedEdges(selfContainedEdges, selfContainedEdgeRanks);
		if (!flag && log.IsVerboseEnabled())
		{
			ULS.SendTraceTag(6651917u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Mars results are empty", new object[0]));
		}
		if (!flag2 && log.IsVerboseEnabled())
		{
			ULS.SendTraceTag(6651918u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Self contained edges or/and ranks are empty", new object[0]));
		}
		if (!flag && !flag2)
		{
			ULS.SendTraceTag(6651919u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Mars results and self contained edges are empty, result is null.", new object[0]));
			return null;
		}
		ResultTable val = MergesResultTableWithEdges(fastIndexEdges, selfContainedEdges, selfContainedEdgeRanks, resultTable, selectProperties, rowLimit);
		ResultTableCollection val2 = new ResultTableCollection(true);
		val2.Properties["QueryId"] = Guid.NewGuid().ToString();
		val2.Add(val);
		return val2;
	}

	internal static string GetRightMostChunk(string input, char separator)
	{
		string[] array = input.Split(separator);
		return array[array.Length - 1];
	}

	private static ResultTable MergesResultTableWithEdges(byte[] fastIndexEdgesBytes, byte[] selfContainedEdgesBytes, IList<double> selfContainedEdgesRanks, ResultTable resultTable, IList<string> selectProperties, int rowLimit)
	{
		List<Edge> list = ((fastIndexEdgesBytes != null) ? Enumerable.To<Edge>((IEnumerable<byte>)fastIndexEdgesBytes) : new List<Edge>());
		int count = list.Count;
		list = list.Distinct(new EdgeComparer()).ToList();
		List<Edge> list2 = ((selfContainedEdgesBytes != null) ? Enumerable.To<Edge>((IEnumerable<byte>)selfContainedEdgesBytes) : new List<Edge>());
		int count2 = list2.Count;
		list2 = list2.Distinct(new EdgeComparer()).ToList();
		int count3 = list2.Count;
		EnsureTableColumnExists(resultTable.Table.Columns, "DocId");
		EnsureTableColumnExists(resultTable.Table.Columns, "Rank");
		EnsureTableColumnExists(resultTable.Table.Columns, "Edges");
		DataTable fastIndexTable = resultTable.Table.Copy();
		ClearResultTable(resultTable);
		MergeFastIndexAndSelfContainedEdgesInResultTable(selfContainedEdgesRanks, resultTable, rowLimit, list2, fastIndexTable, list, selectProperties, out var fastIndexResultsCount, out var selfContainedEdgesResultsCount);
		resultTable.RowCount = resultTable.Table.Rows.Count;
		ULS.SendTraceTag(6651921u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Total Fast Server Edge Count: {0}, Total Self Contained Edges Count: {1}, Total Distinct Fast Server Edges Count: {2}, Total Distinct Self Contained Edges Count: {3}, Fast Server Edge Count in Result Table Collection: {4}, Self Contained Edge Count in Result Table Collection: {5}", new object[6] { count, count2, list.Count, count3, fastIndexResultsCount, selfContainedEdgesResultsCount }));
		return resultTable;
	}

	private static void MergesResultTableWithEdges(ResultTable nodeTable, List<Edge> fastIndexEdges)
	{
		nodeTable.Table.Columns.Add("Edges", typeof(string));
		int columnIndex = nodeTable.Table.Columns.IndexOf("Edges");
		for (int i = 0; i < nodeTable.Table.Rows.Count; i++)
		{
			long nodeDocId = Convert.ToInt64(GetColumnValueInARow(nodeTable, i, "DocId"), CultureInfo.InvariantCulture);
			List<Edge> list = fastIndexEdges.FindAll((Edge x) => ((Edge)(ref x)).ObjectId == nodeDocId);
			if (list.Count > 0)
			{
				using MemoryStream memoryStream = new MemoryStream();
				DataContractJsonSerializerSettings dataContractJsonSerializerSettings = new DataContractJsonSerializerSettings();
				dataContractJsonSerializerSettings.DateTimeFormat = new DateTimeFormat("yyyy-MM-ddTHH:mm:ss.fffffffZ");
				DataContractJsonSerializerSettings settings = dataContractJsonSerializerSettings;
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(List<Edge>), settings);
				dataContractJsonSerializer.WriteObject((Stream)memoryStream, (object)list);
				byte[] array = memoryStream.ToArray();
				memoryStream.Close();
				DataRow dataRow = nodeTable.Table.Rows[i];
				dataRow[columnIndex] = Encoding.UTF8.GetString(array, 0, array.Length);
			}
		}
	}

	private static ResultTable FilterResultTable(ResultTableCollection marsResults)
	{
		ResultTable result = null;
		if (marsResults != null)
		{
			result = marsResults.Filter("TableType", KnownTableTypes.RelevantResults).FirstOrDefault();
		}
		return result;
	}

	private static void MergeFastIndexAndSelfContainedEdgesInResultTable(IList<double> selfContainedEdgesRanks, ResultTable resultTable, int rowLimit, List<Edge> selfContainedEdges, DataTable fastIndexTable, List<Edge> fastIndexEdges, IList<string> selectProperties, out int fastIndexResultsCount, out int selfContainedEdgesResultsCount)
	{
		bool flag = true;
		int selfContainedEdgesListCurrentIndex = 0;
		int fastIndexResultTableCurrentIndex = 0;
		selfContainedEdgesResultsCount = 0;
		string queryingUserPrincipalName;
		if (Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity != null && Thread.CurrentPrincipal.Identity.Name != null)
		{
			string name = Thread.CurrentPrincipal.Identity.Name;
			queryingUserPrincipalName = GetRightMostChunk(name, '|');
		}
		else
		{
			queryingUserPrincipalName = string.Empty;
		}
		while (resultTable.Table.Rows.Count < rowLimit && flag)
		{
			bool hasAddedSelfContainedEdgesSuccessfully = false;
			flag = GenerateResultTableRow(selfContainedEdges, selfContainedEdgesRanks, ref selfContainedEdgesListCurrentIndex, fastIndexTable, ref fastIndexResultTableCurrentIndex, fastIndexEdges, resultTable.Table, queryingUserPrincipalName, out hasAddedSelfContainedEdgesSuccessfully);
			if (hasAddedSelfContainedEdgesSuccessfully)
			{
				selfContainedEdgesResultsCount++;
			}
		}
		if (selectProperties != null)
		{
			foreach (string selectProperty in selectProperties)
			{
				EnsureTableColumnExists(resultTable.Table.Columns, selectProperty);
			}
		}
		fastIndexResultsCount = fastIndexResultTableCurrentIndex;
	}

	private static void ClearResultTable(ResultTable nodeTable)
	{
		while (nodeTable.Table.Rows.Count > 0)
		{
			nodeTable.Table.Rows.RemoveAt(0);
		}
	}

	private static bool HasSelfContainedEdges(byte[] selfContainedEdges, IList<double> selfContainedEdgesRanks)
	{
		if (selfContainedEdges != null)
		{
			return selfContainedEdgesRanks != null;
		}
		return false;
	}

	private static string GetColumnValueInARow(ResultTable resultTable, int rowIndex, string columnName)
	{
		string result = null;
		int num = resultTable.Table.Columns.IndexOf(columnName);
		if (num >= 0)
		{
			DataRow dataRow = resultTable.Table.Rows[rowIndex];
			if (dataRow[num] != DBNull.Value && dataRow[num] != null)
			{
				result = dataRow[num].ToString();
			}
		}
		return result;
	}

	private static int EnsureTableColumnExists(DataColumnCollection columns, string colName, Type columnType = null)
	{
		int num = columns.IndexOf(colName);
		if (num == -1)
		{
			num = columns.IndexOf((columnType == null) ? columns.Add(colName) : columns.Add(colName, columnType));
		}
		return num;
	}

	private static bool GenerateResultTableRow(List<Edge> selfContainedEdges, IList<double> selfContainedEdgesRanks, ref int selfContainedEdgesListCurrentIndex, DataTable fastIndexTable, ref int fastIndexResultTableCurrentIndex, List<Edge> fastIndexEdges, DataTable resultTable, string queryingUserPrincipalName, out bool hasAddedSelfContainedEdgesSuccessfully)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		hasAddedSelfContainedEdgesSuccessfully = false;
		bool flag = selfContainedEdgesListCurrentIndex <= selfContainedEdges.Count - 1;
		bool flag2 = fastIndexResultTableCurrentIndex <= fastIndexTable.Rows.Count - 1;
		if (!flag && !flag2)
		{
			return false;
		}
		if (flag && (selfContainedEdgesRanks == null || selfContainedEdges.Count != selfContainedEdgesRanks.Count))
		{
			ULS.SendTraceTag(6651922u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Malformed self conainted edges information. Self contained edges Ranks list must be the same count as self contained edges' ranks", new object[0]));
			return false;
		}
		double num = (flag ? selfContainedEdgesRanks[selfContainedEdgesListCurrentIndex] : double.MinValue);
		double num2 = (flag2 ? ReadRank(fastIndexTable.Rows[fastIndexResultTableCurrentIndex]) : double.MinValue);
		if (num2 >= num)
		{
			AddFastIndexResultRow(fastIndexTable.Rows[fastIndexResultTableCurrentIndex], fastIndexEdges, resultTable);
			fastIndexResultTableCurrentIndex++;
		}
		else
		{
			Edge edge = selfContainedEdges[selfContainedEdgesListCurrentIndex];
			hasAddedSelfContainedEdgesSuccessfully = AddSelfContainedEdgeRow(edge, num, resultTable, queryingUserPrincipalName);
			selfContainedEdgesListCurrentIndex++;
		}
		return true;
	}

	private static bool AddSelfContainedEdgeRow(Edge edge, double rank, DataTable resultTable, string queryingUserPrincipalName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		IDictionary<string, object> dictionary = null;
		EdgeProperties properties = ((Edge)(ref edge)).Properties;
		dictionary = ((EdgeProperties)(ref properties)).GetBlobAsDictionary();
		if (dictionary == null)
		{
			ULS.SendTraceTag(6651923u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Self contained edge skipped due to malformed blob", new object[0]));
			return false;
		}
		if (dictionary.TryGetValue("UserPrincipalName", out var value))
		{
			if (!string.Equals(value.ToString(), queryingUserPrincipalName, StringComparison.InvariantCultureIgnoreCase))
			{
				ULS.SendTraceTag(7172099u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Self contained edge skipped due to mismatching user principal name property. Querying user - <name>{0}</name>, In Edge - {1}", new object[2]
				{
					queryingUserPrincipalName,
					value.ToString()
				}));
				return false;
			}
			DataRow dataRow = resultTable.NewRow();
			dataRow["DocId"] = ((Edge)(ref edge)).ObjectId;
			foreach (KeyValuePair<string, object> item in dictionary)
			{
				try
				{
					int columnIndex = EnsureTableColumnExists(resultTable.Columns, item.Key, (item.Value != null) ? item.Value.GetType() : typeof(string));
					dataRow[columnIndex] = CastToSupportedType(item.Value);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6848717u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Self Contained Edge Property {0} was skipped due to exception: {1}", new object[2] { item.Key, ex.Message }));
				}
			}
			EdgeProperties properties2 = ((Edge)(ref edge)).Properties;
			((EdgeProperties)(ref properties2)).Blob = new byte[0];
			Edge val = edge;
			((Edge)(ref val)).Properties = properties2;
			dataRow["Edges"] = ToJsonString((Edge[])(object)new Edge[1] { val });
			dataRow["Rank"] = rank;
			resultTable.Rows.Add(dataRow);
			return true;
		}
		ULS.SendTraceTag(7172100u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Self contained edge skipped due to missing user principal name property", new object[0]));
		return false;
	}

	private static void AddFastIndexResultRow(DataRow current, List<Edge> fastIndexEdges, DataTable resultTable)
	{
		long nodeDocId = current.ReadGeneric<long>("DocId");
		List<Edge> list = fastIndexEdges.FindAll((Edge edge) => ((Edge)(ref edge)).ObjectId == nodeDocId);
		if (list.Count > 0)
		{
			current["Edges"] = ToJsonString(list);
		}
		resultTable.ImportRow(current);
	}

	private static double ReadRank(DataRow dataRow)
	{
		return dataRow.ReadGeneric<double>("Rank");
	}

	private static bool HasMarsResults(ResultTable resultTable)
	{
		if (resultTable == null || resultTable.RowCount == 0)
		{
			return false;
		}
		return true;
	}

	private static string ToJsonString<T>(T obj)
	{
		using MemoryStream memoryStream = new MemoryStream();
		DataContractJsonSerializerSettings dataContractJsonSerializerSettings = new DataContractJsonSerializerSettings();
		dataContractJsonSerializerSettings.DateTimeFormat = new DateTimeFormat("yyyy-MM-ddTHH:mm:ss.fffffffZ");
		DataContractJsonSerializerSettings settings = dataContractJsonSerializerSettings;
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T), settings);
		dataContractJsonSerializer.WriteObject((Stream)memoryStream, (object)obj);
		byte[] array = memoryStream.ToArray();
		return Encoding.UTF8.GetString(array, 0, array.Length);
	}

	private static object CastToSupportedType(object obj)
	{
		if (obj == null)
		{
			return null;
		}
		Type type = obj.GetType();
		if (type.IsPrimitive || type == typeof(decimal) || type == typeof(string) || type == typeof(DateTime))
		{
			return obj;
		}
		return obj.ToString();
	}
}
