using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EDB RID: 3803
	[DesignerCategory("code")]
	[XmlInclude(typeof(CalendarViewType))]
	[DebuggerStepThrough]
	[XmlInclude(typeof(FractionalPageViewType))]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[XmlInclude(typeof(IndexedPageViewType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlInclude(typeof(ContactsViewType))]
	[Serializable]
	public abstract class BasePagingType
	{
		// Token: 0x17003031 RID: 12337
		// (get) Token: 0x06009DB9 RID: 40377 RVA: 0x0040C1B7 File Offset: 0x0040A3B7
		// (set) Token: 0x06009DBA RID: 40378 RVA: 0x0040C1BF File Offset: 0x0040A3BF
		[XmlAttribute]
		public int MaxEntriesReturned
		{
			get
			{
				return this.maxEntriesReturnedField;
			}
			set
			{
				this.maxEntriesReturnedField = value;
			}
		}

		// Token: 0x17003032 RID: 12338
		// (get) Token: 0x06009DBB RID: 40379 RVA: 0x0040C1C8 File Offset: 0x0040A3C8
		// (set) Token: 0x06009DBC RID: 40380 RVA: 0x0040C1D0 File Offset: 0x0040A3D0
		[XmlIgnore]
		public bool MaxEntriesReturnedSpecified
		{
			get
			{
				return this.maxEntriesReturnedFieldSpecified;
			}
			set
			{
				this.maxEntriesReturnedFieldSpecified = value;
			}
		}

		// Token: 0x04005A39 RID: 23097
		private int maxEntriesReturnedField;

		// Token: 0x04005A3A RID: 23098
		private bool maxEntriesReturnedFieldSpecified;
	}
}
