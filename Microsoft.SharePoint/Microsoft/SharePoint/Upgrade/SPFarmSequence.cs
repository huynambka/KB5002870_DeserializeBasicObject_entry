using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003345 RID: 13125
	[Guid("77E7F90E-1989-46c2-AD65-361A53DCB2E0")]
	[TargetUpgradableObject(typeof(SPFarm))]
	[TargetSchemaVersion("16.0.26.6")]
	[ActionBaseType(typeof(SPFarmAction))]
	internal sealed class SPFarmSequence : SPPersistedObjectWssSequence
	{
		// Token: 0x17009F13 RID: 40723
		// (get) Token: 0x0601ECCD RID: 126157 RVA: 0x00A9AEC6 File Offset: 0x00A990C6
		private SPFarm Farm
		{
			get
			{
				if (this.m_farm == null)
				{
					this.m_farm = base.UpgradableObject as SPFarm;
				}
				return this.m_farm;
			}
		}

		// Token: 0x17009F14 RID: 40724
		// (get) Token: 0x0601ECCE RID: 126158 RVA: 0x00A9AEED File Offset: 0x00A990ED
		public override bool CanUpgrade
		{
			get
			{
				return !this.Farm.ConfigurationDatabase.NeedsUpgrade && base.CanUpgrade;
			}
		}

		// Token: 0x0601ECCF RID: 126159 RVA: 0x00A9AF09 File Offset: 0x00A99109
		private void RecordSqmData()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_UPGRADEINPLACE);
		}

		// Token: 0x0601ECD0 RID: 126160 RVA: 0x00A9AF15 File Offset: 0x00A99115
		public override void PreUpgrade()
		{
			this.RecordSqmData();
			base.PreUpgrade();
		}

		// Token: 0x0601ECD1 RID: 126161 RVA: 0x00A9AF23 File Offset: 0x00A99123
		public override void PostUpgrade()
		{
			base.PostUpgrade();
		}

		// Token: 0x0601ECD2 RID: 126162 RVA: 0x00A9AF2B File Offset: 0x00A9912B
		public override void FinalizeUpgrade()
		{
			base.Log.DebugTag(2459607U, string.Format(CultureInfo.InvariantCulture, "No action needed in finalize upgrade. Gradual upgrade is not supported in the current version of SharePoint.", new object[0]));
		}

		// Token: 0x0601ECD3 RID: 126163 RVA: 0x00A9AF54 File Offset: 0x00A99154
		public override void AddNextLevelObjects()
		{
			base.AddNextLevelObjects();
			if (!base.Session.MajorVersionUpgrade)
			{
				List<Guid> list = new List<Guid>();
				foreach (SPService spservice in this.Farm.Services)
				{
					if (null != spservice && spservice.Applications != null)
					{
						foreach (SPServiceApplication spserviceApplication in spservice.Applications)
						{
							if (list.Contains(spserviceApplication.Id))
							{
								base.Log.DebugTag(2459608U, string.Format(CultureInfo.InvariantCulture, "Do not add duplicate entry of Service Application [{0}] to the upgrade hierarchy.", new object[] { spserviceApplication }));
							}
							else
							{
								list.Add(spserviceApplication.Id);
								base.Log.DebugTag(2459609U, string.Format(CultureInfo.InvariantCulture, "Adding Service Application [{0}] to the upgrade hierarchy.", new object[] { spserviceApplication }));
								base.HierarchyManager.AddNextLevelObject(this.Farm, spserviceApplication);
							}
						}
					}
				}
				foreach (SPServiceApplicationProxyGroup spserviceApplicationProxyGroup in this.Farm.ServiceApplicationProxyGroups)
				{
					if (spserviceApplicationProxyGroup != null && spserviceApplicationProxyGroup.Proxies != null)
					{
						foreach (SPServiceApplicationProxy spserviceApplicationProxy in spserviceApplicationProxyGroup.Proxies)
						{
							if (spserviceApplicationProxy.GetType().ToString().IndexOf("UserProfileApplicationProxy", StringComparison.InvariantCultureIgnoreCase) < 0)
							{
								base.Log.DebugTag(8736984U, string.Format(CultureInfo.InvariantCulture, "Skipping addition of Service Application Proxy [{0}] to the upgrade hierarchy.", new object[] { spserviceApplicationProxy }));
							}
							else if (list.Contains(spserviceApplicationProxy.Id))
							{
								base.Log.DebugTag(8736985U, string.Format(CultureInfo.InvariantCulture, "Do not add duplicate entry of Service Application Proxy [{0}] to the upgrade hierarchy.", new object[] { spserviceApplicationProxy }));
							}
							else
							{
								list.Add(spserviceApplicationProxy.Id);
								base.Log.DebugTag(8736986U, string.Format(CultureInfo.InvariantCulture, "Adding Service Application Proxy [{0}] to the upgrade hierarchy.", new object[] { spserviceApplicationProxy }));
								base.HierarchyManager.AddNextLevelObject(this.Farm, spserviceApplicationProxy);
							}
						}
					}
				}
			}
			if (SPServer.Local != null)
			{
				base.HierarchyManager.AddNextLevelObject(this.Farm, SPServer.Local);
			}
		}

		// Token: 0x040195B9 RID: 103865
		private SPFarm m_farm;
	}
}
