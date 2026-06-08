using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EF0 RID: 3824
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class UnsubscribeType : BaseRequestType
	{
		// Token: 0x1700305B RID: 12379
		// (get) Token: 0x06009E21 RID: 40481 RVA: 0x0040C521 File Offset: 0x0040A721
		// (set) Token: 0x06009E22 RID: 40482 RVA: 0x0040C529 File Offset: 0x0040A729
		[XmlElement(Order = 0)]
		public string SubscriptionId
		{
			get
			{
				return this.subscriptionIdField;
			}
			set
			{
				this.subscriptionIdField = value;
			}
		}

		// Token: 0x04005A66 RID: 23142
		private string subscriptionIdField;
	}
}
