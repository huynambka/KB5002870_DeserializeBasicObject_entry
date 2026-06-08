using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E54 RID: 3668
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum ContainmentModeType
	{
		// Token: 0x040058EC RID: 22764
		FullString,
		// Token: 0x040058ED RID: 22765
		Prefixed,
		// Token: 0x040058EE RID: 22766
		Substring,
		// Token: 0x040058EF RID: 22767
		PrefixOnWords,
		// Token: 0x040058F0 RID: 22768
		ExactPhrase
	}
}
