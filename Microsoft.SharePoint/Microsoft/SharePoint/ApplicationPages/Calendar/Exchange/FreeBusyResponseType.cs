using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E98 RID: 3736
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[Serializable]
	public class FreeBusyResponseType
	{
		// Token: 0x17002FE8 RID: 12264
		// (get) Token: 0x06009CEC RID: 40172 RVA: 0x0040BB06 File Offset: 0x00409D06
		// (set) Token: 0x06009CED RID: 40173 RVA: 0x0040BB0E File Offset: 0x00409D0E
		[XmlElement(Order = 0)]
		public ResponseMessageType ResponseMessage
		{
			get
			{
				return this.responseMessageField;
			}
			set
			{
				this.responseMessageField = value;
			}
		}

		// Token: 0x17002FE9 RID: 12265
		// (get) Token: 0x06009CEE RID: 40174 RVA: 0x0040BB17 File Offset: 0x00409D17
		// (set) Token: 0x06009CEF RID: 40175 RVA: 0x0040BB1F File Offset: 0x00409D1F
		[XmlElement(Order = 1)]
		public FreeBusyView FreeBusyView
		{
			get
			{
				return this.freeBusyViewField;
			}
			set
			{
				this.freeBusyViewField = value;
			}
		}

		// Token: 0x040059B6 RID: 22966
		private ResponseMessageType responseMessageField;

		// Token: 0x040059B7 RID: 22967
		private FreeBusyView freeBusyViewField;
	}
}
