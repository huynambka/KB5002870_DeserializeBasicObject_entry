using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration;

[Guid("004E6437-0067-4c04-AAB4-559421008627")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDeveloperDashboardSettings : SPPersistedObject
{
	[Persisted]
	private SPDeveloperDashboardLevel m_DisplayLevel;

	[Persisted]
	private int m_MaxQueriesToRecord = 50;

	[Persisted]
	private int m_MaxCriticalEventsToRecord = 50;

	[Persisted]
	private bool m_AutoLaunchEnabled;

	[Persisted]
	private ulong m_RequiredPermissions = 262144uL;

	[Persisted]
	private bool m_TraceEnabled;

	[Persisted]
	private List<string> m_AdditionalEventsToTrack2 = new List<string>();

	[Persisted]
	private List<string> m_DeveloperDashboardUserScripts = new List<string>();

	[Persisted]
	private SPDiagnosticsConditions m_DiagnosticsConditions = new SPDiagnosticsConditions(enabled: true);

	[Persisted]
	private List<string> m_AlwaysOnUsers = new List<string>();

	[Persisted]
	private string m_ULSLogShare;

	[Persisted]
	private bool m_UseDisplayLevelForEnabled = true;

	public bool UseDisplayLevelForEnabled
	{
		get
		{
			return m_UseDisplayLevelForEnabled;
		}
		set
		{
			m_UseDisplayLevelForEnabled = value;
		}
	}

	public SPDeveloperDashboardLevel DisplayLevel
	{
		get
		{
			return m_DisplayLevel;
		}
		set
		{
			m_DisplayLevel = value;
		}
	}

	public bool TraceEnabled
	{
		get
		{
			return m_TraceEnabled;
		}
		set
		{
			m_TraceEnabled = value;
		}
	}

	public bool AutoLaunchEnabled
	{
		get
		{
			return m_AutoLaunchEnabled;
		}
		set
		{
			m_AutoLaunchEnabled = value;
		}
	}

	public SPBasePermissions RequiredPermissions
	{
		get
		{
			return (SPBasePermissions)m_RequiredPermissions;
		}
		set
		{
			m_RequiredPermissions = (ulong)value;
		}
	}

	public int MaximumSQLQueriesToTrack
	{
		get
		{
			return m_MaxQueriesToRecord;
		}
		set
		{
			m_MaxQueriesToRecord = value;
		}
	}

	public int MaximumCriticalEventsToTrack
	{
		get
		{
			return m_MaxCriticalEventsToRecord;
		}
		set
		{
			m_MaxCriticalEventsToRecord = value;
		}
	}

	public IList<string> AdditionalEventsToTrack => m_AdditionalEventsToTrack2;

	public IList<string> UserScripts => m_DeveloperDashboardUserScripts;

	public SPDiagnosticsConditions DiagnosticsConditions => m_DiagnosticsConditions;

	internal IList<string> AlwaysOnUsers => m_AlwaysOnUsers;

	internal string ULSLogShare
	{
		get
		{
			return m_ULSLogShare;
		}
		set
		{
			m_ULSLogShare = value;
		}
	}

	public SPDeveloperDashboardSettings()
	{
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		SPSqlQueryCounter.s_MaxQueriesToRecord = m_MaxQueriesToRecord;
		SPCriticalTraceCounter.s_MaxTracesToRecord = m_MaxCriticalEventsToRecord;
		DeveloperDashboard.s_AutoLaunchEnabled = m_AutoLaunchEnabled;
		DeveloperDashboard.s_DisplayLevel = m_DisplayLevel;
		List<uint> list = new List<uint>();
		foreach (string item in m_AdditionalEventsToTrack2)
		{
			list.Add(TagToEventId(item));
		}
		SPCriticalTraceCounter.s_AdditionalTracesToRecord = list;
	}

	protected override void Validate()
	{
		base.Validate();
		foreach (string item in m_AdditionalEventsToTrack2)
		{
			TagToEventId(item);
		}
	}

	protected override void OnPreCreate()
	{
		base.OnPreCreate();
		if (base.Farm.InitializationSettings.ContainsKey("DevDashboard_UseDisplayLevelForEnabled"))
		{
			UseDisplayLevelForEnabled = base.Farm.InitializationSettings.GetValue<bool>("DevDashboard_UseDisplayLevelForEnabled");
		}
	}

	private static uint TagToEventId(string tag)
	{
		if (tag.Length != 4 && tag.Length != 5)
		{
			throw new ArgumentOutOfRangeException("tag", tag);
		}
		return TaggingUtilities.GetiTagFromTag(tag);
	}

	public void EnableDiagnosticMode()
	{
		DisplayLevel = SPDeveloperDashboardLevel.OnDemand;
		RequiredPermissions = SPBasePermissions.EmptyMask;
		TraceEnabled = true;
		Update();
	}

	public void DisableDiagnosticMode()
	{
		DisplayLevel = SPDeveloperDashboardLevel.Off;
		RequiredPermissions = SPBasePermissions.AddAndCustomizePages;
		TraceEnabled = false;
		m_AutoLaunchEnabled = false;
		Update();
	}

	public override void Update()
	{
		if (DisplayLevel == SPDeveloperDashboardLevel.OnDemand || DisplayLevel == SPDeveloperDashboardLevel.On)
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			SPPersistedTypeCollection providers = new SPPersistedTypeCollection(localOrThrow, typeof(SPDiagnosticsProvider));
			EnsurePerfMetricProvider(providers, localOrThrow);
			EnsureSqlPerfMetricProvider(providers, localOrThrow);
		}
		base.Update();
	}

	internal SPDeveloperDashboardSettings(SPWebService service)
		: base(string.Empty, service)
	{
	}

	private void EnsurePerfMetricProvider(SPPersistedTypeCollection providers, SPFarm farm)
	{
		bool flag = false;
		if (providers != null)
		{
			foreach (SPDiagnosticsProvider provider in providers)
			{
				if (provider is SPDiagnosticsMetricsProvider)
				{
					if (provider.IsDisabled)
					{
						provider.IsDisabled = false;
						provider.Update(ensure: true);
					}
					flag = true;
				}
			}
		}
		if (!flag)
		{
			SPTimerService timerService = farm.TimerService;
			SPDiagnosticsMetricsProvider sPDiagnosticsMetricsProvider = new SPDiagnosticsMetricsProvider(timerService);
			sPDiagnosticsMetricsProvider.IsDisabled = false;
			sPDiagnosticsMetricsProvider.Update(ensure: true);
		}
	}

	private void EnsureSqlPerfMetricProvider(SPPersistedTypeCollection providers, SPFarm farm)
	{
		bool flag = false;
		if (providers != null)
		{
			foreach (SPDiagnosticsProvider provider in providers)
			{
				if (provider is SPDiagnosticsXEventQueryDataProvider)
				{
					if (provider.IsDisabled)
					{
						provider.IsDisabled = false;
						provider.Update(ensure: true);
					}
					flag = true;
				}
			}
		}
		if (!flag)
		{
			SPTimerService timerService = farm.TimerService;
			SPDiagnosticsXEventQueryDataProvider sPDiagnosticsXEventQueryDataProvider = new SPDiagnosticsXEventQueryDataProvider(timerService);
			sPDiagnosticsXEventQueryDataProvider.IsDisabled = false;
			sPDiagnosticsXEventQueryDataProvider.Update(ensure: true);
		}
	}
}
