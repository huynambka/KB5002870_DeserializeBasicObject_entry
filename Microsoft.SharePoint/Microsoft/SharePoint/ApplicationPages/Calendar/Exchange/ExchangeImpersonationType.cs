using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DAB RID: 3499
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class ExchangeImpersonationType
	{
		// Token: 0x17002D2E RID: 11566
		// (get) Token: 0x060096BA RID: 38586 RVA: 0x004086BC File Offset: 0x004068BC
		// (set) Token: 0x060096BB RID: 38587 RVA: 0x004086C4 File Offset: 0x004068C4
		[XmlElement(Order = 0)]
		public ConnectingSIDType ConnectingSID
		{
			get
			{
				return this.connectingSIDField;
			}
			set
			{
				this.connectingSIDField = value;
			}
		}

		// Token: 0x040053D2 RID: 21458
		private ConnectingSIDType connectingSIDField;
	}
}
