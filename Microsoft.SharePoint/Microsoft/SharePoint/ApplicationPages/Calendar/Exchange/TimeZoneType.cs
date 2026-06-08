using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E12 RID: 3602
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class TimeZoneType
	{
		// Token: 0x17002EA8 RID: 11944
		// (get) Token: 0x060099FD RID: 39421 RVA: 0x0040A24E File Offset: 0x0040844E
		// (set) Token: 0x060099FE RID: 39422 RVA: 0x0040A256 File Offset: 0x00408456
		[XmlElement(DataType = "duration", Order = 0)]
		public string BaseOffset
		{
			get
			{
				return this.baseOffsetField;
			}
			set
			{
				this.baseOffsetField = value;
			}
		}

		// Token: 0x17002EA9 RID: 11945
		// (get) Token: 0x060099FF RID: 39423 RVA: 0x0040A25F File Offset: 0x0040845F
		// (set) Token: 0x06009A00 RID: 39424 RVA: 0x0040A267 File Offset: 0x00408467
		[XmlElement(Order = 1)]
		public TimeChangeType Standard
		{
			get
			{
				return this.standardField;
			}
			set
			{
				this.standardField = value;
			}
		}

		// Token: 0x17002EAA RID: 11946
		// (get) Token: 0x06009A01 RID: 39425 RVA: 0x0040A270 File Offset: 0x00408470
		// (set) Token: 0x06009A02 RID: 39426 RVA: 0x0040A278 File Offset: 0x00408478
		[XmlElement(Order = 2)]
		public TimeChangeType Daylight
		{
			get
			{
				return this.daylightField;
			}
			set
			{
				this.daylightField = value;
			}
		}

		// Token: 0x17002EAB RID: 11947
		// (get) Token: 0x06009A03 RID: 39427 RVA: 0x0040A281 File Offset: 0x00408481
		// (set) Token: 0x06009A04 RID: 39428 RVA: 0x0040A289 File Offset: 0x00408489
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

		// Token: 0x0400572D RID: 22317
		private string baseOffsetField;

		// Token: 0x0400572E RID: 22318
		private TimeChangeType standardField;

		// Token: 0x0400572F RID: 22319
		private TimeChangeType daylightField;

		// Token: 0x04005730 RID: 22320
		private string timeZoneNameField;
	}
}
