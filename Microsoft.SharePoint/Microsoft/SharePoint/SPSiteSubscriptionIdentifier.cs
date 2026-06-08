using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001680 RID: 5760
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteSubscriptionIdentifier
	{
		// Token: 0x0600E9EA RID: 59882 RVA: 0x005B886C File Offset: 0x005B6A6C
		public SPSiteSubscriptionIdentifier(Guid siteSubscriptionId)
		{
			this.m_SiteSubscriptionId = siteSubscriptionId;
		}

		// Token: 0x17004772 RID: 18290
		// (get) Token: 0x0600E9EB RID: 59883 RVA: 0x005B887B File Offset: 0x005B6A7B
		public Guid Id
		{
			get
			{
				return this.m_SiteSubscriptionId;
			}
		}

		// Token: 0x17004773 RID: 18291
		// (get) Token: 0x0600E9EC RID: 59884 RVA: 0x005B8883 File Offset: 0x005B6A83
		public static SPSiteSubscriptionIdentifier Default
		{
			get
			{
				return new SPSiteSubscriptionIdentifier(Guid.Empty);
			}
		}

		// Token: 0x0600E9ED RID: 59885 RVA: 0x005B888F File Offset: 0x005B6A8F
		public static implicit operator Guid(SPSiteSubscriptionIdentifier identifier)
		{
			if (null == identifier)
			{
				throw new ArgumentNullException("identifier");
			}
			return identifier.m_SiteSubscriptionId;
		}

		// Token: 0x0600E9EE RID: 59886 RVA: 0x005B88AB File Offset: 0x005B6AAB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.m_SiteSubscriptionId.ToString();
		}

		// Token: 0x0600E9EF RID: 59887 RVA: 0x005B88BE File Offset: 0x005B6ABE
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SPSiteSubscriptionIdentifier);
		}

		// Token: 0x0600E9F0 RID: 59888 RVA: 0x005B88CC File Offset: 0x005B6ACC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Equals(SPSiteSubscriptionIdentifier siteSubscriptionIdentifier)
		{
			return object.ReferenceEquals(this, siteSubscriptionIdentifier) || (siteSubscriptionIdentifier != null && this.m_SiteSubscriptionId == siteSubscriptionIdentifier.m_SiteSubscriptionId);
		}

		// Token: 0x0600E9F1 RID: 59889 RVA: 0x005B88EF File Offset: 0x005B6AEF
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return this.m_SiteSubscriptionId.GetHashCode();
		}

		// Token: 0x0600E9F2 RID: 59890 RVA: 0x005B8902 File Offset: 0x005B6B02
		public static bool operator ==(SPSiteSubscriptionIdentifier siteSubscriptionIdentifierA, SPSiteSubscriptionIdentifier siteSubscriptionIdentifierB)
		{
			return object.ReferenceEquals(siteSubscriptionIdentifierA, siteSubscriptionIdentifierB) || (siteSubscriptionIdentifierA != null && siteSubscriptionIdentifierB != null && siteSubscriptionIdentifierA.Equals(siteSubscriptionIdentifierB));
		}

		// Token: 0x0600E9F3 RID: 59891 RVA: 0x005B891E File Offset: 0x005B6B1E
		public static bool operator !=(SPSiteSubscriptionIdentifier siteSubscriptionIdentifierA, SPSiteSubscriptionIdentifier siteSubscriptionIdentifierB)
		{
			return !(siteSubscriptionIdentifierA == siteSubscriptionIdentifierB);
		}

		// Token: 0x040092E4 RID: 37604
		private Guid m_SiteSubscriptionId;
	}
}
