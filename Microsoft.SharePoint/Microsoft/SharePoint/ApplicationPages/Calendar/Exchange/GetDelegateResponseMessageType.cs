using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DBC RID: 3516
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class GetDelegateResponseMessageType : BaseDelegateResponseMessageType
	{
		// Token: 0x17002D54 RID: 11604
		// (get) Token: 0x06009713 RID: 38675 RVA: 0x004089AA File Offset: 0x00406BAA
		// (set) Token: 0x06009714 RID: 38676 RVA: 0x004089B2 File Offset: 0x00406BB2
		[XmlElement(Order = 0)]
		public DeliverMeetingRequestsType DeliverMeetingRequests
		{
			get
			{
				return this.deliverMeetingRequestsField;
			}
			set
			{
				this.deliverMeetingRequestsField = value;
			}
		}

		// Token: 0x17002D55 RID: 11605
		// (get) Token: 0x06009715 RID: 38677 RVA: 0x004089BB File Offset: 0x00406BBB
		// (set) Token: 0x06009716 RID: 38678 RVA: 0x004089C3 File Offset: 0x00406BC3
		[XmlIgnore]
		public bool DeliverMeetingRequestsSpecified
		{
			get
			{
				return this.deliverMeetingRequestsFieldSpecified;
			}
			set
			{
				this.deliverMeetingRequestsFieldSpecified = value;
			}
		}

		// Token: 0x04005541 RID: 21825
		private DeliverMeetingRequestsType deliverMeetingRequestsField;

		// Token: 0x04005542 RID: 21826
		private bool deliverMeetingRequestsFieldSpecified;
	}
}
