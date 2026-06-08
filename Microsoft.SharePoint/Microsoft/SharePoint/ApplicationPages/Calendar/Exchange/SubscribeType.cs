using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EF1 RID: 3825
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SubscribeType : BaseRequestType
	{
		// Token: 0x1700305C RID: 12380
		// (get) Token: 0x06009E24 RID: 40484 RVA: 0x0040C53A File Offset: 0x0040A73A
		// (set) Token: 0x06009E25 RID: 40485 RVA: 0x0040C542 File Offset: 0x0040A742
		[XmlElement("PushSubscriptionRequest", typeof(PushSubscriptionRequestType), Order = 0)]
		[XmlElement("PullSubscriptionRequest", typeof(PullSubscriptionRequestType), Order = 0)]
		public BaseSubscriptionRequestType Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x04005A67 RID: 23143
		private BaseSubscriptionRequestType itemField;
	}
}
