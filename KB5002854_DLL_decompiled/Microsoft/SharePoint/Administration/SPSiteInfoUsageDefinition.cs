using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("695b7b8d-7932-4c06-9920-34a95c79602b")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteInfoUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "SiteInfoUsage";

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "SiteInfoUsage";

	public override bool ProvisionSchema => false;

	public override Type UsageEntryType => typeof(SPSiteInfoUsageEntry);

	public override string Description => SPResource.GetString("SPSiteInfoUsageDefinitionDescription");

	public static SPSiteInfoUsageDefinition Local => SPUsageDefinition.GetLocal<SPSiteInfoUsageDefinition>();

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("ContentDBId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("TimeCreated", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("DiskUsed", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DiskQuota", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("LastContentChange", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("SubscriptionId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("Deleted", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("PlatformVersion", SqlDbType.NVarChar, 64));
				list.Add(new SPColumnDefinition("SiteOwnerUserLogin", SqlDbType.NVarChar));
				list.Add(new SPColumnDefinition("SiteOwnerSystemUserKey", SqlDbType.NVarChar));
				list.Add(new SPColumnDefinition("AuditFlags", SqlDbType.Int));
				list.Add(new SPColumnDefinition("TrimAuditLog", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("SiteSecondaryOwnerLogin", SqlDbType.NVarChar));
				list.Add(new SPColumnDefinition("ShareByEmailEnabled", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("ShareByLinkEnabled", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("DocumentCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("SiteUrl", SqlDbType.NVarChar));
				list.Add(new SPColumnDefinition("IsOneDrive", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("SiteOwnerName", SqlDbType.NVarChar));
				list.Add(new SPColumnDefinition("SiteSecondaryOwnerName", SqlDbType.NVarChar));
				list.Add(new SPColumnDefinition("StorageMetricsTotalSize", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("GroupId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("GridFarmId", SqlDbType.Int));
				list.Add(new SPColumnDefinition("SiteClassification", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("HubSiteId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("GeoLocation", SqlDbType.NVarChar, 128));
				list.Add(new SPColumnDefinition("TenantInstanceId", SqlDbType.UniqueIdentifier));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public SPSiteInfoUsageDefinition()
	{
	}

	public SPSiteInfoUsageDefinition(SPFarm farm)
		: base(farm)
	{
		UsageDatabaseEnabled = false;
	}

	public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPSiteInfoUsageEntry(value);
	}
}
