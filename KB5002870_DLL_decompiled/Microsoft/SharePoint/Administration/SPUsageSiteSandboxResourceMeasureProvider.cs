using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("2539AEF4-50F0-47C3-88A1-F43EF718925A")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPUsageSiteSandboxResourceMeasureProvider : SPUsageProvider
{
	internal const string NameOfTable = "SandboxSiteResourceMeasure";

	internal const string SiteIdColumnName = "SiteId";

	internal const string MaxResourceMeasureNameColumnName = "MaxResourceMeasureName";

	internal const string MaxResourceMeasureColumnName = "MaxResourceMeasure";

	internal const string AvgResourceMeasureNameColumnName = "AvgResourceMeasureName";

	internal const string AvgResourceMeasureColumnName = "AvgResourceMeasure";

	private List<SPColumnDefinition> m_Columns;

	private static SPUsageTableDefinition table;

	public static SPUsageTableDefinition TableDefinition
	{
		get
		{
			if (table == null)
			{
				SPUsageTableDefinition sPUsageTableDefinition = new SPUsageTableDefinition("SandboxSiteResourceMeasure");
				sPUsageTableDefinition.AddColumn("SiteId", SqlDbType.UniqueIdentifier);
				sPUsageTableDefinition.AddColumn("MaxResourceMeasureName", SqlDbType.NVarChar, 256);
				sPUsageTableDefinition.AddColumn("MaxResourceMeasure", SqlDbType.Float);
				sPUsageTableDefinition.AddColumn("AvgResourceMeasureName", SqlDbType.NVarChar, 256);
				sPUsageTableDefinition.AddColumn("AvgResourceMeasure", SqlDbType.Float);
				Interlocked.CompareExchange(ref table, sPUsageTableDefinition, null);
			}
			return table;
		}
	}

	public override string TableName => TableDefinition.Name;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				SPUsageTableDefinition tableDefinition = TableDefinition;
				foreach (SPUsageColumnDefinition item in tableDefinition)
				{
					if (-1 != item.Length)
					{
						list.Add(new SPColumnDefinition(item.Name, item.Type, item.Length));
					}
					else
					{
						list.Add(new SPColumnDefinition(item.Name, item.Type));
					}
				}
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPUsageSiteSandboxResourceMeasureEntry);

	public override string Description => SPResource.GetString("SiteSandboxResourceMeasureProviderDescription");

	public SPUsageSiteSandboxResourceMeasureProvider()
	{
	}

	public SPUsageSiteSandboxResourceMeasureProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPUsageSiteSandboxResourceMeasureEntry(value);
	}
}
