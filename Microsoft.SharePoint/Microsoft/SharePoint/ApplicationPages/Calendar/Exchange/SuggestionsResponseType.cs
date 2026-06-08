using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E8F RID: 3727
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class SuggestionsResponseType
	{
		// Token: 0x17002FC8 RID: 12232
		// (get) Token: 0x06009CA4 RID: 40100 RVA: 0x0040B8A6 File Offset: 0x00409AA6
		// (set) Token: 0x06009CA5 RID: 40101 RVA: 0x0040B8AE File Offset: 0x00409AAE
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

		// Token: 0x17002FC9 RID: 12233
		// (get) Token: 0x06009CA6 RID: 40102 RVA: 0x0040B8B7 File Offset: 0x00409AB7
		// (set) Token: 0x06009CA7 RID: 40103 RVA: 0x0040B8BF File Offset: 0x00409ABF
		[XmlArrayItem(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 1)]
		public SuggestionDayResult[] SuggestionDayResultArray
		{
			get
			{
				return this.suggestionDayResultArrayField;
			}
			set
			{
				this.suggestionDayResultArrayField = value;
			}
		}

		// Token: 0x0400598F RID: 22927
		private ResponseMessageType responseMessageField;

		// Token: 0x04005990 RID: 22928
		private SuggestionDayResult[] suggestionDayResultArrayField;
	}
}
