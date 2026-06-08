using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteLookupInfo : ISPSiteLookupInfo
{
	internal SPHostHeaderSiteUriScheme m_hostHeaderSiteUriSchema;

	private string m_subscriptionName;

	private string m_appSiteDomainId;

	private string m_appSiteDomainPrefix;

	private List<SPSiteUrl> m_siteUrls;

	private SPSiteCollectionPropertyCache m_Cache;

	[DataMember]
	public Guid SiteId { get; set; }

	[DataMember]
	public Guid DatabaseId { get; set; }

	[DataMember]
	public Guid ApplicationId { get; set; }

	[DataMember]
	public Guid SiteSubscriptionId { get; set; }

	[DataMember]
	public string Path { get; set; }

	[DataMember]
	public bool HostHeaderIsSiteName { get; set; }

	[DataMember]
	SPHostHeaderSiteUriScheme ISPSiteLookupInfo.HostHeaderSiteUriScheme
	{
		get
		{
			return m_hostHeaderSiteUriSchema;
		}
		set
		{
			m_hostHeaderSiteUriSchema = value;
		}
	}

	[DataMember]
	string ISPSiteLookupInfo.SubscriptionName
	{
		get
		{
			return m_subscriptionName;
		}
		set
		{
			m_subscriptionName = value;
		}
	}

	[DataMember]
	string ISPSiteLookupInfo.AppSiteDomainId
	{
		get
		{
			return m_appSiteDomainId;
		}
		set
		{
			m_appSiteDomainId = value;
		}
	}

	[DataMember]
	string ISPSiteLookupInfo.AppSiteDomainPrefix
	{
		get
		{
			return m_appSiteDomainPrefix;
		}
		set
		{
			m_appSiteDomainPrefix = value;
		}
	}

	[DataMember]
	List<SPSiteUrl> ISPSiteLookupInfo.SiteUrls
	{
		get
		{
			return m_siteUrls;
		}
		set
		{
			m_siteUrls = value;
		}
	}

	[DataMember]
	public string RedirectUrl { get; set; }

	SPSiteCollectionPropertyCache ISPSiteLookupInfo.Cache
	{
		get
		{
			if (m_Cache == null)
			{
				Interlocked.CompareExchange(ref m_Cache, new SPSiteCollectionPropertyCache(), null);
			}
			return m_Cache;
		}
	}

	internal static SPSiteLookupInfo Empty
	{
		get
		{
			SPSiteLookupInfo sPSiteLookupInfo = new SPSiteLookupInfo();
			sPSiteLookupInfo.Path = string.Empty;
			sPSiteLookupInfo.SiteId = Guid.Empty;
			sPSiteLookupInfo.DatabaseId = Guid.Empty;
			sPSiteLookupInfo.ApplicationId = Guid.Empty;
			sPSiteLookupInfo.SiteSubscriptionId = Guid.Empty;
			sPSiteLookupInfo.HostHeaderIsSiteName = false;
			return sPSiteLookupInfo;
		}
	}

	public SPSiteLookupInfo()
	{
		m_hostHeaderSiteUriSchema = SPHostHeaderSiteUriScheme.Http;
	}

	internal bool EqualsTo(object obj)
	{
		if (!(obj is SPSiteLookupInfo sPSiteLookupInfo))
		{
			return false;
		}
		if (SiteId == sPSiteLookupInfo.SiteId && DatabaseId == sPSiteLookupInfo.DatabaseId && ApplicationId == sPSiteLookupInfo.ApplicationId && SiteSubscriptionId == sPSiteLookupInfo.SiteSubscriptionId && string.Compare(Path, sPSiteLookupInfo.Path, StringComparison.InvariantCultureIgnoreCase) == 0 && string.Compare(RedirectUrl, sPSiteLookupInfo.RedirectUrl, StringComparison.InvariantCultureIgnoreCase) == 0 && HostHeaderIsSiteName == sPSiteLookupInfo.HostHeaderIsSiteName && ((ISPSiteLookupInfo)this).HostHeaderSiteUriScheme == ((ISPSiteLookupInfo)sPSiteLookupInfo).HostHeaderSiteUriScheme && string.Compare(((ISPSiteLookupInfo)this).AppSiteDomainId, ((ISPSiteLookupInfo)sPSiteLookupInfo).AppSiteDomainId, StringComparison.InvariantCultureIgnoreCase) == 0 && string.Compare(((ISPSiteLookupInfo)this).SubscriptionName, ((ISPSiteLookupInfo)sPSiteLookupInfo).SubscriptionName, StringComparison.InvariantCultureIgnoreCase) == 0 && string.Compare(((ISPSiteLookupInfo)this).AppSiteDomainPrefix, ((ISPSiteLookupInfo)sPSiteLookupInfo).AppSiteDomainPrefix, StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			return SiteUrlsEquals(((ISPSiteLookupInfo)this).SiteUrls, ((ISPSiteLookupInfo)sPSiteLookupInfo).SiteUrls);
		}
		return false;
	}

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
		foreach (SPSiteUrl lh in lhs)
		{
			bool flag = false;
			foreach (SPSiteUrl lh2 in lhs)
			{
				if (lh.EqualsTo(lh2))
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
}
