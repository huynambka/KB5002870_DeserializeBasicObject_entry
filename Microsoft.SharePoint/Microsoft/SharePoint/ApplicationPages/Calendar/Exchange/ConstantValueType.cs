using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E53 RID: 3667
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class ConstantValueType
	{
		// Token: 0x17002F4E RID: 12110
		// (get) Token: 0x06009B7C RID: 39804 RVA: 0x0040AEEC File Offset: 0x004090EC
		// (set) Token: 0x06009B7D RID: 39805 RVA: 0x0040AEF4 File Offset: 0x004090F4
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

		// Token: 0x040058EA RID: 22762
		private string valueField;
	}
}
