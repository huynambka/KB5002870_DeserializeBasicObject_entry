using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E1C RID: 3612
	[DebuggerStepThrough]
	[XmlInclude(typeof(ReplyToItemType))]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlInclude(typeof(ForwardItemType))]
	[XmlInclude(typeof(CancelCalendarItemType))]
	[DesignerCategory("code")]
	[XmlInclude(typeof(ReplyAllToItemType))]
	[Serializable]
	public class SmartResponseType : SmartResponseBaseType
	{
		// Token: 0x17002EE2 RID: 12002
		// (get) Token: 0x06009A78 RID: 39544 RVA: 0x0040A660 File Offset: 0x00408860
		// (set) Token: 0x06009A79 RID: 39545 RVA: 0x0040A668 File Offset: 0x00408868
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

		// Token: 0x04005778 RID: 22392
		private BodyType newBodyContentField;
	}
}
