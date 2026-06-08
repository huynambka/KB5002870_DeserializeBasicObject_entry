using System;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x02000B66 RID: 2918
	internal enum SPAclRightsMask : ulong
	{
		// Token: 0x04004605 RID: 17925
		None,
		// Token: 0x04004606 RID: 17926
		FullControl = 18446744073709551615UL,
		// Token: 0x04004607 RID: 17927
		ChangePermissions = 9223372036854775808UL,
		// Token: 0x04004608 RID: 17928
		AllReservedRights = 17293822569102704640UL,
		// Token: 0x04004609 RID: 17929
		StandardRead = 72057594037927936UL,
		// Token: 0x0400460A RID: 17930
		StandardWrite = 144115188075855872UL,
		// Token: 0x0400460B RID: 17931
		StandardExecute = 288230376151711744UL,
		// Token: 0x0400460C RID: 17932
		StandardDelete = 576460752303423488UL,
		// Token: 0x0400460D RID: 17933
		AllStandardRights = 1080863910568919040UL,
		// Token: 0x0400460E RID: 17934
		AllSpecificRights = 72057594037927935UL
	}
}
