using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("D807DDE5-AB28-4607-B40F-5A30B960706B")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPUsageSolutionSandboxResourceMeasureProvider : SPUsageProvider
{
	internal const string NameOfTable = "SandboxSolutionResourceMeasure";

	internal const string SiteIdColumnName = "SiteId";

	internal const string SolutionIdColumnName = "SolutionId";

	internal const string MaxResourceMeasureNameColumnName = "MaxResourceMeasureName";

	internal const string MaxResourceMeasureColumnName = "MaxResourceMeasure";

	internal const string RecentInvocationCountColumnName = "RecentInvocationCount";

	internal const string OnActivationColumnName = "OnActivation";

	internal const int MaxResourceMeasureNameLength = 256;

	private List<SPColumnDefinition> m_Columns;

	private static SPUsageTableDefinition table;

	public static SPUsageTableDefinition TableDefinition
	{
		get
		{
			if (table == null)
			{
				SPUsageTableDefinition sPUsageTableDefinition = new SPUsageTableDefinition("SandboxSolutionResourceMeasure");
				sPUsageTableDefinition.AddColumn("SiteId", SqlDbType.UniqueIdentifier);
				sPUsageTableDefinition.AddColumn("SolutionId", SqlDbType.UniqueIdentifier);
				sPUsageTableDefinition.AddColumn("MaxResourceMeasureName", SqlDbType.NVarChar, 256);
				sPUsageTableDefinition.AddColumn("MaxResourceMeasure", SqlDbType.Float);
				sPUsageTableDefinition.AddColumn("RecentInvocationCount", SqlDbType.Int);
				sPUsageTableDefinition.AddColumn("OnActivation", SqlDbType.Bit);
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

	public override Type UsageEntryType => typeof(SPUsageSolutionSandboxResourceMeasureEntry);

	public override string Description => SPResource.GetString("SolutionSandboxResourceMeasureProviderDescription");

	public SPUsageSolutionSandboxResourceMeasureProvider()
	{
	}

	public SPUsageSolutionSandboxResourceMeasureProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPUsageSolutionSandboxResourceMeasureEntry(value);
	}
}
