using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteSubscriptionIdentifier
{
	private Guid m_SiteSubscriptionId;

	public Guid Id => m_SiteSubscriptionId;

	public static SPSiteSubscriptionIdentifier Default => new SPSiteSubscriptionIdentifier(Guid.Empty);

	public SPSiteSubscriptionIdentifier(Guid siteSubscriptionId)
	{
		m_SiteSubscriptionId = siteSubscriptionId;
	}

	public static implicit operator Guid(SPSiteSubscriptionIdentifier identifier)
	{
		if (null == identifier)
		{
			throw new ArgumentNullException("identifier");
		}
		return identifier.m_SiteSubscriptionId;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return m_SiteSubscriptionId.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		return Equals(obj as SPSiteSubscriptionIdentifier);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Equals(SPSiteSubscriptionIdentifier siteSubscriptionIdentifier)
	{
		if (!object.ReferenceEquals(this, siteSubscriptionIdentifier))
		{
			if ((object)siteSubscriptionIdentifier != null)
			{
				return m_SiteSubscriptionId == siteSubscriptionIdentifier.m_SiteSubscriptionId;
			}
			return false;
		}
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		return m_SiteSubscriptionId.GetHashCode();
	}

	public static bool operator ==(SPSiteSubscriptionIdentifier siteSubscriptionIdentifierA, SPSiteSubscriptionIdentifier siteSubscriptionIdentifierB)
	{
		if (!object.ReferenceEquals(siteSubscriptionIdentifierA, siteSubscriptionIdentifierB))
		{
			if ((object)siteSubscriptionIdentifierA != null && (object)siteSubscriptionIdentifierB != null)
			{
				return siteSubscriptionIdentifierA.Equals(siteSubscriptionIdentifierB);
			}
			return false;
		}
		return true;
	}

	public static bool operator !=(SPSiteSubscriptionIdentifier siteSubscriptionIdentifierA, SPSiteSubscriptionIdentifier siteSubscriptionIdentifierB)
	{
		return !(siteSubscriptionIdentifierA == siteSubscriptionIdentifierB);
	}
}
