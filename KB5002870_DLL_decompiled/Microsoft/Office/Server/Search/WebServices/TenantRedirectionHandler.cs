using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Http;
using Microsoft.Office.Server.Search.SearchSubscriptionSettings;
using Microsoft.Office.Server.Search.lib.OM.SearchSubscriptionSettings;

namespace Microsoft.Office.Server.Search.WebServices;

public class TenantRedirectionHandler : RedirectionHandler
{
	private ITenantIndexOperations tenantOperations;

	private IRealmResolver realmHandler;

	public TenantRedirectionHandler(ITenantIndexOperations tenantOperations, IRealmResolver realmHandler)
	{
		this.tenantOperations = tenantOperations;
		this.realmHandler = realmHandler;
	}

	public TenantRedirectionHandler(Guid ssaId)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		tenantOperations = (ITenantIndexOperations)new SearchSubscriptionSettingsStore(ssaId);
		realmHandler = (IRealmResolver)new RealmResolver(ssaId);
	}

	public override RedirectionInfo GetRedirectionInfo(Guid realm)
	{
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		RedirectionInfo redirectionInfo = new RedirectionInfo();
		if (realm.Equals(realmHandler.GetSystemTenantRealm()))
		{
			ULS.SendTraceTag(36313094u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Realm is System Tenant");
			return redirectionInfo;
		}
		SearchTenantSettings searchTenantSettingsByRealmId = tenantOperations.GetSearchTenantSettingsByRealmId(realm);
		if (searchTenantSettingsByRealmId == null)
		{
			string text = $"Unable to retrieve Search tenant settings for realm id [{realm}]";
			ULS.SendTraceTag(36230732u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, text);
			throw new ArgumentNullException(text);
		}
		if (!searchTenantSettingsByRealmId.IsActive)
		{
			ULS.SendTraceTag(36230733u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Chameleon: RealmId [{0}] is not active in this farm", realm);
			object value = null;
			if (!searchTenantSettingsByRealmId.Settings.TryGetValue("TargetSearchFarmLabel", out value))
			{
				string text2 = $"Tenant with realm id [{realm}] has moved, but target Search farm was not found.";
				ULS.SendTraceTag(36275029u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, text2);
				throw new BadRequestException(text2, (Exception)null);
			}
			string text3 = value as string;
			ULS.SendTraceTag(36275028u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Tenant location is [{0}]", text3);
			redirectionInfo.IsRedirectionNeeded = true;
			redirectionInfo.Location = text3;
			redirectionInfo.RedirectionType = "Tenant";
		}
		else
		{
			ULS.SendTraceTag(36230735u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: RealmId [{0}] is active in this farm", realm);
		}
		return redirectionInfo;
	}
}
