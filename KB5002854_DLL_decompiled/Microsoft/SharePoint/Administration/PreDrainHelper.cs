using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class PreDrainHelper
{
	public static string BuildSqlConnectionString(string serverlist, string dbid, string dbname, string customername, string sqlConnection)
	{
		ULS.SendTraceTag(20063902u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "buiding connectionstring for serverlist [{0}] dbid [{1}] dbname [{2}] customername [{3}]", serverlist, dbid, dbname, customername);
		string[] array = sqlConnection.Split(';');
		string text = array[2].Split('=')[1].Trim();
		string text2 = array[3].Split('=')[1].Trim();
		string[] array2 = serverlist.Split(':');
		string[] array3 = array2;
		foreach (string text3 in array3)
		{
			dbid = dbid.Replace("-", "_");
			string text4 = customername + "_" + dbname + "_" + dbid;
			string sqlConnectionString = $"Data Source={text3}.database.windows.net;User Id={text};Password={text2};Pooling=True;Min Pool Size=0;Max Pool Size=100;Connect Timeout=60;Network Library=dbmssocn";
			ULS.SendTraceTag(20063903u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Checking database [{0}] exists on server [{1}]", text4, text3);
			if (CheckDbExists(text4, sqlConnectionString))
			{
				ULS.SendTraceTag(20063904u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Database [{0}] found on server [{1}]", text4, text3);
				return $"Data Source={text3}.database.windows.net;Initial Catalog={text4};User Id={text};Password={text2};Pooling=True;Min Pool Size=0;Max Pool Size=100;Connect Timeout=60;Network Library=dbmssocn";
			}
		}
		throw new Exception($"Didn't find the DB [{dbname}] exists on any of the SQL Azure servers");
	}

	private static bool CheckDbExists(string dbname, string sqlConnectionString)
	{
		string cmdText = "select * from sys.databases";
		using SqlConnection sqlConnection = new SqlConnection(sqlConnectionString);
		sqlConnection.Open();
		SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		while (sqlDataReader.Read())
		{
			if (string.Equals(sqlDataReader.GetString(0), dbname, StringComparison.CurrentCultureIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}
}
