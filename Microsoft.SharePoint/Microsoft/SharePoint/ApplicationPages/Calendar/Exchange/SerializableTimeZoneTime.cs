using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E93 RID: 3731
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SerializableTimeZoneTime
	{
		// Token: 0x17002FD2 RID: 12242
		// (get) Token: 0x06009CBC RID: 40124 RVA: 0x0040B970 File Offset: 0x00409B70
		// (set) Token: 0x06009CBD RID: 40125 RVA: 0x0040B978 File Offset: 0x00409B78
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

		// Token: 0x17002FD3 RID: 12243
		// (get) Token: 0x06009CBE RID: 40126 RVA: 0x0040B981 File Offset: 0x00409B81
		// (set) Token: 0x06009CBF RID: 40127 RVA: 0x0040B989 File Offset: 0x00409B89
		[XmlElement(Order = 1)]
		public string Time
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

		// Token: 0x17002FD4 RID: 12244
		// (get) Token: 0x06009CC0 RID: 40128 RVA: 0x0040B992 File Offset: 0x00409B92
		// (set) Token: 0x06009CC1 RID: 40129 RVA: 0x0040B99A File Offset: 0x00409B9A
		[XmlElement(Order = 2)]
		public short DayOrder
		{
			get
			{
				return this.dayOrderField;
			}
			set
			{
				this.dayOrderField = value;
			}
		}

		// Token: 0x17002FD5 RID: 12245
		// (get) Token: 0x06009CC2 RID: 40130 RVA: 0x0040B9A3 File Offset: 0x00409BA3
		// (set) Token: 0x06009CC3 RID: 40131 RVA: 0x0040B9AB File Offset: 0x00409BAB
		[XmlElement(Order = 3)]
		public short Month
		{
			get
			{
				return this.monthField;
			}
			set
			{
				this.monthField = value;
			}
		}

		// Token: 0x17002FD6 RID: 12246
		// (get) Token: 0x06009CC4 RID: 40132 RVA: 0x0040B9B4 File Offset: 0x00409BB4
		// (set) Token: 0x06009CC5 RID: 40133 RVA: 0x0040B9BC File Offset: 0x00409BBC
		[XmlElement(Order = 4)]
		public string DayOfWeek
		{
			get
			{
				return this.dayOfWeekField;
			}
			set
			{
				this.dayOfWeekField = value;
			}
		}

		// Token: 0x17002FD7 RID: 12247
		// (get) Token: 0x06009CC6 RID: 40134 RVA: 0x0040B9C5 File Offset: 0x00409BC5
		// (set) Token: 0x06009CC7 RID: 40135 RVA: 0x0040B9CD File Offset: 0x00409BCD
		[XmlElement(Order = 5)]
		public string Year
		{
			get
			{
				return this.yearField;
			}
			set
			{
				this.yearField = value;
			}
		}

		// Token: 0x04005999 RID: 22937
		private int biasField;

		// Token: 0x0400599A RID: 22938
		private string timeField;

		// Token: 0x0400599B RID: 22939
		private short dayOrderField;

		// Token: 0x0400599C RID: 22940
		private short monthField;

		// Token: 0x0400599D RID: 22941
		private string dayOfWeekField;

		// Token: 0x0400599E RID: 22942
		private string yearField;
	}
}
