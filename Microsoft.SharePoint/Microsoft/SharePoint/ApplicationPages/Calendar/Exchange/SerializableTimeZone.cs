using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E92 RID: 3730
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class SerializableTimeZone
	{
		// Token: 0x17002FCF RID: 12239
		// (get) Token: 0x06009CB5 RID: 40117 RVA: 0x0040B935 File Offset: 0x00409B35
		// (set) Token: 0x06009CB6 RID: 40118 RVA: 0x0040B93D File Offset: 0x00409B3D
		[XmlElement(Order = 0)]
		public int Bias
		{
			get
			{
				return this.biasField;
			}
			set
			{
				this.biasField = value;
			}
		}

		// Token: 0x17002FD0 RID: 12240
		// (get) Token: 0x06009CB7 RID: 40119 RVA: 0x0040B946 File Offset: 0x00409B46
		// (set) Token: 0x06009CB8 RID: 40120 RVA: 0x0040B94E File Offset: 0x00409B4E
		[XmlElement(Order = 1)]
		public SerializableTimeZoneTime StandardTime
		{
			get
			{
				return this.standardTimeField;
			}
			set
			{
				this.standardTimeField = value;
			}
		}

		// Token: 0x17002FD1 RID: 12241
		// (get) Token: 0x06009CB9 RID: 40121 RVA: 0x0040B957 File Offset: 0x00409B57
		// (set) Token: 0x06009CBA RID: 40122 RVA: 0x0040B95F File Offset: 0x00409B5F
		[XmlElement(Order = 2)]
		public SerializableTimeZoneTime DaylightTime
		{
			get
			{
				return this.daylightTimeField;
			}
			set
			{
				this.daylightTimeField = value;
			}
		}

		// Token: 0x04005996 RID: 22934
		private int biasField;

		// Token: 0x04005997 RID: 22935
		private SerializableTimeZoneTime standardTimeField;

		// Token: 0x04005998 RID: 22936
		private SerializableTimeZoneTime daylightTimeField;
	}
}
