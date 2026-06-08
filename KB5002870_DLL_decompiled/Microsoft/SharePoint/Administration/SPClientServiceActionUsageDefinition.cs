using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("1db69968-54db-414e-8859-1e301da67eb5")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPClientServiceActionUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "ClientServiceActionUsage";

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "ClientServiceActionUsage";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("RequestId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("StartTime", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("Duration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ActionName", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("ExceptionDetails", SqlDbType.NVarChar, 3800));
				list.Add(new SPColumnDefinition("ErrorCode", SqlDbType.Int));
				list.Add(new SPColumnDefinition("QueryCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("QueryDurationSum", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ActionOrder", SqlDbType.Int));
				list.Add(new SPColumnDefinition("CPUDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ManagedMemoryBytes", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ManagedMemoryBytesLOH", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("Description", SqlDbType.NVarChar, 3800));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPClientServiceActionUsageEntry);

	public override string Description => SPResource.GetString("SPClientServiceActionUsageDefinitionDescription");

	public static SPClientServiceActionUsageDefinition Local => SPUsageDefinition.GetLocal<SPClientServiceActionUsageDefinition>();

	public SPClientServiceActionUsageDefinition()
	{
	}

	public SPClientServiceActionUsageDefinition(SPFarm farm)
		: base(farm)
	{
		UsageDatabaseEnabled = false;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPClientServiceActionUsageEntry(value);
	}
}
