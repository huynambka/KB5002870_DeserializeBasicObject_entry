using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.Office.Server.Utilities;

internal class UserProfileLocalizationInstaller
{
	internal static void Install(SqlSession sqlSession, string schemaName, Guid partitionID, string templateFile, int lcid, bool propertyDisplayNamesOnly)
	{
		ULS.SendTraceTag(909276270u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "UserProfileLocalizationInstaller.Install (BEGIN)");
		if (sqlSession == null)
		{
			throw new ArgumentNullException("sqlSession");
		}
		if (string.IsNullOrEmpty(schemaName))
		{
			throw new ArgumentNullException("schemaName");
		}
		if (templateFile == null)
		{
			throw new ArgumentNullException("templateFile");
		}
		if (partitionID != SPServiceApplicationUtilities.DefaultPartitionId)
		{
			ULS.SendTraceTag(5904333u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Localization changes are now processed only on default partition. Specified partition [Id={0}] will be ignored.", partitionID);
			return;
		}
		checked
		{
			using FileStream input = new FileStream(templateFile, FileMode.Open, FileAccess.Read, FileShare.Read);
			ULS.SendTraceTag(909276271u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "End- FileStream(templateFile = {0}, FileMode.Open)", templateFile);
			using XmlReader reader = XmlReader.Create(input, new XmlReaderSettings
			{
				CloseInput = false,
				DtdProcessing = DtdProcessing.Prohibit
			});
			using DataSet dataSet = new DataSet();
			dataSet.Locale = CultureInfo.InvariantCulture;
			CultureInfo cultureInfo = new CultureInfo(lcid);
			Dictionary<string, long> dictionary = null;
			try
			{
				dataSet.ReadXml(reader);
				using SqlCommand sqlCommand = new SqlCommand();
				DataRelation dataRelation = null;
				foreach (DataTable table in dataSet.Tables)
				{
					ULS.SendTraceTag(909276272u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "myTable set as: {0}", table.ToString());
					if (table.TableName.StartsWith("_", StringComparison.OrdinalIgnoreCase) || string.Equals(table.TableName, "Table", StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					dataRelation = table.ParentRelations[0];
					string text = table.TableName + "_Text";
					ULS.SendTraceTag(909276273u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "UpdateColumnName set as: {0}", text);
					StringBuilder stringBuilder = new StringBuilder(table.Rows.Count * 120);
					foreach (DataRow row in table.Rows)
					{
						string text2 = row.GetParentRow(dataRelation)["name"].ToString();
						string text3 = (string)row[text];
						string stringWithCultureInfo = StringResourceManager.GetStringWithCultureInfo(text3, cultureInfo);
						if (string.IsNullOrEmpty(stringWithCultureInfo))
						{
							ULS.SendTraceTag(909276274u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "UserProfileLocalizationInstaller error: {0}, {1}, {2}.", table.TableName, text3, stringWithCultureInfo);
						}
						string text4 = (string.IsNullOrEmpty(stringWithCultureInfo) ? string.Empty : stringWithCultureInfo.Trim().Replace("'", "''"));
						if (text2.Equals("PropertyList", StringComparison.OrdinalIgnoreCase))
						{
							if (dictionary == null)
							{
								dictionary = LoadPropertyIdNameMapFromDefaultPartition(sqlSession, schemaName);
							}
							string text5 = (string)row["PropertyName"];
							long value = 0L;
							if (dictionary.TryGetValue(text5, out value))
							{
								GenerateSqlForPropertyListLoc(schemaName, stringBuilder, table.TableName, value, lcid, text4);
								continue;
							}
							ULS.SendTraceTag(5628255u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "UserProfileLocalizationInstaller error: Property [Name={0}] does not exist in database.", text5);
						}
						else
						{
							if (propertyDisplayNamesOnly)
							{
								continue;
							}
							StringBuilder stringBuilder2 = new StringBuilder();
							for (int i = 0; i < table.Columns.Count; i++)
							{
								if (!table.Columns[i].ColumnName.StartsWith("_", StringComparison.OrdinalIgnoreCase) && !table.Columns[i].ColumnName.Equals(text, StringComparison.OrdinalIgnoreCase) && !table.Columns[i].ColumnName.Equals("Table_Id", StringComparison.OrdinalIgnoreCase) && row[i] != DBNull.Value)
								{
									stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, " AND {0}='{1}'", new object[2]
									{
										table.Columns[i].ColumnName,
										((string)row[i]).Trim()
									});
								}
							}
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "IF EXISTS (SELECT TOP 1 1 FROM {0} (NOLOCK) WHERE PartitionID = '{1}' {2} AND {3} != N'{4}')\r\n    UPDATE {0} SET {3} = N'{4}' WHERE 1=1 {2};", "[" + schemaName + "]." + text2, SPServiceApplicationUtilities.DefaultPartitionId, stringBuilder2.ToString(), table.TableName, text4);
							stringBuilder.AppendLine();
						}
					}
					if (stringBuilder.Length > 0)
					{
						sqlCommand.CommandText = stringBuilder.ToString();
						ULS.SendTraceTag(909276275u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Start- sqlConnection.ExecuteNonQuery(cmd={0})", sqlCommand.CommandText);
						sqlSession.ExecuteNonQuery(sqlCommand);
						ULS.SendTraceTag(909276276u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "End- sqlConnection.ExecuteNonQuery");
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909276277u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "UserProfileLocalizationInstaller.Install: {0}.", ex);
			}
			finally
			{
				ULS.SendTraceTag(909276278u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "UserProfileLocalizationInstaller.Install (END)");
			}
		}
	}

	private static void GenerateSqlForPropertyListLoc(string schemaName, StringBuilder sqlCommand, string columnName, long propertyId, int lcid, string encodedValue)
	{
		Guid defaultPartitionId = SPServiceApplicationUtilities.DefaultPartitionId;
		int num = 0;
		if (columnName.Equals("DisplayName", StringComparison.OrdinalIgnoreCase))
		{
			num = 1;
		}
		else if (columnName.Equals("Description", StringComparison.OrdinalIgnoreCase))
		{
			num = 2;
		}
		if (num == 0)
		{
			throw new ArgumentException(StringResourceManager.GetString("Exception_UserProfileLocalizationInstaller_cs0"));
		}
		sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "\r\nMERGE [{5}].PropertyListLoc AS target\r\nUSING (SELECT '{0}', {1}, {2}, {3}, N'{4}') AS source (PartitionId, PropertyId, PropertyField, Lcid, [Text])\r\nON (target.PartitionId = source.PartitionId AND target.PropertyId = source.PropertyId AND target.PropertyField = source.PropertyField AND target.Lcid = source.Lcid)\r\nWHEN MATCHED AND target.[Text] != source.[Text] THEN \r\n    UPDATE SET target.[Text] = source.[Text]\r\nWHEN NOT MATCHED BY target THEN\r\n    INSERT (PartitionId,PropertyId,PropertyField,Lcid,[Text])\r\n    VALUES (source.PartitionId,source.PropertyId,source.PropertyField,source.Lcid,source.[Text]);\r\n", defaultPartitionId, propertyId, num, lcid, encodedValue, schemaName);
		sqlCommand.AppendLine();
	}

	private static Dictionary<string, long> LoadPropertyIdNameMapFromDefaultPartition(SqlSession sqlSession, string schemaName)
	{
		Guid defaultPartitionId = SPServiceApplicationUtilities.DefaultPartitionId;
		Dictionary<string, long> dictionary = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
		string cmdText = "SELECT PropertyName, PropertyID FROM [" + schemaName + "].PropertyList (NOLOCK) WHERE PartitionID = @PartitionId";
		try
		{
			ULS.SendTraceTag(5628256u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Loading property Name(Partition/PropertyId) map for partition [Id={0}].", defaultPartitionId);
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = defaultPartitionId;
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
			{
				while (sqlDataReader.Read())
				{
					dictionary.Add(sqlDataReader.GetString(0), sqlDataReader.GetInt64(1));
				}
			}
			ULS.SendTraceTag(5628257u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Loaded property Name(Partition/PropertyId) map for partition [Id={0}]. Count={1}", defaultPartitionId, dictionary.Count);
		}
		catch (Exception ex)
		{
			SqlException ex2 = ex as SqlException;
			string text = null;
			text = ((ex2 == null) ? "Exception" : string.Format(CultureInfo.InvariantCulture, "Error {0}", new object[1] { ex2.Number }));
			ULS.SendTraceTag(5628258u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Could not load property Name/Id map. {0}: {1}", text, ex);
		}
		return dictionary;
	}
}
