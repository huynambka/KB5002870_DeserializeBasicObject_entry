using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E58 RID: 3672
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class ExcludesValueType
	{
		// Token: 0x17002F52 RID: 12114
		// (get) Token: 0x06009B87 RID: 39815 RVA: 0x0040AF48 File Offset: 0x00409148
		// (set) Token: 0x06009B88 RID: 39816 RVA: 0x0040AF50 File Offset: 0x00409150
		[XmlAttribute]
		public string Value
		{
			get
			{
				return this.valueField;
			}
			set
			{
				this.valueField = value;
			}
		}

		// Token: 0x040058FD RID: 22781
		private string valueField;
	}
}
