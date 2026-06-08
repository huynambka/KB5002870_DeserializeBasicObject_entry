using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DBF RID: 3519
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlInclude(typeof(AlternateIdType))]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[XmlInclude(typeof(AlternatePublicFolderItemIdType))]
	[DebuggerStepThrough]
	[XmlInclude(typeof(AlternatePublicFolderIdType))]
	[Serializable]
	public abstract class AlternateIdBaseType
	{
		// Token: 0x17002D57 RID: 11607
		// (get) Token: 0x0600971B RID: 38683 RVA: 0x004089ED File Offset: 0x00406BED
		// (set) Token: 0x0600971C RID: 38684 RVA: 0x004089F5 File Offset: 0x00406BF5
		[XmlAttribute]
		public IdFormatType Format
		{
			get
			{
				return this.formatField;
			}
			set
			{
				this.formatField = value;
			}
		}

		// Token: 0x04005548 RID: 21832
		private IdFormatType formatField;
	}
}
