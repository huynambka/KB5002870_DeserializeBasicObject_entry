using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E13 RID: 3603
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class TimeChangeType
	{
		// Token: 0x17002EAC RID: 11948
		// (get) Token: 0x06009A06 RID: 39430 RVA: 0x0040A29A File Offset: 0x0040849A
		// (set) Token: 0x06009A07 RID: 39431 RVA: 0x0040A2A2 File Offset: 0x004084A2
		[XmlElement(DataType = "duration", Order = 0)]
		public string Offset
		{
			get
			{
				return this.offsetField;
			}
			set
			{
				this.offsetField = value;
			}
		}

		// Token: 0x17002EAD RID: 11949
		// (get) Token: 0x06009A08 RID: 39432 RVA: 0x0040A2AB File Offset: 0x004084AB
		// (set) Token: 0x06009A09 RID: 39433 RVA: 0x0040A2B3 File Offset: 0x004084B3
		[XmlElement("AbsoluteDate", typeof(DateTime), DataType = "date", Order = 1)]
		[XmlElement("RelativeYearlyRecurrence", typeof(RelativeYearlyRecurrencePatternType), Order = 1)]
		public object Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x17002EAE RID: 11950
		// (get) Token: 0x06009A0A RID: 39434 RVA: 0x0040A2BC File Offset: 0x004084BC
		// (set) Token: 0x06009A0B RID: 39435 RVA: 0x0040A2C4 File Offset: 0x004084C4
		[XmlElement(DataType = "time", Order = 2)]
		public DateTime Time
		{
			get
			{
				return this.timeField;
			}
			set
			{
				this.timeField = value;
			}
		}

		// Token: 0x17002EAF RID: 11951
		// (get) Token: 0x06009A0C RID: 39436 RVA: 0x0040A2CD File Offset: 0x004084CD
		// (set) Token: 0x06009A0D RID: 39437 RVA: 0x0040A2D5 File Offset: 0x004084D5
		[XmlAttribute]
		public string TimeZoneName
		{
			get
			{
				return this.timeZoneNameField;
			}
			set
			{
				this.timeZoneNameField = value;
			}
		}

		// Token: 0x04005731 RID: 22321
		private string offsetField;

		// Token: 0x04005732 RID: 22322
		private object itemField;

		// Token: 0x04005733 RID: 22323
		private DateTime timeField;

		// Token: 0x04005734 RID: 22324
		private string timeZoneNameField;
	}
}
