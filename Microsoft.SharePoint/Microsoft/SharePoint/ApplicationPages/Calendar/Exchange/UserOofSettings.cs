using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E82 RID: 3714
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class UserOofSettings
	{
		// Token: 0x17002FB3 RID: 12211
		// (get) Token: 0x06009C70 RID: 40048 RVA: 0x0040B6F1 File Offset: 0x004098F1
		// (set) Token: 0x06009C71 RID: 40049 RVA: 0x0040B6F9 File Offset: 0x004098F9
		[XmlElement(Order = 0)]
		public OofState OofState
		{
			get
			{
				return this.oofStateField;
			}
			set
			{
				this.oofStateField = value;
			}
		}

		// Token: 0x17002FB4 RID: 12212
		// (get) Token: 0x06009C72 RID: 40050 RVA: 0x0040B702 File Offset: 0x00409902
		// (set) Token: 0x06009C73 RID: 40051 RVA: 0x0040B70A File Offset: 0x0040990A
		[XmlElement(Order = 1)]
		public ExternalAudience ExternalAudience
		{
			get
			{
				return this.externalAudienceField;
			}
			set
			{
				this.externalAudienceField = value;
			}
		}

		// Token: 0x17002FB5 RID: 12213
		// (get) Token: 0x06009C74 RID: 40052 RVA: 0x0040B713 File Offset: 0x00409913
		// (set) Token: 0x06009C75 RID: 40053 RVA: 0x0040B71B File Offset: 0x0040991B
		[XmlElement(Order = 2)]
		public Duration Duration
		{
			get
			{
				return this.durationField;
			}
			set
			{
				this.durationField = value;
			}
		}

		// Token: 0x17002FB6 RID: 12214
		// (get) Token: 0x06009C76 RID: 40054 RVA: 0x0040B724 File Offset: 0x00409924
		// (set) Token: 0x06009C77 RID: 40055 RVA: 0x0040B72C File Offset: 0x0040992C
		[XmlElement(Order = 3)]
		public ReplyBody InternalReply
		{
			get
			{
				return this.internalReplyField;
			}
			set
			{
				this.internalReplyField = value;
			}
		}

		// Token: 0x17002FB7 RID: 12215
		// (get) Token: 0x06009C78 RID: 40056 RVA: 0x0040B735 File Offset: 0x00409935
		// (set) Token: 0x06009C79 RID: 40057 RVA: 0x0040B73D File Offset: 0x0040993D
		[XmlElement(Order = 4)]
		public ReplyBody ExternalReply
		{
			get
			{
				return this.externalReplyField;
			}
			set
			{
				this.externalReplyField = value;
			}
		}

		// Token: 0x0400596D RID: 22893
		private OofState oofStateField;

		// Token: 0x0400596E RID: 22894
		private ExternalAudience externalAudienceField;

		// Token: 0x0400596F RID: 22895
		private Duration durationField;

		// Token: 0x04005970 RID: 22896
		private ReplyBody internalReplyField;

		// Token: 0x04005971 RID: 22897
		private ReplyBody externalReplyField;
	}
}
