using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E23 RID: 3619
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class PostReplyItemType : PostReplyItemBaseType
	{
		// Token: 0x17002EE3 RID: 12003
		// (get) Token: 0x06009A81 RID: 39553 RVA: 0x0040A6A9 File Offset: 0x004088A9
		// (set) Token: 0x06009A82 RID: 39554 RVA: 0x0040A6B1 File Offset: 0x004088B1
		[XmlElement(Order = 0)]
		public BodyType NewBodyContent
		{
			get
			{
				return this.newBodyContentField;
			}
			set
			{
				this.newBodyContentField = value;
			}
		}

		// Token: 0x04005779 RID: 22393
		private BodyType newBodyContentField;
	}
}
