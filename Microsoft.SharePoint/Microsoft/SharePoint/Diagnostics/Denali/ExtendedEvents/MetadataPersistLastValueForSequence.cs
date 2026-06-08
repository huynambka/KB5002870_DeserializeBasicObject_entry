using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029C0 RID: 10688
	internal sealed class MetadataPersistLastValueForSequence : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FB8 RID: 32696
		// (get) Token: 0x06019B03 RID: 105219 RVA: 0x0093B1E9 File Offset: 0x009393E9
		// (set) Token: 0x06019B04 RID: 105220 RVA: 0x0093B1F1 File Offset: 0x009393F1
		public int SequenceObjectId { get; set; }

		// Token: 0x17007FB9 RID: 32697
		// (get) Token: 0x06019B05 RID: 105221 RVA: 0x0093B1FA File Offset: 0x009393FA
		// (set) Token: 0x06019B06 RID: 105222 RVA: 0x0093B202 File Offset: 0x00939402
		public string PersistedValue { get; set; }

		// Token: 0x17007FBA RID: 32698
		// (get) Token: 0x06019B07 RID: 105223 RVA: 0x0093B20B File Offset: 0x0093940B
		public override string EventName
		{
			get
			{
				return "sqlserver.metadata_persist_last_value_for_sequence";
			}
		}

		// Token: 0x06019B08 RID: 105224 RVA: 0x0093B214 File Offset: 0x00939414
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SequenceObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PersistedValue = value;
				return;
			default:
				return;
			}
		}
	}
}
