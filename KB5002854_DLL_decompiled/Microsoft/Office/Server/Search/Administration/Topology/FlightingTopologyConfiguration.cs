using System;
using System.Collections.Generic;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Config;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class FlightingTopologyConfiguration : ITopologyConfiguration
{
	public sealed class Flights
	{
		private bool? overrideGenerateIndexSystems;

		private bool? overrideGenerateGraphIndexSystems;

		public bool TenantPartitioningGenerateIndexSystems => overrideGenerateIndexSystems ?? VariantConfiguration.IsFeatureEnabled((ExpFeatureId)17);

		public bool TenantPartitioningGenerateGraphIndexSystems => overrideGenerateGraphIndexSystems ?? VariantConfiguration.IsFeatureEnabled((ExpFeatureId)18);

		public void OverrideFlights(bool generateIndexSystems, bool generateGraphIndexSystems)
		{
			overrideGenerateIndexSystems = generateIndexSystems;
			overrideGenerateGraphIndexSystems = generateGraphIndexSystems;
		}
	}

	private readonly bool graphServerEnabled;

	private readonly int fastServerIndexSystemsPerNode;

	private readonly int graphServerIndexSystemsPerNode;

	private readonly Flights flights;

	public bool GraphServerEnabled => graphServerEnabled;

	public TimeSpan TenantPartitioningClientCacheTTL { get; private set; }

	public TimeSpan TenantPartitioningSynchronizeInterval { get; private set; }

	public long TenantPartitioningMinimumTenantSizeOnLargeSystems { get; private set; }

	public long TenantPartitioningMaximumMovesPerIndexSystem { get; private set; }

	public long TenantPartitioningMaximumPendingDeleteTenant { get; private set; }

	public TimeSpan TenantPartitioningDeleteTimeout { get; private set; }

	public TimeSpan TenantPartitioningTenantSizeSyncInterval { get; private set; }

	public int PercentageCrawledForMoveSuccess { get; private set; }

	public TimeSpan TenantPartitioningUpdateGroupSyncTimeout { get; private set; }

	private int? GetInt(string name, List<SearchSetting> searchSettings)
	{
		try
		{
			return (int)SearchSetting.GetSetting(new SearchSetting.SearchSettingId(name, SearchSetting.SearchSettingDatabaseType.Config), searchSettings);
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	private TimeSpan? GetMillis(string name, List<SearchSetting> searchSettings)
	{
		int? num = GetInt(name, searchSettings);
		if (!num.HasValue)
		{
			return null;
		}
		return TimeSpan.FromMilliseconds(num.Value);
	}

	public FlightingTopologyConfiguration(bool graphServerEnabled, List<SearchSetting> searchSettings)
		: this(graphServerEnabled, searchSettings, new Flights())
	{
	}

	public FlightingTopologyConfiguration(bool graphServerEnabled, List<SearchSetting> searchSettings, Flights flights)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DefaultTopologyConfiguration val = new DefaultTopologyConfiguration();
		this.flights = flights;
		TenantPartitioningClientCacheTTL = GetMillis(SearchSetting.Setting_TenantPartitioning_ClientCacheTTLMS, searchSettings) ?? val.TenantPartitioningClientCacheTTL;
		TenantPartitioningDeleteTimeout = GetMillis(SearchSetting.Setting_TenantPartitioning_DeleteTimeoutMS, searchSettings) ?? val.TenantPartitioningDeleteTimeout;
		TenantPartitioningSynchronizeInterval = GetMillis(SearchSetting.Setting_TenantPartitioning_SynchronizeIntervalMS, searchSettings) ?? val.TenantPartitioningSynchronizeInterval;
		TenantPartitioningTenantSizeSyncInterval = GetMillis(SearchSetting.Setting_TenantPartitioning_TenantSizeSyncIntervalMS, searchSettings) ?? val.TenantPartitioningTenantSizeSyncInterval;
		TenantPartitioningMaximumMovesPerIndexSystem = ((long?)GetInt(SearchSetting.Setting_TenantPartitioning_MaxMovesPerIndexSystem, searchSettings)) ?? val.TenantPartitioningMaximumMovesPerIndexSystem;
		TenantPartitioningMaximumPendingDeleteTenant = ((long?)GetInt(SearchSetting.Setting_TenantPartitioning_MaxPendingDeleteTenant, searchSettings)) ?? val.TenantPartitioningMaximumPendingDeleteTenant;
		TenantPartitioningMinimumTenantSizeOnLargeSystems = ((long?)GetInt(SearchSetting.Setting_TenantPartitioning_MinTenantSizeOnLargeSystems, searchSettings)) ?? val.TenantPartitioningMinimumTenantSizeOnLargeSystems;
		PercentageCrawledForMoveSuccess = GetInt(SearchSetting.Setting_TenantPartitioning_PercentageCrawledForMoveSuccess, searchSettings) ?? val.PercentageCrawledForMoveSuccess;
		TenantPartitioningUpdateGroupSyncTimeout = GetMillis(SearchSetting.Setting_TenantPartitioning_UpdateGroupSyncTimeoutMS, searchSettings) ?? val.TenantPartitioningUpdateGroupSyncTimeout;
		this.graphServerEnabled = graphServerEnabled;
		fastServerIndexSystemsPerNode = GetInt(SearchSetting.Setting_TenantPartitioning_SmallFSIndexSystemsPerNode, searchSettings) ?? 0;
		if (fastServerIndexSystemsPerNode == 0 && flights.TenantPartitioningGenerateIndexSystems)
		{
			fastServerIndexSystemsPerNode = 1;
		}
		graphServerIndexSystemsPerNode = GetInt(SearchSetting.Setting_TenantPartitioning_SmallGSIndexSystemsPerNode, searchSettings) ?? 0;
		if (graphServerIndexSystemsPerNode == 0 && flights.TenantPartitioningGenerateGraphIndexSystems)
		{
			graphServerIndexSystemsPerNode = 1;
		}
	}

	public int GetSmallIndexSystemsPerPartition(IndexSystemIndexType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if ((int)type == 1)
		{
			return fastServerIndexSystemsPerNode;
		}
		if ((int)type == 2)
		{
			return graphServerIndexSystemsPerNode;
		}
		return 0;
	}
}
