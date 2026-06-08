using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class TableIndexRowCount : SPSimpleUsageEvent
{
	internal string ServerName;

	internal string DatabaseName;

	internal string TableName;

	internal string IndexName;

	internal long RowCount;

	internal long InRowDataPages;

	internal long InRowUsedPages;

	internal long InRowReservedPages;

	internal long LobUsedPages;

	internal long LobReservedPages;

	internal long RowOverflowUsedPages;

	internal long RowOverflowReservedPages;

	internal long TotalUsedPageCount;

	internal long TotalReservedPageCount;

	internal string Compression;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ServerName", ServerName);
			dictionary.Add("DatabaseName", DatabaseName);
			dictionary.Add("TableName", TableName);
			dictionary.Add("IndexName", IndexName);
			dictionary.Add("RowCount", RowCount);
			dictionary.Add("InRowDataPages", InRowDataPages);
			dictionary.Add("InRowUsedPages", InRowUsedPages);
			dictionary.Add("InRowReservedPages", InRowReservedPages);
			dictionary.Add("LobUsedPages", LobUsedPages);
			dictionary.Add("LobReservedPages", LobReservedPages);
			dictionary.Add("RowOverflowUsedPages", RowOverflowUsedPages);
			dictionary.Add("RowOverflowReservedPages", RowOverflowReservedPages);
			dictionary.Add("TotalUsedPageCount", TotalUsedPageCount);
			dictionary.Add("TotalReservedPageCount", TotalReservedPageCount);
			dictionary.Add("Compression", Compression);
			return dictionary;
		}
	}

	public TableIndexRowCount(string pServerName, string pDatabaseName, string pTableName, string pIndexName, long pRowCount, long pInRowDataPages, long pInRowUsedPages, long pInRowReservedPages, long pLobUsedPages, long pLobReservedPages, long pRowOverflowUsedPages, long pRowOverflowReservedPages, long pTotalUsedPageCount, long pTotalReservedPageCount, string pCompression)
	{
		ServerName = pServerName;
		DatabaseName = pDatabaseName;
		TableName = pTableName;
		IndexName = pIndexName;
		RowCount = pRowCount;
		InRowDataPages = pInRowDataPages;
		InRowUsedPages = pInRowUsedPages;
		InRowReservedPages = pInRowReservedPages;
		LobUsedPages = pLobUsedPages;
		LobReservedPages = pLobReservedPages;
		RowOverflowUsedPages = pRowOverflowUsedPages;
		RowOverflowReservedPages = pRowOverflowReservedPages;
		TotalUsedPageCount = pTotalUsedPageCount;
		TotalReservedPageCount = pTotalReservedPageCount;
		Compression = pCompression;
	}

	internal TableIndexRowCount()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("TableIndexRowCount", PropertyDictionary);
	}

	public static void WriteLog(string pServerName, string pDatabaseName, string pTableName, string pIndexName, long pRowCount, long pInRowDataPages, long pInRowUsedPages, long pInRowReservedPages, long pLobUsedPages, long pLobReservedPages, long pRowOverflowUsedPages, long pRowOverflowReservedPages, long pTotalUsedPageCount, long pTotalReservedPageCount, string pCompression)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ServerName", pServerName);
		dictionary.Add("DatabaseName", pDatabaseName);
		dictionary.Add("TableName", pTableName);
		dictionary.Add("IndexName", pIndexName);
		dictionary.Add("RowCount", pRowCount);
		dictionary.Add("InRowDataPages", pInRowDataPages);
		dictionary.Add("InRowUsedPages", pInRowUsedPages);
		dictionary.Add("InRowReservedPages", pInRowReservedPages);
		dictionary.Add("LobUsedPages", pLobUsedPages);
		dictionary.Add("LobReservedPages", pLobReservedPages);
		dictionary.Add("RowOverflowUsedPages", pRowOverflowUsedPages);
		dictionary.Add("RowOverflowReservedPages", pRowOverflowReservedPages);
		dictionary.Add("TotalUsedPageCount", pTotalUsedPageCount);
		dictionary.Add("TotalReservedPageCount", pTotalReservedPageCount);
		dictionary.Add("Compression", pCompression);
		SPSimpleUsageEventLog.WriteLog("TableIndexRowCount", dictionary);
	}
}
