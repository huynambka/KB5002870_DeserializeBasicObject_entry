using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C15 RID: 3093
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class SPUsageEntryFormatter
	{
		// Token: 0x0600855F RID: 34143 RVA: 0x003B6850 File Offset: 0x003B4A50
		internal static string Serialize(SPUsageEntry entry)
		{
			if (entry == null)
			{
				return null;
			}
			SPKeyValuePairSerializationInfo spkeyValuePairSerializationInfo = new SPKeyValuePairSerializationInfo();
			ISerializableUsageEntry serializableUsageEntry = entry as ISerializableUsageEntry;
			if (serializableUsageEntry != null)
			{
				serializableUsageEntry.GetObjectData(spkeyValuePairSerializationInfo);
			}
			else
			{
				SPUsageEntryFormatter.GetObjectData(entry, spkeyValuePairSerializationInfo);
			}
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter))
			{
				SPKeyValuePairSerializer.Serialize(xmlWriter, spkeyValuePairSerializationInfo);
			}
			return stringWriter.ToString();
		}

		// Token: 0x06008560 RID: 34144 RVA: 0x003B68C0 File Offset: 0x003B4AC0
		internal static SPUsageEntry Deserialize(string xmlData, Type type)
		{
			if (string.IsNullOrEmpty(xmlData))
			{
				return null;
			}
			if (null == type || !type.IsSubclassOf(typeof(SPUsageEntry)))
			{
				return null;
			}
			SPKeyValuePairSerializationInfo spkeyValuePairSerializationInfo = new SPKeyValuePairSerializationInfo();
			using (StringReader stringReader = new StringReader(xmlData))
			{
				using (XmlReader xmlReader = XmlReader.Create(stringReader))
				{
					foreach (KeyValuePair<string, object> keyValuePair in SPKeyValuePairSerializer.Deserialize(xmlReader))
					{
						spkeyValuePairSerializationInfo.AddValue(keyValuePair.Key, keyValuePair.Value);
					}
				}
			}
			SPUsageEntry spusageEntry;
			if (null != type.GetInterface(typeof(ISerializableUsageEntry).FullName))
			{
				spusageEntry = (SPUsageEntry)Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, new object[] { spkeyValuePairSerializationInfo }, CultureInfo.InvariantCulture);
			}
			else
			{
				spusageEntry = (SPUsageEntry)FormatterServices.GetSafeUninitializedObject(type);
				SPUsageEntryFormatter.PutObjectData(spusageEntry, spkeyValuePairSerializationInfo);
			}
			return spusageEntry;
		}

		// Token: 0x06008561 RID: 34145 RVA: 0x003B69EC File Offset: 0x003B4BEC
		private static void GetObjectData(SPUsageEntry usageEntry, SPKeyValuePairSerializationInfo info)
		{
			if (usageEntry == null)
			{
				throw new ArgumentNullException("usageEntry");
			}
			Dictionary<string, FieldInfo> serializableFields = SPUsageEntryFormatter.GetSerializableFields(usageEntry.GetType());
			foreach (FieldInfo fieldInfo in serializableFields.Values)
			{
				info.AddValue(fieldInfo.Name, fieldInfo.GetValue(usageEntry));
			}
		}

		// Token: 0x06008562 RID: 34146 RVA: 0x003B6A68 File Offset: 0x003B4C68
		private static void PutObjectData(SPUsageEntry usageEntry, SPKeyValuePairSerializationInfo info)
		{
			if (usageEntry == null)
			{
				throw new ArgumentNullException("usageEntry");
			}
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			Dictionary<string, FieldInfo> serializableFields = SPUsageEntryFormatter.GetSerializableFields(usageEntry.GetType());
			foreach (KeyValuePair<string, object> keyValuePair in ((IEnumerable<KeyValuePair<string, object>>)info))
			{
				FieldInfo fieldInfo = null;
				if (serializableFields.TryGetValue(keyValuePair.Key, out fieldInfo))
				{
					fieldInfo.SetValue(usageEntry, keyValuePair.Value);
				}
			}
		}

		// Token: 0x06008563 RID: 34147 RVA: 0x003B6AF4 File Offset: 0x003B4CF4
		private static Dictionary<string, FieldInfo> GetSerializableFields(Type type)
		{
			Dictionary<string, FieldInfo> dictionary = null;
			if (SPUsageEntryFormatter.s_UsageEntryFields.TryGetValue(type.GUID, out dictionary))
			{
				return dictionary;
			}
			dictionary = new Dictionary<string, FieldInfo>();
			FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			for (int i = 0; i < fields.Length; i++)
			{
				if (Attribute.GetCustomAttribute(fields[i], typeof(NonSerializedAttribute)) == null)
				{
					dictionary.Add(fields[i].Name, fields[i]);
				}
			}
			SPUsageEntryFormatter.s_UsageEntryFields.Add(type.GUID, dictionary);
			return dictionary;
		}

		// Token: 0x04004AC5 RID: 19141
		private static Dictionary<Guid, Dictionary<string, FieldInfo>> s_UsageEntryFields = new Dictionary<Guid, Dictionary<string, FieldInfo>>();
	}
}
