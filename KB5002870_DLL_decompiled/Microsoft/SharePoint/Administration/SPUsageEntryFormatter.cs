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

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SPUsageEntryFormatter
{
	private static Dictionary<Guid, Dictionary<string, FieldInfo>> s_UsageEntryFields = new Dictionary<Guid, Dictionary<string, FieldInfo>>();

	internal static string Serialize(SPUsageEntry entry)
	{
		if (entry == null)
		{
			return null;
		}
		SPKeyValuePairSerializationInfo sPKeyValuePairSerializationInfo = new SPKeyValuePairSerializationInfo();
		if (entry is ISerializableUsageEntry serializableUsageEntry)
		{
			serializableUsageEntry.GetObjectData(sPKeyValuePairSerializationInfo);
		}
		else
		{
			GetObjectData(entry, sPKeyValuePairSerializationInfo);
		}
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using (XmlWriter writer = XmlWriter.Create(stringWriter))
		{
			SPKeyValuePairSerializer.Serialize(writer, sPKeyValuePairSerializationInfo);
		}
		return stringWriter.ToString();
	}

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
		SPKeyValuePairSerializationInfo sPKeyValuePairSerializationInfo = new SPKeyValuePairSerializationInfo();
		using (StringReader input = new StringReader(xmlData))
		{
			using XmlReader reader = XmlReader.Create(input);
			foreach (KeyValuePair<string, object> item in SPKeyValuePairSerializer.Deserialize(reader))
			{
				sPKeyValuePairSerializationInfo.AddValue(item.Key, item.Value);
			}
		}
		SPUsageEntry sPUsageEntry = null;
		if (null != type.GetInterface(typeof(ISerializableUsageEntry).FullName))
		{
			sPUsageEntry = (SPUsageEntry)Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, new object[1] { sPKeyValuePairSerializationInfo }, CultureInfo.InvariantCulture);
		}
		else
		{
			sPUsageEntry = (SPUsageEntry)FormatterServices.GetSafeUninitializedObject(type);
			PutObjectData(sPUsageEntry, sPKeyValuePairSerializationInfo);
		}
		return sPUsageEntry;
	}

	private static void GetObjectData(SPUsageEntry usageEntry, SPKeyValuePairSerializationInfo info)
	{
		if (usageEntry == null)
		{
			throw new ArgumentNullException("usageEntry");
		}
		Dictionary<string, FieldInfo> serializableFields = GetSerializableFields(usageEntry.GetType());
		foreach (FieldInfo value in serializableFields.Values)
		{
			info.AddValue(value.Name, value.GetValue(usageEntry));
		}
	}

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
		Dictionary<string, FieldInfo> serializableFields = GetSerializableFields(usageEntry.GetType());
		foreach (KeyValuePair<string, object> item in (IEnumerable<KeyValuePair<string, object>>)info)
		{
			FieldInfo value = null;
			if (serializableFields.TryGetValue(item.Key, out value))
			{
				value.SetValue(usageEntry, item.Value);
			}
		}
	}

	private static Dictionary<string, FieldInfo> GetSerializableFields(Type type)
	{
		Dictionary<string, FieldInfo> value = null;
		if (s_UsageEntryFields.TryGetValue(type.GUID, out value))
		{
			return value;
		}
		value = new Dictionary<string, FieldInfo>();
		FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		for (int i = 0; i < fields.Length; i++)
		{
			Attribute customAttribute = Attribute.GetCustomAttribute(fields[i], typeof(NonSerializedAttribute));
			if (customAttribute == null)
			{
				value.Add(fields[i].Name, fields[i]);
			}
		}
		s_UsageEntryFields.Add(type.GUID, value);
		return value;
	}
}
