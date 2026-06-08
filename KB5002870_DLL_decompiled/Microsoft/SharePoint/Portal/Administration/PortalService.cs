using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Administration;

[Guid("FC9AC73A-BAC2-48A2-91C8-375D767F6A27")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PortalService : SPService
{
	[Persisted]
	private string m_SSOProviderAssembly;

	[Persisted]
	private string m_SSOProviderClass;

	[Persisted]
	private Guid m_SiteDatabaseServiceId;

	[Persisted]
	private Guid m_ServiceDatabaseServiceId;

	[Persisted]
	private string m_MasterSiteDirectoryLocation;

	[Persisted]
	private bool m_EnforceNewListingForSites;

	[Persisted]
	private string m_SiteDirectoryEntryRequirements;

	[Persisted]
	private string m_MasterSiteDirectorySiteId;

	[Persisted]
	private string m_MasterSiteDirectoryWebId;

	public string SSOProviderAssembly
	{
		get
		{
			return m_SSOProviderAssembly;
		}
		set
		{
			m_SSOProviderAssembly = value;
		}
	}

	public string SSOProviderClass
	{
		get
		{
			return m_SSOProviderClass;
		}
		set
		{
			m_SSOProviderClass = value;
		}
	}

	public string MasterSiteDirectoryLocation
	{
		get
		{
			return m_MasterSiteDirectoryLocation;
		}
		set
		{
			m_MasterSiteDirectoryLocation = value;
		}
	}

	public string MasterSiteDirectorySiteId
	{
		get
		{
			return m_MasterSiteDirectorySiteId;
		}
		set
		{
			m_MasterSiteDirectorySiteId = value;
		}
	}

	public string MasterSiteDirectoryWebId
	{
		get
		{
			return m_MasterSiteDirectoryWebId;
		}
		set
		{
			m_MasterSiteDirectoryWebId = value;
		}
	}

	public bool EnforceNewListingForSites
	{
		get
		{
			return m_EnforceNewListingForSites;
		}
		set
		{
			m_EnforceNewListingForSites = Convert.ToBoolean(value);
		}
	}

	public string SiteDirectoryEntryRequirements
	{
		get
		{
			return m_SiteDirectoryEntryRequirements;
		}
		set
		{
			m_SiteDirectoryEntryRequirements = value;
		}
	}

	internal Guid DefaultSiteDatabaseServiceId
	{
		get
		{
			return m_SiteDatabaseServiceId;
		}
		set
		{
			m_SiteDatabaseServiceId = value;
		}
	}

	internal Guid DefaultServiceDatabaseServiceId
	{
		get
		{
			return m_ServiceDatabaseServiceId;
		}
		set
		{
			m_ServiceDatabaseServiceId = value;
		}
	}

	public override string TypeName => StringResourceManager.GetString((LocStringId)7045);

	public override bool Hidden => true;

	public PortalService()
	{
	}

	public PortalService(string name, SPFarm farm)
		: base(name, farm)
	{
		((SPService)this).AutoProvision = true;
	}
}
