using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006F6 RID: 1782
	internal class PreDrainHelper
	{
		// Token: 0x0600457F RID: 17791 RVA: 0x00228778 File Offset: 0x00226978
		public static string BuildSqlConnectionString(string serverlist, string dbid, string dbname, string customername, string sqlConnection)
		{
			ULS.SendTraceTag(20063902U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "buiding connectionstring for serverlist [{0}] dbid [{1}] dbname [{2}] customername [{3}]", new object[] { serverlist, dbid, dbname, customername });
			string[] array = sqlConnection.Split(new char[] { ';' });
			string text = array[2].Split(new char[] { '=' })[1].Trim();
			string text2 = array[3].Split(new char[] { '=' })[1].Trim();
			string[] array2 = serverlist.Split(new char[] { ':' });
			foreach (string text3 in array2)
			{
				dbid = dbid.Replace("-", "_");
				string text4 = string.Concat(new string[] { customername, "_", dbname, "_", dbid });
				string text5 = string.Format("Data Source={0}.database.windows.net;User Id={1};Password={2};Pooling=True;Min Pool Size=0;Max Pool Size=100;Connect Timeout=60;Network Library=dbmssocn", text3, text, text2);
				ULS.SendTraceTag(20063903U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Checking database [{0}] exists on server [{1}]", new object[] { text4, text3 });
				if (PreDrainHelper.CheckDbExists(text4, text5))
				{
					ULS.SendTraceTag(20063904U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Database [{0}] found on server [{1}]", new object[] { text4, text3 });
					return string.Format("Data Source={0}.database.windows.net;Initial Catalog={1};User Id={2};Password={3};Pooling=True;Min Pool Size=0;Max Pool Size=100;Connect Timeout=60;Network Library=dbmssocn", new object[] { text3, text4, text, text2 });
				}
			}
			throw new Exception(string.Format("Didn't find the DB [{0}] exists on any of the SQL Azure servers", dbname));
		}

		// Token: 0x06004580 RID: 17792 RVA: 0x00228944 File Offset: 0x00226B44
		private static bool CheckDbExists(string dbname, string sqlConnectionString)
		{
			string text = "select * from sys.databases";
			bool flag;
			using (SqlConnection sqlConnection = new SqlConnection(sqlConnectionString))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand(text, sqlConnection);
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				while (sqlDataReader.Read())
				{
					if (string.Equals(sqlDataReader.GetString(0), dbname, StringComparison.CurrentCultureIgnoreCase))
					{
						return true;
					}
				}
				flag = false;
			}
			return flag;
		}
	}
}
