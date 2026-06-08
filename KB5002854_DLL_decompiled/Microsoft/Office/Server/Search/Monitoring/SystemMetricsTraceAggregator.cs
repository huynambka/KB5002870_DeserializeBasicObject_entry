using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Performance;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class SystemMetricsTraceAggregator : CrawlerTraceAggregator<DataBuffer>
{
	private enum VariableProcesses
	{
		IDX_MSSDMN,
		IDX_NODERUNNER,
		NUM_VARIABLE_PROCESSES
	}

	private enum FixedProcessPerfCounterIndices
	{
		TOTAL_CPU,
		TOTAL_MEMORY,
		MSSEARCH_CPU,
		MSSEARCH_MEMORY,
		TIMER_CPU,
		TIMER_MEMORY,
		NUM_FIXED_PROCESS_COUNTERS
	}

	private enum VariableProcessPerfCounterIndices
	{
		MSSDMN_CPU,
		MSSDMN_MEMORY,
		NODERUNNER_CPU,
		NODERUNNER_MEMORY,
		NUM_VARIABLE_PROCESS_COUNTERS
	}

	private enum CounterName
	{
		MEMORY_IN_BYTES,
		CPU_PERCENTAGE,
		NUM_COUNTER_NAMES
	}

	private const string MemoryPercentageName = "% Committed Bytes In Use";

	private const double SIZE_1M = 1048576.0;

	private const int MAX_MSSDMN_PROCESSES = 20;

	private const int MAX_NODERUNNER_PROCESSES = 5;

	private string tableName = "Search_SystemMetrics";

	private string[] CounterNames = new string[2] { "Working Set", "% Processor Time" };

	private string[] VariableProcessNames = new string[2] { "mssdmn", "noderunner" };

	private List<SPColumnDefinition> columnCache = new List<SPColumnDefinition>();

	private int m_numCPU;

	private PerformanceCounter[] FixedProcessesCounters;

	private PerformanceCounter[][][] VariableProcessesCounters = new PerformanceCounter[2][][];

	private double[] FixedProcessesValues;

	private double[] VariableProcessesValues;

	private int[] MaxProcesses = new int[2] { 20, 5 };

	private int[] ProcessCount;

	private IList<SPColumnDefinition> columns
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			if (columnCache.Count == 0)
			{
				columnCache.Add(new SPColumnDefinition("CPUUsage", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("MemoryUsage", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("MssearchCPU", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("MssearchMemory", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("TimerCPU", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("TimerMemory", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("NoderunnerCPU", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("NoderunnerMemory", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("MssdmnCPU", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("MssdmnMemory", SqlDbType.Int));
			}
			return columnCache;
		}
	}

	public SystemMetricsTraceAggregator()
	{
		m_numCPU = Environment.ProcessorCount;
		FixedProcessesValues = new double[6];
		FixedProcessesCounters = new PerformanceCounter[6];
		FixedProcessesCounters[0] = new PerformanceCounter("Processor Information", CounterNames[1], "_Total");
		FixedProcessesCounters[1] = new PerformanceCounter("Memory", "% Committed Bytes In Use");
		FixedProcessesCounters[2] = new PerformanceCounter("Process", CounterNames[1], "mssearch");
		FixedProcessesCounters[3] = new PerformanceCounter("Process", CounterNames[0], "mssearch");
		FixedProcessesCounters[4] = new PerformanceCounter("Process", CounterNames[1], "OWSTIMER");
		FixedProcessesCounters[5] = new PerformanceCounter("Process", CounterNames[0], "OWSTIMER");
		ProcessCount = new int[2];
		VariableProcessesValues = new double[4];
		for (int i = 0; i < 6; i++)
		{
			FixedProcessesValues[i] = 0.0;
			try
			{
				FixedProcessesCounters[i].Initialize(checkForNoData: false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2135950u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SystemMetricsTraceAggregator: Error attempting to initialize FixedProcess counter {0}. {1}", i.ToString(), ex.ToString());
			}
		}
		for (int j = 0; j < 2; j++)
		{
			VariableProcessesCounters[j] = new PerformanceCounter[MaxProcesses[j]][];
			for (int k = 0; k < MaxProcesses[j]; k++)
			{
				string processName = GetProcessName(k, VariableProcessNames[j]);
				VariableProcessesCounters[j][k] = new PerformanceCounter[2];
				for (int l = 0; l < 2; l++)
				{
					VariableProcessesCounters[j][k][l] = new PerformanceCounter("Process", CounterNames[l], processName);
				}
			}
			ProcessCount[j] = 0;
		}
	}

	public override void ProvisionSchema(ILoggingProvider persist)
	{
		persist.CreateTable(tableName, columns);
	}

	public string GetProcessName(int num, string processName)
	{
		if (num == 0)
		{
			return processName;
		}
		return processName + "#" + num;
	}

	public override void Flush(ILoggingProvider persist)
	{
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			for (int i = 0; i < 4; i++)
			{
				VariableProcessesValues[i] = 0.0;
			}
			for (int j = 0; j < 2; j++)
			{
				ProcessCount[j] = 0;
				for (int k = 0; k < MaxProcesses[j]; k++)
				{
					try
					{
						if (VariableProcessesCounters[j][k][1].Initialize(checkForNoData: true))
						{
							ProcessCount[j]++;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2135951u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SystemMetricsTraceAggregator error attempting to initialize VariableProcess counter. {0}", ex.ToString());
					}
				}
			}
			for (int l = 0; l < 6; l++)
			{
				try
				{
					if (FixedProcessesCounters[l].IsInitializationSuccessful)
					{
						FixedProcessesValues[l] = FixedProcessesCounters[l].NextValue(0, 0, initialize: false);
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(2135952u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SystemMetricsTraceAggregator error getting next value {0}", ex2.ToString());
				}
			}
			string text = string.Empty;
			for (int m = 0; m < 2; m++)
			{
				for (int n = 0; n < ProcessCount[m]; n++)
				{
					try
					{
						text = GetProcessName(n, VariableProcessNames[m]);
						VariableProcessesCounters[m][n][0].Initialize(checkForNoData: false);
						if (m == 0)
						{
							if (VariableProcessesCounters[m][n][0].IsInitializationSuccessful)
							{
								VariableProcessesValues[1] += VariableProcessesCounters[m][n][0].NextValue(0, 0, initialize: false);
							}
							if (VariableProcessesCounters[m][n][1].IsInitializationSuccessful)
							{
								VariableProcessesValues[0] += VariableProcessesCounters[m][n][1].NextValue(0, 0, initialize: false);
							}
						}
						else
						{
							if (VariableProcessesCounters[m][n][0].IsInitializationSuccessful)
							{
								VariableProcessesValues[3] += VariableProcessesCounters[m][n][0].NextValue(0, 0, initialize: false);
							}
							if (VariableProcessesCounters[m][n][1].IsInitializationSuccessful)
							{
								VariableProcessesValues[2] += VariableProcessesCounters[m][n][1].NextValue(0, 0, initialize: false);
							}
						}
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(2135953u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SystemMetricsTraceAggregator error getting PDH value for process {0}, {1}", text, ex3.ToString());
					}
				}
			}
			for (int num = 0; num < 2; num++)
			{
				for (int num2 = 0; num2 < MaxProcesses[num]; num2++)
				{
					VariableProcessesCounters[num][num2][1].Dispose();
					VariableProcessesCounters[num][num2][0].Dispose();
				}
			}
			if (!((FixedProcessesValues[2] + FixedProcessesValues[4] + VariableProcessesValues[2] + VariableProcessesValues[0]) / (double)m_numCPU > 100.0))
			{
				persist.WriteDataRowToServer(tableName, columns, utcNow, Environment.MachineName, new object[10]
				{
					FixedProcessesValues[0],
					FixedProcessesValues[1],
					FixedProcessesValues[2] / (double)m_numCPU,
					FixedProcessesValues[3] / 1048576.0,
					FixedProcessesValues[4] / (double)m_numCPU,
					FixedProcessesValues[5] / 1048576.0,
					VariableProcessesValues[2] / (double)m_numCPU,
					VariableProcessesValues[3] / 1048576.0,
					VariableProcessesValues[0] / (double)m_numCPU,
					VariableProcessesValues[1] / 1048576.0
				});
			}
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(2135954u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush system monitoring data. {0}", new object[1] { ex4.ToString() }));
			throw ex4;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser parser)
	{
	}
}
