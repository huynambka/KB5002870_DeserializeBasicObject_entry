using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E85 RID: 3717
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class Duration
	{
		// Token: 0x17002FB8 RID: 12216
		// (get) Token: 0x06009C7B RID: 40059 RVA: 0x0040B74E File Offset: 0x0040994E
		// (set) Token: 0x06009C7C RID: 40060 RVA: 0x0040B756 File Offset: 0x00409956
		[XmlElement(Order = 0)]
		public DateTime StartTime
		{
			get
			{
				return this.startTimeField;
			}
			set
			{
				this.startTimeField = value;
			}
		}

		// Token: 0x17002FB9 RID: 12217
		// (get) Token: 0x06009C7D RID: 40061 RVA: 0x0040B75F File Offset: 0x0040995F
		// (set) Token: 0x06009C7E RID: 40062 RVA: 0x0040B767 File Offset: 0x00409967
		[XmlElement(Order = 1)]
		public DateTime EndTime
		{
			get
			{
				return this.endTimeField;
			}
			set
			{
				this.endTimeField = value;
			}
		}

		// Token: 0x0400597A RID: 22906
		private DateTime startTimeField;

		// Token: 0x0400597B RID: 22907
		private DateTime endTimeField;
	}
}
