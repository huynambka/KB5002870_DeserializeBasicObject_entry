using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public class PushedDataTabular
{
	private const int ChunkSize = 1000;

	private const int ReportRowChunkSize = 100;

	private static string RefreshWithPushedDataTemplate = "\r\n<Refresh xmlns=\"http://schemas.microsoft.com/analysisservices/2014/engine\">\r\n  <DatabaseID>{{DatabaseId}}</DatabaseID>\r\n  <PushedData>InputRowset</PushedData>\r\n  <EndOfData>EndOfInputRowset</EndOfData>\r\n  <Partitions>\r\n    <!-- Begin Refresh Partition schema -->\r\n    <xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:sql=\"urn:schemas-microsoft-com:xml-sql\">\r\n      <xs:element>\r\n        <xs:complexType>\r\n          <xs:sequence>\r\n            <xs:element type=\"row\" />\r\n          </xs:sequence>\r\n        </xs:complexType>\r\n      </xs:element>\r\n      <xs:complexType name=\"row\">\r\n        <xs:sequence>\r\n          <xs:element name=\"ID\" type=\"xs:unsignedLong\" sql:field=\"ID\" minOccurs=\"0\" />\r\n          <xs:element name=\"ID.Table\" type=\"xs:string\" sql:field=\"ID.Table\" minOccurs=\"0\" />\r\n          <xs:element name=\"ID.Partition\" type=\"xs:string\" sql:field=\"ID.Partition\" minOccurs=\"0\" />\r\n          <xs:element name=\"RefreshType\" type=\"xs:long\" sql:field=\"RefreshType\" minOccurs=\"0\" />\r\n        </xs:sequence>\r\n      </xs:complexType>\r\n    </xs:schema>\r\n    <!-- End Refresh Partition schema -->\r\n    <row xmlns=\"urn:schemas-microsoft-com:xml-analysis:rowset\">\r\n      <ID.Table>{{TableName}}</ID.Table>\r\n      <ID.Partition>{{PartitionName}}</ID.Partition>\r\n      <RefreshType>{{RefreshType}}</RefreshType>\r\n    </row>\r\n  </Partitions>\r\n</Refresh>";

	public Partition Partition { get; private set; }

	public PushedDataTabular(Partition part)
	{
		Partition = part;
	}

	private void SendChunk(DataTable data, bool lastChunk = true, RefreshType refreshType = (RefreshType)4)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected I4, but got Unknown
		Model model = ((MetadataObject)Partition).Model;
		AdomdConnection val = new AdomdConnection(model.Server.ConnectionString);
		val.SessionID = model.Server.SessionID;
		val.Open();
		AdomdCommand val2 = val.CreateCommand();
		val2.CommandText = RefreshWithPushedDataTemplate.Replace("{{DatabaseId}}", ((NamedComponent)model.Database).ID).Replace("{{TableName}}", ((NamedMetadataObject)Partition.Table).Name).Replace("{{PartitionName}}", ((NamedMetadataObject)Partition).Name)
			.Replace("{{RefreshType}}", Convert.ToString((int)refreshType));
		val2.Parameters.Add("InputRowset", (object)data);
		val2.Parameters.Add("EndOfInputRowset", (object)lastChunk);
		val2.ExecuteNonQuery();
		val.Close(false);
	}

	private DataTable CreateDataTable(IEnumerable<string> columnNames, IEnumerable<Type> columnTypes, IEnumerable<object[]> rows)
	{
		DataTable dataTable = new DataTable("abc");
		using (IEnumerator<string> enumerator = columnNames.GetEnumerator())
		{
			using IEnumerator<Type> enumerator2 = columnTypes.GetEnumerator();
			bool flag;
			bool flag2;
			while (true)
			{
				flag = enumerator.MoveNext();
				flag2 = enumerator2.MoveNext();
				if (!flag || !flag2)
				{
					break;
				}
				dataTable.Columns.Add(enumerator.Current, enumerator2.Current);
			}
			if (flag || flag2)
			{
				throw new VerificationFailedException("Names and types should be the same length");
			}
		}
		foreach (object[] row in rows)
		{
			dataTable.Rows.Add(row);
		}
		return dataTable;
	}

	public void SendChunk(IEnumerable<string> columnNames, IEnumerable<Type> columnTypes, IEnumerable<object[]> rows, bool lastChunk, RefreshType refreshType = (RefreshType)4)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		DataTable data = CreateDataTable(columnNames, columnTypes, rows);
		SendChunk(data, lastChunk, refreshType);
	}

	private Dictionary<string, Column> GetReverseColumnMapping()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, Column> dictionary = new Dictionary<string, Column>(StringComparer.InvariantCultureIgnoreCase);
		foreach (Column item in (MetadataObjectCollection<Column, Table>)(object)Partition.Table.Columns)
		{
			if ((int)item.Type == 1)
			{
				dictionary[((DataColumn)item).SourceColumn] = item;
			}
		}
		return dictionary;
	}

	private static string CreateExcelColumnName(int index)
	{
		if (index < 0)
		{
			return null;
		}
		if (index < 26)
		{
			return Convert.ToString((char)(65 + index), CultureInfo.InvariantCulture);
		}
		return CreateExcelColumnName(index / 26 - 1) + CreateExcelColumnName(index % 26);
	}

	private void GetRowsetColumnMapping(IDataReader reader, out List<string> rowsetColumnNames, out List<Type> rowsetColumnTypes, out int[] readerColumnArray)
	{
		DataTable schemaTable = reader.GetSchemaTable();
		rowsetColumnNames = new List<string>();
		rowsetColumnTypes = new List<Type>();
		List<int> list = new List<int>();
		Dictionary<string, Column> reverseColumnMapping = GetReverseColumnMapping();
		int num = 0;
		int num2 = 0;
		foreach (DataRow row in schemaTable.Rows)
		{
			string key = (string)row["ColumnName"];
			if (reverseColumnMapping.TryGetValue(key, out var _))
			{
				string item = CreateExcelColumnName(num2);
				rowsetColumnNames.Add(item);
				rowsetColumnTypes.Add((Type)row["DataType"]);
				list.Add(num);
				num2++;
			}
			num++;
		}
		readerColumnArray = list.ToArray();
	}

	private void GetDataChunk(IDataReader reader, int[] readerColumns, ref int rowCount, Action<int> progressCallback, out IEnumerable<object[]> data, out bool last)
	{
		List<object[]> list = new List<object[]>();
		last = true;
		while (reader.Read())
		{
			rowCount++;
			if (progressCallback != null && rowCount % 100 == 0)
			{
				progressCallback(rowCount);
			}
			object[] array = new object[readerColumns.Length];
			for (int i = 0; i < readerColumns.Length; i++)
			{
				array[i] = reader.GetValue(readerColumns[i]);
			}
			list.Add(array);
			if (list.Count == 1000)
			{
				last = false;
				break;
			}
		}
		data = list;
	}

	public void SendCommandResult(IDbCommand command, Action<int> progressCallback = null, RefreshType refreshType = (RefreshType)4)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		using IDataReader reader = command.ExecuteReader();
		GetRowsetColumnMapping(reader, out var rowsetColumnNames, out var rowsetColumnTypes, out var readerColumnArray);
		bool flag = false;
		int rowCount = 0;
		bool last;
		do
		{
			GetDataChunk(reader, readerColumnArray, ref rowCount, progressCallback, out var data, out last);
			if (data != null)
			{
				DataTable data2 = CreateDataTable(rowsetColumnNames, rowsetColumnTypes, data);
				SendChunk(data2, last, refreshType);
				flag = last;
			}
			progressCallback?.Invoke(rowCount);
		}
		while (!last);
		if (!flag)
		{
			DataTable data3 = CreateDataTable(rowsetColumnNames, rowsetColumnTypes, null);
			SendChunk(data3, lastChunk: true, refreshType);
		}
	}
}
