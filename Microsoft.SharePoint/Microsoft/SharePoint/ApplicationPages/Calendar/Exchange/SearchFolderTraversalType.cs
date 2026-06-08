using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E63 RID: 3683
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum SearchFolderTraversalType
	{
		// Token: 0x04005903 RID: 22787
		Shallow,
		// Token: 0x04005904 RID: 22788
		Deep
	}
}
