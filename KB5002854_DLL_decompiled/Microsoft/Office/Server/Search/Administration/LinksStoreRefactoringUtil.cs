using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal static class LinksStoreRefactoringUtil
{
	internal static readonly Dictionary<LinksStoreMoveTaskExecutor.MoveTaskType, string> TableNames = new Dictionary<LinksStoreMoveTaskExecutor.MoveTaskType, string>
	{
		{
			LinksStoreMoveTaskExecutor.MoveTaskType.SearchAlerts,
			"MSSSearchAlertsDocumentInfo"
		},
		{
			LinksStoreMoveTaskExecutor.MoveTaskType.SearchAnalytics,
			"MSSSearchAnalytics"
		}
	};

	internal static readonly string[] QueryLogTableNames = new string[6] { "MSSQLogPageImpressionBlock", "MSSQLogPageImpressionQuery", "MSSQLogPageImpressionQueryRule", "MSSQLogPageImpressionResult", "MSSQLogPageClick", "MSSQLogResultDocs" };

	internal static List<LinksStoreMoveTaskExecutor.MoveTaskType> MoveTaskTypes = new List<LinksStoreMoveTaskExecutor.MoveTaskType>
	{
		LinksStoreMoveTaskExecutor.MoveTaskType.SearchAnalytics,
		LinksStoreMoveTaskExecutor.MoveTaskType.SearchAlerts
	};

	internal static Dictionary<string, int> PreMoveRowCount = new Dictionary<string, int>();

	internal static readonly Dictionary<LinksStoreMoveTaskExecutor.MoveTaskType, string> IdColumnNames = new Dictionary<LinksStoreMoveTaskExecutor.MoveTaskType, string>
	{
		{
			LinksStoreMoveTaskExecutor.MoveTaskType.SearchAlerts,
			"PartitionBucket"
		},
		{
			LinksStoreMoveTaskExecutor.MoveTaskType.SearchAnalytics,
			"RowId"
		}
	};

	internal static string GetRefactoringTempTableNameForTableName(string tableName)
	{
		return tableName + "RefactoringTemp";
	}

	internal static DataTable GetRowCounts(IEnumerable<LinksStore> refStores)
	{
		ULS.SendTraceTag(18618137u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: GetRowCounts: Counting number of rows in {0} stores.", refStores.Count());
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn
		{
			ColumnName = "LinksStore"
		});
		dataTable.Columns.Add(new DataColumn
		{
			ColumnName = "TableName"
		});
		dataTable.Columns.Add(new DataColumn
		{
			ColumnName = "RowCount"
		});
		IEnumerable<string> enumerable = QueryLogTableNames.Concat(MoveTaskTypes.Select((LinksStoreMoveTaskExecutor.MoveTaskType moveTaskType) => TableNames[moveTaskType])).Concat(MoveTaskTypes.Select((LinksStoreMoveTaskExecutor.MoveTaskType moveTaskType) => GetRefactoringTempTableNameForTableName(TableNames[moveTaskType])));
		foreach (string item in enumerable)
		{
			foreach (LinksStore refStore in refStores)
			{
				if (SqlTableExists(refStore, item))
				{
					int numberofRowsInTable = GetNumberofRowsInTable(refStore, item);
					dataTable.Rows.Add(refStore.Name, item, numberofRowsInTable);
					ULS.SendTraceTag(18618138u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoresRefactoring: Count: LinksStore: {0}, TableName: {1}, RowCount: {2}", refStore.Name, item, numberofRowsInTable);
				}
			}
		}
		return dataTable;
	}

	internal static bool SqlTableExists(LinksStore linksStore, string sqlTableName)
	{
		string commandText = string.Format(CultureInfo.InvariantCulture, "\r\n                IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'{0}') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) SELECT 0                 \r\n                ELSE SELECT -1                 \r\n                ", new object[1] { sqlTableName });
		int returnValue = 0;
		if (!GetSingleValueFromQuery(linksStore.Database.SqlSession, commandText, 10, ref returnValue) || returnValue == -1)
		{
			return false;
		}
		return true;
	}

	internal static int GetNumberofRowsInTable(LinksStore linksStore, string sqlTableName)
	{
		string commandText = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT COUNT(*) FROM {0}\r\n                ", new object[1] { sqlTableName });
		int returnValue = 0;
		try
		{
			GetSingleValueFromQuery(linksStore.Database.SqlSession, commandText, 10, ref returnValue);
		}
		catch
		{
		}
		return returnValue;
	}

	internal static bool GetSingleValueFromQuery<T>(SqlSession sqlSession, string commandText, int timeout, ref T returnValue)
	{
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = commandText;
			sqlCommand.CommandTimeout = timeout;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			if (!sqlDataReader.HasRows || sqlDataReader.IsDBNull(0))
			{
				return false;
			}
			object value = sqlDataReader.GetValue(0);
			if (value is DBNull)
			{
				return false;
			}
			returnValue = (T)value;
		}
		return true;
	}
}
