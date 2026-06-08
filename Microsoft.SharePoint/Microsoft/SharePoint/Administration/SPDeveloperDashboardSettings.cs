using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000857 RID: 2135
	[Guid("004E6437-0067-4c04-AAB4-559421008627")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDeveloperDashboardSettings : SPPersistedObject
	{
		// Token: 0x17001863 RID: 6243
		// (get) Token: 0x0600577F RID: 22399 RVA: 0x002A3030 File Offset: 0x002A1230
		// (set) Token: 0x06005780 RID: 22400 RVA: 0x002A3038 File Offset: 0x002A1238
		public bool UseDisplayLevelForEnabled
		{
			get
			{
				return this.m_UseDisplayLevelForEnabled;
			}
			set
			{
				this.m_UseDisplayLevelForEnabled = value;
			}
		}

		// Token: 0x17001864 RID: 6244
		// (get) Token: 0x06005781 RID: 22401 RVA: 0x002A3041 File Offset: 0x002A1241
		// (set) Token: 0x06005782 RID: 22402 RVA: 0x002A3049 File Offset: 0x002A1249
		public SPDeveloperDashboardLevel DisplayLevel
		{
			get
			{
				return this.m_DisplayLevel;
			}
			set
			{
				this.m_DisplayLevel = value;
			}
		}

		// Token: 0x17001865 RID: 6245
		// (get) Token: 0x06005783 RID: 22403 RVA: 0x002A3052 File Offset: 0x002A1252
		// (set) Token: 0x06005784 RID: 22404 RVA: 0x002A305A File Offset: 0x002A125A
		public bool TraceEnabled
		{
			get
			{
				return this.m_TraceEnabled;
			}
			set
			{
				this.m_TraceEnabled = value;
			}
		}

		// Token: 0x17001866 RID: 6246
		// (get) Token: 0x06005785 RID: 22405 RVA: 0x002A3063 File Offset: 0x002A1263
		// (set) Token: 0x06005786 RID: 22406 RVA: 0x002A306B File Offset: 0x002A126B
		public bool AutoLaunchEnabled
		{
			get
			{
				return this.m_AutoLaunchEnabled;
			}
			set
			{
				this.m_AutoLaunchEnabled = value;
			}
		}

		// Token: 0x17001867 RID: 6247
		// (get) Token: 0x06005787 RID: 22407 RVA: 0x002A3074 File Offset: 0x002A1274
		// (set) Token: 0x06005788 RID: 22408 RVA: 0x002A307C File Offset: 0x002A127C
		public SPBasePermissions RequiredPermissions
		{
			get
			{
				return (SPBasePermissions)this.m_RequiredPermissions;
			}
			set
			{
				this.m_RequiredPermissions = (ulong)value;
			}
		}

		// Token: 0x17001868 RID: 6248
		// (get) Token: 0x06005789 RID: 22409 RVA: 0x002A3085 File Offset: 0x002A1285
		// (set) Token: 0x0600578A RID: 22410 RVA: 0x002A308D File Offset: 0x002A128D
		public int MaximumSQLQueriesToTrack
		{
			get
			{
				return this.m_MaxQueriesToRecord;
			}
			set
			{
				this.m_MaxQueriesToRecord = value;
			}
		}

		// Token: 0x17001869 RID: 6249
		// (get) Token: 0x0600578B RID: 22411 RVA: 0x002A3096 File Offset: 0x002A1296
		// (set) Token: 0x0600578C RID: 22412 RVA: 0x002A309E File Offset: 0x002A129E
		public int MaximumCriticalEventsToTrack
		{
			get
			{
				return this.m_MaxCriticalEventsToRecord;
			}
			set
			{
				this.m_MaxCriticalEventsToRecord = value;
			}
		}

		// Token: 0x1700186A RID: 6250
		// (get) Token: 0x0600578D RID: 22413 RVA: 0x002A30A7 File Offset: 0x002A12A7
		public IList<string> AdditionalEventsToTrack
		{
			get
			{
				return this.m_AdditionalEventsToTrack2;
			}
		}

		// Token: 0x1700186B RID: 6251
		// (get) Token: 0x0600578E RID: 22414 RVA: 0x002A30AF File Offset: 0x002A12AF
		public IList<string> UserScripts
		{
			get
			{
				return this.m_DeveloperDashboardUserScripts;
			}
		}

		// Token: 0x1700186C RID: 6252
		// (get) Token: 0x0600578F RID: 22415 RVA: 0x002A30B7 File Offset: 0x002A12B7
		public SPDiagnosticsConditions DiagnosticsConditions
		{
			get
			{
				return this.m_DiagnosticsConditions;
			}
		}

		// Token: 0x1700186D RID: 6253
		// (get) Token: 0x06005790 RID: 22416 RVA: 0x002A30BF File Offset: 0x002A12BF
		internal IList<string> AlwaysOnUsers
		{
			get
			{
				return this.m_AlwaysOnUsers;
			}
		}

		// Token: 0x1700186E RID: 6254
		// (get) Token: 0x06005791 RID: 22417 RVA: 0x002A30C7 File Offset: 0x002A12C7
		// (set) Token: 0x06005792 RID: 22418 RVA: 0x002A30CF File Offset: 0x002A12CF
		internal string ULSLogShare
		{
			get
			{
				return this.m_ULSLogShare;
			}
			set
			{
				this.m_ULSLogShare = value;
			}
		}

		// Token: 0x06005793 RID: 22419 RVA: 0x002A30D8 File Offset: 0x002A12D8
		public SPDeveloperDashboardSettings()
		{
		}

		// Token: 0x06005794 RID: 22420 RVA: 0x002A313C File Offset: 0x002A133C
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			SPSqlQueryCounter.s_MaxQueriesToRecord = this.m_MaxQueriesToRecord;
			SPCriticalTraceCounter.s_MaxTracesToRecord = this.m_MaxCriticalEventsToRecord;
			DeveloperDashboard.s_AutoLaunchEnabled = this.m_AutoLaunchEnabled;
			DeveloperDashboard.s_DisplayLevel = this.m_DisplayLevel;
			List<uint> list = new List<uint>();
			foreach (string text in this.m_AdditionalEventsToTrack2)
			{
				list.Add(SPDeveloperDashboardSettings.TagToEventId(text));
			}
			SPCriticalTraceCounter.s_AdditionalTracesToRecord = list;
		}

		// Token: 0x06005795 RID: 22421 RVA: 0x002A31D4 File Offset: 0x002A13D4
		protected override void Validate()
		{
			base.Validate();
			foreach (string text in this.m_AdditionalEventsToTrack2)
			{
				SPDeveloperDashboardSettings.TagToEventId(text);
			}
		}

		// Token: 0x06005796 RID: 22422 RVA: 0x002A3230 File Offset: 0x002A1430
		protected override void OnPreCreate()
		{
			base.OnPreCreate();
			if (base.Farm.InitializationSettings.ContainsKey("DevDashboard_UseDisplayLevelForEnabled"))
			{
				this.UseDisplayLevelForEnabled = base.Farm.InitializationSettings.GetValue<bool>("DevDashboard_UseDisplayLevelForEnabled");
			}
		}

		// Token: 0x06005797 RID: 22423 RVA: 0x002A326A File Offset: 0x002A146A
		private static uint TagToEventId(string tag)
		{
			if (tag.Length != 4 && tag.Length != 5)
			{
				throw new ArgumentOutOfRangeException("tag", tag);
			}
			return TaggingUtilities.GetiTagFromTag(tag);
		}

		// Token: 0x06005798 RID: 22424 RVA: 0x002A3290 File Offset: 0x002A1490
		public void EnableDiagnosticMode()
		{
			this.DisplayLevel = SPDeveloperDashboardLevel.OnDemand;
			this.RequiredPermissions = SPBasePermissions.EmptyMask;
			this.TraceEnabled = true;
			this.Update();
		}

		// Token: 0x06005799 RID: 22425 RVA: 0x002A32AE File Offset: 0x002A14AE
		public void DisableDiagnosticMode()
		{
			this.DisplayLevel = SPDeveloperDashboardLevel.Off;
			this.RequiredPermissions = SPBasePermissions.AddAndCustomizePages;
			this.TraceEnabled = false;
			this.m_AutoLaunchEnabled = false;
			this.Update();
		}

		// Token: 0x0600579A RID: 22426 RVA: 0x002A32D8 File Offset: 0x002A14D8
		public override void Update()
		{
			if (this.DisplayLevel == SPDeveloperDashboardLevel.OnDemand || this.DisplayLevel == SPDeveloperDashboardLevel.On)
			{
				SPFarm localOrThrow = SPFarm.LocalOrThrow;
				SPPersistedTypeCollection sppersistedTypeCollection = new SPPersistedTypeCollection(localOrThrow, typeof(SPDiagnosticsProvider));
				this.EnsurePerfMetricProvider(sppersistedTypeCollection, localOrThrow);
				this.EnsureSqlPerfMetricProvider(sppersistedTypeCollection, localOrThrow);
			}
			base.Update();
		}

		// Token: 0x0600579B RID: 22427 RVA: 0x002A3324 File Offset: 0x002A1524
		internal SPDeveloperDashboardSettings(SPWebService service)
			: base(string.Empty, service)
		{
		}

		// Token: 0x0600579C RID: 22428 RVA: 0x002A3390 File Offset: 0x002A1590
		private void EnsurePerfMetricProvider(SPPersistedTypeCollection providers, SPFarm farm)
		{
			bool flag = false;
			if (providers != null)
			{
				foreach (object obj in providers)
				{
					SPDiagnosticsProvider spdiagnosticsProvider = (SPDiagnosticsProvider)obj;
					if (spdiagnosticsProvider is SPDiagnosticsMetricsProvider)
					{
						if (spdiagnosticsProvider.IsDisabled)
						{
							spdiagnosticsProvider.IsDisabled = false;
							spdiagnosticsProvider.Update(true);
						}
						flag = true;
					}
				}
			}
			if (!flag)
			{
				SPTimerService timerService = farm.TimerService;
				new SPDiagnosticsMetricsProvider(timerService)
				{
					IsDisabled = false
				}.Update(true);
			}
		}

		// Token: 0x0600579D RID: 22429 RVA: 0x002A3428 File Offset: 0x002A1628
		private void EnsureSqlPerfMetricProvider(SPPersistedTypeCollection providers, SPFarm farm)
		{
			bool flag = false;
			if (providers != null)
			{
				foreach (object obj in providers)
				{
					SPDiagnosticsProvider spdiagnosticsProvider = (SPDiagnosticsProvider)obj;
					if (spdiagnosticsProvider is SPDiagnosticsXEventQueryDataProvider)
					{
						if (spdiagnosticsProvider.IsDisabled)
						{
							spdiagnosticsProvider.IsDisabled = false;
							spdiagnosticsProvider.Update(true);
						}
						flag = true;
					}
				}
			}
			if (!flag)
			{
				SPTimerService timerService = farm.TimerService;
				new SPDiagnosticsXEventQueryDataProvider(timerService)
				{
					IsDisabled = false
				}.Update(true);
			}
		}

		// Token: 0x04003536 RID: 13622
		[Persisted]
		private SPDeveloperDashboardLevel m_DisplayLevel;

		// Token: 0x04003537 RID: 13623
		[Persisted]
		private int m_MaxQueriesToRecord = 50;

		// Token: 0x04003538 RID: 13624
		[Persisted]
		private int m_MaxCriticalEventsToRecord = 50;

		// Token: 0x04003539 RID: 13625
		[Persisted]
		private bool m_AutoLaunchEnabled;

		// Token: 0x0400353A RID: 13626
		[Persisted]
		private ulong m_RequiredPermissions = 262144UL;

		// Token: 0x0400353B RID: 13627
		[Persisted]
		private bool m_TraceEnabled;

		// Token: 0x0400353C RID: 13628
		[Persisted]
		private List<string> m_AdditionalEventsToTrack2 = new List<string>();

		// Token: 0x0400353D RID: 13629
		[Persisted]
		private List<string> m_DeveloperDashboardUserScripts = new List<string>();

		// Token: 0x0400353E RID: 13630
		[Persisted]
		private SPDiagnosticsConditions m_DiagnosticsConditions = new SPDiagnosticsConditions(true);

		// Token: 0x0400353F RID: 13631
		[Persisted]
		private List<string> m_AlwaysOnUsers = new List<string>();

		// Token: 0x04003540 RID: 13632
		[Persisted]
		private string m_ULSLogShare;

		// Token: 0x04003541 RID: 13633
		[Persisted]
		private bool m_UseDisplayLevelForEnabled = true;
	}
}
