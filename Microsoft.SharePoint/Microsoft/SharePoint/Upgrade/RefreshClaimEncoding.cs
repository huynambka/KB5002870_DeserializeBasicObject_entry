using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031BC RID: 12732
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal abstract class RefreshClaimEncoding : SPFarmAction
	{
		// Token: 0x17009D26 RID: 40230
		// (get) Token: 0x0601E6DB RID: 124635
		public abstract string Name { get; }

		// Token: 0x17009D27 RID: 40231
		// (get) Token: 0x0601E6DC RID: 124636
		public new abstract string Description { get; }

		// Token: 0x17009D28 RID: 40232
		// (get) Token: 0x0601E6DD RID: 124637
		protected abstract bool ForceUpdate { get; }

		// Token: 0x0601E6DE RID: 124638 RVA: 0x00A7ADA8 File Offset: 0x00A78FA8
		private void TestFarm()
		{
			if (null == base.Farm)
			{
				string text = "Can't perform '{0}' upgrade action because the Farm property is null.";
				base.Log.ErrorTag(8938318U, text, new object[] { this.Name });
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, text, new object[] { this.Name }));
			}
			if (base.Farm.Services == null)
			{
				string text2 = "Can't perform '{0}' upgrade action because the Farm has null Services property.";
				base.Log.ErrorTag(8938319U, text2, new object[] { this.Name });
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, text2, new object[] { this.Name }));
			}
		}

		// Token: 0x0601E6DF RID: 124639 RVA: 0x00A7AE6C File Offset: 0x00A7906C
		private SPSecurityTokenService GetSPSecurityTokenService()
		{
			SPSecurityTokenService spsecurityTokenService = null;
			try
			{
				spsecurityTokenService = base.Farm.Services.GetValue<SPSecurityTokenService>("SecurityTokenService");
				if (null == spsecurityTokenService)
				{
					string text = "Can't perform '{0}' upgrade action because the Farm has no SPSecurityTokenService.";
					base.Log.ErrorTag(8938320U, text, new object[] { this.Name });
					throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, text, new object[] { this.Name }));
				}
			}
			catch (SPUpgradeException)
			{
				throw;
			}
			catch (Exception)
			{
				string text2 = "Can't perform '{0}' upgrade action because the there was an exception getting the farm SPSecurityTokenService.";
				base.Log.ErrorTag(8938321U, text2, new object[] { this.Name });
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, text2, new object[] { this.Name }));
			}
			return spsecurityTokenService;
		}

		// Token: 0x0601E6E0 RID: 124640 RVA: 0x00A7AF5C File Offset: 0x00A7915C
		private SPClaimEncodingManager GetSPClaimEncodingManager(SPSecurityTokenService service)
		{
			SPClaimEncodingManager spclaimEncodingManager = null;
			try
			{
				spclaimEncodingManager = base.Farm.GetObject("ClaimEncodingManager", service.Id, typeof(SPClaimEncodingManager)) as SPClaimEncodingManager;
				if (null == spclaimEncodingManager)
				{
					string text = "Can't perform '{0}' upgrade action because the Farm has no SPClaimEncodingManager.";
					base.Log.ErrorTag(8938322U, text, new object[] { this.Name });
					throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, text, new object[] { this.Name }));
				}
			}
			catch (SPUpgradeException)
			{
				throw;
			}
			catch (Exception)
			{
				string text2 = "Can't perform '{0}' upgrade action because the there was an exception getting the farm SPClaimEncodingManager.";
				base.Log.ErrorTag(8938323U, text2, new object[] { this.Name });
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, text2, new object[] { this.Name }));
			}
			return spclaimEncodingManager;
		}

		// Token: 0x0601E6E1 RID: 124641 RVA: 0x00A7B05C File Offset: 0x00A7925C
		private SPClaimProviderManager GetSPClaimProviderManager(SPSecurityTokenService service)
		{
			SPClaimProviderManager spclaimProviderManager = null;
			try
			{
				spclaimProviderManager = base.Farm.GetObject("ClaimProviderManager", service.Id, typeof(SPClaimProviderManager)) as SPClaimProviderManager;
				if (null == spclaimProviderManager)
				{
					string text = "Can't perform '{0}' upgrade action because the Farm has no SPClaimProviderManager.";
					base.Log.ErrorTag(8938324U, text, new object[] { this.Name });
					throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, text, new object[] { this.Name }));
				}
			}
			catch (SPUpgradeException)
			{
				throw;
			}
			catch (Exception)
			{
				string text2 = "Can't perform '{0}' upgrade action because the there was an exception getting the farm SPClaimProviderManager.";
				base.Log.ErrorTag(8938325U, text2, new object[] { this.Name });
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, text2, new object[] { this.Name }));
			}
			return spclaimProviderManager;
		}

		// Token: 0x0601E6E2 RID: 124642 RVA: 0x00A7B15C File Offset: 0x00A7935C
		public override void Upgrade()
		{
			base.Log.DebugTag(8938326U, "Starting '{0}' upgrade action.", new object[] { this.Name });
			this.TestFarm();
			SPSecurityTokenService spsecurityTokenService = this.GetSPSecurityTokenService();
			SPClaimEncodingManager spclaimEncodingManager = this.GetSPClaimEncodingManager(spsecurityTokenService);
			SPClaimProviderManager spclaimProviderManager = this.GetSPClaimProviderManager(spsecurityTokenService);
			try
			{
				bool flag = false;
				base.Log.DebugTag(8938327U, "Performing Initialize on SPClaimEncodingManager.");
				if (spclaimEncodingManager.Initialize())
				{
					flag = true;
				}
				base.Log.DebugTag(8938328U, "Successfully performed Initialize on SPClaimEncodingManager.");
				base.Log.DebugTag(8938329U, "Performing Refresh on SPClaimEncodingManager.");
				if (spclaimEncodingManager.RefreshWithoutUpdate(spclaimProviderManager))
				{
					flag = true;
				}
				base.Log.DebugTag(8938330U, "Successfully performed Refresh on SPClaimEncodingManager.");
				if (flag)
				{
					base.Log.DebugTag(8938331U, "Performing Update on SPClaimEncodingManager.");
					spclaimEncodingManager.Update();
					base.Log.DebugTag(8938332U, "Successfully performed Update on SPClaimEncodingManager.");
				}
				else if (this.ForceUpdate)
				{
					base.Log.DebugTag(8938333U, "Performing forced Update on SPClaimEncodingManager.");
					spclaimEncodingManager.Update();
					base.Log.DebugTag(8938334U, "Successfully performed forced Update on SPClaimEncodingManager.");
				}
				else
				{
					base.Log.DebugTag(8938335U, "Not performing Update on SPClaimEncodingManager since it's not needed.");
				}
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(8938336U, "Exception during '{0}' upgrade action. Exception: '{1}'.", new object[] { this.Name, ex });
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Exception during '{0}' upgrade action", new object[] { this.Name }));
			}
			base.Log.DebugTag(8938337U, "Finished '{0}' Upgrade", new object[] { this.Name });
		}
	}
}
