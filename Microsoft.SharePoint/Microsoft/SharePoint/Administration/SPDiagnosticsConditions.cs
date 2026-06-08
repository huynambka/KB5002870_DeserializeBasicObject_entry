using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200085F RID: 2143
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDiagnosticsConditions : SPAutoSerializingObject
	{
		// Token: 0x060057DB RID: 22491 RVA: 0x002A4839 File Offset: 0x002A2A39
		public SPDiagnosticsConditions()
		{
		}

		// Token: 0x060057DC RID: 22492 RVA: 0x002A4841 File Offset: 0x002A2A41
		public SPDiagnosticsConditions(bool enabled)
		{
			this.m_List = new List<SPDiagnosticsCondition>();
			this.m_BuiltIns = new List<SPDiagnosticsCondition>();
			this.m_Enabled = enabled;
			this.AddDefaultConditions();
		}

		// Token: 0x060057DD RID: 22493 RVA: 0x002A486C File Offset: 0x002A2A6C
		public void AddCondition(SPDiagnosticsCondition c)
		{
			if (this.m_List == null)
			{
				this.m_List = new List<SPDiagnosticsCondition>();
			}
			this.TrimList();
			this.m_List.Add(c);
		}

		// Token: 0x17001885 RID: 6277
		public SPDiagnosticsCondition this[int index]
		{
			get
			{
				if (this.m_List != null)
				{
					return this.m_List[index];
				}
				return null;
			}
		}

		// Token: 0x17001886 RID: 6278
		// (get) Token: 0x060057DF RID: 22495 RVA: 0x002A48AB File Offset: 0x002A2AAB
		public int Count
		{
			get
			{
				if (this.m_List != null)
				{
					return this.m_List.Count;
				}
				return 0;
			}
		}

		// Token: 0x060057E0 RID: 22496 RVA: 0x002A48C2 File Offset: 0x002A2AC2
		public bool RemoveCondition(SPDiagnosticsCondition c)
		{
			return this.m_List != null && this.m_List.Remove(c);
		}

		// Token: 0x060057E1 RID: 22497 RVA: 0x002A48DC File Offset: 0x002A2ADC
		public bool Enable()
		{
			bool enabled = this.m_Enabled;
			this.m_Enabled = true;
			return enabled;
		}

		// Token: 0x060057E2 RID: 22498 RVA: 0x002A48F8 File Offset: 0x002A2AF8
		public bool Disable()
		{
			bool enabled = this.m_Enabled;
			this.m_Enabled = false;
			return enabled;
		}

		// Token: 0x060057E3 RID: 22499 RVA: 0x002A4914 File Offset: 0x002A2B14
		private void AddDefaultConditions()
		{
			SPDiagnosticsCondition spdiagnosticsCondition = new SPDiagnosticsCondition("DeveloperDashboard", "true", SPDiagnosticsConditionField.UrlParam);
			this.m_BuiltIns.Add(spdiagnosticsCondition);
			spdiagnosticsCondition = new SPDiagnosticsCondition("WSS_DeveloperDashboard", "true", SPDiagnosticsConditionField.Cookie);
			this.m_BuiltIns.Add(spdiagnosticsCondition);
		}

		// Token: 0x060057E4 RID: 22500 RVA: 0x002A495C File Offset: 0x002A2B5C
		internal bool Matches(string userName)
		{
			bool flag;
			using (new SPMonitoredScope("Matching per user conditions for ULS boosting", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter()
			}))
			{
				if (!this.m_Enabled)
				{
					flag = false;
				}
				else
				{
					flag = this.ListMatches(this.m_BuiltIns, userName) || this.ListMatches(this.m_List, userName);
				}
			}
			return flag;
		}

		// Token: 0x060057E5 RID: 22501 RVA: 0x002A49E8 File Offset: 0x002A2BE8
		private bool ListMatches(List<SPDiagnosticsCondition> list, string userName)
		{
			return list != null && list.Exists((SPDiagnosticsCondition c) => c.Matches(userName));
		}

		// Token: 0x060057E6 RID: 22502 RVA: 0x002A4A1C File Offset: 0x002A2C1C
		internal bool Matches(HttpRequest request)
		{
			bool flag;
			using (new SPMonitoredScope("Matching conditions for ULS boosting", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter()
			}))
			{
				if (!this.m_Enabled)
				{
					flag = false;
				}
				else
				{
					flag = this.ListMatches(this.m_BuiltIns, request) || this.ListMatches(this.m_List, request);
				}
			}
			return flag;
		}

		// Token: 0x060057E7 RID: 22503 RVA: 0x002A4AA8 File Offset: 0x002A2CA8
		private bool ListMatches(List<SPDiagnosticsCondition> list, HttpRequest request)
		{
			return list != null && list.Exists((SPDiagnosticsCondition c) => c.Matches(request));
		}

		// Token: 0x060057E8 RID: 22504 RVA: 0x002A4ADC File Offset: 0x002A2CDC
		private void TrimList()
		{
			SPWebService contentService = SPWebService.ContentService;
			if (null == contentService)
			{
				return;
			}
			List<SPDiagnosticsCondition> list = new List<SPDiagnosticsCondition>();
			bool flag = false;
			foreach (SPDiagnosticsCondition spdiagnosticsCondition in this.m_List)
			{
				if (!spdiagnosticsCondition.IsExpired)
				{
					list.Add(spdiagnosticsCondition);
				}
				else
				{
					flag = true;
				}
			}
			if (flag)
			{
				this.m_List = list;
			}
		}

		// Token: 0x0400357D RID: 13693
		[Persisted]
		private List<SPDiagnosticsCondition> m_List;

		// Token: 0x0400357E RID: 13694
		[Persisted]
		private List<SPDiagnosticsCondition> m_BuiltIns;

		// Token: 0x0400357F RID: 13695
		[Persisted]
		private bool m_Enabled;
	}
}
