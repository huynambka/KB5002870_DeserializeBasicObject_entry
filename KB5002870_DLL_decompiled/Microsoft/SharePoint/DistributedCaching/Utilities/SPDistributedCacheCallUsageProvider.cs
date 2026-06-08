using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Guid("18DAD834-F4AF-4F5F-A8D8-AEC4E90C665D")]
public sealed class SPDistributedCacheCallUsageProvider : SPUsageProvider
{
	internal const string s_TableName = "SPDistributedCacheCalls";

	private List<SPColumnDefinition> m_Columns;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("DistributedCacheName", SqlDbType.NVarChar, 255));
				list.Add(new SPColumnDefinition("DistributedCacheApiName", SqlDbType.NVarChar, 255));
				list.Add(new SPColumnDefinition("DistributedCacheApiDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheObjectSize", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheMisses", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheHits", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheFailures", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheObjectsRequested", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheFailedRequestEndPoint", SqlDbType.NVarChar, 128));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override string TableName => "SPDistributedCacheCalls";

	public override bool ProvisionSchema => true;

	public override Type UsageEntryType => typeof(SPDistributedCacheUsageEntry);

	public override bool Hidden => false;

	public override string Description => "Definition of usage fields for SPDistributedCache calls";

	public SPDistributedCacheCallUsageProvider()
	{
	}

	public SPDistributedCacheCallUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPDistributedCacheUsageEntry(value);
	}

	public static void RegisterUsageProvider()
	{
		SPDistributedCacheCallUsageProvider local = SPUsageDefinition.GetLocal<SPDistributedCacheCallUsageProvider>();
		if (null != local)
		{
			local.Enabled = true;
			local.Update();
		}
	}
}
