using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("E23929D7-F4A2-46BF-A969-3385DD5D26DB")]
public sealed class VerifyTenantConfiguredRoutingStateJobUsageProvider : SPUsageProvider
{
	internal const string s_TableName = "VerifyTenantConfiguredRoutingStateJobUsage";

	private List<SPColumnDefinition> m_Columns;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("DatabaseName", SqlDbType.NVarChar, 255));
				list.Add(new SPColumnDefinition("GridDBId", SqlDbType.Int));
				list.Add(new SPColumnDefinition("TenantType", SqlDbType.Int));
				list.Add(new SPColumnDefinition("BatchSize", SqlDbType.Int));
				list.Add(new SPColumnDefinition("TotalTenantsCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ProcessedTenantsCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("SuccessCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("NeedsRepairCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("StartTenantIdCursor", SqlDbType.Int));
				list.Add(new SPColumnDefinition("EndTenantIdCursor", SqlDbType.Int));
				list.Add(new SPColumnDefinition("TimeTakenInMs", SqlDbType.BigInt));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override string TableName => "VerifyTenantConfiguredRoutingStateJobUsage";

	public override bool ProvisionSchema => true;

	public override Type UsageEntryType => typeof(VerifyTenantConfiguredRoutingStateJobEntry);

	public override bool Hidden => false;

	public override string Description => "Definition of usage fields for VerifyTenantConfiguredRoutingStateJob runs";

	public VerifyTenantConfiguredRoutingStateJobUsageProvider()
	{
	}

	public VerifyTenantConfiguredRoutingStateJobUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new VerifyTenantConfiguredRoutingStateJobEntry(value);
	}

	public static void EnsureUsageProvider()
	{
		VerifyTenantConfiguredRoutingStateJobUsageProvider local = SPUsageDefinition.GetLocal<VerifyTenantConfiguredRoutingStateJobUsageProvider>();
		if (null != local)
		{
			local.Enabled = true;
			local.Update();
		}
	}
}
