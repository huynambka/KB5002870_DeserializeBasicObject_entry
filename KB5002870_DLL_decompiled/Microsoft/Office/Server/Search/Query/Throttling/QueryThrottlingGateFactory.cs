using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingGateFactory
{
	private delegate IQueryThrottlingGate CreateGateDelegate(ThrottlingGateType gateType);

	private Dictionary<ThrottlingGateType, CreateGateDelegate> m_createGateDelegates;

	internal QueryThrottlingComponent ThrottlingComponent { get; private set; }

	internal QueryThrottlingGateFactory(QueryThrottlingComponent component)
	{
		ThrottlingComponent = component;
		m_createGateDelegates = new Dictionary<ThrottlingGateType, CreateGateDelegate>
		{
			{
				ThrottlingGateType.Latency,
				CreateLatencyGate
			},
			{
				ThrottlingGateType.CpuQueryProcessing,
				CreateCpuQueryProcessingGate
			},
			{
				ThrottlingGateType.CpuIndex,
				CreateCpuIndexGate
			},
			{
				ThrottlingGateType.Load,
				CreateLoadGate
			}
		};
	}

	internal IQueryThrottlingGate CreateOrRetrieveGate(ThrottlingGateType gateType, out bool gateChanged)
	{
		IQueryThrottlingGate queryThrottlingGate = null;
		gateChanged = false;
		bool flag = false;
		switch (gateType)
		{
		case ThrottlingGateType.Latency:
			flag = ThrottlingComponent.SearchApplication.LatencyBasedQueryThrottling;
			break;
		case ThrottlingGateType.CpuQueryProcessing:
			flag = ThrottlingComponent.SearchApplication.CpuBasedQueryThrottling;
			break;
		case ThrottlingGateType.CpuIndex:
			flag = ThrottlingComponent.SearchApplication.CpuBasedQueryThrottling;
			break;
		case ThrottlingGateType.Load:
			flag = ThrottlingComponent.SearchApplication.LoadBasedQueryThrottling;
			break;
		default:
			ULS.SendTraceTag(1439365u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Unsupported gate type {0}", gateType.ToString());
			return null;
		}
		return AddOrUpdateGate(flag, gateType, out gateChanged);
	}

	private IQueryThrottlingGate AddOrUpdateGate(bool gateActive, ThrottlingGateType gateType, out bool gateChanged)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439366u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Updating throttling gate {0}", gateType.ToString());
		}
		IQueryThrottlingGate queryThrottlingGate = null;
		gateChanged = false;
		queryThrottlingGate = ThrottlingComponent.GetThrottlingGate(gateType);
		if (gateActive)
		{
			if (queryThrottlingGate == null)
			{
				ULS.SendTraceTag(1439367u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "Enabling throttling gate {0}", gateType.ToString());
				CreateGateDelegate createGateDelegate = m_createGateDelegates[gateType];
				queryThrottlingGate = createGateDelegate(gateType);
				if (ThrottlingComponent.AddThrottlingGate(queryThrottlingGate))
				{
					gateChanged = true;
				}
				else
				{
					ULS.SendTraceTag(1439368u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose, "Gate {0} was already present in the throttling component", gateType.ToString());
				}
			}
		}
		else if (queryThrottlingGate != null)
		{
			ULS.SendTraceTag(1439369u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "Disabling throttling gate {0}", gateType.ToString());
			if (!ThrottlingComponent.RemoveThrottlingGate(queryThrottlingGate))
			{
				ULS.SendTraceTag(1439370u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose, "Throttling gate {0} was already removed from the throttling component", gateType.ToString());
			}
			queryThrottlingGate = null;
			gateChanged = true;
		}
		return queryThrottlingGate;
	}

	private IQueryThrottlingGate CreateLatencyGate(ThrottlingGateType gateType)
	{
		return new QueryThrottlingLatencyTrendGate(ThrottlingComponent, gateType);
	}

	private IQueryThrottlingGate CreateCpuQueryProcessingGate(ThrottlingGateType gateType)
	{
		return new QueryThrottlingMachineHealthGate(ThrottlingComponent, gateType, ThrottlingMachineHealthComponentRole.QueryProcessing, ThrottlingMachineHealthType.Cpu);
	}

	private IQueryThrottlingGate CreateCpuIndexGate(ThrottlingGateType gateType)
	{
		return new QueryThrottlingMachineHealthGate(ThrottlingComponent, gateType, ThrottlingMachineHealthComponentRole.Index, ThrottlingMachineHealthType.Cpu);
	}

	private IQueryThrottlingGate CreateLoadGate(ThrottlingGateType gateType)
	{
		return new QueryThrottlingLoadTrendGate(ThrottlingComponent, gateType);
	}
}
