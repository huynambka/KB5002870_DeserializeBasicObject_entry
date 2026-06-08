using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DB3 RID: 3507
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class DelegateUserResponseMessageType : ResponseMessageType
	{
		// Token: 0x17002D3C RID: 11580
		// (get) Token: 0x060096DC RID: 38620 RVA: 0x004087DA File Offset: 0x004069DA
		// (set) Token: 0x060096DD RID: 38621 RVA: 0x004087E2 File Offset: 0x004069E2
		[XmlElement(Order = 0)]
		public DelegateUserType DelegateUser
		{
			get
			{
				return this.delegateUserField;
			}
			set
			{
				this.delegateUserField = value;
			}
		}

		// Token: 0x04005520 RID: 21792
		private DelegateUserType delegateUserField;
	}
}
