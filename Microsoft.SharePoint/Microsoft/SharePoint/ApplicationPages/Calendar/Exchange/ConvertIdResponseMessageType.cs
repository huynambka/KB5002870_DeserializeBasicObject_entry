using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DBE RID: 3518
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class ConvertIdResponseMessageType : ResponseMessageType
	{
		// Token: 0x17002D56 RID: 11606
		// (get) Token: 0x06009718 RID: 38680 RVA: 0x004089D4 File Offset: 0x00406BD4
		// (set) Token: 0x06009719 RID: 38681 RVA: 0x004089DC File Offset: 0x00406BDC
		[XmlElement(Order = 0)]
		public AlternateIdBaseType AlternateId
		{
			get
			{
				return this.alternateIdField;
			}
			set
			{
				this.alternateIdField = value;
			}
		}

		// Token: 0x04005547 RID: 21831
		private AlternateIdBaseType alternateIdField;
	}
}
