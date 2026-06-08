using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E4C RID: 3660
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class SearchFolderType : FolderType
	{
		// Token: 0x17002F41 RID: 12097
		// (get) Token: 0x06009B5B RID: 39771 RVA: 0x0040ADD7 File Offset: 0x00408FD7
		// (set) Token: 0x06009B5C RID: 39772 RVA: 0x0040ADDF File Offset: 0x00408FDF
		[XmlElement(Order = 0)]
		public SearchParametersType SearchParameters
		{
			get
			{
				return this.searchParametersField;
			}
			set
			{
				this.searchParametersField = value;
			}
		}

		// Token: 0x040058DD RID: 22749
		private SearchParametersType searchParametersField;
	}
}
