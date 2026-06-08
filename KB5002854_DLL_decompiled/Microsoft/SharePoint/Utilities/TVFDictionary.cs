using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Utilities;

internal class TVFDictionary
{
	internal class TVFEntry
	{
		private string m_tableName;

		private string m_indexName;

		private int m_numArgs;

		internal string TableName => m_tableName;

		internal string IndexName => m_indexName;

		internal int NumArgs => m_numArgs;

		internal TVFEntry(string tableName, string indexName, int numArgs)
		{
			m_tableName = tableName;
			m_indexName = indexName;
			m_numArgs = numArgs;
		}
	}

	private static Dictionary<string, TVFEntry> s_Dict = null;

	private static uint[] arrayExempt = new uint[1] { 388132951u };

	private static void EnsureDictionary()
	{
		if (s_Dict != null)
		{
			return;
		}
		s_Dict = new Dictionary<string, TVFEntry>();
		SPSqlSchema schemaLatest = SPSqlSchema.SchemaLatest;
		foreach (Table value in schemaLatest.Tables.Values)
		{
			foreach (TVF value2 in value.TVFs.Values)
			{
				foreach (string allName in value2.GetAllNames())
				{
					s_Dict.Add(allName, new TVFEntry(value.Name, value2.Index.Name, value2.Restrictions.Count));
				}
			}
		}
	}

	internal static string TableName(string tvfName)
	{
		EnsureDictionary();
		if (s_Dict.ContainsKey(tvfName))
		{
			return s_Dict[tvfName].TableName;
		}
		return null;
	}

	internal static string IndexName(string tvfName)
	{
		EnsureDictionary();
		if (s_Dict.ContainsKey(tvfName))
		{
			return s_Dict[tvfName].IndexName;
		}
		return null;
	}

	internal static int NumArgs(string tvfName)
	{
		EnsureDictionary();
		if (s_Dict.ContainsKey(tvfName))
		{
			return s_Dict[tvfName].NumArgs;
		}
		return 0;
	}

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
			foreach (Match item in matchCollection)
			{
				string value = item.Value;
				bool flag = false;
				if (NumArgs(value) == 0)
				{
					return false;
				}
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("descendant::sql:StmtSimple", xmlNamespaceManager);
				foreach (XmlNode item2 in xmlNodeList)
				{
					XmlAttribute xmlAttribute = item2.Attributes["StatementText"];
					if ((xmlAttribute != null && xmlAttribute.Value.IndexOf(value, StringComparison.Ordinal) >= 0) || xmlNodeList.Count == 1)
					{
						XmlNodeList xmlNodeList2 = item2.SelectNodes("descendant::sql:SeekPredicate", xmlNamespaceManager);
						if (xmlNodeList2.Count == 0)
						{
							xmlNodeList2 = item2.SelectNodes("descendant::sql:SeekKeys", xmlNamespaceManager);
						}
						foreach (XmlNode item3 in xmlNodeList2)
						{
							XmlNodeList xmlNodeList3 = item3.SelectNodes("sql:Prefix[@ScanType='EQ']/sql:RangeColumns/sql:ColumnReference", xmlNamespaceManager);
							if (xmlNodeList3.Count >= NumArgs(value))
							{
								flag = true;
								foreach (XmlNode item4 in xmlNodeList3)
								{
									XmlAttributeCollection attributes = item4.Attributes;
									if (attributes["Table"] == null || attributes["Table"].Value != "[" + TableName(value) + "]")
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
				if (flag)
				{
					continue;
				}
				crc32 = Crc32.GetCrc32(queryText);
				uint[] array = arrayExempt;
				foreach (uint num in array)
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
		return false;
	}
}
