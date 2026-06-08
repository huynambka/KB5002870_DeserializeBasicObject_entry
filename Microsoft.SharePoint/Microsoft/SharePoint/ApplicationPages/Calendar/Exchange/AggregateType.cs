using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EC9 RID: 3785
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum AggregateType
	{
		// Token: 0x04005A1E RID: 23070
		Minimum,
		// Token: 0x04005A1F RID: 23071
		Maximum
	}
}
