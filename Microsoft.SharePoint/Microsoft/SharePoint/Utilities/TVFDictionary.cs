using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020034AE RID: 13486
	internal class TVFDictionary
	{
		// Token: 0x0601F7DC RID: 128988 RVA: 0x00AF06E8 File Offset: 0x00AEE8E8
		private static void EnsureDictionary()
		{
			if (TVFDictionary.s_Dict == null)
			{
				TVFDictionary.s_Dict = new Dictionary<string, TVFDictionary.TVFEntry>();
				SPSqlSchema schemaLatest = SPSqlSchema.SchemaLatest;
				foreach (Table table in schemaLatest.Tables.Values)
				{
					foreach (TVF tvf in table.TVFs.Values)
					{
						foreach (string text in tvf.GetAllNames())
						{
							TVFDictionary.s_Dict.Add(text, new TVFDictionary.TVFEntry(table.Name, tvf.Index.Name, tvf.Restrictions.Count));
						}
					}
				}
			}
		}

		// Token: 0x0601F7DD RID: 128989 RVA: 0x00AF0804 File Offset: 0x00AEEA04
		internal static string TableName(string tvfName)
		{
			TVFDictionary.EnsureDictionary();
			if (TVFDictionary.s_Dict.ContainsKey(tvfName))
			{
				return TVFDictionary.s_Dict[tvfName].TableName;
			}
			return null;
		}

		// Token: 0x0601F7DE RID: 128990 RVA: 0x00AF082A File Offset: 0x00AEEA2A
		internal static string IndexName(string tvfName)
		{
			TVFDictionary.EnsureDictionary();
			if (TVFDictionary.s_Dict.ContainsKey(tvfName))
			{
				return TVFDictionary.s_Dict[tvfName].IndexName;
			}
			return null;
		}

		// Token: 0x0601F7DF RID: 128991 RVA: 0x00AF0850 File Offset: 0x00AEEA50
		internal static int NumArgs(string tvfName)
		{
			TVFDictionary.EnsureDictionary();
			if (TVFDictionary.s_Dict.ContainsKey(tvfName))
			{
				return TVFDictionary.s_Dict[tvfName].NumArgs;
			}
			return 0;
		}

		// Token: 0x0601F7E0 RID: 128992 RVA: 0x00AF0878 File Offset: 0x00AEEA78
		internal static bool TVFBadCall(string queryText, string strQueryPlan, ref string strTVFName, ref uint crc32)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(strQueryPlan))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("sql", xmlDocument.DocumentElement.NamespaceURI);
				MatchCollection matchCollection = Regex.Matches(queryText, "TVF_[a-zA-Z0-9_]*", RegexOptions.Compiled);
				foreach (object obj in matchCollection)
				{
					Match match = (Match)obj;
					string value = match.Value;
					bool flag = false;
					if (TVFDictionary.NumArgs(value) == 0)
					{
						return false;
					}
					XmlNodeList xmlNodeList = xmlDocument.SelectNodes("descendant::sql:StmtSimple", xmlNamespaceManager);
					foreach (object obj2 in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj2;
						XmlAttribute xmlAttribute = xmlNode.Attributes["StatementText"];
						if ((xmlAttribute != null && xmlAttribute.Value.IndexOf(value, StringComparison.Ordinal) >= 0) || xmlNodeList.Count == 1)
						{
							XmlNodeList xmlNodeList2 = xmlNode.SelectNodes("descendant::sql:SeekPredicate", xmlNamespaceManager);
							if (xmlNodeList2.Count == 0)
							{
								xmlNodeList2 = xmlNode.SelectNodes("descendant::sql:SeekKeys", xmlNamespaceManager);
							}
							foreach (object obj3 in xmlNodeList2)
							{
								XmlNode xmlNode2 = (XmlNode)obj3;
								XmlNodeList xmlNodeList3 = xmlNode2.SelectNodes("sql:Prefix[@ScanType='EQ']/sql:RangeColumns/sql:ColumnReference", xmlNamespaceManager);
								if (xmlNodeList3.Count >= TVFDictionary.NumArgs(value))
								{
									flag = true;
									foreach (object obj4 in xmlNodeList3)
									{
										XmlNode xmlNode3 = (XmlNode)obj4;
										XmlAttributeCollection attributes = xmlNode3.Attributes;
										if (attributes["Table"] == null || attributes["Table"].Value != "[" + TVFDictionary.TableName(value) + "]")
										{
											flag = false;
											break;
										}
									}
								}
								if (flag)
								{
									break;
								}
							}
						}
						if (flag)
						{
							break;
						}
					}
					if (!flag)
					{
						crc32 = Crc32.GetCrc32(queryText);
						foreach (uint num in TVFDictionary.arrayExempt)
						{
							if (num == crc32)
							{
								return false;
							}
						}
						strTVFName = value;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x04019CF7 RID: 105719
		private static Dictionary<string, TVFDictionary.TVFEntry> s_Dict = null;

		// Token: 0x04019CF8 RID: 105720
		private static uint[] arrayExempt = new uint[] { 388132951U };

		// Token: 0x020034AF RID: 13487
		internal class TVFEntry
		{
			// Token: 0x0601F7E3 RID: 128995 RVA: 0x00AF0BC0 File Offset: 0x00AEEDC0
			internal TVFEntry(string tableName, string indexName, int numArgs)
			{
				this.m_tableName = tableName;
				this.m_indexName = indexName;
				this.m_numArgs = numArgs;
			}

			// Token: 0x1700A210 RID: 41488
			// (get) Token: 0x0601F7E4 RID: 128996 RVA: 0x00AF0BDD File Offset: 0x00AEEDDD
			internal string TableName
			{
				get
				{
					return this.m_tableName;
				}
			}

			// Token: 0x1700A211 RID: 41489
			// (get) Token: 0x0601F7E5 RID: 128997 RVA: 0x00AF0BE5 File Offset: 0x00AEEDE5
			internal string IndexName
			{
				get
				{
					return this.m_indexName;
				}
			}

			// Token: 0x1700A212 RID: 41490
			// (get) Token: 0x0601F7E6 RID: 128998 RVA: 0x00AF0BED File Offset: 0x00AEEDED
			internal int NumArgs
			{
				get
				{
					return this.m_numArgs;
				}
			}

			// Token: 0x04019CF9 RID: 105721
			private string m_tableName;

			// Token: 0x04019CFA RID: 105722
			private string m_indexName;

			// Token: 0x04019CFB RID: 105723
			private int m_numArgs;
		}
	}
}
