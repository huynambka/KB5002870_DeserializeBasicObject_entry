using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E7D RID: 3709
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class ConflictResultsType
	{
		// Token: 0x17002FA1 RID: 12193
		// (get) Token: 0x06009C47 RID: 40007 RVA: 0x0040B597 File Offset: 0x00409797
		// (set) Token: 0x06009C48 RID: 40008 RVA: 0x0040B59F File Offset: 0x0040979F
		[XmlElement(Order = 0)]
		public int Count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x0400595B RID: 22875
		private int countField;
	}
}
