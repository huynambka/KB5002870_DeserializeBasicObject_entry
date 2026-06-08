using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200166F RID: 5743
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPSiteCacheEntryChangeEventArgs : EventArgs
	{
		// Token: 0x0600E92B RID: 59691 RVA: 0x005B3DE0 File Offset: 0x005B1FE0
		internal SPSiteCacheEntryChangeEventArgs(SPFarm farm, string fullPath, SPSiteCacheEntryChangeEvent changeEvent)
		{
			this.m_Farm = farm;
			SPSiteFileSystemCacheHelper.ParseSubCacheTypeAndKeyFromCacheFilename(fullPath, out this.m_SubCacheType, out this.m_LookupKey);
			this.m_ChangeEvent = changeEvent;
		}

		// Token: 0x17004738 RID: 18232
		// (get) Token: 0x0600E92C RID: 59692 RVA: 0x005B3E09 File Offset: 0x005B2009
		internal SPFarm Farm
		{
			get
			{
				return this.m_Farm;
			}
		}

		// Token: 0x17004739 RID: 18233
		// (get) Token: 0x0600E92D RID: 59693 RVA: 0x005B3E11 File Offset: 0x005B2011
		internal Type SubCacheType
		{
			get
			{
				return this.m_SubCacheType;
			}
		}

		// Token: 0x1700473A RID: 18234
		// (get) Token: 0x0600E92E RID: 59694 RVA: 0x005B3E19 File Offset: 0x005B2019
		internal object[] LookupKey
		{
			get
			{
				return this.m_LookupKey;
			}
		}

		// Token: 0x1700473B RID: 18235
		// (get) Token: 0x0600E92F RID: 59695 RVA: 0x005B3E21 File Offset: 0x005B2021
		internal SPSiteCacheEntryChangeEvent ChangeEvent
		{
			get
			{
				return this.m_ChangeEvent;
			}
		}

		// Token: 0x04009292 RID: 37522
		private SPFarm m_Farm;

		// Token: 0x04009293 RID: 37523
		private Type m_SubCacheType;

		// Token: 0x04009294 RID: 37524
		private object[] m_LookupKey;

		// Token: 0x04009295 RID: 37525
		private SPSiteCacheEntryChangeEvent m_ChangeEvent;
	}
}
