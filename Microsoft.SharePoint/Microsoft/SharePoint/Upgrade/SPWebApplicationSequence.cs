using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200335D RID: 13149
	[TargetUpgradableObject(typeof(SPWebApplication))]
	internal class SPWebApplicationSequence : SPSequence
	{
		// Token: 0x17009F65 RID: 40805
		// (get) Token: 0x0601ED5F RID: 126303 RVA: 0x00A9D8F8 File Offset: 0x00A9BAF8
		private SPWebApplication WebApplication
		{
			get
			{
				if (this.m_webApp == null)
				{
					this.m_webApp = base.UpgradableObject as SPWebApplication;
				}
				return this.m_webApp;
			}
		}

		// Token: 0x17009F66 RID: 40806
		// (get) Token: 0x0601ED60 RID: 126304 RVA: 0x00A9D920 File Offset: 0x00A9BB20
		public override bool CanUpgrade
		{
			get
			{
				SPService spservice = this.WebApplication.Parent as SPService;
				return (!(spservice != null) || !spservice.NeedsUpgradeOutOfCompatibilityRange) && base.CanUpgrade;
			}
		}

		// Token: 0x0601ED61 RID: 126305 RVA: 0x00A9D958 File Offset: 0x00A9BB58
		public override void AddNextLevelObjects()
		{
			bool flag = false;
			base.AddNextLevelObjects();
			base.Log.DebugTag(2459674U, string.Format(CultureInfo.InvariantCulture, "Web application [{0}] has {1} IisSettings object", new object[]
			{
				this.WebApplication,
				this.WebApplication.IisSettings.Count
			}));
			foreach (SPIisSettings spiisSettings in this.WebApplication.IisSettings.Values)
			{
				int num = spiisSettings.PreferredInstanceId;
				SPIisWebSite spiisWebSite = null;
				try
				{
					base.Log.DebugTag(2459675U, string.Format(CultureInfo.InvariantCulture, "Searching for sites with Server Comment = {0}", new object[] { spiisSettings.ServerComment }));
					if (SPIisWebSite.LookupByServerComment(spiisSettings.ServerComment, out num))
					{
						spiisWebSite = new SPIisWebSite(num);
						flag = true;
					}
					else if (this.WebApplication is SPAdministrationWebApplication)
					{
						base.Log.DebugTag(2459676U, string.Format(CultureInfo.InvariantCulture, "Searching for sites with previous version admin site name [{0}]", new object[] { SPConstants.AdminSiteNamePreviousVersion }));
						if (SPIisWebSite.LookupByServerComment(SPConstants.AdminSiteNamePreviousVersion, out num))
						{
							base.Log.DebugTag(2459677U, string.Format(CultureInfo.InvariantCulture, "Adding a iis web site object with instance Id = [{0}]", new object[] { num }));
							spiisWebSite = new SPIisWebSite(num);
							flag = true;
						}
					}
					else
					{
						base.Log.DebugTag(2459678U, string.Format(CultureInfo.InvariantCulture, "Cannot find any iis web site with Server Comment = [{0}]", new object[] { spiisSettings.ServerComment }));
						num = spiisSettings.PreferredInstanceId;
						spiisWebSite = new SPIisWebSite(num);
						if (spiisWebSite.Exists)
						{
							base.Log.DebugTag(2459679U, string.Format(CultureInfo.InvariantCulture, "But we find an iis web site matching the preferred instance id = [{0}]", new object[] { num }));
							flag = true;
						}
					}
					if (flag && spiisWebSite != null)
					{
						base.Log.DebugTag(2459680U, string.Format(CultureInfo.InvariantCulture, "Adding a iis web site object with instance Id = [{0}]", new object[] { num }));
						spiisWebSite.UpgradeContext[typeof(SPWebApplication)] = this.WebApplication;
						base.HierarchyManager.AddNextLevelObject(this.WebApplication, spiisWebSite);
					}
					else
					{
						base.Log.DebugTag(2459681U, string.Format(CultureInfo.InvariantCulture, "Not adding iis web site object with instance Id = [{0}] since it does not appear to exist.", new object[] { num }));
					}
				}
				finally
				{
					if (spiisWebSite != null)
					{
						spiisWebSite.Dispose();
					}
				}
			}
		}

		// Token: 0x040195DF RID: 103903
		private SPWebApplication m_webApp;
	}
}
