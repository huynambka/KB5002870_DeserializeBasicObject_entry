using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EEC RID: 3820
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class GetUserAvailabilityRequestType : BaseRequestType
	{
		// Token: 0x1700304D RID: 12365
		// (get) Token: 0x06009E01 RID: 40449 RVA: 0x0040C413 File Offset: 0x0040A613
		// (set) Token: 0x06009E02 RID: 40450 RVA: 0x0040C41B File Offset: 0x0040A61B
		[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", Order = 0)]
		public SerializableTimeZone TimeZone
		{
			get
			{
				return this.timeZoneField;
			}
			set
			{
				this.timeZoneField = value;
			}
		}

		// Token: 0x1700304E RID: 12366
		// (get) Token: 0x06009E03 RID: 40451 RVA: 0x0040C424 File Offset: 0x0040A624
		// (set) Token: 0x06009E04 RID: 40452 RVA: 0x0040C42C File Offset: 0x0040A62C
		[XmlArray(Order = 1)]
		[XmlArrayItem(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public MailboxData[] MailboxDataArray
		{
			get
			{
				return this.mailboxDataArrayField;
			}
			set
			{
				this.mailboxDataArrayField = value;
			}
		}

		// Token: 0x1700304F RID: 12367
		// (get) Token: 0x06009E05 RID: 40453 RVA: 0x0040C435 File Offset: 0x0040A635
		// (set) Token: 0x06009E06 RID: 40454 RVA: 0x0040C43D File Offset: 0x0040A63D
		[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", Order = 2)]
		public FreeBusyViewOptionsType FreeBusyViewOptions
		{
			get
			{
				return this.freeBusyViewOptionsField;
			}
			set
			{
				this.freeBusyViewOptionsField = value;
			}
		}

		// Token: 0x17003050 RID: 12368
		// (get) Token: 0x06009E07 RID: 40455 RVA: 0x0040C446 File Offset: 0x0040A646
		// (set) Token: 0x06009E08 RID: 40456 RVA: 0x0040C44E File Offset: 0x0040A64E
		[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", Order = 3)]
		public SuggestionsViewOptionsType SuggestionsViewOptions
		{
			get
			{
				return this.suggestionsViewOptionsField;
			}
			set
			{
				this.suggestionsViewOptionsField = value;
			}
		}

		// Token: 0x04005A58 RID: 23128
		private SerializableTimeZone timeZoneField;

		// Token: 0x04005A59 RID: 23129
		private MailboxData[] mailboxDataArrayField;

		// Token: 0x04005A5A RID: 23130
		private FreeBusyViewOptionsType freeBusyViewOptionsField;

		// Token: 0x04005A5B RID: 23131
		private SuggestionsViewOptionsType suggestionsViewOptionsField;
	}
}
