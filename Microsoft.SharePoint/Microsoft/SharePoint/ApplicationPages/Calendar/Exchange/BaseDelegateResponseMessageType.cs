using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DB2 RID: 3506
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlInclude(typeof(RemoveDelegateResponseMessageType))]
	[XmlInclude(typeof(AddDelegateResponseMessageType))]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[XmlInclude(typeof(GetDelegateResponseMessageType))]
	[XmlInclude(typeof(UpdateDelegateResponseMessageType))]
	[Serializable]
	public abstract class BaseDelegateResponseMessageType : ResponseMessageType
	{
		// Token: 0x17002D3B RID: 11579
		// (get) Token: 0x060096D9 RID: 38617 RVA: 0x004087C1 File Offset: 0x004069C1
		// (set) Token: 0x060096DA RID: 38618 RVA: 0x004087C9 File Offset: 0x004069C9
		[XmlArray(Order = 0)]
		[XmlArrayItem(IsNullable = false)]
		public DelegateUserResponseMessageType[] ResponseMessages
		{
			get
			{
				return this.responseMessagesField;
			}
			set
			{
				this.responseMessagesField = value;
			}
		}

		// Token: 0x0400551F RID: 21791
		private DelegateUserResponseMessageType[] responseMessagesField;
	}
}
