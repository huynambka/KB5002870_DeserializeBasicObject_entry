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

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPUsageEntryTextFormatter
{
	private const char KEY_VALUE_SEPERATOR = '\t';

	private const char PAIR_SEPERATOR = '\n';

	private const string DEFAULT_PROVIDER_NAME = "Noname";

	private const string KEY_VALUE_SEPERATOR_REPLACEMENT = "    ";

	private const string PAIR_SEPERATOR_REPLACEMENT = " ";

	private static BinaryFormatter formatter = new BinaryFormatter();

	internal static byte[] Serialize(SPUsageDefinition usageDefinition, SPUsageEntry usageEntry)
	{
		StringBuilder stringBuilder = new StringBuilder();
		GetCommonColumns(GetProviderName(usageDefinition), usageEntry, stringBuilder);
		SPUsageProvider sPUsageProvider = usageDefinition as SPUsageProvider;
		if (sPUsageProvider != null)
		{
			GetCustomColumns(sPUsageProvider, usageEntry, stringBuilder);
		}
		return StringToByteArray(stringBuilder.ToString());
	}

	private static void GetCommonColumns(string providerName, SPUsageEntry usageEntry, StringBuilder sb)
	{
		if (sb == null)
		{
			throw new ArgumentNullException("sb");
		}
		sb.Append(SerializePair("ProviderName", providerName));
		sb.Append('\n');
		sb.Append(SerializePair("FarmId", usageEntry.FarmId.ToString()));
		sb.Append('\n');
		sb.Append(SerializePair("UserLogin", usageEntry.User));
		sb.Append('\n');
		sb.Append(SerializePair("SiteSubscriptionId", usageEntry.SiteSubscriptionId.ToString()));
		sb.Append('\n');
		sb.Append(SerializePair("TimestampUtc", usageEntry.TimestampUtc.ToString("yyyy-MM-dd HH:mm:ss.fff", DateTimeFormatInfo.InvariantInfo)));
		sb.Append('\n');
		sb.Append(SerializePair("CorrelationId", usageEntry.CorrelationId.ToString()));
		sb.Append('\n');
	}

	private static void GetCustomColumns(SPUsageProvider provider, SPUsageEntry usageEntry, StringBuilder sb)
	{
		if (!(usageEntry is ISerializableUsageEntry serializableUsageEntry))
		{
			return;
		}
		SPKeyValuePairSerializationInfo sPKeyValuePairSerializationInfo = new SPKeyValuePairSerializationInfo();
		serializableUsageEntry.GetObjectData(sPKeyValuePairSerializationInfo);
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
							ULS.SendTraceTag(2115159u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed to get column number ({0}) from provider ({1})", i, provider.Name);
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
				object obj = null;
				string name = provider.Columns[j].Name;
				obj = sPKeyValuePairSerializationInfo.GetRawValue(name);
				if (obj == null)
				{
					sb.Append(SerializePair(name, ""));
					sb.Append('\n');
					continue;
				}
				switch (provider.Columns[j].Type)
				{
				case SqlDbType.Binary:
				case SqlDbType.Image:
				case SqlDbType.Timestamp:
				case SqlDbType.VarBinary:
					sb.Append(SerializePair(name, Convert.ToBase64String(obj as byte[])));
					break;
				case SqlDbType.Variant:
				case SqlDbType.Udt:
				case SqlDbType.Structured:
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						formatter.Serialize(memoryStream, obj);
						sb.Append(SerializePair(name, Convert.ToBase64String(memoryStream.ToArray())));
					}
					break;
				}
				case SqlDbType.DateTime:
				case SqlDbType.DateTime2:
					sb.Append(SerializePair(name, ((DateTime)obj).ToString("yyyy-MM-dd HH:mm:ss.fff", DateTimeFormatInfo.InvariantInfo)));
					break;
				default:
					sb.Append(SerializePair(name, obj.ToString()));
					break;
				}
				sb.Append('\n');
			}
		}
		else
		{
			GetCustomColumns(sPKeyValuePairSerializationInfo, sb);
		}
	}

	private static string GetProviderName(SPUsageDefinition usageDefinition)
	{
		SPUsageProvider sPUsageProvider = usageDefinition as SPUsageProvider;
		if (sPUsageProvider != null)
		{
			if (string.IsNullOrEmpty(sPUsageProvider.TableName))
			{
				return sPUsageProvider.TypeName;
			}
			return sPUsageProvider.TableName;
		}
		return "Noname";
	}

	private static void GetCustomColumns(SPKeyValuePairSerializationInfo entryInfo, StringBuilder sb)
	{
		foreach (KeyValuePair<string, object> item in (IEnumerable<KeyValuePair<string, object>>)entryInfo)
		{
			switch (item.Key.ToUpperInvariant())
			{
			case "FARMID":
			case "USERLOGIN":
			case "SITESUBSCRIPTIONID":
			case "LOGTIME":
			case "CORRELATIONID":
			case "MACHINENAME":
				continue;
			}
			object rawValue = entryInfo.GetRawValue(item.Key);
			if (rawValue != null)
			{
				Type type = rawValue.GetType();
				if (type.IsPrimitive || type == typeof(Guid))
				{
					sb.Append(SerializePair(item.Key, rawValue.ToString()));
				}
				else if (type == typeof(DateTime))
				{
					sb.Append(SerializePair(item.Key, ((DateTime)rawValue).ToString("yyyy-MM-dd HH:mm:ss.fff", DateTimeFormatInfo.InvariantInfo)));
				}
				else if (type == typeof(string))
				{
					sb.Append(SerializePair(item.Key, string.Copy((string)rawValue)));
				}
				else
				{
					using MemoryStream memoryStream = new MemoryStream();
					formatter.Serialize(memoryStream, rawValue);
					sb.Append(SerializePair(item.Key, Convert.ToBase64String(memoryStream.ToArray())));
				}
			}
			else
			{
				sb.Append(SerializePair(item.Key, ""));
			}
			sb.Append('\n');
		}
	}

	private static string SerializePair(string key, string value)
	{
		return RemoveSpecialCharacters(key) + '\t' + RemoveSpecialCharacters(value);
	}

	private static string RemoveSpecialCharacters(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		string oldValue = new string('\t', 1);
		string oldValue2 = new string('\n', 1);
		string text = str.Replace(oldValue, "    ");
		return text.Replace(oldValue2, " ");
	}

	private static byte[] StringToByteArray(string str)
	{
		return Encoding.UTF8.GetBytes(str);
	}
}
