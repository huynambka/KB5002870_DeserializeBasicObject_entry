using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DAD RID: 3501
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[Serializable]
	public class SetUserOofSettingsResponse
	{
		// Token: 0x17002D32 RID: 11570
		// (get) Token: 0x060096C4 RID: 38596 RVA: 0x00408710 File Offset: 0x00406910
		// (set) Token: 0x060096C5 RID: 38597 RVA: 0x00408718 File Offset: 0x00406918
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

		// Token: 0x040053D6 RID: 21462
		private ResponseMessageType responseMessageField;
	}
}
