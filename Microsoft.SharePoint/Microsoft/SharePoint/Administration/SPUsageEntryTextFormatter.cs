using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C16 RID: 3094
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPUsageEntryTextFormatter
	{
		// Token: 0x06008565 RID: 34149 RVA: 0x003B6B7C File Offset: 0x003B4D7C
		internal static byte[] Serialize(SPUsageDefinition usageDefinition, SPUsageEntry usageEntry)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SPUsageEntryTextFormatter.GetCommonColumns(SPUsageEntryTextFormatter.GetProviderName(usageDefinition), usageEntry, stringBuilder);
			SPUsageProvider spusageProvider = usageDefinition as SPUsageProvider;
			if (spusageProvider != null)
			{
				SPUsageEntryTextFormatter.GetCustomColumns(spusageProvider, usageEntry, stringBuilder);
			}
			return SPUsageEntryTextFormatter.StringToByteArray(stringBuilder.ToString());
		}

		// Token: 0x06008566 RID: 34150 RVA: 0x003B6BC0 File Offset: 0x003B4DC0
		private static void GetCommonColumns(string providerName, SPUsageEntry usageEntry, StringBuilder sb)
		{
			if (sb == null)
			{
				throw new ArgumentNullException("sb");
			}
			sb.Append(SPUsageEntryTextFormatter.SerializePair("ProviderName", providerName));
			sb.Append('\n');
			sb.Append(SPUsageEntryTextFormatter.SerializePair("FarmId", usageEntry.FarmId.ToString()));
			sb.Append('\n');
			sb.Append(SPUsageEntryTextFormatter.SerializePair("UserLogin", usageEntry.User));
			sb.Append('\n');
			sb.Append(SPUsageEntryTextFormatter.SerializePair("SiteSubscriptionId", usageEntry.SiteSubscriptionId.ToString()));
			sb.Append('\n');
			sb.Append(SPUsageEntryTextFormatter.SerializePair("TimestampUtc", usageEntry.TimestampUtc.ToString("yyyy-MM-dd HH:mm:ss.fff", DateTimeFormatInfo.InvariantInfo)));
			sb.Append('\n');
			sb.Append(SPUsageEntryTextFormatter.SerializePair("CorrelationId", usageEntry.CorrelationId.ToString()));
			sb.Append('\n');
		}

		// Token: 0x06008567 RID: 34151 RVA: 0x003B6CD4 File Offset: 0x003B4ED4
		private static void GetCustomColumns(SPUsageProvider provider, SPUsageEntry usageEntry, StringBuilder sb)
		{
			ISerializableUsageEntry serializableUsageEntry = usageEntry as ISerializableUsageEntry;
			if (serializableUsageEntry == null)
			{
				return;
			}
			SPKeyValuePairSerializationInfo spkeyValuePairSerializationInfo = new SPKeyValuePairSerializationInfo();
			serializableUsageEntry.GetObjectData(spkeyValuePairSerializationInfo);
			bool flag = true;
			try
			{
				if (provider.Columns == null || provider.Columns.Count == 0)
				{
					flag = false;
				}
				else
				{
					try
					{
						for (int i = 0; i < provider.Columns.Count; i++)
						{
							if (string.IsNullOrEmpty(provider.Columns[i].Name))
							{
								ULS.SendTraceTag(2115159U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed to get column number ({0}) from provider ({1})", new object[] { i, provider.Name });
								flag = false;
								break;
							}
						}
					}
					catch (IndexOutOfRangeException)
					{
						flag = false;
					}
				}
			}
			catch (NotImplementedException)
			{
				flag = false;
			}
			if (flag)
			{
				for (int j = 0; j < provider.Columns.Count; j++)
				{
					string name = provider.Columns[j].Name;
					object rawValue = spkeyValuePairSerializationInfo.GetRawValue(name);
					if (rawValue != null)
					{
						SqlDbType type = provider.Columns[j].Type;
						if (type <= SqlDbType.DateTime)
						{
							if (type == SqlDbType.Binary)
							{
								goto IL_0178;
							}
							if (type != SqlDbType.DateTime)
							{
								goto IL_01FB;
							}
							goto IL_01D1;
						}
						else
						{
							if (type != SqlDbType.Image)
							{
								switch (type)
								{
								case SqlDbType.Timestamp:
								case SqlDbType.VarBinary:
									goto IL_0178;
								case SqlDbType.TinyInt:
								case SqlDbType.VarChar:
									goto IL_01FB;
								case SqlDbType.Variant:
									break;
								default:
									switch (type)
									{
									case SqlDbType.Udt:
									case SqlDbType.Structured:
										break;
									case SqlDbType.Date:
									case SqlDbType.Time:
										goto IL_01FB;
									case SqlDbType.DateTime2:
										goto IL_01D1;
									default:
										goto IL_01FB;
									}
									break;
								}
								using (MemoryStream memoryStream = new MemoryStream())
								{
									SPUsageEntryTextFormatter.formatter.Serialize(memoryStream, rawValue);
									sb.Append(SPUsageEntryTextFormatter.SerializePair(name, Convert.ToBase64String(memoryStream.ToArray())));
									goto IL_0210;
								}
								goto IL_01D1;
							}
							goto IL_0178;
						}
						IL_0210:
						sb.Append('\n');
						goto IL_0219;
						IL_0178:
						sb.Append(SPUsageEntryTextFormatter.SerializePair(name, Convert.ToBase64String(rawValue as byte[])));
						goto IL_0210;
						IL_01D1:
						sb.Append(SPUsageEntryTextFormatter.SerializePair(name, ((DateTime)rawValue).ToString("yyyy-MM-dd HH:mm:ss.fff", DateTimeFormatInfo.InvariantInfo)));
						goto IL_0210;
						IL_01FB:
						sb.Append(SPUsageEntryTextFormatter.SerializePair(name, rawValue.ToString()));
						goto IL_0210;
					}
					sb.Append(SPUsageEntryTextFormatter.SerializePair(name, ""));
					sb.Append('\n');
					IL_0219:;
				}
				return;
			}
			SPUsageEntryTextFormatter.GetCustomColumns(spkeyValuePairSerializationInfo, sb);
		}

		// Token: 0x06008568 RID: 34152 RVA: 0x003B6F44 File Offset: 0x003B5144
		private static string GetProviderName(SPUsageDefinition usageDefinition)
		{
			SPUsageProvider spusageProvider = usageDefinition as SPUsageProvider;
			if (!(spusageProvider != null))
			{
				return "Noname";
			}
			if (string.IsNullOrEmpty(spusageProvider.TableName))
			{
				return spusageProvider.TypeName;
			}
			return spusageProvider.TableName;
		}

		// Token: 0x06008569 RID: 34153 RVA: 0x003B6F84 File Offset: 0x003B5184
		private static void GetCustomColumns(SPKeyValuePairSerializationInfo entryInfo, StringBuilder sb)
		{
			foreach (KeyValuePair<string, object> keyValuePair in ((IEnumerable<KeyValuePair<string, object>>)entryInfo))
			{
				string text;
				switch (text = keyValuePair.Key.ToUpperInvariant())
				{
				case "FARMID":
				case "USERLOGIN":
				case "SITESUBSCRIPTIONID":
				case "LOGTIME":
				case "CORRELATIONID":
				case "MACHINENAME":
					continue;
				}
				object rawValue = entryInfo.GetRawValue(keyValuePair.Key);
				if (rawValue == null)
				{
					goto IL_01BC;
				}
				Type type = rawValue.GetType();
				if (type.IsPrimitive || type == typeof(Guid))
				{
					sb.Append(SPUsageEntryTextFormatter.SerializePair(keyValuePair.Key, rawValue.ToString()));
				}
				else if (type == typeof(DateTime))
				{
					sb.Append(SPUsageEntryTextFormatter.SerializePair(keyValuePair.Key, ((DateTime)rawValue).ToString("yyyy-MM-dd HH:mm:ss.fff", DateTimeFormatInfo.InvariantInfo)));
				}
				else
				{
					if (!(type == typeof(string)))
					{
						using (MemoryStream memoryStream = new MemoryStream())
						{
							SPUsageEntryTextFormatter.formatter.Serialize(memoryStream, rawValue);
							sb.Append(SPUsageEntryTextFormatter.SerializePair(keyValuePair.Key, Convert.ToBase64String(memoryStream.ToArray())));
							goto IL_01D4;
						}
						goto IL_01BC;
					}
					sb.Append(SPUsageEntryTextFormatter.SerializePair(keyValuePair.Key, string.Copy((string)rawValue)));
				}
				IL_01D4:
				sb.Append('\n');
				continue;
				IL_01BC:
				sb.Append(SPUsageEntryTextFormatter.SerializePair(keyValuePair.Key, ""));
				goto IL_01D4;
			}
		}

		// Token: 0x0600856A RID: 34154 RVA: 0x003B71BC File Offset: 0x003B53BC
		private static string SerializePair(string key, string value)
		{
			return SPUsageEntryTextFormatter.RemoveSpecialCharacters(key) + '\t' + SPUsageEntryTextFormatter.RemoveSpecialCharacters(value);
		}

		// Token: 0x0600856B RID: 34155 RVA: 0x003B71D8 File Offset: 0x003B53D8
		private static string RemoveSpecialCharacters(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return null;
			}
			string text = new string('\t', 1);
			string text2 = new string('\n', 1);
			string text3 = str.Replace(text, "    ");
			return text3.Replace(text2, " ");
		}

		// Token: 0x0600856C RID: 34156 RVA: 0x003B721A File Offset: 0x003B541A
		private static byte[] StringToByteArray(string str)
		{
			return Encoding.UTF8.GetBytes(str);
		}

		// Token: 0x04004AC6 RID: 19142
		private const char KEY_VALUE_SEPERATOR = '\t';

		// Token: 0x04004AC7 RID: 19143
		private const char PAIR_SEPERATOR = '\n';

		// Token: 0x04004AC8 RID: 19144
		private const string DEFAULT_PROVIDER_NAME = "Noname";

		// Token: 0x04004AC9 RID: 19145
		private const string KEY_VALUE_SEPERATOR_REPLACEMENT = "    ";

		// Token: 0x04004ACA RID: 19146
		private const string PAIR_SEPERATOR_REPLACEMENT = " ";

		// Token: 0x04004ACB RID: 19147
		private static BinaryFormatter formatter = new BinaryFormatter();
	}
}
