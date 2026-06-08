using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02000186 RID: 390
	internal class StoredProcedureInfoGenerator
	{
		// Token: 0x0600174B RID: 5963 RVA: 0x001974C0 File Offset: 0x001956C0
		public static void CheckStoredProcUsage(string sqlFile, string sprocsListFile)
		{
			string[] array = File.ReadAllLines(sprocsListFile);
			using (TextReader textReader = File.OpenText(sqlFile))
			{
				string text;
				while ((text = textReader.ReadLine()) != null)
				{
					MatchCollection matchCollection = StoredProcedureInfoGenerator.s_RegexReference.Matches(text);
					for (int i = 0; i < matchCollection.Count; i++)
					{
						string text2 = matchCollection[i].Value.Trim();
						bool flag = false;
						for (int j = 0; j < array.Length; j++)
						{
							string text3 = array[j].Trim();
							if (string.Compare(text2, text3, StringComparison.OrdinalIgnoreCase) == 0)
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "StoredProcedureInfoGenerator : ERROR {0} referenced in file {1} is not defined in {2}.", new object[] { text2, sqlFile, sprocsListFile }));
						}
					}
				}
			}
		}

		// Token: 0x0600174C RID: 5964 RVA: 0x001975A8 File Offset: 0x001957A8
		public static void GetStoredProcInfo(SqlSchema schema, string inputFile, string sqlInternalFile, SortedList<string, List<StoredProcedureParameterInfo>> procs)
		{
			using (TextReader textReader = File.OpenText(inputFile))
			{
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				string text = null;
				List<StoredProcedureParameterInfo> list = null;
				int num = 0;
				string text2 = "[" + schema.SchemaName + "].";
				string text3 = schema.SchemaName + ".";
				WhiteListFile whiteListFile = null;
				if (!string.IsNullOrEmpty(sqlInternalFile) && File.Exists(sqlInternalFile))
				{
					whiteListFile = WhiteListFile.Load(sqlInternalFile);
				}
				string text4;
				while ((text4 = textReader.ReadLine()) != null)
				{
					num++;
					Match match = StoredProcedureInfoGenerator.s_RegexProc.Match(text4);
					if (match.Success)
					{
						if (flag || flag2)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unexpected CREATE PROCEDURE inside another CREATE PROCEDURE. File {0}, line {1}", new object[] { inputFile, num }));
						}
						flag2 = (flag = true);
						Group group = match.Groups["name"];
						text = group.Value;
						if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
						{
							text = text.Replace(text2, "");
						}
						else
						{
							if (!text.StartsWith(text3, StringComparison.OrdinalIgnoreCase))
							{
								throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Stored procedure {0} does not specify default schema {1}", new object[] { text, text2 }));
							}
							text = text.Replace(text3, "");
						}
						text = text.Replace("[", "");
						text = text.Replace("]", "");
						list = new List<StoredProcedureParameterInfo>();
						if (group.Index + group.Length < text4.Length)
						{
							StoredProcedureInfoGenerator.ParseParameters(schema, text4.Substring(group.Index + group.Length), list);
						}
					}
					else if (string.Compare(text4.Trim(), "GO", StringComparison.OrdinalIgnoreCase) == 0)
					{
						if (flag && !flag3)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SET NOCOUNT does not exist in stored procedure {2}.  File {0}, line {1}", new object[] { text, inputFile, num }));
						}
						flag = false;
						flag3 = false;
					}
					else if (string.Compare(text4.Trim(), "AS", StringComparison.OrdinalIgnoreCase) == 0)
					{
						if (flag && flag2)
						{
							if (procs.ContainsKey(text))
							{
								if (list.Count != procs[text].Count)
								{
									throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Duplicate procedures with name {0} have different numbers of parameters.", new object[] { text }));
								}
								for (int i = 0; i < list.Count; i++)
								{
									if (list[i].DbType != procs[text][i].DbType || list[i].Size != procs[text][i].Size)
									{
										throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Duplicate procedures with name {0} have different types of parameters.", new object[] { text }));
									}
								}
							}
							else if (whiteListFile == null || !whiteListFile.ContainsObject(text))
							{
								procs.Add(text, list);
							}
						}
						flag2 = false;
					}
					else if (text4.Trim().StartsWith("SET NOCOUNT", StringComparison.OrdinalIgnoreCase))
					{
						if (flag)
						{
							flag3 = true;
						}
					}
					else if (flag && flag2)
					{
						try
						{
							StoredProcedureInfoGenerator.ParseParameters(schema, text4, list);
						}
						catch (Exception ex)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "StoredProcedureInfoGenerator : ERROR Cannot parse stored procedure {0}. {1}.", new object[] { text, ex }));
						}
					}
				}
			}
		}

		// Token: 0x0600174D RID: 5965 RVA: 0x0019796C File Offset: 0x00195B6C
		public static void GenerateStoredProcInfo(SqlSchema schema, SortedList<string, List<StoredProcedureParameterInfo>> procs, string database, string outputFile)
		{
			using (TextWriter textWriter = new StreamWriter(File.Open(outputFile, FileMode.Create)))
			{
				textWriter.WriteLine("\r\nusing System;\r\nusing System.Collections.Generic;\r\nusing System.Text;\r\nusing System.Data;\r\nusing System.Data.SqlClient;\r\n#if WSS\r\nusing Microsoft.SharePoint.Utilities;\r\nusing Microsoft.SharePoint.Utilities.Sql;\r\nnamespace Microsoft.SharePoint\r\n#else\r\nusing Microsoft.Office.Server.Data.Sql;\r\nnamespace Microsoft.Office.Server.Data.Sql\r\n#endif\r\n{{\r\n    internal static class SPStoredProcedures{0}\r\n    {{\r\n        private static Dictionary<string, List<StoredProcedureParameterInfo> > s_procs;\r\n        private static object s_Lock = new object();\r\n\r\n        internal static void Ensure() {{}}\r\n        \r\n        static SPStoredProcedures{0}()\r\n        {{\r\n            Init(\"{0}\");\r\n        }}", database);
				string text = "\r\n        internal class {0}\r\n        {{\r\n            private DataTable m_data;\r\n\r\n            internal {0}(SPSqlCommand cmd, string fieldName)\r\n            {{\r\n                m_data = Schema.GetSchema(\"{1}\").TVPs[\"{0}\"].BindToSqlCommand(cmd, fieldName);\r\n            }}";
				Dictionary<string, TableValuedParameter> tvps = schema.TVPs;
				foreach (TableValuedParameter tableValuedParameter in tvps.Values)
				{
					textWriter.WriteLine(text, tableValuedParameter.Name, database);
					textWriter.Write("\r\n            internal void Add(");
					bool flag = true;
					foreach (Column column in tableValuedParameter.Columns.Values)
					{
						bool flag2 = false;
						if (column.BaseType == SqlDbType.Binary || column.BaseType == SqlDbType.VarBinary || column.BaseType == SqlDbType.VarChar || column.BaseType == SqlDbType.NVarChar)
						{
							flag2 = true;
						}
						bool flag3;
						string text2 = StoredProcedureInfoGenerator.SqlDbTypeToCSVarType(column.BaseType, out flag3);
						textWriter.Write((flag ? "" : ", ") + "{0}{2}{1}", text2, column.Name, (column.Nullable && !flag2) ? "? " : " ");
						flag = false;
					}
					textWriter.Write(")\r\n            {");
					foreach (Column column2 in tableValuedParameter.Columns.Values)
					{
						if ((column2.BaseType == SqlDbType.Binary || column2.BaseType == SqlDbType.VarBinary || column2.BaseType == SqlDbType.VarChar || column2.BaseType == SqlDbType.NVarChar) && column2.Size != -1)
						{
							bool flag4;
							StoredProcedureInfoGenerator.SqlDbTypeToCSVarType(column2.BaseType, out flag4);
							textWriter.Write("\r\n                if ({0} != null && {0}.Length > {1})\r\n                    throw new ArgumentException(\"Length of parameter {0} exceeds specified max for the column\");", column2.Name, column2.Size);
						}
					}
					textWriter.Write("\r\n                m_data.Rows.Add(");
					flag = true;
					foreach (Column column3 in tableValuedParameter.Columns.Values)
					{
						textWriter.Write((flag ? "" : ", ") + column3.Name);
						flag = false;
					}
					textWriter.WriteLine(");\r\n            }\r\n        }");
				}
				string text3 = "\r\n        private static void GetStoredProceduresBatch{0}(Dictionary<string, List<StoredProcedureParameterInfo>> procs)\r\n        {{\r\n            List<StoredProcedureParameterInfo> parameters;\r\n";
				string text4 = "        }";
				string text5 = "\r\n            //////////////////////\r\n            parameters = new List<StoredProcedureParameterInfo>();\r\n            procs.Add(\"{0}\", parameters);                \r\n";
				string text6 = "            parameters.Add(new StoredProcedureParameterInfo(\"{0}\", SqlDbType.{1}, {2}, {3}, {4}));";
				string text7 = "            parameters.Add(new StoredProcedureParameterInfo(\"{0}\", Schema.GetSchema(\"{2}\").TVPs[\"{1}\"]));";
				int num = 0;
				int num2 = 0;
				foreach (string text8 in procs.Keys)
				{
					if (num2 == 0)
					{
						textWriter.Write(text3, num);
					}
					textWriter.WriteLine(text5, text8);
					textWriter.WriteLine(text6, new object[] { "@RETURN_VALUE", "Int", "0", "true", "false" });
					foreach (StoredProcedureParameterInfo storedProcedureParameterInfo in procs[text8])
					{
						if (storedProcedureParameterInfo.DbType != SqlDbType.Structured)
						{
							textWriter.WriteLine(text6, new object[]
							{
								storedProcedureParameterInfo.Name,
								Enum.GetName(typeof(SqlDbType), storedProcedureParameterInfo.DbType),
								storedProcedureParameterInfo.Size,
								storedProcedureParameterInfo.Output ? "true" : "false",
								storedProcedureParameterInfo.HasDefault ? "true" : "false"
							});
						}
						else
						{
							textWriter.WriteLine(text7, storedProcedureParameterInfo.Name, storedProcedureParameterInfo.TypeName, database);
						}
					}
					num2++;
					if (num2 == 10)
					{
						textWriter.WriteLine(text4);
						num++;
						num2 = 0;
					}
				}
				if (num2 != 0)
				{
					textWriter.WriteLine(text4);
				}
				else
				{
					num--;
				}
				textWriter.WriteLine("\r\n        private static void Init(string database)\r\n        {\r\n            if (s_procs == null)\r\n            {\r\n                lock (s_Lock)\r\n                {\r\n                    if (s_procs == null)\r\n                    {\r\n                        Dictionary<string, List<StoredProcedureParameterInfo> > procs = new Dictionary<string, List<StoredProcedureParameterInfo> >();");
				string text9 = "                        SPStoredProcedures{0}.GetStoredProceduresBatch{1}(procs);";
				for (int i = 0; i <= num; i++)
				{
					textWriter.WriteLine(text9, database, i);
				}
				textWriter.WriteLine("\r\n                        s_procs = procs;\r\n                        SPStoredProcedures.Add(database, procs);\r\n                    }\r\n                }\r\n            }\r\n        }\r\n");
				foreach (string text10 in procs.Keys)
				{
					string text11 = null;
					foreach (StoredProcedureParameterInfo storedProcedureParameterInfo2 in procs[text10])
					{
						if (!(storedProcedureParameterInfo2.Name == "@RequestGuid"))
						{
							string text12 = storedProcedureParameterInfo2.Name.Replace("@", "");
							bool flag5;
							string text13 = StoredProcedureInfoGenerator.SqlDbTypeToCSVarType(storedProcedureParameterInfo2.DbType, out flag5);
							bool flag6 = storedProcedureParameterInfo2.DbType == SqlDbType.Structured;
							if (flag6)
							{
								text13 = storedProcedureParameterInfo2.TypeName;
							}
							if (text11 == null)
							{
								text11 = (storedProcedureParameterInfo2.Output ? "out SqlParameter" : ((flag6 ? "out " : "") + text13 + (flag5 ? "?" : ""))) + " " + text12;
							}
							else
							{
								text11 = string.Concat(new string[]
								{
									text11,
									", ",
									storedProcedureParameterInfo2.Output ? "out SqlParameter" : ((flag6 ? "out " : "") + text13 + (flag5 ? "?" : "")),
									" ",
									text12
								});
							}
						}
					}
					string text14 = "\r\n        internal static SPSqlCommand {0}(\r\n            {1})\r\n        {{";
					string text15 = "\r\n            SPSqlCommand command = new SPSqlCommand();\r\n\r\n            try\r\n            {{\r\n                command.SetStoredProcedure(\"{1}.{0}\");";
					textWriter.Write(text14, text10, text11);
					foreach (StoredProcedureParameterInfo storedProcedureParameterInfo3 in procs[text10])
					{
						if (!(storedProcedureParameterInfo3.Name == "@RequestGuid") && (storedProcedureParameterInfo3.DbType == SqlDbType.Binary || storedProcedureParameterInfo3.DbType == SqlDbType.VarBinary || storedProcedureParameterInfo3.DbType == SqlDbType.VarChar || storedProcedureParameterInfo3.DbType == SqlDbType.NVarChar) && storedProcedureParameterInfo3.Size != -1 && !storedProcedureParameterInfo3.Output)
						{
							textWriter.Write("\r\n            if ({0} != null && {0}.Length > {1})\r\n                throw new ArgumentException(\"Length of parameter {0} exceeds specified max for the column\");", storedProcedureParameterInfo3.Name.Replace("@", ""), storedProcedureParameterInfo3.Size);
						}
					}
					textWriter.Write(text15, text10, schema.SchemaName);
					foreach (StoredProcedureParameterInfo storedProcedureParameterInfo4 in procs[text10])
					{
						if (!(storedProcedureParameterInfo4.Name == "@RequestGuid"))
						{
							string text16 = "\r\n                if ({3} == null)\r\n                    command.Parameters.Add(\"{0}\", SqlDbType.{1}).Value = DBNull.Value;\r\n                else\r\n                    command.Parameters.Add(\"{0}\", SqlDbType.{1}).Value = ({2}){3};";
							string text17 = "\r\n                if ({3} != null)\r\n                    command.Parameters.Add(\"{0}\", SqlDbType.{1}).Value = ({2}){3};";
							string text18 = "\r\n                {0} = command.Parameters.Add(\"{1}\", SqlDbType.{2});\r\n                {0}.Direction = ParameterDirection.Output;";
							string text19 = "\r\n                {0} = command.Parameters.Add(\"{1}\", SqlDbType.{2}, {3});\r\n                {0}.Direction = ParameterDirection.Output;";
							string text20 = "\r\n                {0} = new {1}(command, \"{2}\");";
							bool flag7 = storedProcedureParameterInfo4.DbType == SqlDbType.Structured;
							if (flag7)
							{
								textWriter.WriteLine(text20, storedProcedureParameterInfo4.Name.Replace("@", ""), storedProcedureParameterInfo4.TypeName, storedProcedureParameterInfo4.Name);
							}
							else if (storedProcedureParameterInfo4.Output)
							{
								if (storedProcedureParameterInfo4.DbType == SqlDbType.NVarChar || storedProcedureParameterInfo4.DbType == SqlDbType.VarChar || storedProcedureParameterInfo4.DbType == SqlDbType.VarBinary)
								{
									textWriter.WriteLine(text19, new object[]
									{
										storedProcedureParameterInfo4.Name.Replace("@", ""),
										storedProcedureParameterInfo4.Name,
										storedProcedureParameterInfo4.DbType.ToString(),
										storedProcedureParameterInfo4.Size.ToString(CultureInfo.InvariantCulture)
									});
								}
								else
								{
									textWriter.WriteLine(text18, storedProcedureParameterInfo4.Name.Replace("@", ""), storedProcedureParameterInfo4.Name, storedProcedureParameterInfo4.DbType.ToString());
								}
							}
							else
							{
								bool flag8;
								textWriter.WriteLine(storedProcedureParameterInfo4.HasDefault ? text17 : text16, new object[]
								{
									storedProcedureParameterInfo4.Name,
									storedProcedureParameterInfo4.DbType.ToString(),
									StoredProcedureInfoGenerator.SqlDbTypeToCSVarType(storedProcedureParameterInfo4.DbType, out flag8),
									storedProcedureParameterInfo4.Name.Replace("@", "")
								});
							}
						}
					}
					textWriter.WriteLine("\r\n            }\r\n            catch\r\n            {\r\n                command.Dispose();\r\n                throw;\r\n            }\r\n            return command;\r\n        }\r\n");
				}
				textWriter.WriteLine("\r\n    }\r\n}    \r\n");
			}
		}

		// Token: 0x0600174E RID: 5966 RVA: 0x0019834C File Offset: 0x0019654C
		private static void ParseParameters(SqlSchema schema, string input, List<StoredProcedureParameterInfo> parameters)
		{
			foreach (string text in input.Split(new char[] { ',' }))
			{
				Match match = StoredProcedureInfoGenerator.s_RegexParam.Match(text);
				if (match.Success)
				{
					string value = match.Groups["name"].Value;
					bool success = match.Groups["output"].Success;
					bool success2 = match.Groups["default"].Success;
					string text2;
					SqlDbType sqlDbType;
					int num;
					schema.StringToSqlDbType(match.Groups["type"].Value, out text2, out sqlDbType, out num);
					StoredProcedureParameterInfo storedProcedureParameterInfo;
					if (schema.CustomTypes.ContainsKey(text2))
					{
						storedProcedureParameterInfo = new StoredProcedureParameterInfo(value, schema.CustomTypes[text2], success, success2);
					}
					else if (schema.TVPs.ContainsKey(text2))
					{
						storedProcedureParameterInfo = new StoredProcedureParameterInfo(value, schema.TVPs[text2]);
					}
					else
					{
						storedProcedureParameterInfo = new StoredProcedureParameterInfo(value, sqlDbType, num, success, success2);
					}
					parameters.Add(storedProcedureParameterInfo);
				}
			}
		}

		// Token: 0x0600174F RID: 5967 RVA: 0x00198474 File Offset: 0x00196674
		private static string SqlDbTypeToCSVarType(SqlDbType dbtype, out bool bNullable)
		{
			bNullable = true;
			switch (dbtype)
			{
			case SqlDbType.BigInt:
				return "long";
			case SqlDbType.Binary:
			case SqlDbType.VarBinary:
				bNullable = false;
				return "byte[]";
			case SqlDbType.Bit:
				return "bool";
			case SqlDbType.Char:
			case SqlDbType.NChar:
			case SqlDbType.NVarChar:
			case SqlDbType.VarChar:
			case SqlDbType.Xml:
				bNullable = false;
				return "string";
			case SqlDbType.DateTime:
				return "DateTime";
			case SqlDbType.Float:
				return "double";
			case SqlDbType.Int:
				return "int";
			case SqlDbType.UniqueIdentifier:
				return "Guid";
			case SqlDbType.SmallInt:
				return "short";
			case SqlDbType.Timestamp:
				return "long";
			case SqlDbType.TinyInt:
				return "byte";
			case SqlDbType.Variant:
				bNullable = false;
				return "object";
			case SqlDbType.Structured:
				bNullable = false;
				return "DataTable";
			}
			throw new InvalidOperationException("Unknown type: " + dbtype.ToString());
		}

		// Token: 0x04000AD0 RID: 2768
		private const string RegexPattern = "\\s*((ALTER)|(^CREATE))\\s+PROC(EDURE)?\\s+(?<name>[\\[\\]\\._\\w]+)";

		// Token: 0x04000AD1 RID: 2769
		private const string RegexReferencePattern = "proc_[\\w_]+";

		// Token: 0x04000AD2 RID: 2770
		private const string ParamRegexPattern = "\\s*(?<name>@[\\w@]+)\\s+(?<type>\\w+(\\([\\w\\d]+\\))?)(?<default>\\s*=\\s*[\\'\\-A-Za-z0-9]+)?(?<output>\\s+OUT(PUT)?)?";

		// Token: 0x04000AD3 RID: 2771
		private static Regex s_RegexProc = new Regex("\\s*((ALTER)|(^CREATE))\\s+PROC(EDURE)?\\s+(?<name>[\\[\\]\\._\\w]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

		// Token: 0x04000AD4 RID: 2772
		private static Regex s_RegexReference = new Regex("proc_[\\w_]+", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

		// Token: 0x04000AD5 RID: 2773
		private static Regex s_RegexParam = new Regex("\\s*(?<name>@[\\w@]+)\\s+(?<type>\\w+(\\([\\w\\d]+\\))?)(?<default>\\s*=\\s*[\\'\\-A-Za-z0-9]+)?(?<output>\\s+OUT(PUT)?)?", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}
}
