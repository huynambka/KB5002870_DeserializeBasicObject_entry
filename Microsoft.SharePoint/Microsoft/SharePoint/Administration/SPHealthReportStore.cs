using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000900 RID: 2304
	[Guid("708D9802-A6AF-40a2-86A5-F7018D589161")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPHealthReportStore : SPPersistedObject
	{
		// Token: 0x17001AC9 RID: 6857
		// (get) Token: 0x06005FA9 RID: 24489 RVA: 0x002D839C File Offset: 0x002D659C
		public static SPHealthReportStore Local
		{
			get
			{
				SPHealthReportStore sphealthReportStore = null;
				if (SPFarm.Local != null)
				{
					sphealthReportStore = SPFarm.Local.GetChild<SPHealthReportStore>("HealthReportSQL");
				}
				return sphealthReportStore;
			}
		}

		// Token: 0x17001ACA RID: 6858
		// (get) Token: 0x06005FAA RID: 24490 RVA: 0x002D83E0 File Offset: 0x002D65E0
		public ReadOnlyCollection<SPHealthReportCreationData> AllReports
		{
			get
			{
				List<SPHealthReportCreationData> list = new List<SPHealthReportCreationData>(this.m_CreationData.Values);
				list.Sort((SPHealthReportCreationData first, SPHealthReportCreationData second) => string.Compare(first.Name, second.Name, StringComparison.CurrentCultureIgnoreCase));
				return new ReadOnlyCollection<SPHealthReportCreationData>(list);
			}
		}

		// Token: 0x06005FAB RID: 24491 RVA: 0x002D8427 File Offset: 0x002D6627
		public void AddHealthReport(SPHealthReportCreationData creationData)
		{
			if (creationData == null)
			{
				throw new ArgumentNullException("creationData");
			}
			this.m_CreationData[creationData.Name.ToUpperInvariant()] = creationData;
		}

		// Token: 0x06005FAC RID: 24492 RVA: 0x002D8450 File Offset: 0x002D6650
		public void RemoveHealthReport(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Equals(SPHealthReportStore.TOPACTIVEUSER, StringComparison.OrdinalIgnoreCase) || name.Equals(SPHealthReportStore.SLOWESTPAGE, StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(SPResource.GetString("BuiltInReportCannotDelete", new object[] { name }));
			}
			this.m_CreationData.Remove(name.ToUpperInvariant());
		}

		// Token: 0x06005FAD RID: 24493 RVA: 0x002D84B5 File Offset: 0x002D66B5
		public bool Contains(string name)
		{
			return !string.IsNullOrEmpty(name) && this.m_CreationData.ContainsKey(name.ToUpperInvariant());
		}

		// Token: 0x06005FAE RID: 24494 RVA: 0x002D84D2 File Offset: 0x002D66D2
		public SPHealthReportCreationData GetReportCreationData(string reportName)
		{
			if (string.IsNullOrEmpty(reportName))
			{
				return null;
			}
			return this.m_CreationData[reportName.ToUpperInvariant()];
		}

		// Token: 0x06005FAF RID: 24495 RVA: 0x002D84F0 File Offset: 0x002D66F0
		public SPHealthReportStore(SPPersistedObject parent)
			: base("HealthReportSQL", parent)
		{
			this.AddHealthReport(new SPHealthReportCreationData(SPHealthReportStore.TOPACTIVEUSER, "dbo.proc_GetMostActiveUsers", true, true, true, true, true));
			this.AddHealthReport(new SPHealthReportCreationData(SPHealthReportStore.SLOWESTPAGE, "dbo.proc_GetSlowestPages", true, true, true, true, true));
		}

		// Token: 0x06005FB0 RID: 24496 RVA: 0x002D8548 File Offset: 0x002D6748
		public SPHealthReportStore()
		{
		}

		// Token: 0x04003974 RID: 14708
		internal const string OBJECTNAME = "HealthReportSQL";

		// Token: 0x04003975 RID: 14709
		internal static readonly string TOPACTIVEUSER = SPResource.GetString("TopActiveUserHealthReportName", new object[0]);

		// Token: 0x04003976 RID: 14710
		internal static readonly string SLOWESTPAGE = SPResource.GetString("SlowestPagesHealthReportName", new object[0]);

		// Token: 0x04003977 RID: 14711
		[Persisted]
		private Dictionary<string, SPHealthReportCreationData> m_CreationData = new Dictionary<string, SPHealthReportCreationData>();
	}
}
