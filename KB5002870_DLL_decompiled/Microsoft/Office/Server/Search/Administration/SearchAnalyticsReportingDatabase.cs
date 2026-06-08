using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.SharepointIsolation;
using Microsoft.Office.Server.Search.Upgrade;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("FCE6C9B4-ED1B-401d-9DDD-26DFC2DE6DCF")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchAnalyticsReportingDatabase : SearchDatabase
{
	protected override string FriendlyName => StringResourceManager.GetString(LocStringId.SearchAnalyticsReportingDatabase_BR_TypeFmt_Text);

	protected override string Description => StringResourceManager.GetString(LocStringId.SearchAnalyticsReportingDatabase_BR_Description_Text);

	internal override DatabaseManager DatabaseManager => new ApplicationAnalyticsReportingDatabaseManager(base.SqlSession);

	protected override Guid VersionGuid => typeof(SearchAnalyticsReportingDatabaseSequence).GUID;

	protected override string InvalidDatabaseLocalizedExceptionMessage => StringResourceManager.GetString(LocStringId.InvalidAnalyticsReportingStoreId);

	public SearchAnalyticsReportingDatabase()
	{
	}

	public SearchAnalyticsReportingDatabase(string name, SPDatabaseServiceInstance databaseService)
		: base(name, databaseService)
	{
	}

	public static SearchAnalyticsReportingDatabase CreateInstance(SPFarm farm, SPDatabaseParameters databaseParameters)
	{
		return CreateInstance(farm, databaseParameters, (SPDatabaseValidation)0);
	}

	public static SearchAnalyticsReportingDatabase CreateInstance(SPFarm farm, SPDatabaseParameters databaseParameters, SPDatabaseValidation validationParameters)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return SearchDatabase.CreateInstance<SearchAnalyticsReportingDatabase>(new SearchDatabaseParameters(databaseParameters), validationParameters);
	}

	internal static byte[] GenerateCompositeKey(SPPartitionOptions partitionOptions, Guid tenantId, Guid siteId)
	{
		if (partitionOptions == SPPartitionOptions.UnPartitioned)
		{
			partitionOptions = SPPartitionOptions.UniquePartitionPerSubscription;
		}
		tenantId = SPServiceApplicationUtilities.GetRawPartitionId(partitionOptions, tenantId);
		return GenerateRawCompositeKey(tenantId, siteId);
	}

	internal static byte[] GenerateRawCompositeKey(Guid tenantId, Guid siteId)
	{
		byte[] array = new byte[32];
		Buffer.BlockCopy(tenantId.ToByteArray(), 0, array, 0, 16);
		Buffer.BlockCopy(siteId.ToByteArray(), 0, array, 16, 16);
		return array;
	}

	public static SearchAnalyticsReportingDatabase CreateNew(SPFarm farm, SPDatabaseParameters databaseParameters)
	{
		SearchAnalyticsReportingDatabase searchAnalyticsReportingDatabase = CreateInstance(farm, databaseParameters);
		((SPPersistedObject)searchAnalyticsReportingDatabase).Provision();
		searchAnalyticsReportingDatabase.WriteInitialValues();
		return searchAnalyticsReportingDatabase;
	}

	protected override void WriteInitialValues()
	{
		base.WriteInitialValues();
		if (GetDataRange() == null)
		{
			CreateDataRange(GenerateRawCompositeKey(Guid.Empty, Guid.Empty), null);
		}
	}

	public override void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)FriendlyName);
		val.Information.SetParameter("SPDescription", (object)Description);
	}

	public void EnsureTopologyInConfigDB(AnalyticsReportingStore ars)
	{
	}
}
