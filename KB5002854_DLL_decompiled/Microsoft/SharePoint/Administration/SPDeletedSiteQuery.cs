using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDeletedSiteQuery
{
	private Guid m_siteId = Guid.Empty;

	private Guid m_subscriptionId = Guid.Empty;

	private DateTime m_dtFrom = DateTime.MinValue;

	private DateTime m_dtTo = DateTime.MaxValue;

	private string m_strPathLike;

	public Guid SiteId
	{
		get
		{
			return m_siteId;
		}
		set
		{
			m_siteId = value;
		}
	}

	public Guid SiteSubscriptionId
	{
		get
		{
			return m_subscriptionId;
		}
		set
		{
			m_subscriptionId = value;
		}
	}

	public DateTime From
	{
		get
		{
			return m_dtFrom;
		}
		set
		{
			m_dtFrom = value;
		}
	}

	public DateTime To
	{
		get
		{
			return m_dtTo;
		}
		set
		{
			m_dtTo = value;
		}
	}

	public string PathLike
	{
		get
		{
			return m_strPathLike;
		}
		set
		{
			m_strPathLike = value;
		}
	}
}
