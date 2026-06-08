using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.SharePoint.Instrumentation.DataContract;

namespace Microsoft.SharePoint.Instrumentation.Utilities
{
	// Token: 0x02001BBA RID: 7098
	[DataContract(Name = "E", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
	internal class EventHelper
	{
		// Token: 0x060119EF RID: 72175 RVA: 0x006D3CB4 File Offset: 0x006D1EB4
		internal static Event DeserializeEventData(string jsonString, Type eventType, Event.EventSerializer serializer)
		{
			if (serializer == Event.EventSerializer.JSON)
			{
				return (Event)EventHelper.DeserializeFromJson(jsonString, eventType);
			}
			throw new NotSupportedException();
		}

		// Token: 0x060119F0 RID: 72176 RVA: 0x006D3CCC File Offset: 0x006D1ECC
		internal static PiiDictionary DeserializeEventProperties(string jsonString, Event.EventSerializer serializer)
		{
			PiiDictionary piiDictionary = new PiiDictionary();
			if (serializer == Event.EventSerializer.JSON)
			{
				return piiDictionary.DeserializeFromJson(jsonString);
			}
			throw new NotSupportedException();
		}

		// Token: 0x060119F1 RID: 72177 RVA: 0x006D3CF0 File Offset: 0x006D1EF0
		internal static string SerializeObjectToJson(object e)
		{
			if (e == null)
			{
				return null;
			}
			char[] array = new char[1];
			char[] array2 = array;
			DateTimeFormat dateTimeFormat = new DateTimeFormat("yyyyMMdd-HHmmss.fff", CultureInfo.InvariantCulture);
			dateTimeFormat.DateTimeStyles = DateTimeStyles.AdjustToUniversal;
			DataContractJsonSerializerSettings dataContractJsonSerializerSettings = new DataContractJsonSerializerSettings();
			dataContractJsonSerializerSettings.DateTimeFormat = dateTimeFormat;
			dataContractJsonSerializerSettings.UseSimpleDictionaryFormat = true;
			Type type = e.GetType();
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(type, dataContractJsonSerializerSettings);
			string text = null;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				dataContractJsonSerializer.WriteObject(memoryStream, e);
				if (memoryStream.Length > 2147483647L)
				{
					text = Encoding.UTF8.GetString(memoryStream.GetBuffer()).TrimEnd(array2);
				}
				else
				{
					text = Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
				}
			}
			return text;
		}

		// Token: 0x060119F2 RID: 72178 RVA: 0x006D3DC4 File Offset: 0x006D1FC4
		internal static object DeserializeFromJson(string jsonString, Type eventType)
		{
			object obj = null;
			DateTimeFormat dateTimeFormat = new DateTimeFormat("yyyyMMdd-HHmmss.fff", CultureInfo.InvariantCulture);
			dateTimeFormat.DateTimeStyles = DateTimeStyles.AdjustToUniversal;
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(eventType, new DataContractJsonSerializerSettings
			{
				DateTimeFormat = dateTimeFormat,
				UseSimpleDictionaryFormat = true
			});
			using (MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonString)))
			{
				obj = dataContractJsonSerializer.ReadObject(memoryStream);
			}
			return obj;
		}
	}
}
