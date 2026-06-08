using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Management.Automation;
using Microsoft.Ceres.CoreServices.Admin;
using Microsoft.Ceres.CoreServices.Services.HealthCheck;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.CoreServices.Services.SystemManager.Constellation;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchStatus")]
internal sealed class GetSearchStatus : SPGetCmdletBase<object>
{
	private const string StatusLabel = "Status";

	private const string DescriptionLabel = "State";

	private SearchServiceApplication ssa;

	private ISearchTopology searchTopology;

	private bool text;

	private bool detailed;

	private bool primary;

	private bool constellation;

	private bool jobStatus;

	private bool detailSearchRuntime;

	private bool healthReport;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchApplication"] = value;
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
	public SearchTopologyPipeBind SearchTopology
	{
		get
		{
			return (SearchTopologyPipeBind)((SPCmdlet)this).Fields["SearchTopology"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchTopology"] = value;
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = false)]
	public SwitchParameter Primary
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return SwitchParameter.op_Implicit(primary);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			primary = SwitchParameter.op_Implicit(value);
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = false)]
	public SwitchParameter Text
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return SwitchParameter.op_Implicit(text);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			text = SwitchParameter.op_Implicit(value);
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = false)]
	public SwitchParameter Detailed
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return SwitchParameter.op_Implicit(detailed);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			detailed = SwitchParameter.op_Implicit(value);
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = false)]
	public SwitchParameter Constellation
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return SwitchParameter.op_Implicit(constellation);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			constellation = SwitchParameter.op_Implicit(value);
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = false)]
	public SwitchParameter JobStatus
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return SwitchParameter.op_Implicit(jobStatus);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			jobStatus = SwitchParameter.op_Implicit(value);
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = false)]
	public SwitchParameter HealthReport
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return SwitchParameter.op_Implicit(healthReport);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			healthReport = SwitchParameter.op_Implicit(value);
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = false)]
	public SwitchParameter DetailSearchRuntime
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return SwitchParameter.op_Implicit(detailSearchRuntime);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			detailSearchRuntime = SwitchParameter.op_Implicit(value);
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = false)]
	public string Component { get; set; }

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
		ssa = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		searchTopology = ((SearchTopology != null) ? SearchTopology.Read(SearchApplication) : ssa.ActiveTopology);
	}

	protected override IEnumerable<object> RetrieveDataObjects()
	{
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		List<object> list = new List<object>();
		SystemClient systemClient = searchTopology.GetSystemClient();
		try
		{
			string text = ((!string.IsNullOrEmpty(Component)) ? Component : ((AbstractSystemClient)systemClient).NodeName);
			if (constellation)
			{
				INodeControllerManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<INodeControllerManagementAgent>(text, "NodeController");
				using (managementAgentClient as IDisposable)
				{
					list.AddRange(GetConstellationStatus(managementAgentClient));
				}
			}
			else if (healthReport)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "{0}.HealthReport", new object[1] { text });
				IHealthReporterManagementAgent managementAgentClient2 = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IHealthReporterManagementAgent>(text, text2);
				using (managementAgentClient2 as IDisposable)
				{
					if (!managementAgentClient2.HealthStatusOk)
					{
						WriteLine("** Health status for {0} is NOT OK **", managementAgentClient2.HealthStatusOk);
					}
					list.AddRange(GetHealthReport(managementAgentClient2));
				}
			}
			else
			{
				IAdminServiceManagementAgent managementAgentClient3 = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IAdminServiceManagementAgent>(text, "AdminService");
				using (managementAgentClient3 as IDisposable)
				{
					if (primary)
					{
						WriteLine("Primary = {0}", managementAgentClient3.IsPrimary);
						list.Add(managementAgentClient3.IsPrimary);
					}
					else if (detailSearchRuntime)
					{
						list.Add(GetSystemConfiguration(managementAgentClient3));
					}
					else if (jobStatus)
					{
						list.AddRange(GetJobStatus(managementAgentClient3));
					}
					else
					{
						list.AddRange(GetSystemInfo(managementAgentClient3));
						if ((int)searchTopology.ConstellationType == 0)
						{
							list.AddRange(GetCrawlComponents());
						}
						WriteSystemInfo(list);
					}
				}
			}
		}
		finally
		{
			((IDisposable)systemClient)?.Dispose();
		}
		if (this.text)
		{
			list.Clear();
		}
		return list;
	}

	private IEnumerable<SearchStatusInfo> GetConstellationStatus(INodeControllerManagementAgent agent)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		List<SearchStatusInfo> list = new List<SearchStatusInfo>();
		ConstellationStatus constellationStatus = agent.GetConstellationStatus();
		list.Add(new SearchStatusInfo("AppliedConstellationVersion", constellationStatus.AppliedConstellationVersion));
		list.Add(new SearchStatusInfo("CurrentConstellationVersion", constellationStatus.CurrentConstellationVersion));
		list.Add(new SearchStatusInfo("CurrentOperation", ((object)constellationStatus.CurrentOperation).ToString()));
		list.Add(new SearchStatusInfo("LastAppliedOperation", ((object)constellationStatus.LastAppliedOperation).ToString()));
		list.Add(new SearchStatusInfo("LastOperationCompleted", constellationStatus.LastOperationCompleted));
		list.Add(new SearchStatusInfo("LastOperationStart", constellationStatus.LastOperationStart));
		list.Add(new SearchStatusInfo("StatusMessage", constellationStatus.StatusMessage));
		list.Add(new SearchStatusInfo("WasHotReconfigured", constellationStatus.WasHotReconfigured.ToString()));
		int num = list.Aggregate(0, (int val, SearchStatusInfo info) => Math.Max(val, info.Name.Length));
		string format = "{0,-" + num + "} : {1}";
		foreach (SearchStatusInfo item in list)
		{
			WriteLine(format, item.Name, item.Message);
		}
		return list;
	}

	private IEnumerable<SearchStatusInfo> GetHealthReport(IHealthReporterManagementAgent healthReporterManagementAgent)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between I4 and Unknown
		List<SearchStatusInfo> list = new List<SearchStatusInfo>();
		IEnumerable<HealthReportItem> healthStatus = healthReporterManagementAgent.HealthStatus;
		int num = healthStatus.Aggregate(0, (int val, HealthReportItem item) => Math.Max(val, item.Id.Length));
		string format = "{0,-" + num + "} : {1} [{2}]";
		foreach (HealthReportItem item in healthStatus)
		{
			if (detailed || 1 <= (int)item.Level)
			{
				list.Add(new SearchStatusInfo(item.Id, item.Message)
				{
					Level = ((object)item.Level).ToString()
				});
				WriteLine(format, item.Id, item.Message, item.Level);
			}
		}
		return list;
	}

	private string GetSystemConfiguration(IAdminServiceManagementAgent basicAdmin)
	{
		string text = basicAdmin.SystemConfiguration();
		WriteLine(text);
		return text;
	}

	private IEnumerable<SearchStatusInfo> GetJobStatus(IAdminServiceManagementAgent basicAdmin)
	{
		IEnumerable<SystemStatusInfo> enumerable = basicAdmin.SystemStatus();
		foreach (SystemStatusInfo item in enumerable)
		{
			int num = Math.Max("Status".Length, GetLongestString(item.ExtendedStatus.Keys));
			string format = "{0,-" + num + "} : {1}";
			WriteLine(format, "Name", item.ActivityName);
			WriteLine(format, "Status", item.StatusString);
			foreach (KeyValuePair<string, string> item2 in item.ExtendedStatus)
			{
				WriteLine(format, item2.Key, item2.Value);
			}
			WriteLine();
		}
		return enumerable.Select((SystemStatusInfo info) => new SearchStatusInfo(info.ActivityName, info.StatusString, info.ExtendedStatus));
	}

	private void WriteSystemInfo(IEnumerable<object> result)
	{
		foreach (SearchStatusInfo item in result.OfType<SearchStatusInfo>())
		{
			bool flag = item.State == "Active";
			int num = Math.Max("State".Length, GetLongestString(item.Details.Keys));
			if (!flag && num < "State".Length)
			{
				num = "State".Length;
			}
			string format = string.Format(CultureInfo.InvariantCulture, "{{0,-{0}}} : {{1}}", new object[1] { num });
			WriteLine(format, "Name", item.Name);
			WriteLine(format, "State", item.State);
			if (!flag)
			{
				WriteLine(format, "State", item.Message);
			}
			foreach (KeyValuePair<string, string> detail in item.Details)
			{
				WriteLine(format, detail.Key, detail.Value);
			}
			WriteLine();
		}
	}

	private static IEnumerable<SearchStatusInfo> GetSystemInfo(IAdminServiceManagementAgent basicAdmin)
	{
		return from info in basicAdmin.SystemInfo()
			select new SearchStatusInfo(info.Name, ((object)info.State).ToString(), ((int)info.State != 1) ? info.Description : string.Empty, info.Details);
	}

	private IEnumerable<SearchStatusInfo> GetCrawlComponents()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		CrawlComponentCollection crawlComponents = ssa.CrawlComponents;
		List<SearchStatusInfo> list = new List<SearchStatusInfo>();
		foreach (CrawlComponent item in (IEnumerable<CrawlComponent>)crawlComponents)
		{
			SearchStatusInfo searchStatusInfo = new SearchStatusInfo(item.DisplayName, ((object)SearchAdminUtils.GetSearchCrawlState(((SearchComponent<CrawlComponentState>)(object)item).State)).ToString(), ((int)((SearchComponent<CrawlComponentState>)(object)item).State != 1) ? ((object)((SearchComponent<CrawlComponentState>)(object)item).State).ToString() : string.Empty);
			if (!string.IsNullOrEmpty(((SearchComponent)item).ServerName))
			{
				searchStatusInfo.AddDetail("Host", ((SearchComponent)item).ServerName);
			}
			list.Add(searchStatusInfo);
		}
		return list;
	}

	private void WriteLine(string format, params object[] arg)
	{
		WriteLine(string.Format(CultureInfo.CurrentCulture, format, arg));
	}

	private void WriteLine(string s)
	{
		if (text)
		{
			Console.WriteLine(s);
		}
	}

	private void WriteLine()
	{
		WriteLine(string.Empty);
	}

	private static int GetLongestString(IEnumerable<string> strings)
	{
		return strings.Aggregate(0, (int current, string key) => Math.Max(current, key.Length));
	}
}
