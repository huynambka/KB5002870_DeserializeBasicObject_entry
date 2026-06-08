using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E40 RID: 3648
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class CalendarPermissionType : BasePermissionType
	{
		// Token: 0x17002F24 RID: 12068
		// (get) Token: 0x06009B1A RID: 39706 RVA: 0x0040ABB2 File Offset: 0x00408DB2
		// (set) Token: 0x06009B1B RID: 39707 RVA: 0x0040ABBA File Offset: 0x00408DBA
		[XmlElement(Order = 0)]
		public CalendarPermissionReadAccessType ReadItems
		{
			get
			{
				return this.readItemsField;
			}
			set
			{
				this.readItemsField = value;
			}
		}

		// Token: 0x17002F25 RID: 12069
		// (get) Token: 0x06009B1C RID: 39708 RVA: 0x0040ABC3 File Offset: 0x00408DC3
		// (set) Token: 0x06009B1D RID: 39709 RVA: 0x0040ABCB File Offset: 0x00408DCB
		[XmlIgnore]
		public bool ReadItemsSpecified
		{
			get
			{
				return this.readItemsFieldSpecified;
			}
			set
			{
				this.readItemsFieldSpecified = value;
			}
		}

		// Token: 0x17002F26 RID: 12070
		// (get) Token: 0x06009B1E RID: 39710 RVA: 0x0040ABD4 File Offset: 0x00408DD4
		// (set) Token: 0x06009B1F RID: 39711 RVA: 0x0040ABDC File Offset: 0x00408DDC
		[XmlElement(Order = 1)]
		public CalendarPermissionLevelType CalendarPermissionLevel
		{
			get
			{
				return this.calendarPermissionLevelField;
			}
			set
			{
				this.calendarPermissionLevelField = value;
			}
		}

		// Token: 0x0400589C RID: 22684
		private CalendarPermissionReadAccessType readItemsField;

		// Token: 0x0400589D RID: 22685
		private bool readItemsFieldSpecified;

		// Token: 0x0400589E RID: 22686
		private CalendarPermissionLevelType calendarPermissionLevelField;
	}
}
