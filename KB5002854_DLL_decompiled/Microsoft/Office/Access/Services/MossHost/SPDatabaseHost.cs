using System;
using System.Globalization;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.MossHost;

internal class SPDatabaseHost : DatabaseStorageHost
{
	private readonly Guid m_siteId;

	private readonly Guid m_webId;

	private SafeSPWeb m_web;

	private IDatabaseConfiguration m_databaseConfiguration;

	protected override DatabaseStorageHostType Type => DatabaseStorageHostType.SharePoint;

	internal SafeSPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				using (SafeSPSite safeSPSite = new SafeSPSite(m_siteId))
				{
					m_web = safeSPSite.OpenWeb(m_webId);
				}
				ValidateWeb(m_web);
			}
			return m_web;
		}
	}

	public override string DatabaseName => Web.AppDatabaseName;

	public override IDatabaseConfiguration DatabaseConfiguration
	{
		get
		{
			if (m_databaseConfiguration == null)
			{
				IDatabaseServerConfiguration serverConfiguration = new DatabaseServerConfiguration(Web.AppDatabaseServerReferenceId);
				m_databaseConfiguration = new DatabaseConfiguration(serverConfiguration, DatabaseName, Web.LocaleId);
			}
			return m_databaseConfiguration;
		}
	}

	public override string StorageId => DatabaseStorage.GetStorageId(Web.SiteId, Web.AppInstanceId, DatabaseName);

	public override bool IsTest => SharePointHelperMethods.IsTestAppUrl(Web.Url);

	public override bool Archivable => Web.IsAccessWeb;

	public override DateTime LastAccessedDate => Web.AppDatabaseLastAccessedDate ?? DatabaseStorageHost.Today;

	public override DatabaseStorageState StorageState => GetDatabaseStorageState(((object)Web.AppDatabaseStorageState).ToString());

	public override DatabaseBlobProperties StorageProperties => new DatabaseBlobProperties(Web.Url, Web.Template, Web.LocaleId, DatabaseName, Web.AppInstanceId, Web.SubscriptionId, Web.AppDatabaseServerReferenceId, LastAccessedDate);

	internal static SPDatabaseHost GetInstance(DatabaseStorageType storageType, Guid siteId, Guid webId)
	{
		return new SPDatabaseHost(storageType, siteId, webId);
	}

	internal static SPDatabaseHost GetInstance(DatabaseStorageType storageType, SafeSPWeb web)
	{
		return new SPDatabaseHost(storageType, web.SiteId, web.ID, web);
	}

	internal static SPDatabaseHost GetInstance(IDatabaseStorage storage, SafeSPWeb web)
	{
		return new SPDatabaseHost(storage, web.SiteId, web.ID, web);
	}

	internal SPDatabaseHost(DatabaseStorageType storageType, Guid siteId, Guid webId, SafeSPWeb web = null)
		: base(storageType)
	{
		m_siteId = siteId;
		m_webId = webId;
		m_web = web;
	}

	internal SPDatabaseHost(IDatabaseStorage storage, Guid siteId, Guid webId, SafeSPWeb web = null)
		: base(storage)
	{
		m_siteId = siteId;
		m_webId = webId;
		m_web = web;
	}

	public override object Clone()
	{
		return new SPDatabaseHost(m_storageType, m_siteId, m_webId);
	}

	internal override void UpdateAccessedDateInternal()
	{
		Web.TrySetAppDatabaseAsAccessed();
	}

	internal override bool TrySetStorageState(DatabaseStorageState expectedState, DatabaseStorageState newState)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		return Web.TrySetAppDatabaseStorageState(GetSPAppDatabaseStorageState(expectedState.ToString()), GetSPAppDatabaseStorageState(newState.ToString()));
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "SiteId='{0}'; WebId='{1}'; AppInstanceId='{2}'; DatabaseName='{3}'; ServerReferenceId='{4}'; ServerName='{5}'; StorageState='{6}'", Web.SiteId, Web.ID, Web.AppInstanceId, DatabaseName, Web.AppDatabaseServerReferenceId, DatabaseConfiguration.ServerName, StorageState);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && m_web != null)
		{
			m_web.Dispose();
		}
		base.Dispose(disposing);
	}

	internal static SPAppDatabaseStorageState GetSPAppDatabaseStorageState(string state)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!Enum.TryParse<SPAppDatabaseStorageState>(state, out SPAppDatabaseStorageState result))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cannot parse '{0}' to SPAppDatabaseStorageState", new object[1] { state }));
		}
		return result;
	}

	internal static DatabaseStorageState GetDatabaseStorageState(string state)
	{
		if (!Enum.TryParse<DatabaseStorageState>(state, out var result))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cannot parse '{0}' to DatabaseStorageState", new object[1] { state }));
		}
		return result;
	}

	internal static void ValidateWeb(SafeSPWeb web)
	{
		if (web == null)
		{
			throw new InvalidOperationException("the Web object could not be found");
		}
	}
}
