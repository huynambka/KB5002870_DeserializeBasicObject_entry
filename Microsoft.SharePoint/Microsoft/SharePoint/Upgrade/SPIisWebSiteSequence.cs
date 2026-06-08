using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003348 RID: 13128
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPIisWebSiteSequence : SPActionSequence, IBuildVersioned
	{
		// Token: 0x17009F1B RID: 40731
		// (get) Token: 0x0601ECE2 RID: 126178 RVA: 0x00A9B820 File Offset: 0x00A99A20
		public SPIisWebSite IisWebSite
		{
			get
			{
				return (SPIisWebSite)base.UpgradableObject;
			}
		}

		// Token: 0x17009F1C RID: 40732
		// (get) Token: 0x0601ECE3 RID: 126179 RVA: 0x00A9B82D File Offset: 0x00A99A2D
		public SPWebApplication WebApplication
		{
			get
			{
				if (this.m_webApp == null)
				{
					this.m_webApp = this.IisWebSite.UpgradeContext[typeof(SPWebApplication)] as SPWebApplication;
				}
				return this.m_webApp;
			}
		}

		// Token: 0x17009F1D RID: 40733
		// (get) Token: 0x0601ECE4 RID: 126180 RVA: 0x00A9B868 File Offset: 0x00A99A68
		public virtual Version TargetBuildVersion
		{
			get
			{
				return SPUtility.CurrentBuildVersion;
			}
		}

		// Token: 0x17009F1E RID: 40734
		// (get) Token: 0x0601ECE5 RID: 126181 RVA: 0x00A9B86F File Offset: 0x00A99A6F
		// (set) Token: 0x0601ECE6 RID: 126182 RVA: 0x00A9B881 File Offset: 0x00A99A81
		public virtual Version BuildVersion
		{
			get
			{
				return SPProvisioningAssistant.GetBuildVersionOnIisWebSite(this.IisWebSite.InstanceId);
			}
			set
			{
			}
		}

		// Token: 0x17009F1F RID: 40735
		// (get) Token: 0x0601ECE7 RID: 126183 RVA: 0x00A9B883 File Offset: 0x00A99A83
		public virtual Version MinSupportedBuildVersion
		{
			get
			{
				return SPConstant.MinSupportedBuildVersion;
			}
		}

		// Token: 0x17009F20 RID: 40736
		// (get) Token: 0x0601ECE8 RID: 126184 RVA: 0x00A9B88A File Offset: 0x00A99A8A
		internal override bool LocalOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x040195BE RID: 103870
		private SPWebApplication m_webApp;
	}
}
