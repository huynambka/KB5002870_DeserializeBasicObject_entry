using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EC2 RID: 3778
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class PullSubscriptionRequestType : BaseSubscriptionRequestType
	{
		// Token: 0x17003012 RID: 12306
		// (get) Token: 0x06009D67 RID: 40295 RVA: 0x0040BF08 File Offset: 0x0040A108
		// (set) Token: 0x06009D68 RID: 40296 RVA: 0x0040BF10 File Offset: 0x0040A110
		[XmlElement(Order = 0)]
		public int Timeout
		{
			get
			{
				return this.timeoutField;
			}
			set
			{
				this.timeoutField = value;
			}
		}

		// Token: 0x04005A0A RID: 23050
		private int timeoutField;
	}
}
