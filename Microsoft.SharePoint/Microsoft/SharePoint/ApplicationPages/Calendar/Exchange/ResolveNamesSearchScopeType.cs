using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EF5 RID: 3829
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum ResolveNamesSearchScopeType
	{
		// Token: 0x04005A70 RID: 23152
		ActiveDirectory,
		// Token: 0x04005A71 RID: 23153
		ActiveDirectoryContacts,
		// Token: 0x04005A72 RID: 23154
		Contacts,
		// Token: 0x04005A73 RID: 23155
		ContactsActiveDirectory
	}
}
