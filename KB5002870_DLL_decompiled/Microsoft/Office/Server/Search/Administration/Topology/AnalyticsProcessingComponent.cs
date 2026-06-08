using System;

namespace Microsoft.Office.Server.Search.Administration.Topology;

public sealed class AnalyticsProcessingComponent : Component
{
	private const string NumProcessingTasksInParallelKeyName = "NumProcessingTasksInParallel";

	private const string MaxSortMemoryInMBKeyName = "MaxSortMemoryInMB";

	internal override string AdminAgentName => "AnalysisEngine";

	public uint NumProcessingTasksInParallel
	{
		get
		{
			if (base.Properties.ContainsKey("NumProcessingTasksInParallel"))
			{
				uint num = Convert.ToUInt32(base.Properties["NumProcessingTasksInParallel"]);
				if (num != 0)
				{
					return num;
				}
			}
			return DefaultNumProcessingTasksInParallel();
		}
		set
		{
			base.Properties["NumProcessingTasksInParallel"] = value.ToString();
		}
	}

	public uint MaxSortMemoryInMB
	{
		get
		{
			if (base.Properties.ContainsKey("MaxSortMemoryInMB"))
			{
				uint num = Convert.ToUInt32(base.Properties["MaxSortMemoryInMB"]);
				if (num != 0)
				{
					return num;
				}
			}
			return DefaultMaxSortMemoryInMB();
		}
		set
		{
			base.Properties["MaxSortMemoryInMB"] = value.ToString();
		}
	}

	public AnalyticsProcessingComponent()
	{
	}

	public AnalyticsProcessingComponent(string serverName)
		: base(serverName)
	{
	}

	public AnalyticsProcessingComponent(Guid serverId)
		: base(serverId)
	{
	}

	private uint DefaultNumProcessingTasksInParallel()
	{
		if (SearchAdminUtils.IsStandalone() || SearchAdminUtils.IsSPFSKU())
		{
			return 2u;
		}
		if (SearchAdminUtils.IsSpo())
		{
			return 12u;
		}
		return 4u;
	}

	private uint DefaultMaxSortMemoryInMB()
	{
		return DefaultNumProcessingTasksInParallel() * 100;
	}
}
