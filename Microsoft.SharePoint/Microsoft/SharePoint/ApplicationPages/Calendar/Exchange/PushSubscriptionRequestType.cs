using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EC3 RID: 3779
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class PushSubscriptionRequestType : BaseSubscriptionRequestType
	{
		// Token: 0x17003013 RID: 12307
		// (get) Token: 0x06009D6A RID: 40298 RVA: 0x0040BF21 File Offset: 0x0040A121
		// (set) Token: 0x06009D6B RID: 40299 RVA: 0x0040BF29 File Offset: 0x0040A129
		[XmlElement(Order = 0)]
		public int StatusFrequency
		{
			get
			{
				return this.statusFrequencyField;
			}
			set
			{
				this.statusFrequencyField = value;
			}
		}

		// Token: 0x17003014 RID: 12308
		// (get) Token: 0x06009D6C RID: 40300 RVA: 0x0040BF32 File Offset: 0x0040A132
		// (set) Token: 0x06009D6D RID: 40301 RVA: 0x0040BF3A File Offset: 0x0040A13A
		[XmlElement(Order = 1)]
		public string URL
		{
			get
			{
				return this.uRLField;
			}
			set
			{
				this.uRLField = value;
			}
		}

		// Token: 0x04005A0B RID: 23051
		private int statusFrequencyField;

		// Token: 0x04005A0C RID: 23052
		private string uRLField;
	}
}
