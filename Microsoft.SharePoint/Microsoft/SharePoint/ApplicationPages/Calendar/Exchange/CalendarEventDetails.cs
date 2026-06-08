using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E94 RID: 3732
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class CalendarEventDetails
	{
		// Token: 0x17002FD8 RID: 12248
		// (get) Token: 0x06009CC9 RID: 40137 RVA: 0x0040B9DE File Offset: 0x00409BDE
		// (set) Token: 0x06009CCA RID: 40138 RVA: 0x0040B9E6 File Offset: 0x00409BE6
		[XmlElement(Order = 0)]
		public string ID
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x17002FD9 RID: 12249
		// (get) Token: 0x06009CCB RID: 40139 RVA: 0x0040B9EF File Offset: 0x00409BEF
		// (set) Token: 0x06009CCC RID: 40140 RVA: 0x0040B9F7 File Offset: 0x00409BF7
		[XmlElement(Order = 1)]
		public string Subject
		{
			get
			{
				return this.subjectField;
			}
			set
			{
				this.subjectField = value;
			}
		}

		// Token: 0x17002FDA RID: 12250
		// (get) Token: 0x06009CCD RID: 40141 RVA: 0x0040BA00 File Offset: 0x00409C00
		// (set) Token: 0x06009CCE RID: 40142 RVA: 0x0040BA08 File Offset: 0x00409C08
		[XmlElement(Order = 2)]
		public string Location
		{
			get
			{
				return this.locationField;
			}
			set
			{
				this.locationField = value;
			}
		}

		// Token: 0x17002FDB RID: 12251
		// (get) Token: 0x06009CCF RID: 40143 RVA: 0x0040BA11 File Offset: 0x00409C11
		// (set) Token: 0x06009CD0 RID: 40144 RVA: 0x0040BA19 File Offset: 0x00409C19
		[XmlElement(Order = 3)]
		public bool IsMeeting
		{
			get
			{
				return this.isMeetingField;
			}
			set
			{
				this.isMeetingField = value;
			}
		}

		// Token: 0x17002FDC RID: 12252
		// (get) Token: 0x06009CD1 RID: 40145 RVA: 0x0040BA22 File Offset: 0x00409C22
		// (set) Token: 0x06009CD2 RID: 40146 RVA: 0x0040BA2A File Offset: 0x00409C2A
		[XmlElement(Order = 4)]
		public bool IsRecurring
		{
			get
			{
				return this.isRecurringField;
			}
			set
			{
				this.isRecurringField = value;
			}
		}

		// Token: 0x17002FDD RID: 12253
		// (get) Token: 0x06009CD3 RID: 40147 RVA: 0x0040BA33 File Offset: 0x00409C33
		// (set) Token: 0x06009CD4 RID: 40148 RVA: 0x0040BA3B File Offset: 0x00409C3B
		[XmlElement(Order = 5)]
		public bool IsException
		{
			get
			{
				return this.isExceptionField;
			}
			set
			{
				this.isExceptionField = value;
			}
		}

		// Token: 0x17002FDE RID: 12254
		// (get) Token: 0x06009CD5 RID: 40149 RVA: 0x0040BA44 File Offset: 0x00409C44
		// (set) Token: 0x06009CD6 RID: 40150 RVA: 0x0040BA4C File Offset: 0x00409C4C
		[XmlElement(Order = 6)]
		public bool IsReminderSet
		{
			get
			{
				return this.isReminderSetField;
			}
			set
			{
				this.isReminderSetField = value;
			}
		}

		// Token: 0x17002FDF RID: 12255
		// (get) Token: 0x06009CD7 RID: 40151 RVA: 0x0040BA55 File Offset: 0x00409C55
		// (set) Token: 0x06009CD8 RID: 40152 RVA: 0x0040BA5D File Offset: 0x00409C5D
		[XmlElement(Order = 7)]
		public bool IsPrivate
		{
			get
			{
				return this.isPrivateField;
			}
			set
			{
				this.isPrivateField = value;
			}
		}

		// Token: 0x0400599F RID: 22943
		private string idField;

		// Token: 0x040059A0 RID: 22944
		private string subjectField;

		// Token: 0x040059A1 RID: 22945
		private string locationField;

		// Token: 0x040059A2 RID: 22946
		private bool isMeetingField;

		// Token: 0x040059A3 RID: 22947
		private bool isRecurringField;

		// Token: 0x040059A4 RID: 22948
		private bool isExceptionField;

		// Token: 0x040059A5 RID: 22949
		private bool isReminderSetField;

		// Token: 0x040059A6 RID: 22950
		private bool isPrivateField;
	}
}
