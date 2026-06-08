using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E7C RID: 3708
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class UpdateItemResponseMessageType : ItemInfoResponseMessageType
	{
		// Token: 0x17002FA0 RID: 12192
		// (get) Token: 0x06009C44 RID: 40004 RVA: 0x0040B57E File Offset: 0x0040977E
		// (set) Token: 0x06009C45 RID: 40005 RVA: 0x0040B586 File Offset: 0x00409786
		[XmlElement(Order = 0)]
		public ConflictResultsType ConflictResults
		{
			get
			{
				return this.conflictResultsField;
			}
			set
			{
				this.conflictResultsField = value;
			}
		}

		// Token: 0x0400595A RID: 22874
		private ConflictResultsType conflictResultsField;
	}
}
