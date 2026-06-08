using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EE7 RID: 3815
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class AddDelegateType : BaseDelegateType
	{
		// Token: 0x17003043 RID: 12355
		// (get) Token: 0x06009DE8 RID: 40424 RVA: 0x0040C341 File Offset: 0x0040A541
		// (set) Token: 0x06009DE9 RID: 40425 RVA: 0x0040C349 File Offset: 0x0040A549
		[XmlArrayItem("DelegateUser", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 0)]
		public DelegateUserType[] DelegateUsers
		{
			get
			{
				return this.delegateUsersField;
			}
			set
			{
				this.delegateUsersField = value;
			}
		}

		// Token: 0x17003044 RID: 12356
		// (get) Token: 0x06009DEA RID: 40426 RVA: 0x0040C352 File Offset: 0x0040A552
		// (set) Token: 0x06009DEB RID: 40427 RVA: 0x0040C35A File Offset: 0x0040A55A
		[XmlElement(Order = 1)]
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

		// Token: 0x17003045 RID: 12357
		// (get) Token: 0x06009DEC RID: 40428 RVA: 0x0040C363 File Offset: 0x0040A563
		// (set) Token: 0x06009DED RID: 40429 RVA: 0x0040C36B File Offset: 0x0040A56B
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

		// Token: 0x04005A4E RID: 23118
		private DelegateUserType[] delegateUsersField;

		// Token: 0x04005A4F RID: 23119
		private DeliverMeetingRequestsType deliverMeetingRequestsField;

		// Token: 0x04005A50 RID: 23120
		private bool deliverMeetingRequestsFieldSpecified;
	}
}
