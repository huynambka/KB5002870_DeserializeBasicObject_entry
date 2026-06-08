using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPSiteSubscriptionMetadata
{
	private string m_oldName;

	private string m_name;

	private Guid m_subscriptionId;

	private SPSubscriptionSettingsServiceApplicationProxy m_proxy;

	private bool m_exists;

	private bool m_UseTenantStore;

	private bool m_IsReadOnlyModeDueToFallBack;

	private bool m_IsFundamentalSiteMissing;

	private bool m_BypassSubscriptionSettingsServiceOnWrite;

	private bool m_ShouldReadFromTenantStore;

	internal string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			string text = ValidateSubscriptionName(shouldThrow: true, value);
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OdpIDN, null, null))
			{
				if (text.StartsWith("xn--", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(5620483u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "SiteSubscription name {0} is not a Unicode string.", text);
					throw new SPException(SPResource.GetString("IdnUrlNotInUnicodeString"));
				}
				text = UrlConverter.ConvertHostToAscii(text, returnHostOnFailure: false);
				if (text == null)
				{
					ULS.SendTraceTag(5620484u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Unexpected, "Failed to convert host {0} to ascii.", value);
					throw new SPException(SPResource.GetString("IdnUrlConversionFailed"));
				}
			}
			if (CompareName(text) != 0)
			{
				m_name = text;
			}
		}
	}

	internal Guid SubscriptionId => m_subscriptionId;

	internal bool Exists => m_exists;

	private SPSiteSubscriptionMetadata(Guid subscriptionId, SPSubscriptionSettingsServiceApplicationProxy proxy)
	{
		Initialize(subscriptionId, null, proxy);
		m_exists = false;
	}

	private SPSiteSubscriptionMetadata(SPSubscriptionMetadata metadata, SPSubscriptionSettingsServiceApplicationProxy proxy)
	{
		if (metadata == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(885847u, ULSCat.msoulscat_WSS_SiteSubscription, "metadata", typeof(ArgumentNullException));
		}
		string text = null;
		text = ValidateSubscriptionName(shouldThrow: true, metadata.Name);
		Initialize(metadata.SubscriptionId, text, proxy);
		m_exists = true;
	}

	private SPSiteSubscriptionMetadata(Guid subscriptionId, string name, SPSubscriptionSettingsServiceApplicationProxy proxy, bool useTenantStore)
	{
		if (useTenantStore)
		{
			m_UseTenantStore = true;
			if (string.IsNullOrEmpty(name))
			{
				m_exists = false;
				Initialize(subscriptionId, null, proxy);
			}
			else
			{
				m_exists = true;
				Initialize(subscriptionId, ValidateSubscriptionName(shouldThrow: true, name), proxy);
			}
			return;
		}
		throw new NotSupportedException("This constructor does not supported called by Non-UseTenantStore mode.");
	}

	internal static SPSiteSubscriptionMetadata CreateNew(Guid subscriptionId, SPSubscriptionSettingsServiceApplicationProxy proxy)
	{
		return new SPSiteSubscriptionMetadata(subscriptionId, proxy);
	}

	internal static SPSiteSubscriptionMetadata CreateExisting(SPSubscriptionMetadata metadata, SPSubscriptionSettingsServiceApplicationProxy proxy)
	{
		return new SPSiteSubscriptionMetadata(metadata, proxy);
	}

	internal static SPSiteSubscriptionMetadata CreateNewOrExistingWithTenantStore(Guid subscriptionId, string name, SPSubscriptionSettingsServiceApplicationProxy proxy)
	{
		return new SPSiteSubscriptionMetadata(subscriptionId, name, proxy, useTenantStore: true);
	}

	internal void Update(bool shouldForceUpdate)
	{
		if (string.IsNullOrEmpty(m_name))
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2380610u, ULSCat.msoulscat_WSS_SiteSubscription, "SPSiteSubscriptionNameInvalid", 48.ToString(CultureInfo.InvariantCulture));
		}
		TransactUpdateMetadata(shouldForceUpdate);
		m_oldName = m_name;
		m_exists = true;
	}

	internal void Delete()
	{
		if (m_exists)
		{
			if (m_UseTenantStore)
			{
				using SPTenantStore sPTenantStore = SPTenantStore.LoadFromSiteSubscriptionId(SubscriptionId, useTenantStoreCache: false);
				sPTenantStore.RemoveProperty("SubscriptionName");
			}
			if (!m_BypassSubscriptionSettingsServiceOnWrite)
			{
				m_proxy.DeleteSubscriptionMetadata(m_subscriptionId, isDualWrite: true);
			}
		}
		m_exists = false;
		m_oldName = null;
	}

	internal int CompareName(string compareTo)
	{
		return string.Compare(m_name, compareTo, StringComparison.OrdinalIgnoreCase);
	}

	internal static string ValidateSubscriptionName(bool shouldThrow, string name)
	{
		string text = null;
		if (string.IsNullOrEmpty(name))
		{
			if (shouldThrow)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(885850u, ULSCat.msoulscat_WSS_SiteSubscription, "SPSiteSubscriptionNameInvalid", 48.ToString(CultureInfo.InvariantCulture));
			}
			return null;
		}
		text = name.Trim();
		if (string.IsNullOrEmpty(text))
		{
			if (shouldThrow)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(885851u, ULSCat.msoulscat_WSS_SiteSubscription, "SPSiteSubscriptionNameInvalid", 48.ToString(CultureInfo.InvariantCulture));
			}
			return null;
		}
		int length = text.Length;
		if (48 < length)
		{
			if (shouldThrow)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(885852u, ULSCat.msoulscat_WSS_SiteSubscription, "SPSiteSubscriptionNameInvalid", 48.ToString(CultureInfo.InvariantCulture));
			}
			return null;
		}
		for (int i = 0; i < length; i++)
		{
			if (!char.IsLetterOrDigit(text[i]) && text[i] != '-')
			{
				if (shouldThrow)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(885853u, ULSCat.msoulscat_WSS_SiteSubscription, "ContainsIllegalChar", text, text[i]);
				}
				return null;
			}
		}
		return text;
	}

	private void Initialize(Guid subscriptionId, string name, SPSubscriptionSettingsServiceApplicationProxy proxy)
	{
		if (!SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(subscriptionId))
		{
			if (null == proxy)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(885854u, ULSCat.msoulscat_WSS_SiteSubscription, "proxy", typeof(ArgumentNullException));
			}
		}
		else
		{
			ULS.SendTraceTag(36501154u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionMetadata:Initialize - ShouldSkipProxy() is TRUE: Ignoring subs-settings proxy");
		}
		m_subscriptionId = subscriptionId;
		m_name = name;
		m_oldName = name;
		m_proxy = proxy;
		if (m_UseTenantStore)
		{
			InitializeTenantStore(m_subscriptionId);
		}
	}

	private void InitializeTenantStore(Guid siteSubscriptionId)
	{
		m_subscriptionId = siteSubscriptionId;
		if (m_subscriptionId == Guid.Empty)
		{
			ULS.SendTraceTag(4745378u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionMetadata: SubscriptionId is empty, postponing tenant store initialization...");
			m_UseTenantStore = false;
		}
		else
		{
			m_UseTenantStore = SPSiteSubscriptionSettingsManager.UseTenantStoreForTenantMetadata(m_subscriptionId, ref m_BypassSubscriptionSettingsServiceOnWrite, ref m_ShouldReadFromTenantStore, ref m_IsReadOnlyModeDueToFallBack, ref m_IsFundamentalSiteMissing);
		}
	}

	private void TransactUpdateMetadata(bool shouldForceUpdate)
	{
		if (string.IsNullOrEmpty(m_name))
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2380611u, ULSCat.msoulscat_WSS_SiteSubscription, "SPSiteSubscriptionNameInvalid", 48.ToString(CultureInfo.InvariantCulture));
		}
		try
		{
			UpdateMetadata(shouldForceUpdate);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2380612u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Unexpected, "Failed to update the tenant name to {0}. Exception: {1}", m_name, ex.ToString());
			ULS.SendTraceTag(2380613u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Failed to update the tenant name to {0}. Will attempt to rollback the tenant name to the old tenant name {1}", m_name, m_oldName);
			if (!m_exists)
			{
				throw;
			}
			string oldName = m_oldName;
			m_oldName = m_name;
			m_name = oldName;
			UpdateMetadata(shouldForceUpdate);
			throw;
		}
	}

	private void UpdateMetadata(bool shouldForceUpdate)
	{
		if (string.IsNullOrEmpty(m_name))
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2380614u, ULSCat.msoulscat_WSS_SiteSubscription, "SPSiteSubscriptionNameInvalid", 48.ToString(CultureInfo.InvariantCulture));
		}
		if (CompareName(m_oldName) == 0 && !shouldForceUpdate)
		{
			return;
		}
		if (m_UseTenantStore)
		{
			using SPTenantStore sPTenantStore = SPTenantStore.LoadFromSiteSubscriptionId(SubscriptionId, useTenantStoreCache: false);
			sPTenantStore.AddOrUpdateProperty("SubscriptionName", Name);
		}
		if (!m_BypassSubscriptionSettingsServiceOnWrite)
		{
			m_proxy.PutSubscriptionMetadata(this, isDualWrite: true);
		}
		if (!m_exists)
		{
			return;
		}
		List<Guid> list = new List<Guid>();
		ISPSiteLookupProviderSiteSubscription iSPSiteLookupProviderSiteSubscription = SPFarm.Local.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
		if (iSPSiteLookupProviderSiteSubscription != null)
		{
			list = iSPSiteLookupProviderSiteSubscription.GetContentDatabaseIdsBySiteSubscription(m_subscriptionId);
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (Guid item in list)
		{
			SPContentDatabase sPContentDatabase = (SPContentDatabase)SPFarm.Local.GetObject(item);
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetSubscriptionName(m_subscriptionId, m_name);
			sPContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue != 0)
			{
				throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_SetSubscriptionName", sPSqlCommand.ReturnValue));
			}
		}
		iSPSiteLookupProviderSiteSubscription.SetSubscriptionName(m_subscriptionId, m_name);
	}
}
