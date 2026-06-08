using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPSiteSubscriptionSettingsObject
{
	private SPSubscriptionSettingsServiceApplicationProxy m_applicationProxy;

	private bool m_UseTenantStore;

	private bool m_IsReadOnlyModeDueToFallBack;

	private bool m_IsFundamentalSiteMissing;

	private bool m_BypassSubscriptionSettingsServiceOnWrite;

	private bool m_ShouldReadFromTenantStore;

	private Guid m_siteSubscriptionId;

	private Guid m_Id;

	private long m_Version;

	private bool m_WasDeleted;

	public Guid Id
	{
		get
		{
			return m_Id;
		}
		protected set
		{
			m_Id = value;
		}
	}

	protected long Version
	{
		get
		{
			return m_Version;
		}
		set
		{
			m_Version = value;
		}
	}

	protected bool WasDeleted
	{
		get
		{
			return m_WasDeleted;
		}
		set
		{
			m_WasDeleted = value;
		}
	}

	internal SPSubscriptionSettingsServiceApplicationProxy ApplicationProxy => m_applicationProxy;

	internal bool UseTenantStore => m_UseTenantStore;

	internal bool IsReadOnlyModeDueToFallBack => m_IsReadOnlyModeDueToFallBack;

	internal bool IsFundamentalSiteMissing => m_IsFundamentalSiteMissing;

	internal bool BypassSubscriptionSettingsServiceOnWrite => m_BypassSubscriptionSettingsServiceOnWrite;

	protected Guid SiteSubscriptionId
	{
		get
		{
			return m_siteSubscriptionId;
		}
		set
		{
			m_siteSubscriptionId = value;
		}
	}

	internal SPSiteSubscriptionSettingsObject(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid siteSubscriptionId)
		: this(applicationProxy, siteSubscriptionId, Guid.Empty, 0L)
	{
	}

	internal void CheckFlightAndInitializeTenantStore(Guid siteSubscriptionId)
	{
		m_siteSubscriptionId = siteSubscriptionId;
		m_UseTenantStore = SPSiteSubscriptionSettingsManager.UseTenantStoreForTenantMetadata(m_siteSubscriptionId, ref m_BypassSubscriptionSettingsServiceOnWrite, ref m_ShouldReadFromTenantStore, ref m_IsReadOnlyModeDueToFallBack, ref m_IsFundamentalSiteMissing);
	}

	internal SPSiteSubscriptionSettingsObject(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid siteSubscriptionId, Guid id, long version)
	{
		if (!SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(SiteSubscriptionId))
		{
			if (null == applicationProxy)
			{
				throw new ArgumentNullException("applicationProxy");
			}
		}
		else
		{
			ULS.SendTraceTag(36501192u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettingsObject - ShouldSkipProxy() is TRUE: Ignoring subs-settings proxy");
		}
		if (version < 0)
		{
			throw new ArgumentOutOfRangeException("version");
		}
		m_applicationProxy = applicationProxy;
		m_siteSubscriptionId = siteSubscriptionId;
		CheckFlightAndInitializeTenantStore(siteSubscriptionId);
		m_Id = id;
		m_Version = version;
	}

	protected abstract string Serialize();

	protected abstract void Deserialize(string xmlData);

	protected abstract void StoreObject(string xmlData);

	protected abstract void RemoveObject();

	public void Delete()
	{
		if (m_WasDeleted)
		{
			throw new InvalidOperationException(SPResource.GetString("UpdatingDeletedObject"));
		}
		if (Guid.Empty != m_Id)
		{
			RemoveObject();
		}
		m_WasDeleted = true;
	}

	public void Update()
	{
		if (m_WasDeleted)
		{
			throw new InvalidOperationException(SPResource.GetString("UpdatingDeletedObject"));
		}
		string xmlData = Serialize();
		StoreObject(xmlData);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} Id={1}", new object[2]
		{
			GetType().Name,
			Id
		});
	}
}
