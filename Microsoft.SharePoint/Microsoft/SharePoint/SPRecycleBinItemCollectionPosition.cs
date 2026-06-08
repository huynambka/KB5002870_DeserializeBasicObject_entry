using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020015DE RID: 5598
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRecycleBinItemCollectionPosition
	{
		// Token: 0x170045A1 RID: 17825
		// (get) Token: 0x0600E431 RID: 58417 RVA: 0x0059C3AE File Offset: 0x0059A5AE
		public static SPRecycleBinItemCollectionPosition FirstPage
		{
			get
			{
				return SPRecycleBinItemCollectionPosition.m_FirstPage;
			}
		}

		// Token: 0x0600E432 RID: 58418 RVA: 0x0059C3B5 File Offset: 0x0059A5B5
		public SPRecycleBinItemCollectionPosition(string pagingInfo)
		{
			this.m_pagingInfo = pagingInfo;
		}

		// Token: 0x170045A2 RID: 17826
		// (get) Token: 0x0600E433 RID: 58419 RVA: 0x0059C3C4 File Offset: 0x0059A5C4
		public string PagingInfo
		{
			get
			{
				return this.m_pagingInfo;
			}
		}

		// Token: 0x04008FC7 RID: 36807
		private static SPRecycleBinItemCollectionPosition m_FirstPage = new SPRecycleBinItemCollectionPosition(null);

		// Token: 0x04008FC8 RID: 36808
		private string m_pagingInfo;
	}
}
