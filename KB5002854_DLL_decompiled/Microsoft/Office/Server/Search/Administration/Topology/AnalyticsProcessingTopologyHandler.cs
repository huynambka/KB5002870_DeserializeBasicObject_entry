using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class AnalyticsProcessingTopologyHandler : CeresTopologyHandler
{
	private const int analysisEngineTimeout = 3600;

	public AnalyticsProcessingTopologyHandler(ISearchTopologyManager manager, SearchTopology topology)
		: base(manager, typeof(AnalyticsProcessingComponent), topology)
	{
	}

	public override void Validate(SearchTopology previousTopology, SearchTopology newTopology)
	{
		if (newTopology.ConstellationType == ConstellationTypes.Full)
		{
			base.Validate(previousTopology, newTopology);
		}
		else if (newTopology.Components.Any((Component x) => x.GetType() == base.ComponentType))
		{
			throw new InvalidTopologyException("Index topology cannot contain analytics components, constellation " + newTopology.ConstellationName);
		}
	}

	public override void RedistributeData(SearchTopology previousTopology, SearchTopology newTopology)
	{
		if (newTopology == null)
		{
			return;
		}
		IEnumerable<AnalyticsProcessingComponent> enumerable = new List<AnalyticsProcessingComponent>();
		if (previousTopology != null)
		{
			enumerable = previousTopology.Components.OfType<AnalyticsProcessingComponent>();
		}
		IEnumerable<AnalyticsProcessingComponent> enumerable2 = newTopology.Components.OfType<AnalyticsProcessingComponent>();
		List<string> list = new List<string>();
		foreach (AnalyticsProcessingComponent item in enumerable)
		{
			bool flag = false;
			foreach (AnalyticsProcessingComponent item2 in enumerable2)
			{
				if (item.EqualsDeployment(item2))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(item.Name);
				ULS.SendTraceTag(1369180u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Analytics Processing Component {0} no longer exists in the new topology", item.Name);
			}
		}
		int num = 0;
		foreach (AnalyticsProcessingComponent item3 in enumerable)
		{
			num += (int)item3.NumProcessingTasksInParallel;
		}
		int num2 = 0;
		foreach (AnalyticsProcessingComponent item4 in enumerable2)
		{
			num2 += (int)item4.NumProcessingTasksInParallel;
		}
		bool flag2 = num != num2;
		int num3 = enumerable.Count();
		int num4 = enumerable2.Count();
		bool flag3 = num3 != num4;
		if (list.Count > 0 || flag3 || flag2)
		{
			DoRedistributeData(list, num2, num4);
		}
	}

	private void DoRedistributeData(List<string> removedWorkers, int sumProcessingTasksInParallel, int numberOfWorkers)
	{
		int millisecondsTimeout = 10000;
		StepwiseTimer stepwiseTimer = new StepwiseTimer(new int[2] { 0, 60 }, 3600);
		ULS.SendTraceTag(17129688u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Starting redistribution of data for analysis engine, constellation {0}", base.ConstellationName);
		bool flag = false;
		while (true)
		{
			SystemClient systemClient = GetSystemClient();
			try
			{
				try
				{
					IAnalysisEngineAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IAnalysisEngineAgent>(((AbstractSystemClient)systemClient).NodeName, "AnalysisEngineComponent");
					((IContextChannel)managementAgentClient).OperationTimeout = TimeSpan.FromMinutes(10.0);
					managementAgentClient.RedistributeData((IEnumerable<string>)removedWorkers, sumProcessingTasksInParallel, numberOfWorkers);
					if (flag)
					{
						ULS.SendTraceTag(17129689u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Redistribution of data for analysis engine completed successfully after retrying, constellation {0}", base.ConstellationName);
					}
					else
					{
						ULS.SendTraceTag(17129690u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Redistribution of data for analysis engine completed successfully, constellation {0}", base.ConstellationName);
					}
					break;
				}
				catch (Exception ex)
				{
					if (stepwiseTimer.FinalTimeout())
					{
						ULS.SendTraceTag(17129691u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Failed to redistribute data in Analysis Engine, constellation {0}: {1}", base.ConstellationName, ex);
						throw;
					}
					if (stepwiseTimer.Timeout())
					{
						ULS.SendTraceTag(17129692u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to redistribute data in Analysis Engine, constellation {0}: {1}, will try again", base.ConstellationName, ex.Message);
					}
					flag = true;
				}
				try
				{
					if (!Manager.Admin.ValidateSystemClientConnection(base.ConstellationName))
					{
						throw new InvalidOperationException("Manager.Admin.ValidateSystemClientConnection() returned false");
					}
					Manager.Admin.Disconnect();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(17129693u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Reconnect to admin node during redistribution of data failed, will try again: {0}", ex2);
				}
				Thread.Sleep(millisecondsTimeout);
			}
			finally
			{
				((IDisposable)systemClient)?.Dispose();
			}
		}
	}
}
