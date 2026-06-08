using System;
using System.Collections.ObjectModel;
using System.DirectoryServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPeoplePickerSettings : SPAutoSerializingObject
{
	[Persisted]
	private Collection<SPPeoplePickerSearchActiveDirectoryDomain> m_SearchActiveDirectoryDomains;

	[Persisted]
	private string m_ActiveDirectoryCustomQuery;

	[Persisted]
	private string m_ActiveDirectoryCustomFilter;

	[Persisted]
	private bool m_OnlySearchWithinSiteCollection;

	[Persisted]
	private bool m_PeopleEditorOnlyResolveWithinSiteCollection;

	[Persisted]
	private bool m_NoWindowsAccountsForNonWindowsAuthenticationMode = true;

	[Persisted]
	private Collection<string> m_DistributionListSearchDomains;

	[Persisted]
	private Collection<string> m_ServiceAccountDirectoryPaths;

	[Persisted]
	private int m_ActiveDirectorySearchTimeout = SPUserUtility.DefaultActiveDirectorySearchTimeout;

	[Persisted]
	private ReferralChasingOption m_ReferralChasingOption;

	[Persisted]
	private bool m_ActiveDirectoryRestrictIsolatedLevel;

	[Persisted]
	private bool m_AllowLocalAccount = true;

	[Persisted]
	private bool m_NoUpnResolveWhenResolvingEmailAddress;

	public Collection<SPPeoplePickerSearchActiveDirectoryDomain> SearchActiveDirectoryDomains
	{
		get
		{
			Collection<SPPeoplePickerSearchActiveDirectoryDomain> collection = m_SearchActiveDirectoryDomains;
			if (collection == null)
			{
				collection = (m_SearchActiveDirectoryDomains = new Collection<SPPeoplePickerSearchActiveDirectoryDomain>());
			}
			return collection;
		}
	}

	public string ActiveDirectoryCustomQuery
	{
		get
		{
			return m_ActiveDirectoryCustomQuery;
		}
		set
		{
			m_ActiveDirectoryCustomQuery = value;
		}
	}

	public string ActiveDirectoryCustomFilter
	{
		get
		{
			return m_ActiveDirectoryCustomFilter;
		}
		set
		{
			m_ActiveDirectoryCustomFilter = value;
		}
	}

	public bool OnlySearchWithinSiteCollection
	{
		get
		{
			return m_OnlySearchWithinSiteCollection;
		}
		set
		{
			m_OnlySearchWithinSiteCollection = value;
		}
	}

	public bool PeopleEditorOnlyResolveWithinSiteCollection
	{
		get
		{
			return m_PeopleEditorOnlyResolveWithinSiteCollection;
		}
		set
		{
			m_PeopleEditorOnlyResolveWithinSiteCollection = value;
		}
	}

	public Collection<string> DistributionListSearchDomains
	{
		get
		{
			Collection<string> collection = m_DistributionListSearchDomains;
			if (collection == null)
			{
				collection = (m_DistributionListSearchDomains = new Collection<string>());
			}
			return collection;
		}
	}

	public TimeSpan ActiveDirectorySearchTimeout
	{
		get
		{
			return new TimeSpan(0, 0, m_ActiveDirectorySearchTimeout);
		}
		set
		{
			m_ActiveDirectorySearchTimeout = (int)value.TotalSeconds;
		}
	}

	public bool NoWindowsAccountsForNonWindowsAuthenticationMode
	{
		get
		{
			return m_NoWindowsAccountsForNonWindowsAuthenticationMode;
		}
		set
		{
			m_NoWindowsAccountsForNonWindowsAuthenticationMode = value;
		}
	}

	public Collection<string> ServiceAccountDirectoryPaths
	{
		get
		{
			Collection<string> collection = m_ServiceAccountDirectoryPaths;
			if (collection == null)
			{
				collection = (m_ServiceAccountDirectoryPaths = new Collection<string>());
			}
			return collection;
		}
	}

	public ReferralChasingOption ReferralChasingOption
	{
		get
		{
			return m_ReferralChasingOption;
		}
		set
		{
			m_ReferralChasingOption = value;
		}
	}

	public bool ActiveDirectoryRestrictIsolatedNameLevel
	{
		get
		{
			return m_ActiveDirectoryRestrictIsolatedLevel;
		}
		set
		{
			m_ActiveDirectoryRestrictIsolatedLevel = value;
		}
	}

	public bool AllowLocalAccount
	{
		get
		{
			return m_AllowLocalAccount;
		}
		set
		{
			m_AllowLocalAccount = value;
		}
	}

	public bool NoUpnResolveWhenResolvingEmailAddress
	{
		get
		{
			return m_NoUpnResolveWhenResolvingEmailAddress;
		}
		set
		{
			m_NoUpnResolveWhenResolvingEmailAddress = value;
		}
	}
}
