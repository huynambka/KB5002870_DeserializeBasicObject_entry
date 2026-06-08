using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics;

internal class SPSqlBlockingReportDiagnosticProvider : SPSqlTraceDiagnosticProvider
{
	internal static string s_Name = "job-diagnostics-sql-blocking-report-provider";

	private static SqlTraceEvents[] s_Events = new SqlTraceEvents[1] { SqlTraceEvents.BlockedProcessReport };

	private static char[] waitResourceDelimiters = new char[2] { ' ', ':' };

	public override string DisplayName => SPResource.GetString("SPSqlBlockingReportDiagnosticProviderTitle");

	public override string Description => SPResource.GetString("SPSqlBlockingReportDiagnosticProviderDescription");

	protected override SqlTraceEvents[] Events => s_Events;

	public override string TableName => "SQLBlockingReports";

	public SPSqlBlockingReportDiagnosticProvider()
	{
	}

	public SPSqlBlockingReportDiagnosticProvider(SPService service)
		: base(SPResource.GetString("SPSqlBlockingReportDiagnosticProviderDescription"), s_Name, "every 1 minutes", service)
	{
		base.Title = SPResource.GetString("SPSqlDeadlockDiagnosticProviderTitle");
	}

	protected override void InitializeInstanceForTracing(string instanceName)
	{
		base.InitializeInstanceForTracing(instanceName);
		try
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
			sqlConnectionStringBuilder.DataSource = instanceName;
			sqlConnectionStringBuilder.InitialCatalog = "master";
			sqlConnectionStringBuilder.IntegratedSecurity = true;
			using SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ToString());
			sqlConnection.Open();
			using (SqlCommand sqlCommand = new SqlCommand("\r\nexec sp_configure 'show advanced options', 1\r\nreconfigure\r\nexec sp_configure 'blocked process threshold', 5\r\nreconfigure", sqlConnection))
			{
				sqlCommand.ExecuteNonQuery();
			}
			sqlConnection.Close();
		}
		catch (Exception ex)
		{
			throw new Exception($"The blocking query diagnostics provider could not set the 'blocked process threshold' for the sql instance {instanceName}.  Blocking queries will not be captured in this instance.  Error Code: {ex.Message}", ex);
		}
	}

	internal override void PreProcessEvents(List<SqlTraceEvent> events, SPDatabaseServiceInstance inst)
	{
		try
		{
			if (events == null)
			{
				return;
			}
			string serverConnectionString = GetServerConnectionString(inst);
			if (string.IsNullOrEmpty(serverConnectionString))
			{
				return;
			}
			SqlConnection sqlConnection = new SqlConnection(serverConnectionString);
			foreach (SqlTraceEvent @event in events)
			{
				try
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(@event.textData)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					bool flag = false;
					XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//process[@waitresource]");
					foreach (XmlNode item in xmlNodeList)
					{
						string text = item.Attributes["waitresource"].Value.Trim();
						string[] array = text.Split(waitResourceDelimiters, StringSplitOptions.RemoveEmptyEntries);
						string text2 = string.Empty;
						switch (array[0])
						{
						case "KEY":
						{
							string text4 = ResolveKeyWaitResource(array, sqlConnection);
							if (!string.IsNullOrEmpty(text4))
							{
								text2 = "The key in the waitResource belongs to Index:" + text4;
							}
							break;
						}
						case "OBJECT":
						{
							string text5 = ResolveObjectWaitResource(array, sqlConnection);
							if (!string.IsNullOrEmpty(text5))
							{
								text2 = "This object in the waitResource is: " + text5;
							}
							break;
						}
						case "RID":
						case "PAG":
						case "EXT":
						{
							string text3 = ResolveRIDWaitResource(array, sqlConnection);
							if (!string.IsNullOrEmpty(text3))
							{
								text2 = "This waitResource " + array[0] + " belongs to the database: " + text3;
							}
							break;
						}
						}
						if (item is XmlElement && !string.IsNullOrEmpty(text2) && item.ParentNode != null)
						{
							XmlElement xmlElement = (XmlElement)item;
							XmlComment newChild = xmlDocument.CreateComment(text2);
							xmlElement.ParentNode.InsertBefore(newChild, xmlElement);
							if (!flag)
							{
								flag = true;
							}
						}
					}
					XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("inputbuf");
					foreach (XmlNode item2 in elementsByTagName)
					{
						string text6 = item2.InnerText.Trim();
						if (!text6.StartsWith("Proc [Database Id = "))
						{
							continue;
						}
						string[] array2 = text6.Split();
						if (array2.Length >= 9)
						{
							array2[1] = array2[4];
							array2[2] = array2[8].Substring(0, array2[8].Length - 1);
							item2.InnerText = "sProc: " + ResolveObjectWaitResource(array2, sqlConnection);
							if (!flag)
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						@event.textData = xmlDocument.OuterXml;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2381023u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, ex.ToString());
				}
				finally
				{
					if (sqlConnection.State != ConnectionState.Closed)
					{
						sqlConnection.Close();
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2381024u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, ex2.ToString());
		}
	}

	private string ResolveRIDWaitResource(string[] words, SqlConnection conn)
	{
		if (words.Length < 2)
		{
			return null;
		}
		using SqlCommand sqlCommand = new SqlCommand("\r\nselect db_name(@db_id)");
		if (conn.State != ConnectionState.Open)
		{
			conn.Open();
		}
		sqlCommand.Connection = conn;
		sqlCommand.Parameters.Add("@db_id", SqlDbType.Int).Value = words[1];
		return sqlCommand.ExecuteScalar().ToString();
	}

	private string ResolveObjectWaitResource(string[] words, SqlConnection conn)
	{
		if (words.Length < 3)
		{
			return null;
		}
		using SqlCommand sqlCommand = new SqlCommand("\r\nselect object_name(@object_id, @db_id)");
		if (conn.State != ConnectionState.Open)
		{
			conn.Open();
		}
		sqlCommand.Connection = conn;
		sqlCommand.Parameters.Add("@object_id", SqlDbType.Int).Value = words[2];
		sqlCommand.Parameters.Add("@db_id", SqlDbType.Int).Value = words[1];
		return sqlCommand.ExecuteScalar().ToString();
	}

	private string GetServerConnectionString(SPDatabaseServiceInstance inst)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.DataSource = inst.NormalizedDataSource;
		sqlConnectionStringBuilder.IntegratedSecurity = true;
		sqlConnectionStringBuilder.Enlist = false;
		sqlConnectionStringBuilder.ConnectTimeout = 15;
		return sqlConnectionStringBuilder.ConnectionString;
	}

	private string ResolveKeyWaitResource(string[] words, SqlConnection conn)
	{
		if (words.Length < 3)
		{
			return null;
		}
		using SqlCommand sqlCommand = new SqlCommand("\r\ndeclare @sql nvarchar(1000), @db varchar(50)\r\n\r\nselect @db = DB_NAME(@db_id)\r\n\r\nselect @sql = '\r\nUse ' + @db + '\r\nselect name \r\nfrom sys.indexes join sys.partitions\r\non ( sys.indexes.index_id = sys.partitions.index_id and\r\n\t sys.indexes.object_id = sys.partitions.object_id)\r\nwhere sys.partitions.hobt_id = ' + @hobt_id\r\n\r\nexec sp_executesql @sql");
		if (conn.State != ConnectionState.Open)
		{
			conn.Open();
		}
		sqlCommand.Connection = conn;
		sqlCommand.Parameters.Add("@hobt_id", SqlDbType.NVarChar).Value = words[2];
		sqlCommand.Parameters.Add("@db_id", SqlDbType.Int).Value = words[1];
		return sqlCommand.ExecuteScalar().ToString();
	}
}
