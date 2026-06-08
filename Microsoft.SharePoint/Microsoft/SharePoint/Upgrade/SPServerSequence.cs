using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200334C RID: 13132
	[BackwardsCompatibleSchemaVersion("15.0.4.0")]
	[TargetSchemaVersion("16.0.7.7")]
	[ActionBaseType(typeof(SPServerAction))]
	[Guid("E64B3D3F-90D9-4CD8-9542-C138E39716C4")]
	[TargetUpgradableObject(typeof(SPServer))]
	internal sealed class SPServerSequence : SPPersistedObjectWssSequence, ICompatibleSchemaVersioned
	{
		// Token: 0x17009F27 RID: 40743
		// (get) Token: 0x0601ECF4 RID: 126196 RVA: 0x00A9B914 File Offset: 0x00A99B14
		private SPServer Server
		{
			get
			{
				if (this.m_server == null)
				{
					this.m_server = base.UpgradableObject as SPServer;
				}
				return this.m_server;
			}
		}

		// Token: 0x17009F28 RID: 40744
		// (get) Token: 0x0601ECF5 RID: 126197 RVA: 0x00A9B93C File Offset: 0x00A99B3C
		public override bool CanUpgrade
		{
			get
			{
				return this.Server.Id.Equals(SPServer.Local.Id) && base.CanUpgrade;
			}
		}

		// Token: 0x17009F29 RID: 40745
		// (get) Token: 0x0601ECF6 RID: 126198 RVA: 0x00A9B970 File Offset: 0x00A99B70
		internal override bool LocalOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17009F2A RID: 40746
		// (get) Token: 0x0601ECF7 RID: 126199 RVA: 0x00A9B974 File Offset: 0x00A99B74
		public Version BackwardsCompatibleSchemaVersion
		{
			get
			{
				if (this.m_verCompatSchema == null)
				{
					this.m_verCompatSchema = (SPUtility.GetAttribute(base.GetType(), typeof(BackwardsCompatibleSchemaVersionAttribute), true) as BackwardsCompatibleSchemaVersionAttribute).BackwardsCompatibleSchemaVersion;
					if (this.m_verCompatSchema == null)
					{
						this.m_verCompatSchema = base.TargetSchemaVersion;
					}
				}
				return this.m_verCompatSchema;
			}
		}

		// Token: 0x0601ECF8 RID: 126200 RVA: 0x00A9B9D8 File Offset: 0x00A99BD8
		public override void AddNextLevelObjects()
		{
			base.AddNextLevelObjects();
			List<SPServiceInstance> list = new List<SPServiceInstance>();
			foreach (SPServiceInstance spserviceInstance in this.Server.ServiceInstances)
			{
				if (spserviceInstance.GetType().Equals(typeof(SPWebServiceInstance)))
				{
					base.Log.DebugTag(2459653U, string.Format(CultureInfo.InvariantCulture, "Web service Instance {0} added. Status = {1}", new object[] { spserviceInstance, spserviceInstance.Status }));
					list.Add(spserviceInstance);
				}
			}
			SPUpgradableComparer<SPServiceInstance> spupgradableComparer = new SPUpgradableComparer<SPServiceInstance>();
			list.Sort(spupgradableComparer);
			base.HierarchyManager.AddNextLevelObjects(this.Server, list);
		}

		// Token: 0x040195BF RID: 103871
		private SPServer m_server;

		// Token: 0x040195C0 RID: 103872
		private Version m_verCompatSchema;
	}
}
