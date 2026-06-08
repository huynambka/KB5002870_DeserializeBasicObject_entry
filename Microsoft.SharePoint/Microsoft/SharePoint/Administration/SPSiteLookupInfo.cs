using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000642 RID: 1602
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteLookupInfo : ISPSiteLookupInfo
	{
		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x06003F58 RID: 16216 RVA: 0x00200810 File Offset: 0x001FEA10
		// (set) Token: 0x06003F59 RID: 16217 RVA: 0x00200818 File Offset: 0x001FEA18
		[DataMember]
		public Guid SiteId { get; set; }

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x06003F5A RID: 16218 RVA: 0x00200821 File Offset: 0x001FEA21
		// (set) Token: 0x06003F5B RID: 16219 RVA: 0x00200829 File Offset: 0x001FEA29
		[DataMember]
		public Guid DatabaseId { get; set; }

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x06003F5C RID: 16220 RVA: 0x00200832 File Offset: 0x001FEA32
		// (set) Token: 0x06003F5D RID: 16221 RVA: 0x0020083A File Offset: 0x001FEA3A
		[DataMember]
		public Guid ApplicationId { get; set; }

		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x06003F5E RID: 16222 RVA: 0x00200843 File Offset: 0x001FEA43
		// (set) Token: 0x06003F5F RID: 16223 RVA: 0x0020084B File Offset: 0x001FEA4B
		[DataMember]
		public Guid SiteSubscriptionId { get; set; }

		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x06003F60 RID: 16224 RVA: 0x00200854 File Offset: 0x001FEA54
		// (set) Token: 0x06003F61 RID: 16225 RVA: 0x0020085C File Offset: 0x001FEA5C
		[DataMember]
		public string Path { get; set; }

		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x06003F62 RID: 16226 RVA: 0x00200865 File Offset: 0x001FEA65
		// (set) Token: 0x06003F63 RID: 16227 RVA: 0x0020086D File Offset: 0x001FEA6D
		[DataMember]
		public bool HostHeaderIsSiteName { get; set; }

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x06003F64 RID: 16228 RVA: 0x00200876 File Offset: 0x001FEA76
		// (set) Token: 0x06003F65 RID: 16229 RVA: 0x0020087E File Offset: 0x001FEA7E
		[DataMember]
		SPHostHeaderSiteUriScheme ISPSiteLookupInfo.HostHeaderSiteUriScheme
		{
			get
			{
				return this.m_hostHeaderSiteUriSchema;
			}
			set
			{
				this.m_hostHeaderSiteUriSchema = value;
			}
		}

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x06003F66 RID: 16230 RVA: 0x00200887 File Offset: 0x001FEA87
		// (set) Token: 0x06003F67 RID: 16231 RVA: 0x0020088F File Offset: 0x001FEA8F
		[DataMember]
		string ISPSiteLookupInfo.SubscriptionName
		{
			get
			{
				return this.m_subscriptionName;
			}
			set
			{
				this.m_subscriptionName = value;
			}
		}

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x06003F68 RID: 16232 RVA: 0x00200898 File Offset: 0x001FEA98
		// (set) Token: 0x06003F69 RID: 16233 RVA: 0x002008A0 File Offset: 0x001FEAA0
		[DataMember]
		string ISPSiteLookupInfo.AppSiteDomainId
		{
			get
			{
				return this.m_appSiteDomainId;
			}
			set
			{
				this.m_appSiteDomainId = value;
			}
		}

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x06003F6A RID: 16234 RVA: 0x002008A9 File Offset: 0x001FEAA9
		// (set) Token: 0x06003F6B RID: 16235 RVA: 0x002008B1 File Offset: 0x001FEAB1
		[DataMember]
		string ISPSiteLookupInfo.AppSiteDomainPrefix
		{
			get
			{
				return this.m_appSiteDomainPrefix;
			}
			set
			{
				this.m_appSiteDomainPrefix = value;
			}
		}

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x06003F6C RID: 16236 RVA: 0x002008BA File Offset: 0x001FEABA
		// (set) Token: 0x06003F6D RID: 16237 RVA: 0x002008C2 File Offset: 0x001FEAC2
		[DataMember]
		List<SPSiteUrl> ISPSiteLookupInfo.SiteUrls
		{
			get
			{
				return this.m_siteUrls;
			}
			set
			{
				this.m_siteUrls = value;
			}
		}

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x06003F6E RID: 16238 RVA: 0x002008CB File Offset: 0x001FEACB
		// (set) Token: 0x06003F6F RID: 16239 RVA: 0x002008D3 File Offset: 0x001FEAD3
		[DataMember]
		public string RedirectUrl { get; set; }

		// Token: 0x06003F70 RID: 16240 RVA: 0x002008DC File Offset: 0x001FEADC
		public SPSiteLookupInfo()
		{
			this.m_hostHeaderSiteUriSchema = SPHostHeaderSiteUriScheme.Http;
		}

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x06003F71 RID: 16241 RVA: 0x002008EB File Offset: 0x001FEAEB
		SPSiteCollectionPropertyCache ISPSiteLookupInfo.Cache
		{
			get
			{
				if (this.m_Cache == null)
				{
					Interlocked.CompareExchange<SPSiteCollectionPropertyCache>(ref this.m_Cache, new SPSiteCollectionPropertyCache(), null);
				}
				return this.m_Cache;
			}
		}

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x06003F72 RID: 16242 RVA: 0x00200910 File Offset: 0x001FEB10
		internal static SPSiteLookupInfo Empty
		{
			get
			{
				return new SPSiteLookupInfo
				{
					Path = string.Empty,
					SiteId = Guid.Empty,
					DatabaseId = Guid.Empty,
					ApplicationId = Guid.Empty,
					SiteSubscriptionId = Guid.Empty,
					HostHeaderIsSiteName = false
				};
			}
		}

		// Token: 0x06003F73 RID: 16243 RVA: 0x00200964 File Offset: 0x001FEB64
		internal bool EqualsTo(object obj)
		{
			SPSiteLookupInfo spsiteLookupInfo = obj as SPSiteLookupInfo;
			return spsiteLookupInfo != null && (this.SiteId == spsiteLookupInfo.SiteId && this.DatabaseId == spsiteLookupInfo.DatabaseId && this.ApplicationId == spsiteLookupInfo.ApplicationId && this.SiteSubscriptionId == spsiteLookupInfo.SiteSubscriptionId && string.Compare(this.Path, spsiteLookupInfo.Path, StringComparison.InvariantCultureIgnoreCase) == 0 && string.Compare(this.RedirectUrl, spsiteLookupInfo.RedirectUrl, StringComparison.InvariantCultureIgnoreCase) == 0 && this.HostHeaderIsSiteName == spsiteLookupInfo.HostHeaderIsSiteName && ((ISPSiteLookupInfo)this).HostHeaderSiteUriScheme == ((ISPSiteLookupInfo)spsiteLookupInfo).HostHeaderSiteUriScheme && string.Compare(((ISPSiteLookupInfo)this).AppSiteDomainId, ((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainId, StringComparison.InvariantCultureIgnoreCase) == 0 && string.Compare(((ISPSiteLookupInfo)this).SubscriptionName, ((ISPSiteLookupInfo)spsiteLookupInfo).SubscriptionName, StringComparison.InvariantCultureIgnoreCase) == 0 && string.Compare(((ISPSiteLookupInfo)this).AppSiteDomainPrefix, ((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainPrefix, StringComparison.InvariantCultureIgnoreCase) == 0) && this.SiteUrlsEquals(((ISPSiteLookupInfo)this).SiteUrls, ((ISPSiteLookupInfo)spsiteLookupInfo).SiteUrls);
		}

		// Token: 0x06003F74 RID: 16244 RVA: 0x00200A6C File Offset: 0x001FEC6C
		private bool SiteUrlsEquals(List<SPSiteUrl> lhs, List<SPSiteUrl> rhs)
		{
			if (lhs == null && rhs == null)
			{
				return true;
			}
			if (lhs == null || rhs == null)
			{
				return false;
			}
			if (lhs.Count != rhs.Count)
			{
				return false;
			}
			foreach (SPSiteUrl spsiteUrl in lhs)
			{
				bool flag = false;
				foreach (SPSiteUrl spsiteUrl2 in lhs)
				{
					if (spsiteUrl.EqualsTo(spsiteUrl2))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0400277A RID: 10106
		internal SPHostHeaderSiteUriScheme m_hostHeaderSiteUriSchema;

		// Token: 0x0400277B RID: 10107
		private string m_subscriptionName;

		// Token: 0x0400277C RID: 10108
		private string m_appSiteDomainId;

		// Token: 0x0400277D RID: 10109
		private string m_appSiteDomainPrefix;

		// Token: 0x0400277E RID: 10110
		private List<SPSiteUrl> m_siteUrls;

		// Token: 0x0400277F RID: 10111
		private SPSiteCollectionPropertyCache m_Cache;
	}
}
