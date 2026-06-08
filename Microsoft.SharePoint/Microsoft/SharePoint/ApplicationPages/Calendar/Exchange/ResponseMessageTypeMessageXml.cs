using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DB0 RID: 3504
	[DesignerCategory("code")]
	[XmlType(AnonymousType = true, Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class ResponseMessageTypeMessageXml
	{
		// Token: 0x17002D3A RID: 11578
		// (get) Token: 0x060096D6 RID: 38614 RVA: 0x004087A8 File Offset: 0x004069A8
		// (set) Token: 0x060096D7 RID: 38615 RVA: 0x004087B0 File Offset: 0x004069B0
		[XmlAnyElement(Order = 0)]
		public XmlElement[] Any
		{
			get
			{
				return this.anyField;
			}
			set
			{
				this.anyField = value;
			}
		}

		// Token: 0x0400551A RID: 21786
		private XmlElement[] anyField;
	}
}
