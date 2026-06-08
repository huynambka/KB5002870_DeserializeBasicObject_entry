using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract
{
	// Token: 0x02001BB1 RID: 7089
	[DataContract(Name = "Flighting", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
	internal class FlightingEvent : ServerEvent
	{
		// Token: 0x060119BF RID: 72127 RVA: 0x006D31C0 File Offset: 0x006D13C0
		public FlightingEvent()
		{
		}

		// Token: 0x060119C0 RID: 72128 RVA: 0x006D31C8 File Offset: 0x006D13C8
		public FlightingEvent(string featureId, string flightId)
		{
			this.FeatureId = featureId;
			this.FlightId = flightId;
		}

		// Token: 0x17005625 RID: 22053
		// (get) Token: 0x060119C1 RID: 72129 RVA: 0x006D31DE File Offset: 0x006D13DE
		// (set) Token: 0x060119C2 RID: 72130 RVA: 0x006D31E6 File Offset: 0x006D13E6
		[DataMember(Name = "FeatureId")]
		public string FeatureId { get; set; }

		// Token: 0x17005626 RID: 22054
		// (get) Token: 0x060119C3 RID: 72131 RVA: 0x006D31EF File Offset: 0x006D13EF
		// (set) Token: 0x060119C4 RID: 72132 RVA: 0x006D31F7 File Offset: 0x006D13F7
		[DataMember(Name = "FlightId")]
		public string FlightId { get; set; }

		// Token: 0x17005627 RID: 22055
		// (get) Token: 0x060119C5 RID: 72133 RVA: 0x006D3200 File Offset: 0x006D1400
		internal override Dictionary<string, object> Schema
		{
			get
			{
				Dictionary<string, object> schema = base.Schema;
				schema.Add("FeatureId", this.FeatureId);
				schema.Add("FlightId", this.FlightId);
				return schema;
			}
		}
	}
}
