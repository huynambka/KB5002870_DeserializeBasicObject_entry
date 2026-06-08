using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EEF RID: 3823
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[Serializable]
	public class GetEventsType : BaseRequestType
	{
		// Token: 0x17003059 RID: 12377
		// (get) Token: 0x06009E1C RID: 40476 RVA: 0x0040C4F7 File Offset: 0x0040A6F7
		// (set) Token: 0x06009E1D RID: 40477 RVA: 0x0040C4FF File Offset: 0x0040A6FF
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

		// Token: 0x1700305A RID: 12378
		// (get) Token: 0x06009E1E RID: 40478 RVA: 0x0040C508 File Offset: 0x0040A708
		// (set) Token: 0x06009E1F RID: 40479 RVA: 0x0040C510 File Offset: 0x0040A710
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

		// Token: 0x04005A64 RID: 23140
		private string subscriptionIdField;

		// Token: 0x04005A65 RID: 23141
		private string watermarkField;
	}
}
