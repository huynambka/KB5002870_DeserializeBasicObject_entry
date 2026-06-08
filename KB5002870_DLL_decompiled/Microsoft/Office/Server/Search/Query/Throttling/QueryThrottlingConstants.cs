using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingConstants
{
	internal static Guid GenericTenantId = SearchObjectOwner.DefaultTenantId;

	internal static QueryThrottlingTier DefaultThrottlingTier = (QueryThrottlingTier)2;

	internal static Dictionary<ThrottlingMachineHealthType, QPPerformanceCounterDefinition> MachineHealthCounterMap = new Dictionary<ThrottlingMachineHealthType, QPPerformanceCounterDefinition> { 
	{
		ThrottlingMachineHealthType.Cpu,
		new QPPerformanceCounterDefinition(".", "Processor", "% Processor Time", "_Total")
	} };

	internal static Dictionary<ThrottlingGateType, LocStringId> ThrottlingMessages = new Dictionary<ThrottlingGateType, LocStringId>
	{
		{
			ThrottlingGateType.Latency,
			(LocStringId)4090
		},
		{
			ThrottlingGateType.CpuQueryProcessing,
			(LocStringId)4091
		},
		{
			ThrottlingGateType.CpuIndex,
			(LocStringId)4092
		},
		{
			ThrottlingGateType.Load,
			(LocStringId)4093
		}
	};
}
