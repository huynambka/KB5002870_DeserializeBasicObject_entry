using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012DD RID: 4829
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPChangeFileFragment : SPChange
	{
		// Token: 0x0600BE7F RID: 48767 RVA: 0x004D1275 File Offset: 0x004CF475
		internal SPChangeFileFragment(SPChangeCollection changes, ArrayList rows, int rowIndex)
			: base(changes, rows, rowIndex)
		{
		}

		// Token: 0x17003926 RID: 14630
		// (get) Token: 0x0600BE80 RID: 48768 RVA: 0x004D1280 File Offset: 0x004CF480
		public Guid WebId
		{
			get
			{
				return base.InternalWebId;
			}
		}

		// Token: 0x17003927 RID: 14631
		// (get) Token: 0x0600BE81 RID: 48769 RVA: 0x004D1288 File Offset: 0x004CF488
		public Guid ListId
		{
			get
			{
				return base.InternalListId;
			}
		}

		// Token: 0x17003928 RID: 14632
		// (get) Token: 0x0600BE82 RID: 48770 RVA: 0x004D1290 File Offset: 0x004CF490
		public Guid DocId
		{
			get
			{
				return base.InternalUniqueId;
			}
		}

		// Token: 0x17003929 RID: 14633
		// (get) Token: 0x0600BE83 RID: 48771 RVA: 0x004D1298 File Offset: 0x004CF498
		[PoundPercentUnsafe(ID = "9494d2c0-5be8-4d41-ad9a-11f2f638cc95", AlternateNotImplemented = true)]
		internal string ServerRelativeUrl
		{
			get
			{
				return "/" + base.InternalUrl;
			}
		}
	}
}
