using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E99 RID: 3737
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[Serializable]
	public class GetUserAvailabilityResponseType
	{
		// Token: 0x17002FEA RID: 12266
		// (get) Token: 0x06009CF1 RID: 40177 RVA: 0x0040BB30 File Offset: 0x00409D30
		// (set) Token: 0x06009CF2 RID: 40178 RVA: 0x0040BB38 File Offset: 0x00409D38
		[XmlArray(Order = 0)]
		[XmlArrayItem("FreeBusyResponse", IsNullable = false)]
		public FreeBusyResponseType[] FreeBusyResponseArray
		{
			get
			{
				return this.freeBusyResponseArrayField;
			}
			set
			{
				this.freeBusyResponseArrayField = value;
			}
		}

		// Token: 0x17002FEB RID: 12267
		// (get) Token: 0x06009CF3 RID: 40179 RVA: 0x0040BB41 File Offset: 0x00409D41
		// (set) Token: 0x06009CF4 RID: 40180 RVA: 0x0040BB49 File Offset: 0x00409D49
		[XmlElement(Order = 1)]
		public SuggestionsResponseType SuggestionsResponse
		{
			get
			{
				return this.suggestionsResponseField;
			}
			set
			{
				this.suggestionsResponseField = value;
			}
		}

		// Token: 0x040059B8 RID: 22968
		private FreeBusyResponseType[] freeBusyResponseArrayField;

		// Token: 0x040059B9 RID: 22969
		private SuggestionsResponseType suggestionsResponseField;
	}
}
