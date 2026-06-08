using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class RefreshClaimEncoding : SPFarmAction
{
	public abstract string Name { get; }

	public new abstract string Description { get; }

	protected abstract bool ForceUpdate { get; }

	private void TestFarm()
	{
		if (null == base.Farm)
		{
			string format = "Can't perform '{0}' upgrade action because the Farm property is null.";
			base.Log.ErrorTag(8938318u, format, Name);
			throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, format, new object[1] { Name }));
		}
		if (base.Farm.Services == null)
		{
			string format2 = "Can't perform '{0}' upgrade action because the Farm has null Services property.";
			base.Log.ErrorTag(8938319u, format2, Name);
			throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, format2, new object[1] { Name }));
		}
	}

	private SPSecurityTokenService GetSPSecurityTokenService()
	{
		SPSecurityTokenService sPSecurityTokenService = null;
		try
		{
			sPSecurityTokenService = base.Farm.Services.GetValue<SPSecurityTokenService>("SecurityTokenService");
			if (null == sPSecurityTokenService)
			{
				string format = "Can't perform '{0}' upgrade action because the Farm has no SPSecurityTokenService.";
				base.Log.ErrorTag(8938320u, format, Name);
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, format, new object[1] { Name }));
			}
			return sPSecurityTokenService;
		}
		catch (SPUpgradeException)
		{
			throw;
		}
		catch (Exception)
		{
			string format2 = "Can't perform '{0}' upgrade action because the there was an exception getting the farm SPSecurityTokenService.";
			base.Log.ErrorTag(8938321u, format2, Name);
			throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, format2, new object[1] { Name }));
		}
	}

	private SPClaimEncodingManager GetSPClaimEncodingManager(SPSecurityTokenService service)
	{
		SPClaimEncodingManager sPClaimEncodingManager = null;
		try
		{
			sPClaimEncodingManager = base.Farm.GetObject("ClaimEncodingManager", service.Id, typeof(SPClaimEncodingManager)) as SPClaimEncodingManager;
			if (null == sPClaimEncodingManager)
			{
				string format = "Can't perform '{0}' upgrade action because the Farm has no SPClaimEncodingManager.";
				base.Log.ErrorTag(8938322u, format, Name);
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, format, new object[1] { Name }));
			}
			return sPClaimEncodingManager;
		}
		catch (SPUpgradeException)
		{
			throw;
		}
		catch (Exception)
		{
			string format2 = "Can't perform '{0}' upgrade action because the there was an exception getting the farm SPClaimEncodingManager.";
			base.Log.ErrorTag(8938323u, format2, Name);
			throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, format2, new object[1] { Name }));
		}
	}

	private SPClaimProviderManager GetSPClaimProviderManager(SPSecurityTokenService service)
	{
		SPClaimProviderManager sPClaimProviderManager = null;
		try
		{
			sPClaimProviderManager = base.Farm.GetObject("ClaimProviderManager", service.Id, typeof(SPClaimProviderManager)) as SPClaimProviderManager;
			if (null == sPClaimProviderManager)
			{
				string format = "Can't perform '{0}' upgrade action because the Farm has no SPClaimProviderManager.";
				base.Log.ErrorTag(8938324u, format, Name);
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, format, new object[1] { Name }));
			}
			return sPClaimProviderManager;
		}
		catch (SPUpgradeException)
		{
			throw;
		}
		catch (Exception)
		{
			string format2 = "Can't perform '{0}' upgrade action because the there was an exception getting the farm SPClaimProviderManager.";
			base.Log.ErrorTag(8938325u, format2, Name);
			throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, format2, new object[1] { Name }));
		}
	}

	public override void Upgrade()
	{
		base.Log.DebugTag(8938326u, "Starting '{0}' upgrade action.", Name);
		TestFarm();
		SPSecurityTokenService sPSecurityTokenService = GetSPSecurityTokenService();
		SPClaimEncodingManager sPClaimEncodingManager = GetSPClaimEncodingManager(sPSecurityTokenService);
		SPClaimProviderManager sPClaimProviderManager = GetSPClaimProviderManager(sPSecurityTokenService);
		try
		{
			bool flag = false;
			base.Log.DebugTag(8938327u, "Performing Initialize on SPClaimEncodingManager.");
			if (sPClaimEncodingManager.Initialize())
			{
				flag = true;
			}
			base.Log.DebugTag(8938328u, "Successfully performed Initialize on SPClaimEncodingManager.");
			base.Log.DebugTag(8938329u, "Performing Refresh on SPClaimEncodingManager.");
			if (sPClaimEncodingManager.RefreshWithoutUpdate(sPClaimProviderManager))
			{
				flag = true;
			}
			base.Log.DebugTag(8938330u, "Successfully performed Refresh on SPClaimEncodingManager.");
			if (flag)
			{
				base.Log.DebugTag(8938331u, "Performing Update on SPClaimEncodingManager.");
				sPClaimEncodingManager.Update();
				base.Log.DebugTag(8938332u, "Successfully performed Update on SPClaimEncodingManager.");
			}
			else if (ForceUpdate)
			{
				base.Log.DebugTag(8938333u, "Performing forced Update on SPClaimEncodingManager.");
				sPClaimEncodingManager.Update();
				base.Log.DebugTag(8938334u, "Successfully performed forced Update on SPClaimEncodingManager.");
			}
			else
			{
				base.Log.DebugTag(8938335u, "Not performing Update on SPClaimEncodingManager since it's not needed.");
			}
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(8938336u, "Exception during '{0}' upgrade action. Exception: '{1}'.", Name, ex);
			throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Exception during '{0}' upgrade action", new object[1] { Name }));
		}
		base.Log.DebugTag(8938337u, "Finished '{0}' Upgrade", Name);
	}
}
