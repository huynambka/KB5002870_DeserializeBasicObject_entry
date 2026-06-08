using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019CD RID: 6605
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPGeneralPerformanceCategoryDefinition : SPPerformanceCategoryDefinition
	{
		// Token: 0x06010A5D RID: 68189 RVA: 0x0066367C File Offset: 0x0066187C
		public SPGeneralPerformanceCategoryDefinition()
		{
		}

		// Token: 0x06010A5E RID: 68190 RVA: 0x00663684 File Offset: 0x00661884
		public SPGeneralPerformanceCategoryDefinition(string categoryName, IList<string> counterNames)
			: base(categoryName, counterNames)
		{
		}

		// Token: 0x06010A5F RID: 68191 RVA: 0x0066368E File Offset: 0x0066188E
		public SPGeneralPerformanceCategoryDefinition(string categoryName, IList<string> counterNames, IList<string> instanceNames)
			: base(categoryName, counterNames)
		{
			this.m_InstanceNames = new List<string>(instanceNames);
		}

		// Token: 0x06010A60 RID: 68192 RVA: 0x006636A4 File Offset: 0x006618A4
		public SPGeneralPerformanceCategoryDefinition(string categoryName, IList<string> counterNames, bool monitorAllInstances)
			: base(categoryName, counterNames)
		{
			this.m_MonitorAllInstances = monitorAllInstances;
		}

		// Token: 0x1700528C RID: 21132
		// (get) Token: 0x06010A61 RID: 68193 RVA: 0x006636B8 File Offset: 0x006618B8
		public override IList<string> InstanceNames
		{
			get
			{
				if (this.m_MonitorAllInstances)
				{
					return new List<string> { "*" };
				}
				return this.m_InstanceNames;
			}
		}

		// Token: 0x1700528D RID: 21133
		// (get) Token: 0x06010A62 RID: 68194 RVA: 0x006636E6 File Offset: 0x006618E6
		// (set) Token: 0x06010A63 RID: 68195 RVA: 0x006636EE File Offset: 0x006618EE
		public bool MonitorAllInstances
		{
			get
			{
				return this.m_MonitorAllInstances;
			}
			set
			{
				this.m_MonitorAllInstances = value;
			}
		}

		// Token: 0x06010A64 RID: 68196 RVA: 0x00663714 File Offset: 0x00661914
		public override bool ShouldMonitorInstance(string instanceName)
		{
			if (this.m_MonitorAllInstances)
			{
				return true;
			}
			bool flag = false;
			string cleanedInstanceName = SPGeneralPerformanceCategoryDefinition.CleanupInstanceName(instanceName);
			if (!string.IsNullOrEmpty(instanceName) && this.m_InstanceNames != null)
			{
				flag = this.m_InstanceNames.Exists((string element) => 0 == string.Compare(cleanedInstanceName, element, StringComparison.OrdinalIgnoreCase));
			}
			return flag;
		}

		// Token: 0x06010A65 RID: 68197 RVA: 0x0066376F File Offset: 0x0066196F
		public override void AddInstance(string instanceName)
		{
			if (string.IsNullOrEmpty(instanceName))
			{
				return;
			}
			if (this.m_InstanceNames == null)
			{
				this.m_InstanceNames = new List<string>();
			}
			instanceName = instanceName.ToUpperInvariant();
			if (!this.ShouldMonitorInstance(instanceName))
			{
				this.m_InstanceNames.Add(instanceName);
			}
		}

		// Token: 0x06010A66 RID: 68198 RVA: 0x006637AA File Offset: 0x006619AA
		public override void RemoveInstance(string instanceName)
		{
			if (string.IsNullOrEmpty(instanceName))
			{
				return;
			}
			if (this.MonitorAllInstances)
			{
				throw new InvalidOperationException("This category definition monitors all instances. Cannot remove a single instance");
			}
			this.m_InstanceNames.Remove(instanceName.ToUpperInvariant());
		}

		// Token: 0x06010A67 RID: 68199 RVA: 0x006637DC File Offset: 0x006619DC
		private static string CleanupInstanceName(string instanceName)
		{
			int num = instanceName.IndexOf('#');
			string text;
			if (num > 0)
			{
				text = instanceName.Remove(num);
			}
			else
			{
				text = instanceName;
			}
			return text;
		}

		// Token: 0x0400AA71 RID: 43633
		[Persisted]
		private bool m_MonitorAllInstances;

		// Token: 0x0400AA72 RID: 43634
		[Persisted]
		private List<string> m_InstanceNames;
	}
}
