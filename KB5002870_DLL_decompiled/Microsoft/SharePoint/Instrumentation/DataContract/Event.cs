using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Instrumentation.Utilities;

namespace Microsoft.SharePoint.Instrumentation.DataContract;

[DataContract(Name = "E", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
internal class Event
{
	public enum EventSerializer
	{
		JSON
	}

	public virtual string Name { get; protected set; }

	public Guid Id { get; private set; }

	public DateTime TimestampUtc { get; private set; }

	public string Type { get; private set; }

	public string Version { get; private set; }

	public EventSerializer Serializer { get; private set; }

	public PiiDictionary Properties { get; private set; }

	internal virtual Dictionary<string, object> Schema
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("EventId", Id);
			dictionary.Add("EventTimestampUtc", TimestampUtc);
			dictionary.Add("EventType", Type);
			dictionary.Add("EventVersion", Version);
			dictionary.Add("EventSerializer", (int)Serializer);
			return dictionary;
		}
	}

	public Event()
	{
		Type type = GetType();
		Name = type.Name;
		Type = type.ToString();
		Id = Guid.NewGuid();
		TimestampUtc = DateTime.UtcNow;
		Serializer = EventSerializer.JSON;
		Version = "1.0.0.0";
		Properties = new PiiDictionary();
	}

	public static Event DeserializeEventData(string jsonString, Type eventType)
	{
		return EventHelper.DeserializeEventData(jsonString, eventType, EventSerializer.JSON);
	}

	public string SerializeEventData()
	{
		if (Serializer == EventSerializer.JSON)
		{
			return EventHelper.SerializeObjectToJson(this);
		}
		throw new NotSupportedException();
	}

	public string SerializeEventProperties()
	{
		if (Serializer == EventSerializer.JSON)
		{
			return Properties.SerializeToJson();
		}
		throw new NotSupportedException();
	}

	public void DeserializeEventProperties(string jsonString)
	{
		if (Serializer == EventSerializer.JSON)
		{
			Properties = EventHelper.DeserializeEventProperties(jsonString, EventSerializer.JSON);
			return;
		}
		throw new NotSupportedException();
	}
}
