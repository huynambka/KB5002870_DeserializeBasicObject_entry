using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019D9 RID: 6617
	internal class SPSqlBlockingReportDiagnosticProvider : SPSqlTraceDiagnosticProvider
	{
		// Token: 0x06010ACA RID: 68298 RVA: 0x00665557 File Offset: 0x00663757
		public SPSqlBlockingReportDiagnosticProvider()
		{
		}

		// Token: 0x06010ACB RID: 68299 RVA: 0x0066555F File Offset: 0x0066375F
		public SPSqlBlockingReportDiagnosticProvider(SPService service)
			: base(SPResource.GetString("SPSqlBlockingReportDiagnosticProviderDescription", new object[0]), SPSqlBlockingReportDiagnosticProvider.s_Name, "every 1 minutes", service)
		{
			base.Title = SPResource.GetString("SPSqlDeadlockDiagnosticProviderTitle", new object[0]);
		}

		// Token: 0x06010ACC RID: 68300 RVA: 0x00665598 File Offset: 0x00663798
		protected override void InitializeInstanceForTracing(string instanceName)
		{
			base.InitializeInstanceForTracing(instanceName);
			try
			{
				using (SqlConnection sqlConnection = new SqlConnection(new SqlConnectionStringBuilder
				{
					DataSource = instanceName,
					InitialCatalog = "master",
					IntegratedSecurity = true
				}.ToString()))
				{
					sqlConnection.Open();
					using (SqlCommand sqlCommand = new SqlCommand("\r\nexec sp_configure 'show advanced options', 1\r\nreconfigure\r\nexec sp_configure 'blocked process threshold', 5\r\nreconfigure", sqlConnection))
					{
						sqlCommand.ExecuteNonQuery();
					}
					sqlConnection.Close();
				}
			}
			catch (Exception ex)
			{
				throw new Exception(string.Format("The blocking query diagnostics provider could not set the 'blocked process threshold' for the sql instance {0}.  Blocking queries will not be captured in this instance.  Error Code: {1}", instanceName, ex.Message), ex);
			}
		}

		// Token: 0x170052BA RID: 21178
		// (get) Token: 0x06010ACD RID: 68301 RVA: 0x00665654 File Offset: 0x00663854
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPSqlBlockingReportDiagnosticProviderTitle", new object[0]);
			}
		}

		// Token: 0x170052BB RID: 21179
		// (get) Token: 0x06010ACE RID: 68302 RVA: 0x00665666 File Offset: 0x00663866
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSqlBlockingReportDiagnosticProviderDescription", new object[0]);
			}
		}

		// Token: 0x170052BC RID: 21180
		// (get) Token: 0x06010ACF RID: 68303 RVA: 0x00665678 File Offset: 0x00663878
		protected override SqlTraceEvents[] Events
		{
			get
			{
				return SPSqlBlockingReportDiagnosticProvider.s_Events;
			}
		}

		// Token: 0x06010AD0 RID: 68304 RVA: 0x00665680 File Offset: 0x00663880
		internal override void PreProcessEvents(List<SqlTraceEvent> events, SPDatabaseServiceInstance inst)
		{
			try
			{
				if (events != null)
				{
					string serverConnectionString = this.GetServerConnectionString(inst);
					if (!string.IsNullOrEmpty(serverConnectionString))
					{
						SqlConnection sqlConnection = new SqlConnection(serverConnectionString);
						foreach (SqlTraceEvent sqlTraceEvent in events)
						{
							try
							{
								XmlDocument xmlDocument = new XmlDocument();
								using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(sqlTraceEvent.textData)))
								{
									xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
									xmlDocument.Load(xmlTextReader);
								}
								bool flag = false;
								XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//process[@waitresource]");
								foreach (object obj in xmlNodeList)
								{
									XmlNode xmlNode = (XmlNode)obj;
									string text = xmlNode.Attributes["waitresource"].Value.Trim();
									string[] array = text.Split(SPSqlBlockingReportDiagnosticProvider.waitResourceDelimiters, StringSplitOptions.RemoveEmptyEntries);
									string text2 = string.Empty;
									string text3;
									if ((text3 = array[0]) != null)
									{
										if (!(text3 == "KEY"))
										{
											if (!(text3 == "OBJECT"))
											{
												if (text3 == "RID" || text3 == "PAG" || text3 == "EXT")
												{
													string text4 = this.ResolveRIDWaitResource(array, sqlConnection);
													if (!string.IsNullOrEmpty(text4))
													{
														text2 = "This waitResource " + array[0] + " belongs to the database: " + text4;
													}
												}
											}
											else
											{
												string text5 = this.ResolveObjectWaitResource(array, sqlConnection);
												if (!string.IsNullOrEmpty(text5))
												{
													text2 = "This object in the waitResource is: " + text5;
												}
											}
										}
										else
										{
											string text6 = this.ResolveKeyWaitResource(array, sqlConnection);
											if (!string.IsNullOrEmpty(text6))
											{
												text2 = "The key in the waitResource belongs to Index:" + text6;
											}
										}
									}
									if (xmlNode is XmlElement && !string.IsNullOrEmpty(text2) && xmlNode.ParentNode != null)
									{
										XmlElement xmlElement = (XmlElement)xmlNode;
										XmlComment xmlComment = xmlDocument.CreateComment(text2);
										xmlElement.ParentNode.InsertBefore(xmlComment, xmlElement);
										if (!flag)
										{
											flag = true;
										}
									}
								}
								XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("inputbuf");
								foreach (object obj2 in elementsByTagName)
								{
									XmlNode xmlNode2 = (XmlNode)obj2;
									string text7 = xmlNode2.InnerText.Trim();
									if (text7.StartsWith("Proc [Database Id = "))
									{
										string[] array2 = text7.Split(new char[0]);
										if (array2.Length >= 9)
										{
											array2[1] = array2[4];
											array2[2] = array2[8].Substring(0, array2[8].Length - 1);
											xmlNode2.InnerText = "sProc: " + this.ResolveObjectWaitResource(array2, sqlConnection);
											if (!flag)
											{
												flag = true;
											}
										}
									}
								}
								if (flag)
								{
									sqlTraceEvent.textData = xmlDocument.OuterXml;
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(2381023U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, ex.ToString());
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
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(2381024U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, ex2.ToString());
			}
		}

		// Token: 0x06010AD1 RID: 68305 RVA: 0x00665A74 File Offset: 0x00663C74
		private string ResolveRIDWaitResource(string[] words, SqlConnection conn)
		{
			if (words.Length < 2)
			{
				return null;
			}
			string text2;
			using (SqlCommand sqlCommand = new SqlCommand("\r\nselect db_name(@db_id)"))
			{
				if (conn.State != ConnectionState.Open)
				{
					conn.Open();
				}
				sqlCommand.Connection = conn;
				sqlCommand.Parameters.Add("@db_id", SqlDbType.Int).Value = words[1];
				string text = sqlCommand.ExecuteScalar().ToString();
				text2 = text;
			}
			return text2;
		}

		// Token: 0x06010AD2 RID: 68306 RVA: 0x00665AF0 File Offset: 0x00663CF0
		private string ResolveObjectWaitResource(string[] words, SqlConnection conn)
		{
			if (words.Length < 3)
			{
				return null;
			}
			string text2;
			using (SqlCommand sqlCommand = new SqlCommand("\r\nselect object_name(@object_id, @db_id)"))
			{
				if (conn.State != ConnectionState.Open)
				{
					conn.Open();
				}
				sqlCommand.Connection = conn;
				sqlCommand.Parameters.Add("@object_id", SqlDbType.Int).Value = words[2];
				sqlCommand.Parameters.Add("@db_id", SqlDbType.Int).Value = words[1];
				string text = sqlCommand.ExecuteScalar().ToString();
				text2 = text;
			}
			return text2;
		}

		// Token: 0x06010AD3 RID: 68307 RVA: 0x00665B84 File Offset: 0x00663D84
		private string GetServerConnectionString(SPDatabaseServiceInstance inst)
		{
			return new SqlConnectionStringBuilder
			{
				DataSource = inst.NormalizedDataSource,
				IntegratedSecurity = true,
				Enlist = false,
				ConnectTimeout = 15
			}.ConnectionString;
		}

		// Token: 0x06010AD4 RID: 68308 RVA: 0x00665BC0 File Offset: 0x00663DC0
		private string ResolveKeyWaitResource(string[] words, SqlConnection conn)
		{
			if (words.Length < 3)
			{
				return null;
			}
			string text2;
			using (SqlCommand sqlCommand = new SqlCommand("\r\ndeclare @sql nvarchar(1000), @db varchar(50)\r\n\r\nselect @db = DB_NAME(@db_id)\r\n\r\nselect @sql = '\r\nUse ' + @db + '\r\nselect name \r\nfrom sys.indexes join sys.partitions\r\non ( sys.indexes.index_id = sys.partitions.index_id and\r\n\t sys.indexes.object_id = sys.partitions.object_id)\r\nwhere sys.partitions.hobt_id = ' + @hobt_id\r\n\r\nexec sp_executesql @sql"))
			{
				if (conn.State != ConnectionState.Open)
				{
					conn.Open();
				}
				sqlCommand.Connection = conn;
				sqlCommand.Parameters.Add("@hobt_id", SqlDbType.NVarChar).Value = words[2];
				sqlCommand.Parameters.Add("@db_id", SqlDbType.Int).Value = words[1];
				string text = sqlCommand.ExecuteScalar().ToString();
				text2 = text;
			}
			return text2;
		}

		// Token: 0x170052BD RID: 21181
		// (get) Token: 0x06010AD5 RID: 68309 RVA: 0x00665C54 File Offset: 0x00663E54
		public override string TableName
		{
			get
			{
				return "SQLBlockingReports";
			}
		}

		// Token: 0x0400AA8D RID: 43661
		internal static string s_Name = "job-diagnostics-sql-blocking-report-provider";

		// Token: 0x0400AA8E RID: 43662
		private static SqlTraceEvents[] s_Events = new SqlTraceEvents[] { SqlTraceEvents.BlockedProcessReport };

		// Token: 0x0400AA8F RID: 43663
		private static char[] waitResourceDelimiters = new char[] { ' ', ':' };
	}
}
