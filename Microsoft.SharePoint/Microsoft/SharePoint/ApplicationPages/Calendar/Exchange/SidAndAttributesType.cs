using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E9A RID: 3738
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[Serializable]
	public class SidAndAttributesType
	{
		// Token: 0x17002FEC RID: 12268
		// (get) Token: 0x06009CF6 RID: 40182 RVA: 0x0040BB5A File Offset: 0x00409D5A
		// (set) Token: 0x06009CF7 RID: 40183 RVA: 0x0040BB62 File Offset: 0x00409D62
		[XmlElement(Order = 0)]
		public string SecurityIdentifier
		{
			get
			{
				return this.securityIdentifierField;
			}
			set
			{
				this.securityIdentifierField = value;
			}
		}

		// Token: 0x17002FED RID: 12269
		// (get) Token: 0x06009CF8 RID: 40184 RVA: 0x0040BB6B File Offset: 0x00409D6B
		// (set) Token: 0x06009CF9 RID: 40185 RVA: 0x0040BB73 File Offset: 0x00409D73
		[XmlAttribute]
		public uint Attributes
		{
			get
			{
				return this.attributesField;
			}
			set
			{
				this.attributesField = value;
			}
		}

		// Token: 0x040059BA RID: 22970
		private string securityIdentifierField;

		// Token: 0x040059BB RID: 22971
		private uint attributesField;
	}
}
