using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EE5 RID: 3813
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[Serializable]
	public class UpdateDelegateType : BaseDelegateType
	{
		// Token: 0x1700303F RID: 12351
		// (get) Token: 0x06009DDE RID: 40414 RVA: 0x0040C2ED File Offset: 0x0040A4ED
		// (set) Token: 0x06009DDF RID: 40415 RVA: 0x0040C2F5 File Offset: 0x0040A4F5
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

		// Token: 0x17003040 RID: 12352
		// (get) Token: 0x06009DE0 RID: 40416 RVA: 0x0040C2FE File Offset: 0x0040A4FE
		// (set) Token: 0x06009DE1 RID: 40417 RVA: 0x0040C306 File Offset: 0x0040A506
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

		// Token: 0x17003041 RID: 12353
		// (get) Token: 0x06009DE2 RID: 40418 RVA: 0x0040C30F File Offset: 0x0040A50F
		// (set) Token: 0x06009DE3 RID: 40419 RVA: 0x0040C317 File Offset: 0x0040A517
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

		// Token: 0x04005A4A RID: 23114
		private DelegateUserType[] delegateUsersField;

		// Token: 0x04005A4B RID: 23115
		private DeliverMeetingRequestsType deliverMeetingRequestsField;

		// Token: 0x04005A4C RID: 23116
		private bool deliverMeetingRequestsFieldSpecified;
	}
}
