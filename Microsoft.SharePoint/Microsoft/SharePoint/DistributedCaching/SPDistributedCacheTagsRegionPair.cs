using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A16 RID: 6678
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPDistributedCacheTagsRegionPair
	{
		// Token: 0x06010CA1 RID: 68769 RVA: 0x0067FC88 File Offset: 0x0067DE88
		internal SPDistributedCacheTagsRegionPair()
		{
		}

		// Token: 0x06010CA2 RID: 68770 RVA: 0x0067FC90 File Offset: 0x0067DE90
		internal SPDistributedCacheTagsRegionPair(string identifier, string newRegion, IEnumerable<string> newTags)
		{
			this.Identifier = identifier;
			this.Region = newRegion;
			this.Tags = newTags;
		}

		// Token: 0x1700530A RID: 21258
		// (get) Token: 0x06010CA3 RID: 68771 RVA: 0x0067FCAD File Offset: 0x0067DEAD
		// (set) Token: 0x06010CA4 RID: 68772 RVA: 0x0067FCB5 File Offset: 0x0067DEB5
		internal string Identifier { get; set; }

		// Token: 0x1700530B RID: 21259
		// (get) Token: 0x06010CA5 RID: 68773 RVA: 0x0067FCBE File Offset: 0x0067DEBE
		// (set) Token: 0x06010CA6 RID: 68774 RVA: 0x0067FCC6 File Offset: 0x0067DEC6
		internal IEnumerable<string> Tags { get; set; }

		// Token: 0x1700530C RID: 21260
		// (get) Token: 0x06010CA7 RID: 68775 RVA: 0x0067FCCF File Offset: 0x0067DECF
		// (set) Token: 0x06010CA8 RID: 68776 RVA: 0x0067FCD7 File Offset: 0x0067DED7
		internal string Region { get; set; }

		// Token: 0x1700530D RID: 21261
		// (get) Token: 0x06010CA9 RID: 68777 RVA: 0x0067FCE0 File Offset: 0x0067DEE0
		// (set) Token: 0x06010CAA RID: 68778 RVA: 0x0067FCE8 File Offset: 0x0067DEE8
		internal string AugmentedRegion { get; set; }
	}
}
