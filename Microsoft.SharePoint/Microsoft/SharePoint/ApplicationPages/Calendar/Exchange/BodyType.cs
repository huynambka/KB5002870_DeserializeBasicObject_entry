using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DE4 RID: 3556
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class BodyType
	{
		// Token: 0x17002E08 RID: 11784
		// (get) Token: 0x0600989B RID: 39067 RVA: 0x0040969E File Offset: 0x0040789E
		// (set) Token: 0x0600989C RID: 39068 RVA: 0x004096A6 File Offset: 0x004078A6
		[XmlAttribute("BodyType")]
		public BodyTypeType BodyType1
		{
			get
			{
				return this.bodyType1Field;
			}
			set
			{
				this.bodyType1Field = value;
			}
		}

		// Token: 0x17002E09 RID: 11785
		// (get) Token: 0x0600989D RID: 39069 RVA: 0x004096AF File Offset: 0x004078AF
		// (set) Token: 0x0600989E RID: 39070 RVA: 0x004096B7 File Offset: 0x004078B7
		[XmlText]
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

		// Token: 0x0400562E RID: 22062
		private BodyTypeType bodyType1Field;

		// Token: 0x0400562F RID: 22063
		private string valueField;
	}
}
