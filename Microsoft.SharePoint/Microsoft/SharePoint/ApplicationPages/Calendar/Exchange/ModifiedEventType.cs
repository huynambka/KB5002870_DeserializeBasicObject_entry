using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E6B RID: 3691
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class ModifiedEventType : BaseObjectChangedEventType
	{
		// Token: 0x17002F64 RID: 12132
		// (get) Token: 0x06009BBC RID: 39868 RVA: 0x0040B102 File Offset: 0x00409302
		// (set) Token: 0x06009BBD RID: 39869 RVA: 0x0040B10A File Offset: 0x0040930A
		[XmlElement(Order = 0)]
		public int UnreadCount
		{
			get
			{
				return this.unreadCountField;
			}
			set
			{
				this.unreadCountField = value;
			}
		}

		// Token: 0x17002F65 RID: 12133
		// (get) Token: 0x06009BBE RID: 39870 RVA: 0x0040B113 File Offset: 0x00409313
		// (set) Token: 0x06009BBF RID: 39871 RVA: 0x0040B11B File Offset: 0x0040931B
		[XmlIgnore]
		public bool UnreadCountSpecified
		{
			get
			{
				return this.unreadCountFieldSpecified;
			}
			set
			{
				this.unreadCountFieldSpecified = value;
			}
		}

		// Token: 0x04005916 RID: 22806
		private int unreadCountField;

		// Token: 0x04005917 RID: 22807
		private bool unreadCountFieldSpecified;
	}
}
