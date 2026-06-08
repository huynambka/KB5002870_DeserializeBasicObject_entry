using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("C1F69028-D4A8-43fb-9656-48261BFF5C3A")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSqlIoUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "SqlIoData";

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "SqlIoData";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("DatabaseName", SqlDbType.NVarChar, 100));
				list.Add(new SPColumnDefinition("TableName", SqlDbType.NVarChar, 100));
				list.Add(new SPColumnDefinition("Caller", SqlDbType.NVarChar, 100));
				list.Add(new SPColumnDefinition("Agent", SqlDbType.NVarChar, 100));
				list.Add(new SPColumnDefinition("LogicalReads", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("LogicalLobReads", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("PhysicalReads", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("PhysicalLobReads", SqlDbType.BigInt));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPSqlIoUsageEntry);

	public override string Description => SPResource.GetString("SPSqlIoUsageDefinitionDescription");

	public static SPSqlIoUsageDefinition Local => SPUsageDefinition.GetLocal<SPSqlIoUsageDefinition>();

	public SPSqlIoUsageDefinition()
	{
	}

	public SPSqlIoUsageDefinition(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPSqlIoUsageEntry(value);
	}
}
