using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EDC RID: 3804
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class ContactsViewType : BasePagingType
	{
		// Token: 0x17003033 RID: 12339
		// (get) Token: 0x06009DBE RID: 40382 RVA: 0x0040C1E1 File Offset: 0x0040A3E1
		// (set) Token: 0x06009DBF RID: 40383 RVA: 0x0040C1E9 File Offset: 0x0040A3E9
		[XmlAttribute]
		public string InitialName
		{
			get
			{
				return this.initialNameField;
			}
			set
			{
				this.initialNameField = value;
			}
		}

		// Token: 0x17003034 RID: 12340
		// (get) Token: 0x06009DC0 RID: 40384 RVA: 0x0040C1F2 File Offset: 0x0040A3F2
		// (set) Token: 0x06009DC1 RID: 40385 RVA: 0x0040C1FA File Offset: 0x0040A3FA
		[XmlAttribute]
		public string FinalName
		{
			get
			{
				return this.finalNameField;
			}
			set
			{
				this.finalNameField = value;
			}
		}

		// Token: 0x04005A3B RID: 23099
		private string initialNameField;

		// Token: 0x04005A3C RID: 23100
		private string finalNameField;
	}
}
