using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("f486753b-d115-4285-a390-60dab30a15e3")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBandwidthUsageDefinition : SPUsageProvider
{
	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "BandwidthUsage";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				m_Columns = new List<SPColumnDefinition>();
				m_Columns.Add(new SPColumnDefinition("ComponentId", SqlDbType.Int));
				m_Columns.Add(new SPColumnDefinition("ProductId", SqlDbType.UniqueIdentifier));
				m_Columns.Add(new SPColumnDefinition("RequestUrl", SqlDbType.NVarChar, 260));
				m_Columns.Add(new SPColumnDefinition("AccessType", SqlDbType.Int));
				m_Columns.Add(new SPColumnDefinition("RequestContentLen", SqlDbType.Int));
				m_Columns.Add(new SPColumnDefinition("ResponseContentLen", SqlDbType.Int));
				m_Columns.Add(new SPColumnDefinition("Result", SqlDbType.Int));
				m_Columns.Add(new SPColumnDefinition("Latency", SqlDbType.BigInt));
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPBandwidthUsageEntry);

	public override string Description => SPResource.GetString("SPBandwidthUsageDefinitionDescription");

	public static SPBandwidthUsageDefinition Local => SPUsageDefinition.GetLocal<SPBandwidthUsageDefinition>();

	private SqlSession SqlSession
	{
		get
		{
			if (base.UsageApplication != null && base.UsageApplication.UsageDatabase != null)
			{
				return base.UsageApplication.UsageDatabase.SqlSession;
			}
			return null;
		}
	}

	public SPBandwidthUsageDefinition()
	{
	}

	public SPBandwidthUsageDefinition(SPFarm farm)
		: base(farm)
	{
	}

	public override void OnProvisioning()
	{
		base.OnProvisioning();
		List<SPColumnDefinition> list = new List<SPColumnDefinition>();
		list.Add(new SPColumnDefinition("SiteSubscriptionId", SqlDbType.UniqueIdentifier));
		list.Add(new SPColumnDefinition("ProductId", SqlDbType.UniqueIdentifier));
		list.Add(new SPColumnDefinition("LogTime", SqlDbType.DateTime, 0, indexInASC: false));
		CreateIndex("IX_BandwidthUsage_ProductId", list);
		List<SPColumnDefinition> list2 = new List<SPColumnDefinition>();
		list2.Add(new SPColumnDefinition("SiteSubscriptionId", SqlDbType.UniqueIdentifier));
		list2.Add(new SPColumnDefinition("ComponentId", SqlDbType.Int));
		list2.Add(new SPColumnDefinition("LogTime", SqlDbType.DateTime, 0, indexInASC: false));
		CreateIndex("IX_BandwidthUsage_ComponentId", list2);
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPBandwidthUsageEntry(value);
	}
}
