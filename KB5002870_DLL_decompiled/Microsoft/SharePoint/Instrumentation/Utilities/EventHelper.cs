using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.SharePoint.Instrumentation.DataContract;

namespace Microsoft.SharePoint.Instrumentation.Utilities;

[DataContract(Name = "E", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
internal class EventHelper
{
	internal static Event DeserializeEventData(string jsonString, Type eventType, Event.EventSerializer serializer)
	{
		if (serializer == Event.EventSerializer.JSON)
		{
			return (Event)DeserializeFromJson(jsonString, eventType);
		}
		throw new NotSupportedException();
	}

	internal static PiiDictionary DeserializeEventProperties(string jsonString, Event.EventSerializer serializer)
	{
		PiiDictionary piiDictionary = new PiiDictionary();
		if (serializer == Event.EventSerializer.JSON)
		{
			return piiDictionary.DeserializeFromJson(jsonString);
		}
		throw new NotSupportedException();
	}

	internal static string SerializeObjectToJson(object e)
	{
		if (e == null)
		{
			return null;
		}
		char[] array = new char[1];
		char[] trimChars = array;
		DateTimeFormat dateTimeFormat = new DateTimeFormat("yyyyMMdd-HHmmss.fff", CultureInfo.InvariantCulture);
		dateTimeFormat.DateTimeStyles = DateTimeStyles.AdjustToUniversal;
		DataContractJsonSerializerSettings dataContractJsonSerializerSettings = new DataContractJsonSerializerSettings();
		dataContractJsonSerializerSettings.DateTimeFormat = dateTimeFormat;
		dataContractJsonSerializerSettings.UseSimpleDictionaryFormat = true;
		Type type = e.GetType();
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(type, dataContractJsonSerializerSettings);
		string result = null;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			dataContractJsonSerializer.WriteObject(memoryStream, e);
			result = ((memoryStream.Length <= int.MaxValue) ? Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length) : Encoding.UTF8.GetString(memoryStream.GetBuffer()).TrimEnd(trimChars));
		}
		return result;
	}

	internal static object DeserializeFromJson(string jsonString, Type eventType)
	{
		object obj = null;
		DateTimeFormat dateTimeFormat = new DateTimeFormat("yyyyMMdd-HHmmss.fff", CultureInfo.InvariantCulture);
		dateTimeFormat.DateTimeStyles = DateTimeStyles.AdjustToUniversal;
		DataContractJsonSerializerSettings dataContractJsonSerializerSettings = new DataContractJsonSerializerSettings();
		dataContractJsonSerializerSettings.DateTimeFormat = dateTimeFormat;
		dataContractJsonSerializerSettings.UseSimpleDictionaryFormat = true;
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(eventType, dataContractJsonSerializerSettings);
		using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(jsonString));
		return dataContractJsonSerializer.ReadObject(stream);
	}
}
