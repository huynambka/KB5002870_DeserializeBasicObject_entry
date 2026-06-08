using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E6E RID: 3694
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class SubscribeResponseMessageType : ResponseMessageType
	{
		// Token: 0x17002F67 RID: 12135
		// (get) Token: 0x06009BC4 RID: 39876 RVA: 0x0040B145 File Offset: 0x00409345
		// (set) Token: 0x06009BC5 RID: 39877 RVA: 0x0040B14D File Offset: 0x0040934D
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

		// Token: 0x17002F68 RID: 12136
		// (get) Token: 0x06009BC6 RID: 39878 RVA: 0x0040B156 File Offset: 0x00409356
		// (set) Token: 0x06009BC7 RID: 39879 RVA: 0x0040B15E File Offset: 0x0040935E
		[XmlElement(Order = 1)]
		public string Watermark
		{
			get
			{
				return this.watermarkField;
			}
			set
			{
				this.watermarkField = value;
			}
		}

		// Token: 0x04005921 RID: 22817
		private string subscriptionIdField;

		// Token: 0x04005922 RID: 22818
		private string watermarkField;
	}
}
