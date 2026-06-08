using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000080 RID: 128
	internal class FlightingEvent : SPSimpleUsageEvent
	{
		// Token: 0x06000435 RID: 1077 RVA: 0x0007C000 File Offset: 0x0007A200
		public FlightingEvent(Guid pEventId, DateTime pEventTimestampUtc, string pEventType, string pEventVersion, int pEventSerializer, string pFeatureId, string pFlightId, string pEventData, string pEventProperties)
		{
			this.EventId = pEventId;
			this.EventTimestampUtc = pEventTimestampUtc;
			this.EventType = pEventType;
			this.EventVersion = pEventVersion;
			this.EventSerializer = pEventSerializer;
			this.FeatureId = pFeatureId;
			this.FlightId = pFlightId;
			this.EventData = pEventData;
			this.EventProperties = pEventProperties;
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0007C058 File Offset: 0x0007A258
		internal FlightingEvent()
		{
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0007C060 File Offset: 0x0007A260
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "EventId", this.EventId },
					{ "EventTimestampUtc", this.EventTimestampUtc },
					{ "EventType", this.EventType },
					{ "EventVersion", this.EventVersion },
					{ "EventSerializer", this.EventSerializer },
					{ "FeatureId", this.FeatureId },
					{ "FlightId", this.FlightId },
					{ "EventData", this.EventData },
					{ "EventProperties", this.EventProperties }
				};
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0007C11C File Offset: 0x0007A31C
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("FlightingEvent", this.PropertyDictionary);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0007C130 File Offset: 0x0007A330
		public static void WriteLog(Guid pEventId, DateTime pEventTimestampUtc, string pEventType, string pEventVersion, int pEventSerializer, string pFeatureId, string pFlightId, string pEventData, string pEventProperties)
		{
			SPSimpleUsageEventLog.WriteLog("FlightingEvent", new Dictionary<string, object>
			{
				{ "EventId", pEventId },
				{ "EventTimestampUtc", pEventTimestampUtc },
				{ "EventType", pEventType },
				{ "EventVersion", pEventVersion },
				{ "EventSerializer", pEventSerializer },
				{ "FeatureId", pFeatureId },
				{ "FlightId", pFlightId },
				{ "EventData", pEventData },
				{ "EventProperties", pEventProperties }
			});
		}

		// Token: 0x040002FC RID: 764
		internal Guid EventId;

		// Token: 0x040002FD RID: 765
		internal DateTime EventTimestampUtc;

		// Token: 0x040002FE RID: 766
		internal string EventType;

		// Token: 0x040002FF RID: 767
		internal string EventVersion;

		// Token: 0x04000300 RID: 768
		internal int EventSerializer;

		// Token: 0x04000301 RID: 769
		internal string FeatureId;

		// Token: 0x04000302 RID: 770
		internal string FlightId;

		// Token: 0x04000303 RID: 771
		internal string EventData;

		// Token: 0x04000304 RID: 772
		internal string EventProperties;
	}
}
