using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Instrumentation.Utilities;

namespace Microsoft.SharePoint.Instrumentation.DataContract
{
	// Token: 0x02001BA8 RID: 7080
	[DataContract(Name = "E", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
	internal class Event
	{
		// Token: 0x06011989 RID: 72073 RVA: 0x006D2E34 File Offset: 0x006D1034
		public Event()
		{
			Type type = base.GetType();
			this.Name = type.Name;
			this.Type = type.ToString();
			this.Id = Guid.NewGuid();
			this.TimestampUtc = DateTime.UtcNow;
			this.Serializer = Event.EventSerializer.JSON;
			this.Version = "1.0.0.0";
			this.Properties = new PiiDictionary();
		}

		// Token: 0x17005612 RID: 22034
		// (get) Token: 0x0601198A RID: 72074 RVA: 0x006D2E99 File Offset: 0x006D1099
		// (set) Token: 0x0601198B RID: 72075 RVA: 0x006D2EA1 File Offset: 0x006D10A1
		public virtual string Name { get; protected set; }

		// Token: 0x17005613 RID: 22035
		// (get) Token: 0x0601198C RID: 72076 RVA: 0x006D2EAA File Offset: 0x006D10AA
		// (set) Token: 0x0601198D RID: 72077 RVA: 0x006D2EB2 File Offset: 0x006D10B2
		public Guid Id { get; private set; }

		// Token: 0x17005614 RID: 22036
		// (get) Token: 0x0601198E RID: 72078 RVA: 0x006D2EBB File Offset: 0x006D10BB
		// (set) Token: 0x0601198F RID: 72079 RVA: 0x006D2EC3 File Offset: 0x006D10C3
		public DateTime TimestampUtc { get; private set; }

		// Token: 0x17005615 RID: 22037
		// (get) Token: 0x06011990 RID: 72080 RVA: 0x006D2ECC File Offset: 0x006D10CC
		// (set) Token: 0x06011991 RID: 72081 RVA: 0x006D2ED4 File Offset: 0x006D10D4
		public string Type { get; private set; }

		// Token: 0x17005616 RID: 22038
		// (get) Token: 0x06011992 RID: 72082 RVA: 0x006D2EDD File Offset: 0x006D10DD
		// (set) Token: 0x06011993 RID: 72083 RVA: 0x006D2EE5 File Offset: 0x006D10E5
		public string Version { get; private set; }

		// Token: 0x17005617 RID: 22039
		// (get) Token: 0x06011994 RID: 72084 RVA: 0x006D2EEE File Offset: 0x006D10EE
		// (set) Token: 0x06011995 RID: 72085 RVA: 0x006D2EF6 File Offset: 0x006D10F6
		public Event.EventSerializer Serializer { get; private set; }

		// Token: 0x17005618 RID: 22040
		// (get) Token: 0x06011996 RID: 72086 RVA: 0x006D2EFF File Offset: 0x006D10FF
		// (set) Token: 0x06011997 RID: 72087 RVA: 0x006D2F07 File Offset: 0x006D1107
		public PiiDictionary Properties { get; private set; }

		// Token: 0x17005619 RID: 22041
		// (get) Token: 0x06011998 RID: 72088 RVA: 0x006D2F10 File Offset: 0x006D1110
		internal virtual Dictionary<string, object> Schema
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "EventId", this.Id },
					{ "EventTimestampUtc", this.TimestampUtc },
					{ "EventType", this.Type },
					{ "EventVersion", this.Version },
					{
						"EventSerializer",
						(int)this.Serializer
					}
				};
			}
		}

		// Token: 0x06011999 RID: 72089 RVA: 0x006D2F88 File Offset: 0x006D1188
		public static Event DeserializeEventData(string jsonString, Type eventType)
		{
			return EventHelper.DeserializeEventData(jsonString, eventType, Event.EventSerializer.JSON);
		}

		// Token: 0x0601199A RID: 72090 RVA: 0x006D2F92 File Offset: 0x006D1192
		public string SerializeEventData()
		{
			if (this.Serializer == Event.EventSerializer.JSON)
			{
				return EventHelper.SerializeObjectToJson(this);
			}
			throw new NotSupportedException();
		}

		// Token: 0x0601199B RID: 72091 RVA: 0x006D2FA8 File Offset: 0x006D11A8
		public string SerializeEventProperties()
		{
			if (this.Serializer == Event.EventSerializer.JSON)
			{
				return this.Properties.SerializeToJson(null);
			}
			throw new NotSupportedException();
		}

		// Token: 0x0601199C RID: 72092 RVA: 0x006D2FC4 File Offset: 0x006D11C4
		public void DeserializeEventProperties(string jsonString)
		{
			if (this.Serializer == Event.EventSerializer.JSON)
			{
				this.Properties = EventHelper.DeserializeEventProperties(jsonString, Event.EventSerializer.JSON);
				return;
			}
			throw new NotSupportedException();
		}

		// Token: 0x02001BA9 RID: 7081
		public enum EventSerializer
		{
			// Token: 0x0400B8FD RID: 47357
			JSON
		}
	}
}
