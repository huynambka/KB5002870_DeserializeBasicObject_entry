using System;
using System.Globalization;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services;

internal class BlankDatabaseHost : DatabaseStorageHost
{
	private DatabaseStorageState m_storageState;

	private DateTime m_lastAccessedDate;

	private readonly IDatabaseConfiguration m_databaseConfiguration;

	private readonly DatabaseContext m_databaseContext;

	private readonly bool m_isTest;

	protected override DatabaseStorageHostType Type => DatabaseStorageHostType.Blank;

	private DatabaseContext DatabaseContext => m_databaseContext;

	public override IDatabaseConfiguration DatabaseConfiguration => m_databaseConfiguration;

	public override string DatabaseName => DatabaseConfiguration.DatabaseName;

	public override string StorageId => DatabaseStorage.GetStorageId(DatabaseContext);

	public override bool IsTest => m_isTest;

	public override bool Archivable => AppManifestManager.IsTypeAccessApp(m_databaseContext.PackageType);

	public override DateTime LastAccessedDate => m_lastAccessedDate;

	public override DatabaseStorageState StorageState => m_storageState;

	public override DatabaseBlobProperties StorageProperties => new DatabaseBlobProperties(DatabaseContext.AppTitle, DatabaseContext.PackageType, DatabaseConfiguration.LocaleId, DatabaseName, DatabaseContext.AppInstanceId, DatabaseContext.SiteSubscriptionId, DatabaseConfiguration.ServerReferenceId, m_lastAccessedDate);

	internal static BlankDatabaseHost Create(IDatabaseStorage storage, IDatabaseConfiguration databaseConfiguration, DatabaseContext databaseContext)
	{
		return new BlankDatabaseHost(storage, databaseConfiguration, databaseContext);
	}

	internal BlankDatabaseHost(IDatabaseStorage storage, IDatabaseConfiguration databaseConfiguration, DatabaseContext databaseContext, bool isTest = false)
		: base(storage)
	{
		m_databaseConfiguration = databaseConfiguration;
		m_databaseContext = databaseContext;
		m_lastAccessedDate = DateTime.MinValue;
		m_storageState = DatabaseStorageState.Active;
		m_isTest = isTest;
	}

	public override object Clone()
	{
		return new BlankDatabaseHost(m_storage, m_databaseConfiguration, m_databaseContext, m_isTest);
	}

	internal override void UpdateAccessedDateInternal()
	{
		m_lastAccessedDate = DateTime.UtcNow;
	}

	internal override bool TrySetStorageState(DatabaseStorageState expectedState, DatabaseStorageState newState)
	{
		if (expectedState != StorageState)
		{
			return false;
		}
		m_storageState = newState;
		return true;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "SiteId='{0}'; AppInstanceId='{1}'; AppTitle='{2}'; DatabaseName='{3}'; ServerReferenceId='{4}'; ServerName='{5}'", DatabaseContext.SiteId, DatabaseContext.AppInstanceId, DatabaseContext.AppTitle, DatabaseName, DatabaseConfiguration.ServerReferenceId, DatabaseConfiguration.ServerName);
	}
}
