using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A17 RID: 6679
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPDistributedCachedObjectsByTagsInRegion<T>
	{
		// Token: 0x1700530E RID: 21262
		// (get) Token: 0x06010CAB RID: 68779 RVA: 0x0067FCF1 File Offset: 0x0067DEF1
		// (set) Token: 0x06010CAC RID: 68780 RVA: 0x0067FCF9 File Offset: 0x0067DEF9
		internal string Identifier { get; set; }

		// Token: 0x1700530F RID: 21263
		// (get) Token: 0x06010CAD RID: 68781 RVA: 0x0067FD02 File Offset: 0x0067DF02
		// (set) Token: 0x06010CAE RID: 68782 RVA: 0x0067FD0A File Offset: 0x0067DF0A
		internal IEnumerable<KeyValuePair<string, T>> Results { get; set; }

		// Token: 0x17005310 RID: 21264
		// (get) Token: 0x06010CAF RID: 68783 RVA: 0x0067FD13 File Offset: 0x0067DF13
		// (set) Token: 0x06010CB0 RID: 68784 RVA: 0x0067FD1B File Offset: 0x0067DF1B
		internal string Region { get; set; }

		// Token: 0x17005311 RID: 21265
		// (get) Token: 0x06010CB1 RID: 68785 RVA: 0x0067FD24 File Offset: 0x0067DF24
		// (set) Token: 0x06010CB2 RID: 68786 RVA: 0x0067FD2C File Offset: 0x0067DF2C
		internal SPDistributedCacheException Exception { get; set; }
	}
}
