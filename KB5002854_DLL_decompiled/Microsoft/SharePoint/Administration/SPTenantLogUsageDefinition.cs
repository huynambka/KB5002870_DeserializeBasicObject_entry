using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("C9B49AD1-EF35-4822-B246-69F925744DED")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPTenantLogUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "TenantLog";

	private List<SPColumnDefinition> m_Columns;

	[Persisted]
	private DateTime m_LatestLogCollectionTimeInUtc = DateTime.MinValue;

	public override string TableName => "TenantLog";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("CategoryId", SqlDbType.Int));
				list.Add(new SPColumnDefinition("Message", SqlDbType.NVarChar, 1024));
				list.Add(new SPColumnDefinition("Source", SqlDbType.Int));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPTenantLogUsageEntry);

	public override string Description => SPResource.GetString("SPTenantLogUsageDefinitionDescription");

	public static SPTenantLogUsageDefinition Local => SPUsageDefinition.GetLocal<SPTenantLogUsageDefinition>();

	internal DateTime LatestLogCollectionTimeInUtc
	{
		get
		{
			return m_LatestLogCollectionTimeInUtc;
		}
		set
		{
			m_LatestLogCollectionTimeInUtc = value;
		}
	}

	public SPTenantLogUsageDefinition()
	{
	}

	public SPTenantLogUsageDefinition(SPFarm farm)
		: base(farm)
	{
	}

	public override void OnProvisioning()
	{
		base.OnProvisioning();
		List<SPColumnDefinition> list = new List<SPColumnDefinition>();
		list.Add(new SPColumnDefinition("SiteSubscriptionId", SqlDbType.UniqueIdentifier));
		list.Add(new SPColumnDefinition("LogTime", SqlDbType.DateTime, 0, indexInASC: false));
		SPTenantLogUtility.CreateIndex("IX_TenantLog_SiteSubscriptionId", list);
		List<SPColumnDefinition> list2 = new List<SPColumnDefinition>();
		list2.Add(new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier));
		list2.Add(new SPColumnDefinition("SiteSubscriptionId", SqlDbType.UniqueIdentifier));
		list2.Add(new SPColumnDefinition("LogTime", SqlDbType.DateTime, 0, indexInASC: false));
		SPTenantLogUtility.CreateIndex("IX_TenantLog_CorrelationId", list2);
		List<SPColumnDefinition> list3 = new List<SPColumnDefinition>();
		list3.Add(new SPColumnDefinition("UserLogin", SqlDbType.NVarChar, 300));
		list3.Add(new SPColumnDefinition("SiteSubscriptionId", SqlDbType.UniqueIdentifier));
		list3.Add(new SPColumnDefinition("LogTime", SqlDbType.DateTime, 0, indexInASC: false));
		SPTenantLogUtility.CreateIndex("IX_TenantLog_UserLogin", list3);
		SPTenantLogUtility.CreateTVFs();
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPTenantLogUsageEntry(value);
	}
}
