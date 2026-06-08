using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DE2 RID: 3554
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum DistinguishedFolderIdNameType
	{
		// Token: 0x04005619 RID: 22041
		calendar,
		// Token: 0x0400561A RID: 22042
		contacts,
		// Token: 0x0400561B RID: 22043
		deleteditems,
		// Token: 0x0400561C RID: 22044
		drafts,
		// Token: 0x0400561D RID: 22045
		inbox,
		// Token: 0x0400561E RID: 22046
		journal,
		// Token: 0x0400561F RID: 22047
		notes,
		// Token: 0x04005620 RID: 22048
		outbox,
		// Token: 0x04005621 RID: 22049
		sentitems,
		// Token: 0x04005622 RID: 22050
		tasks,
		// Token: 0x04005623 RID: 22051
		msgfolderroot,
		// Token: 0x04005624 RID: 22052
		publicfoldersroot,
		// Token: 0x04005625 RID: 22053
		root,
		// Token: 0x04005626 RID: 22054
		junkemail,
		// Token: 0x04005627 RID: 22055
		searchfolders,
		// Token: 0x04005628 RID: 22056
		voicemail
	}
}
