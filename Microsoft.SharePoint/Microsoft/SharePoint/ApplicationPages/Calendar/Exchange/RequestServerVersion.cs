using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F12 RID: 3858
	[XmlType(AnonymousType = true, Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class RequestServerVersion
	{
		// Token: 0x06009EB4 RID: 40628 RVA: 0x0040C9FD File Offset: 0x0040ABFD
		public RequestServerVersion()
		{
			this.versionField = ExchangeVersionType.Exchange2007_SP1;
		}

		// Token: 0x17003098 RID: 12440
		// (get) Token: 0x06009EB5 RID: 40629 RVA: 0x0040CA0C File Offset: 0x0040AC0C
		// (set) Token: 0x06009EB6 RID: 40630 RVA: 0x0040CA14 File Offset: 0x0040AC14
		[XmlAttribute]
		public ExchangeVersionType Version
		{
			get
			{
				return this.versionField;
			}
			set
			{
				this.versionField = value;
			}
		}

		// Token: 0x17003099 RID: 12441
		// (get) Token: 0x06009EB7 RID: 40631 RVA: 0x0040CA1D File Offset: 0x0040AC1D
		// (set) Token: 0x06009EB8 RID: 40632 RVA: 0x0040CA25 File Offset: 0x0040AC25
		[XmlAnyAttribute]
		public XmlAttribute[] AnyAttr
		{
			get
			{
				return this.anyAttrField;
			}
			set
			{
				this.anyAttrField = value;
			}
		}

		// Token: 0x04005AC8 RID: 23240
		private ExchangeVersionType versionField;

		// Token: 0x04005AC9 RID: 23241
		private XmlAttribute[] anyAttrField;
	}
}
