using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class TenantYammerProvisioningState : SPSimpleUsageEvent
{
	internal Guid TenantSiteSubscriptionID;

	internal bool IsYammerDefaultEligibleOnNewTenant;

	internal bool IsYammerDomainActivated;

	internal bool LogEligibilityOnly;

	internal bool IsSiteSubscriptionYammerEnabled;

	internal bool IsCNHosted;

	internal string LicenseType;

	internal string ZoneType;

	internal DateTime CreatedTime;

	internal DateTime CreatedTimeThresholdDate;

	internal DateTime YammerDomainActivatedEffective;

	internal DateTime NewTenantEligibilityEvaluated;

	internal DateTime YammerSwitchLastChangeEffective;

	internal string TenantVersion;

	internal string PreferredLanguage;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("TenantSiteSubscriptionID", TenantSiteSubscriptionID);
			dictionary.Add("IsYammerDefaultEligibleOnNewTenant", IsYammerDefaultEligibleOnNewTenant);
			dictionary.Add("IsYammerDomainActivated", IsYammerDomainActivated);
			dictionary.Add("LogEligibilityOnly", LogEligibilityOnly);
			dictionary.Add("IsSiteSubscriptionYammerEnabled", IsSiteSubscriptionYammerEnabled);
			dictionary.Add("IsCNHosted", IsCNHosted);
			dictionary.Add("LicenseType", LicenseType);
			dictionary.Add("ZoneType", ZoneType);
			dictionary.Add("CreatedTime", CreatedTime);
			dictionary.Add("CreatedTimeThresholdDate", CreatedTimeThresholdDate);
			dictionary.Add("YammerDomainActivatedEffective", YammerDomainActivatedEffective);
			dictionary.Add("NewTenantEligibilityEvaluated", NewTenantEligibilityEvaluated);
			dictionary.Add("YammerSwitchLastChangeEffective", YammerSwitchLastChangeEffective);
			dictionary.Add("TenantVersion", TenantVersion);
			dictionary.Add("PreferredLanguage", PreferredLanguage);
			return dictionary;
		}
	}

	public TenantYammerProvisioningState(Guid pTenantSiteSubscriptionID, bool pIsYammerDefaultEligibleOnNewTenant, bool pIsYammerDomainActivated, bool pLogEligibilityOnly, bool pIsSiteSubscriptionYammerEnabled, bool pIsCNHosted, string pLicenseType, string pZoneType, DateTime pCreatedTime, DateTime pCreatedTimeThresholdDate, DateTime pYammerDomainActivatedEffective, DateTime pNewTenantEligibilityEvaluated, DateTime pYammerSwitchLastChangeEffective, string pTenantVersion, string pPreferredLanguage)
	{
		TenantSiteSubscriptionID = pTenantSiteSubscriptionID;
		IsYammerDefaultEligibleOnNewTenant = pIsYammerDefaultEligibleOnNewTenant;
		IsYammerDomainActivated = pIsYammerDomainActivated;
		LogEligibilityOnly = pLogEligibilityOnly;
		IsSiteSubscriptionYammerEnabled = pIsSiteSubscriptionYammerEnabled;
		IsCNHosted = pIsCNHosted;
		LicenseType = pLicenseType;
		ZoneType = pZoneType;
		CreatedTime = pCreatedTime;
		CreatedTimeThresholdDate = pCreatedTimeThresholdDate;
		YammerDomainActivatedEffective = pYammerDomainActivatedEffective;
		NewTenantEligibilityEvaluated = pNewTenantEligibilityEvaluated;
		YammerSwitchLastChangeEffective = pYammerSwitchLastChangeEffective;
		TenantVersion = pTenantVersion;
		PreferredLanguage = pPreferredLanguage;
	}

	internal TenantYammerProvisioningState()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("TenantYammerProvisioningState", PropertyDictionary);
	}

	public static void WriteLog(Guid pTenantSiteSubscriptionID, bool pIsYammerDefaultEligibleOnNewTenant, bool pIsYammerDomainActivated, bool pLogEligibilityOnly, bool pIsSiteSubscriptionYammerEnabled, bool pIsCNHosted, string pLicenseType, string pZoneType, DateTime pCreatedTime, DateTime pCreatedTimeThresholdDate, DateTime pYammerDomainActivatedEffective, DateTime pNewTenantEligibilityEvaluated, DateTime pYammerSwitchLastChangeEffective, string pTenantVersion, string pPreferredLanguage)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("TenantSiteSubscriptionID", pTenantSiteSubscriptionID);
		dictionary.Add("IsYammerDefaultEligibleOnNewTenant", pIsYammerDefaultEligibleOnNewTenant);
		dictionary.Add("IsYammerDomainActivated", pIsYammerDomainActivated);
		dictionary.Add("LogEligibilityOnly", pLogEligibilityOnly);
		dictionary.Add("IsSiteSubscriptionYammerEnabled", pIsSiteSubscriptionYammerEnabled);
		dictionary.Add("IsCNHosted", pIsCNHosted);
		dictionary.Add("LicenseType", pLicenseType);
		dictionary.Add("ZoneType", pZoneType);
		dictionary.Add("CreatedTime", pCreatedTime);
		dictionary.Add("CreatedTimeThresholdDate", pCreatedTimeThresholdDate);
		dictionary.Add("YammerDomainActivatedEffective", pYammerDomainActivatedEffective);
		dictionary.Add("NewTenantEligibilityEvaluated", pNewTenantEligibilityEvaluated);
		dictionary.Add("YammerSwitchLastChangeEffective", pYammerSwitchLastChangeEffective);
		dictionary.Add("TenantVersion", pTenantVersion);
		dictionary.Add("PreferredLanguage", pPreferredLanguage);
		SPSimpleUsageEventLog.WriteLog("TenantYammerProvisioningState", dictionary);
	}
}
