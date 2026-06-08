using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.PolicySync;
using Microsoft.Office.CompliancePolicy.SharePoint.Dar;
using Microsoft.Office.CompliancePolicy.SharePoint.Internal;
using Microsoft.Office.CompliancePolicy.Substrate;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.Server.DLC.Security;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public static class SPComplianceUtility
{
	internal const string DocDeletionFeatureName = "IPSiteLevelPolicy";

	internal const string DLPSearchClientType = "DLPSearch";

	internal const string RetentionSearchClientType = "IPRetentionSearch";

	internal const string AutoLabelSearchClientType = "IPAutoLabelSearch";

	internal const char SerializationDelimiter = ';';

	private const string PolicyCenterUrlProperty = "PolicyCenterUrl";

	private const string ReviewCenterUrlProperty = "ReviewCenterUrl";

	private const string AuthenticationRealmKey = "MS.SP.AuthRealm";

	private const string MsoTenantId = "MsoTenantId";

	internal const string ProdGenericUnifiedPolicySyncSvcUrl = "https://dataservice.protection.outlook.com/PolicySync/PolicySync.svc";

	internal const string IsHybridUnifiedPolicyEnabled = "IsHybridUnifiedPolicyEnabled";

	internal static readonly char[] DnsDomainSeperator = new char[1] { '.' };

	private static Dictionary<string, string> mapping;

	private static List<SPEventReceiverType> holdEventReceiverTypes;

	private static List<Workload> spWorkloads;

	private static object staticSyncRoot = new object();

	private static readonly Guid BindingRelativeUrlKillSwitch = new Guid("a0048961-28cc-44b6-83d5-0a3ab0d62117");

	internal static Dictionary<string, MapKqlPredicateValueDelegate> CommonQueryParameterToSharePointQueryParameterValueMapping = new Dictionary<string, MapKqlPredicateValueDelegate>
	{
		{ "Item.AccessScope", SPDelegateForAccessScope },
		{ "Item.ClassificationDiscovered", SPDelegateForClassificationDiscovered }
	};

	internal static IDictionary<Workload, string> LogicalWorkloadSearchValueMapping = new Dictionary<Workload, string>
	{
		{
			Workload.SharePoint,
			"SharePoint"
		},
		{
			Workload.OneDriveForBusiness,
			"OneDrive"
		},
		{
			Workload.ModernGroup,
			"SharePoint"
		}
	};

	internal static Dictionary<string, string> CommonQueryParameterToSharePointQueryParameterMapping
	{
		get
		{
			if (mapping == null)
			{
				lock (staticSyncRoot)
				{
					if (mapping == null)
					{
						mapping = new Dictionary<string, string>();
						mapping["Item.DisplayName"] = "Title";
						mapping["Item.WhenCreated"] = "Created";
						mapping["Item.WhenModified"] = "LastModifiedTime";
						mapping["Item.LastModifier"] = "ModifiedBy";
						mapping["Item.Creator"] = "Author";
						mapping["Item.ExpiryTime"] = "ExpirationTime";
						mapping["Item.CreationAgeInDays"] = "Created";
						mapping["Item.CreationAgeInMonths"] = "Created";
						mapping["Item.CreationAgeInYears"] = "Created";
						mapping["Item.ModificationAgeInDays"] = "LastModifiedTime";
						mapping["Item.ModificationAgeInMonths"] = "LastModifiedTime";
						mapping["Item.ModificationAgeInYears"] = "LastModifiedTime";
						mapping["Item.TaggedAgeInDays"] = "ComplianceTagWrittenTime";
						mapping["Item.TaggedAgeInMonths"] = "ComplianceTagWrittenTime";
						mapping["Item.TaggedAgeInYears"] = "ComplianceTagWrittenTime";
						mapping["Item.EventAgeInDays"] = "ComplianceTagWrittenTime";
						mapping["Item.EventAgeInMonths"] = "ComplianceTagWrittenTime";
						mapping["Item.EventAgeInYears"] = "ComplianceTagWrittenTime";
						mapping["Item.ComplianceTag"] = "ComplianceTag";
						mapping["Item.ClassificationDiscovered"] = "SensitiveType";
						mapping["Item.Labels"] = "ComplianceTag";
						mapping["Item.Extension"] = "FileExtension";
						mapping["Item.AccessScope"] = "ViewableByExternalUsers";
						mapping["Item.SharedBy"] = "LastSharedByUser";
						mapping["Item.SharedTimeUtc"] = "LastSharedByTime";
						mapping["PolicyTags"] = "PolicyTags";
					}
				}
			}
			return mapping;
		}
	}

	internal static List<SPEventReceiverType> HoldEventReceiverTypes
	{
		get
		{
			if (holdEventReceiverTypes == null)
			{
				lock (staticSyncRoot)
				{
					if (holdEventReceiverTypes == null)
					{
						holdEventReceiverTypes = new List<SPEventReceiverType>();
						holdEventReceiverTypes.Add((SPEventReceiverType)1);
						holdEventReceiverTypes.Add((SPEventReceiverType)3);
						holdEventReceiverTypes.Add((SPEventReceiverType)2);
						holdEventReceiverTypes.Add((SPEventReceiverType)11);
						holdEventReceiverTypes.Add((SPEventReceiverType)8);
						holdEventReceiverTypes.Add((SPEventReceiverType)105);
						holdEventReceiverTypes.Add((SPEventReceiverType)202);
						holdEventReceiverTypes.Add((SPEventReceiverType)203);
						holdEventReceiverTypes.Add((SPEventReceiverType)201);
					}
				}
			}
			return holdEventReceiverTypes;
		}
	}

	internal static List<Workload> SPWorkLoads
	{
		get
		{
			if (spWorkloads == null)
			{
				lock (staticSyncRoot)
				{
					if (spWorkloads == null)
					{
						spWorkloads = new List<Workload>();
						if (SPGlobal.IsSPO)
						{
							spWorkloads.Add(Workload.SharePoint);
							spWorkloads.Add(Workload.OneDriveForBusiness);
							spWorkloads.Add(Workload.ModernGroup);
						}
						else
						{
							spWorkloads.Add(Workload.SharePointOnPremises);
						}
					}
				}
			}
			return spWorkloads;
		}
	}

	public static string GetSiteGroup(int webTemplateId)
	{
		switch (webTemplateId)
		{
		case 21:
		case 22:
		case 54:
			return LogicalWorkloadSearchValueMapping[Workload.OneDriveForBusiness];
		case 3:
		case 16:
		case 3300:
		case 3400:
		case 3500:
		case 6000:
		case 14483:
			return null;
		default:
			return LogicalWorkloadSearchValueMapping[Workload.SharePoint];
		}
	}

	public static bool IsOfficeClientWithKnownFix()
	{
		string officeClientVersion = GetOfficeClientVersion();
		return IsOfficeClientWithKnownFix(officeClientVersion);
	}

	public static bool IsOfficeClientWithKnownFix(string clientVersion)
	{
		if (string.IsNullOrWhiteSpace(clientVersion) || !IsOfficeVersionValid(clientVersion))
		{
			return false;
		}
		if (clientVersion.CompareTo("16.0.6021.1000") >= 0)
		{
			return true;
		}
		if (clientVersion.CompareTo("16.0.6001.1060") >= 0 && clientVersion.CompareTo("16.0.6002.1000") < 0)
		{
			return true;
		}
		if (clientVersion.CompareTo("16.0.4302.1000") >= 0 && clientVersion.CompareTo("16.0.6000.1000") < 0)
		{
			return true;
		}
		return false;
	}

	public static bool IsOfficeVersionValid(string officeVersion)
	{
		if (string.IsNullOrWhiteSpace(officeVersion))
		{
			return false;
		}
		string[] array = officeVersion.Trim().Split('.');
		if (array.Length != 4)
		{
			return false;
		}
		string[] array2 = array;
		foreach (string s in array2)
		{
			if (!int.TryParse(s, out var _))
			{
				return false;
			}
		}
		return true;
	}

	public static string GetListRootFolderProperty(SPList list, string propertyName)
	{
		return GetListRootFolderProperty(list.RootFolder, propertyName);
	}

	public static string GetListRootFolderProperty(SPFolder folder, string propertyName)
	{
		object obj = folder.Properties[propertyName];
		if (obj != null)
		{
			return (string)obj;
		}
		return null;
	}

	public static void SetListRootFolderProperty(SPList list, string propertyName, string propertyValue)
	{
		SetListRootFolderProperty(list.RootFolder, propertyName, propertyValue);
	}

	public static void SetListRootFolderProperty(SPFolder folder, string propertyName, string propertyValue)
	{
		folder.Properties[propertyName] = propertyValue;
		folder.Update();
	}

	internal static string GetOfficeClientApplication()
	{
		SPContext current = SPContext.Current;
		if (current != null && current.HttpRequestContext != null && current.HttpRequestContext.Request != null && current.HttpRequestContext.Request.Headers != null)
		{
			return current.HttpRequestContext.Request.Headers["X-Office-Application"];
		}
		return string.Empty;
	}

	internal static string GetOfficeClientVersion()
	{
		SPContext current = SPContext.Current;
		if (current != null && current.HttpRequestContext != null && current.HttpRequestContext.Request != null && current.HttpRequestContext.Request.Headers != null)
		{
			return current.HttpRequestContext.Request.Headers["X-Office-Version"];
		}
		return string.Empty;
	}

	internal static string GetOfficeClientInfo()
	{
		return string.Format("[{0}:{1}; {2}:{3}]", "X-Office-Application", GetOfficeClientApplication(), "X-Office-Version", GetOfficeClientVersion());
	}

	public static bool IsSiteLevelPolicyFlightEnabled(SPSite site)
	{
		return IsFlightEnabledForTenant(site, ExpFeatureId.IPSiteLevelPolicy);
	}

	public static bool IsSiteLevelDarTaskHouseKeepingFlightEnabled(SPSite site)
	{
		return IsFlightEnabledForTenant(site, ExpFeatureId.IPDarTaskHouseKeeping);
	}

	public static bool IsDlpPolicyFlightEnabled(SPSite site)
	{
		return IsFlightEnabledForTenant(site, ExpFeatureId.IPSiteLevelPolicy);
	}

	public static bool IsSiteLevelPolicyEnableDeleteFlightEnabled(SPSite site)
	{
		return IsFlightEnabledForTenant(site, ExpFeatureId.IPSiteLevelPolicyEnableDelete);
	}

	public static bool IsGlobalHoldFlightEnabled(SPSite site)
	{
		return IsFlightEnabledForTenant(site, ExpFeatureId.IPGlobalHold);
	}

	public static bool IsEventBasedRetentionFlightEnabled(SPSite site)
	{
		return IsFlightEnabledForTenant(site, ExpFeatureId.IPEventBasedRetention);
	}

	public static bool IsAppAuthSearchFlightEnabled(SPSite site)
	{
		return IsFlightEnabledForTenant(site, ExpFeatureId.IPAppAuthSearch);
	}

	public static bool IsSearchPerfMeasurementFlightEnabled(SPSite site)
	{
		return IsFlightEnabledForTenant(site, ExpFeatureId.IPSearchPerfMeasurement);
	}

	public static bool IsRestrictAccessUntilScannedbyDlpEnabled(SPSiteSubscription siteSubscription)
	{
		try
		{
			Guid? tenantId = GetTenantId(siteSubscription);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (tenantId.HasValue)
			{
				dictionary.Add("tenant", tenantId.ToString());
			}
			return IsFlightEnabled(ExpFeatureId.IPDLPRestrictAccessUntilScanned, dictionary);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36312005u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Check for {0} flight failed. Exception: {1}", ExpFeatureId.IPDLPRestrictAccessUntilScanned, ex);
			return false;
		}
	}

	public static bool IsHiPriPolicyProcessingFlightEnaled()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPHiPriPolicyProcessing, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6608201u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Check for IPHiPriPolicyProcessing flight failed. Exception: {0}", ex);
		}
		ULS.SendTraceTag(6608202u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Determine if IPHiPriPolicyProcessing flight is enabled : {0}", flag);
		return flag;
	}

	public static bool IsIPDelayedDeletionFlightEnabled(SPSite site)
	{
		return IsFlightEnabledForTenant(site, ExpFeatureId.IPDelayedDeletion);
	}

	public static bool IsIPUnifiedRetentionSubstrateFlightEnabled(SPSite site)
	{
		return IsFlightEnabledForTenant(site, ExpFeatureId.IPUnifiedRetentionSubstrate);
	}

	public static bool IsFileNotFoundException(Exception ex)
	{
		if (ex is FileNotFoundException)
		{
			return true;
		}
		if (ex is COMException ex2 && (ex2.ErrorCode == -2130247151 || ex2.ErrorCode == SPWin32ErrorHelper.HresultFromWin32(2u)))
		{
			return true;
		}
		SPException ex3 = (SPException)(object)((ex is SPException) ? ex : null);
		if (ex3 != null && (ex3.ErrorCode == -2130247151 || ex3.ErrorCode == SPWin32ErrorHelper.HresultFromWin32(2u)))
		{
			return true;
		}
		return false;
	}

	public static bool IsFlightEnabledForTenant(SPSite site, ExpFeatureId featureId)
	{
		if (site == null)
		{
			throw new SPPermanentPolicyException("site cannot be null");
		}
		return IsFlightEnabledForTenant(site.SiteSubscription, ((SPPersistedObject)((SPPersistedObject)site.WebApplication).Farm).Id, featureId);
	}

	public static bool IsFlightEnabledForTenant(SPSiteSubscription subscription, Guid farmId, ExpFeatureId featureId)
	{
		return IsFlightEnabledForTenant(GetTenantId(subscription), farmId, featureId);
	}

	public static bool IsFlightEnabledForTenant(Guid? tenantId, Guid farmId, ExpFeatureId featureId)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (tenantId.HasValue)
		{
			dictionary.Add("tenant", tenantId.ToString());
		}
		dictionary.Add("farm", farmId.ToString());
		return IsFlightEnabled(featureId, dictionary);
	}

	public static bool IsFlightEnabled(ExpFeatureId featureId, Dictionary<string, string> constraints)
	{
		bool flag = false;
		try
		{
			foreach (string key in constraints.Keys)
			{
				ULS.SendTraceTag(4764113u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Added IP flight constraint : {0}. Value : {1}", key, constraints[key]);
			}
			VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(VariantConfiguration.GetGlobalContext(), constraints.ToArray());
			if (newSnapshot != null)
			{
				IExpFeatureToggle expFeature = newSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4206810u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Check for {0} flight failed. Exception: {1}", featureId, ex);
		}
		ULS.SendTraceTag(4206811u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Determine if {0} flight is enabled : {1}", featureId, flag);
		return flag;
	}

	public static bool IsDlpQueryFilterRestictionFlightEnabled()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPDlpQueryFilterRestiction, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17321995u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Check for IPDlpQueryFilterRestiction flight failed. Exception: {0}", ex);
		}
		ULS.SendTraceTag(17321996u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Determine if IPDlpQueryFilterRestiction flight is enabled : {0}", flag);
		return flag;
	}

	public static Guid? GetTenantId(SPSite site)
	{
		if (site == null)
		{
			throw new SPPermanentPolicyException("site cannot be null");
		}
		return GetTenantId(site.SiteSubscription);
	}

	public static Guid? GetTenantId(SPSiteSubscription subscription)
	{
		Guid? result = null;
		if (subscription != null && subscription.Id != (SPSiteSubscriptionIdentifier)null)
		{
			result = subscription.Id.Id;
		}
		return result;
	}

	public static Workload GetWorkLoadFromSite(SPSite site)
	{
		string templatePrefix = GetTemplatePrefix(site);
		if (templatePrefix == SPComplianceConstants.MySiteTemplate)
		{
			return Workload.OneDriveForBusiness;
		}
		if (templatePrefix == SPComplianceConstants.GroupSiteTemplate)
		{
			return Workload.ModernGroup;
		}
		return Workload.SharePoint;
	}

	public static Guid? GetTenantId(string tenantId)
	{
		if (string.IsNullOrWhiteSpace(tenantId))
		{
			return null;
		}
		if (Guid.TryParse(tenantId, out var result))
		{
			return result;
		}
		return null;
	}

	public static string GetTenantIdAsString(SPSite site)
	{
		return GetTenantId(site).GetValueOrDefault().ToString();
	}

	public static bool IsDLPEncryptActionEnabled()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.DLPEncryptAction, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17332226u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Check for DLPEncryptAction flight failed. Exception: {0}", ex);
		}
		ULS.SendTraceTag(17332227u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Determine if DLPEncryptAction flight is enabled : {0}", flag);
		return flag;
	}

	public static bool IsDarProcessingFlightEnabled()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPDarProcessing, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4781126u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Check for IPDarProcessing flight failed. Exception: {0}", ex);
		}
		ULS.SendTraceTag(4781127u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Determine if IPDarProcessing flight is enabled : {0}", flag);
		return flag;
	}

	public static bool IsPolicyProcessingFlightEnabled()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPPolicyProcessing, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6608203u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Check for IPPolicyProcessing flight failed. Exception: {0}", ex);
		}
		ULS.SendTraceTag(6608204u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Determine if IPPolicyProcessing flight is enabled : {0}", flag);
		return flag;
	}

	public static bool IsDLPProtectionExternalSharingFromLateBindingFlightEnabled()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.DLPProtectionExternalSharingFromLateBinding, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18719960u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Check for DLPProtectionExternalSharingFromLateBinding flight failed. Exception: {0}", ex);
		}
		ULS.SendTraceTag(18719961u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Determine if DLPProtectionExternalSharingFromLateBinding flight is enabled: {0}", flag);
		return flag;
	}

	public static bool IsFlightEnabled(ExpFeatureId flightId)
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(flightId, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21288521u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Check for {0} flight failed. Exception: {1}", flightId.ToString(), ex);
		}
		ULS.SendTraceTag(21288522u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Determine if {0} flight is enabled : {1}", flightId.ToString(), flag);
		return flag;
	}

	public static bool IsIPDLPAccessScopeExternalWorkaroundFlightEnabled()
	{
		return IsFlightEnabled(ExpFeatureId.IPDLPAccessScopeExternalWorkaround);
	}

	public static void CheckSiteLevelPolicyFeatureEnabled(SPSite site)
	{
		if (!IsSiteLevelPolicyFeatureEnabled(site))
		{
			throw new SPPermanentPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_FeatureNotActivated));
		}
	}

	public static string GetTemplate(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (site.RootWeb.WebTemplate == SPComplianceConstants.MySiteTemplate)
		{
			return "MYSITE";
		}
		return site.RootWeb.WebTemplate + "#" + site.RootWeb.Configuration;
	}

	public static string GetTemplatePrefix(string template)
	{
		if (string.IsNullOrEmpty(template))
		{
			return template;
		}
		return template.Split('#')[0];
	}

	public static string GetTemplatePrefix(SPSite site)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
		try
		{
			return site.RootWeb.WebTemplate;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static string XmlEncode(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return input;
		}
		return input.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
			.Replace("\"", "&quot;")
			.Replace("'", "&apos;");
	}

	public static Guid GetGuidFromListItem(object value)
	{
		Guid? nullableGuidFromListItem = GetNullableGuidFromListItem(value);
		if (nullableGuidFromListItem.HasValue)
		{
			return nullableGuidFromListItem.Value;
		}
		throw new SPPerObjectPolicyException("value canot be null");
	}

	public static Guid? GetNullableGuidFromListItem(object value)
	{
		if (Guid.TryParse(value as string, out var result))
		{
			return result;
		}
		return null;
	}

	public static T GetEnumValueFromListItem<T>(object value)
	{
		if (typeof(T) == typeof(PolicyScenario) && (string)value == "AuditAlert")
		{
			value = "AuditSingleEventAlert";
		}
		try
		{
			return (T)Enum.Parse(typeof(T), value as string);
		}
		catch (ArgumentException)
		{
			string text = "cannot resolve the enum value for Type " + typeof(T).ToString() + " value ";
			if (value != null)
			{
				text += value.ToString();
			}
			ULS.SendTraceTag(23667845u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
			throw new ArgumentException(text);
		}
	}

	public static TimeSpan GetTimeSpanValueFromListItem(object value)
	{
		if (TimeSpan.TryParse(value as string, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return default(TimeSpan);
	}

	public static object GetDateTimeValueForListItem(DateTime dateTime)
	{
		if (dateTime == default(DateTime))
		{
			return null;
		}
		return dateTime;
	}

	public static DateTime? Convert(DateTime val)
	{
		if (val == DateTime.MinValue)
		{
			return null;
		}
		return val;
	}

	public static DateTime Convert(DateTime? val)
	{
		if (!val.HasValue)
		{
			return DateTime.MinValue;
		}
		return val.Value;
	}

	public static Guid? Convert(Guid val)
	{
		if (val == Guid.Empty)
		{
			return null;
		}
		return val;
	}

	public static Guid Convert(Guid? val)
	{
		if (!val.HasValue)
		{
			return Guid.Empty;
		}
		return val.Value;
	}

	public static T GetValueFromListItem<T>(object value)
	{
		return GetValueFromListItem(value, default(T));
	}

	public static T GetValueFromListItem<T>(object value, T defaultValue)
	{
		if (value != null)
		{
			return (T)value;
		}
		return defaultValue;
	}

	public static string SerializeSPContainerId(SPContainerId containerId)
	{
		if (containerId == null)
		{
			throw new SPPerObjectPolicyException("containerId cannot be null");
		}
		string text = ((containerId.SiteUrl != null) ? containerId.SiteUrl.ToString().TrimEnd('/') : string.Empty);
		return string.Join(';'.ToString(), 1, containerId.ContainerType, text, (containerId.Title != null) ? containerId.Title.ToString() : string.Empty, (containerId.SiteId != Guid.Empty) ? containerId.SiteId.ToString() : string.Empty, (containerId.WebId != Guid.Empty) ? containerId.WebId.ToString() : string.Empty, (containerId.ListId != Guid.Empty) ? containerId.ListId.ToString() : string.Empty);
	}

	public static string GetPartitialScopeFromSPSite(SPSite site)
	{
		if (site == null)
		{
			throw new SPPerObjectPolicyException("site cannot be null");
		}
		return string.Join(';'.ToString(), 1, SPContainerType.Site, site.Url, string.Empty);
	}

	public static bool SiteTemplateSupportsWorkload(string template, Workload workLoad)
	{
		return workLoad switch
		{
			Workload.ModernGroup => GetTemplatePrefix(template) == SPComplianceConstants.GroupSiteTemplate, 
			Workload.OneDriveForBusiness => template == "MYSITE", 
			Workload.SharePoint => !SPComplianceConstants.ExcludedSiteTemplates.Contains(GetTemplatePrefix(template)), 
			Workload.SharePointOnPremises => true, 
			_ => true, 
		};
	}

	public static SPContainerId DeSerializeSPContainerId(string value)
	{
		if (DeSerializeSPContainerId(value, throwOnError: true, out var containerId))
		{
			return containerId;
		}
		return null;
	}

	public static bool DeSerializeSPContainerId(string value, bool throwOnError, out SPContainerId containerId)
	{
		containerId = null;
		if (string.IsNullOrEmpty(value))
		{
			if (throwOnError)
			{
				throw new SPPerObjectPolicyException("value cannot be null");
			}
			return false;
		}
		string[] array = value.Split(';');
		if (array.Length < 1)
		{
			if (throwOnError)
			{
				throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_SPContainerIdInvalidFormat));
			}
			return false;
		}
		int result = 0;
		if (!int.TryParse(array[0], out result))
		{
			if (throwOnError)
			{
				throw new SPPerObjectPolicyException(string.Format(CultureInfo.InvariantCulture, "Error parsing Version from {0}", new object[1] { array[0] }));
			}
			return false;
		}
		if (result < 1)
		{
			if (throwOnError)
			{
				throw new SPPerObjectPolicyException(string.Format(CultureInfo.InvariantCulture, "Version {0} is no longer Supported", new object[1] { result }));
			}
			return false;
		}
		int num = result;
		if (num == 1)
		{
			if (array.Length != 7)
			{
				if (throwOnError)
				{
					throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_SPContainerIdInvalidFormat));
				}
				return false;
			}
			try
			{
				containerId = new SPContainerId();
				containerId.Version = result;
				containerId.ContainerType = (SPContainerType)Enum.Parse(typeof(SPContainerType), array[1]);
				containerId.Title = array[3];
				containerId.SiteId = DeSerializeGuid(array[4]);
				containerId.SiteUrl = GetSiteUrlFromContainer(array[2], containerId.SiteId);
				containerId.WebId = DeSerializeGuid(array[5]);
				containerId.ListId = DeSerializeGuid(array[6]);
				return true;
			}
			catch (Exception innerException)
			{
				if (throwOnError)
				{
					throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_SPContainerIdInvalidFormat), innerException);
				}
				return false;
			}
		}
		if (throwOnError)
		{
			throw new SPPerObjectPolicyException(string.Format(CultureInfo.InvariantCulture, "Version {0} is not Supported", new object[1] { result }));
		}
		return false;
	}

	public static string SerializeDarTaskAggregate(DarTaskAggregate aggregate)
	{
		if (aggregate == null)
		{
			throw new SPPermanentPolicyException("aggregate cannot be null");
		}
		return string.Join(';'.ToString(), aggregate.Id, aggregate.TaskType, aggregate.Enabled, aggregate.ScopeId, aggregate.ResourceUsageData, aggregate.RetentionPeriod, aggregate.RecurrenceInterval, aggregate.RecurrenceType, aggregate.RecurrenceFrequency, aggregate.ExpirationInDays);
	}

	public static DarTaskAggregate DeserializeDarTaskAggregate(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new SPPermanentPolicyException("value cannot be null");
		}
		string[] array = value.Split(';');
		try
		{
			DarTaskAggregate darTaskAggregate = new DarTaskAggregate();
			if (5 <= array.Length && array.Length <= 10)
			{
				darTaskAggregate.Id = array[0];
				darTaskAggregate.TaskType = array[1];
				darTaskAggregate.Enabled = bool.Parse(array[2]);
				darTaskAggregate.ScopeId = array[3];
				if (int.TryParse(array[4], out var result))
				{
					darTaskAggregate.MaxRunningTasks = result;
				}
				else
				{
					darTaskAggregate.ResourceUsageData = array[4];
				}
				darTaskAggregate.RecurrenceType = RecurrenceType.None;
				darTaskAggregate.ExpirationInDays = 3;
				if (array.Length == 6)
				{
					darTaskAggregate.RetentionPeriod = int.Parse(array[5], CultureInfo.InvariantCulture);
				}
				else if (array.Length == 8)
				{
					darTaskAggregate.RecurrenceInterval = int.Parse(array[5], CultureInfo.InvariantCulture);
					darTaskAggregate.RecurrenceType = (RecurrenceType)Enum.Parse(typeof(RecurrenceType), array[6]);
					darTaskAggregate.RecurrenceFrequency = (RecurrenceFrequency)Enum.Parse(typeof(RecurrenceFrequency), array[7]);
				}
				else if (array.Length == 9)
				{
					darTaskAggregate.RetentionPeriod = int.Parse(array[5], CultureInfo.InvariantCulture);
					darTaskAggregate.RecurrenceInterval = int.Parse(array[6], CultureInfo.InvariantCulture);
					darTaskAggregate.RecurrenceType = (RecurrenceType)Enum.Parse(typeof(RecurrenceType), array[7]);
					darTaskAggregate.RecurrenceFrequency = (RecurrenceFrequency)Enum.Parse(typeof(RecurrenceFrequency), array[8]);
				}
				else if (array.Length == 10)
				{
					darTaskAggregate.RetentionPeriod = int.Parse(array[5], CultureInfo.InvariantCulture);
					darTaskAggregate.RecurrenceInterval = int.Parse(array[6], CultureInfo.InvariantCulture);
					darTaskAggregate.RecurrenceType = (RecurrenceType)Enum.Parse(typeof(RecurrenceType), array[7]);
					darTaskAggregate.RecurrenceFrequency = (RecurrenceFrequency)Enum.Parse(typeof(RecurrenceFrequency), array[8]);
					darTaskAggregate.ExpirationInDays = int.Parse(array[9], CultureInfo.InvariantCulture);
				}
			}
			return darTaskAggregate;
		}
		catch (Exception innerException)
		{
			throw new SPPermanentPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.Dar_DarTaskAggregateInvalidFormat), innerException);
		}
	}

	public static List<string> GetValidAggregateKeys()
	{
		List<string> list = new List<string>();
		list.Add(SPTenantPropertyManager.GetKey(TenantPropertyGroup.DarTaskAggregate, "Common.BindingApplication"));
		list.Add(SPTenantPropertyManager.GetKey(TenantPropertyGroup.DarTaskAggregate, "Common.DLPApplication"));
		list.Add(SPTenantPropertyManager.GetKey(TenantPropertyGroup.DarTaskAggregate, "Common.Iteration"));
		list.Add(SPTenantPropertyManager.GetKey(TenantPropertyGroup.DarTaskAggregate, "Common.NoOp"));
		list.Add(SPTenantPropertyManager.GetKey(TenantPropertyGroup.DarTaskAggregate, "Common.Retention"));
		list.Add(SPTenantPropertyManager.GetKey(TenantPropertyGroup.DarTaskAggregate, "Common.TaskGenerator"));
		return list;
	}

	public static bool IsSPContainerId(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		if (DeSerializeSPContainerId(value, throwOnError: false, out var containerId) && containerId != null)
		{
			return true;
		}
		return false;
	}

	public static string SerializePolicyRule(PolicyRule rule)
	{
		if (rule == null)
		{
			return string.Empty;
		}
		RuleSerializer ruleSerializer = new RuleSerializer();
		return ruleSerializer.SaveRuleToString(rule);
	}

	public static PolicyRule DeSerializePolicyRule(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		RuleParser ruleParser = new RuleParser(new SPPolicyParserFactory(), SPPolicyParserFactory.HighestHonoredVersion);
		return ruleParser.GetRule(value);
	}

	public static PolicyRule DeSerializePolicyRule(string value, PolicyScenario scenario)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		if (scenario != PolicyScenario.ComplianceTag)
		{
			RuleParser ruleParser = new RuleParser(new SPPolicyParserFactory(), SPPolicyParserFactory.HighestHonoredVersion);
			return ruleParser.GetRule(value);
		}
		LabelParser labelParser = new LabelParser();
		return labelParser.GetRule(value);
	}

	public static string GetPolicyCenterUrl(SPWeb web)
	{
		if (web == null)
		{
			throw new SPPermanentPolicyException("web cannot be null");
		}
		return GetConfiguredProperty(web.Site, "PolicyCenterUrl");
	}

	public static string GetPolicyCenterUrl(Guid siteSubscriptionId, SPWebApplication webApplication)
	{
		SPSiteSubscription siteSubscription = null;
		if (siteSubscriptionId != Guid.Empty)
		{
			siteSubscription = SPSiteSubscription.Create(siteSubscriptionId);
		}
		return GetPolicyCenterUrlForSiteSubscription(siteSubscription, webApplication);
	}

	public static string GetPolicyCenterUrlForSiteSubscription(SPSiteSubscription siteSubscription, SPWebApplication webApplication)
	{
		return GetConfiguredProperty(siteSubscription, webApplication, "PolicyCenterUrl");
	}

	public static string GetPolicyCenterUrl(string tenantId, SPWebApplication webApplication)
	{
		Guid result = Guid.Empty;
		if (!Guid.TryParse(tenantId, out result))
		{
			result = Guid.Empty;
		}
		SPSiteSubscription siteSubscription = null;
		if (result != Guid.Empty)
		{
			siteSubscription = SPSiteSubscription.Create(result);
		}
		return GetConfiguredProperty(siteSubscription, webApplication, "PolicyCenterUrl");
	}

	public static void SetPolicyCenterUrl(SPSite site, Uri url)
	{
		if (site == null)
		{
			throw new SPPermanentPolicyException("site cannot be null");
		}
		SetConfiguredProperty(site, "PolicyCenterUrl", (url != null) ? url.ToString() : null);
	}

	public static string GetReviewCenterUrl(SPWeb web)
	{
		if (web == null)
		{
			throw new SPPermanentPolicyException("web cannot be null");
		}
		return GetConfiguredProperty(web.Site, "ReviewCenterUrl");
	}

	public static void SetReviewCenterUrl(SPSite site, Uri url)
	{
		if (site == null)
		{
			throw new SPPermanentPolicyException("site cannot be null");
		}
		SetConfiguredProperty(site, "ReviewCenterUrl", (url != null) ? url.ToString() : null);
	}

	public static bool IsSiteLevelPolicyFeatureEnabled(SPSite site)
	{
		return IsFeatureEnabled(site, IPFeatureIds.SiteLevelPolicy);
	}

	public static bool IsSiteLevelPolicyAdminFeatureEnabled(SPSite site)
	{
		return IsFeatureEnabled(site, IPFeatureIds.SiteLevelPolicyAdmin);
	}

	public static void ToggleSiteLevelPolicyAdminFeature(SPSite site)
	{
		if (site == null)
		{
			throw new SPPermanentPolicyException("site cannot be null");
		}
		if (site.Features[IPFeatureIds.SiteLevelPolicyAdmin] == null)
		{
			site.Features.Add(IPFeatureIds.SiteLevelPolicyAdmin);
		}
		else
		{
			site.Features.Remove(IPFeatureIds.SiteLevelPolicyAdmin);
		}
	}

	public static void ActivateCompliancePropertiesFeature(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site cannot be null");
		}
		if (site.Features[IPFeatureIds.UnifiedCompliancePolicy] == null)
		{
			if (!IsSiteCompatibleWithCompliancePolicyFeature(site, logWindowsEvent: false))
			{
				throw new InvalidOperationException("Site is not compatible with UnifiedCompliancePolicy feature.");
			}
			ULS.SendTraceTag(6431123u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Activating CompliancePropertiesFeature on Site:{0} id:{1}", site.Url, site.ID);
			site.Features.Add(IPFeatureIds.UnifiedCompliancePolicy);
		}
	}

	public static bool EnsureComplianceFields(SPList list)
	{
		if (MarkedAsHavingCompliancePolicyFields(list))
		{
			return false;
		}
		ULS.SendTraceTag(6431124u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Adding compliance policy fields on list:{0} id:{1}", list.Title, list.ID);
		ActivateCompliancePropertiesFeature(list.ParentWeb.Site);
		SPFieldCollection fields = list.Fields;
		if (!fields.Contains(IPFieldIds.UnifiedCompliancePolicyProperties))
		{
			fields.Add(list.ParentWeb.AvailableFields[IPFieldIds.UnifiedCompliancePolicyProperties]);
		}
		if (!fields.Contains(IPFieldIds.UnifiedCompliancePolicyUIAction))
		{
			fields.Add(list.ParentWeb.AvailableFields[IPFieldIds.UnifiedCompliancePolicyUIAction]);
		}
		return MarkAsHavingCompliancePolicyFields(list);
	}

	public static bool EnsureComplianceEventReceivers(SPList list)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		SPEventReceiverDefinitionCollection eventReceivers = list.EventReceivers;
		Type typeFromHandle = typeof(SPCompliancePropertiesUpdateSuppressionReceiver);
		foreach (SPEventReceiverDefinition item in (SPBaseCollection)eventReceivers)
		{
			SPEventReceiverDefinition val = item;
			if (string.Equals(val.Name, typeFromHandle.Name, StringComparison.Ordinal))
			{
				return false;
			}
		}
		ULS.SendTraceTag(7619857u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Adding SPCompliancePropertiesUpdateSuppressionReceiver event handler on list:{0} id:{1}", list.Title, list.ID);
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(eventReceivers, typeFromHandle.Name, typeFromHandle, (SPEventReceiverType)1, 1000);
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(eventReceivers, typeFromHandle.Name, typeFromHandle, (SPEventReceiverType)2, 1000);
		return true;
	}

	public static void DeactivateCompliancePropertiesFeature(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site cannot be null");
		}
		if (site.Features[IPFeatureIds.SiteLevelPolicyAdmin] != null)
		{
			site.Features.Remove(IPFeatureIds.SiteLevelPolicyAdmin);
		}
	}

	public static bool IsFeatureEnabled(SPSite site, Guid featureId)
	{
		if (site == null)
		{
			throw new SPPermanentPolicyException("site cannot be null");
		}
		if (site.Features == null)
		{
			throw new SPPermanentPolicyException("site.Features cannot be null");
		}
		return site.Features[featureId] != null;
	}

	public static bool IsCompliancePolicyFeaturePartiallyProvisioned(SPListItem listItem, bool logWindowsEvent)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		if (IsFeatureEnabled(listItem.Web.Site, IPFeatureIds.UnifiedCompliancePolicy))
		{
			List<string> list = new List<string>();
			if (!listItem.Web.AvailableFields.Contains(IPFieldIds.UnifiedCompliancePolicyProperties))
			{
				list.Add(string.Format(CultureInfo.InvariantCulture, "SPField [ID={0}, Name={1}]", new object[2]
				{
					IPFieldIds.UnifiedCompliancePolicyProperties,
					IPFieldInternalNames.UnifiedCompliancePolicyProperties
				}));
			}
			if (!listItem.Web.AvailableFields.Contains(IPFieldIds.UnifiedCompliancePolicyUIAction))
			{
				list.Add(string.Format(CultureInfo.InvariantCulture, "SPField [ID={0}, Name={1}]", new object[2]
				{
					IPFieldIds.UnifiedCompliancePolicyUIAction,
					IPFieldInternalNames.UnifiedCompliancePolicyUIAction
				}));
			}
			if (list.Count > 0)
			{
				if (logWindowsEvent)
				{
					string @string = string.Format(CultureInfo.InvariantCulture, "SPWeb [ID={0}, URL={1}]", new object[2]
					{
						listItem.Web.ID,
						listItem.Web.Url
					});
					string string2 = "Missing compliance policy field(s): " + string.Join(", ", list);
					ULSEvent.eventDlcUnifiedDlpPolicyPrerequisiteError_ssss.Send(listItem.Web.Site.ID.ToString("D"), "SPWeb", @string, string2);
				}
				return true;
			}
		}
		return false;
	}

	public static SPPolicyStoreProxy GetContextPolicyProxy()
	{
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			throw new InvalidOperationException("No current web context found");
		}
		string policyCenterUrl = GetPolicyCenterUrl(SPContext.Current.Web);
		if (policyCenterUrl != null)
		{
			return new SPPolicyStoreProxy(SPContext.Current.Web, policyCenterUrl);
		}
		return null;
	}

	public static string ObjectToString(object valueToConvert)
	{
		string result = string.Empty;
		if (valueToConvert != null)
		{
			byte[] inArray = ObjectToBytes(valueToConvert);
			result = System.Convert.ToBase64String(inArray);
		}
		return result;
	}

	public static object StringToObject(string str)
	{
		object result = null;
		if (!string.IsNullOrEmpty(str))
		{
			byte[] valueToConvert = System.Convert.FromBase64String(str);
			result = BytesToObject(valueToConvert);
		}
		return result;
	}

	public static byte[] ObjectToBytes(object valueToConvert)
	{
		byte[] result = null;
		if (valueToConvert != null)
		{
			using MemoryStream memoryStream = new MemoryStream();
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(memoryStream, valueToConvert);
			result = memoryStream.ToArray();
		}
		return result;
	}

	public static object BytesToObject(byte[] valueToConvert)
	{
		object result = null;
		if (valueToConvert != null)
		{
			using MemoryStream serializationStream = new MemoryStream(valueToConvert);
			Type[] array = new Type[38]
			{
				typeof(SPSyncAgentConfiguration),
				typeof(TenantInfo),
				typeof(WorkItemBase),
				typeof(SyncStatusUpdateWorkitem),
				typeof(ConfigurationObjectType),
				typeof(Guid),
				typeof(TimeSpan),
				typeof(Workload),
				typeof(Dictionary<ConfigurationObjectType, SyncChangeInfo>),
				typeof(SyncChangeInfo),
				typeof(Dictionary<ConfigurationObjectType, SyncInfo>),
				typeof(KeyValuePair<ConfigurationObjectType, SyncInfo>),
				typeof(PolicyVersion),
				typeof(Queue<SyncNotificationInfo>),
				typeof(Queue<ObjectSyncDiagnosticsInfo>),
				typeof(Queue<Dictionary<string, string>>),
				typeof(SyncInfo),
				typeof(SyncNotificationInfo),
				typeof(ObjectSyncDiagnosticsInfo),
				typeof(Dictionary<string, string>),
				typeof(List<UnifiedPolicyStatus>),
				typeof(UnifiedPolicyStatus),
				typeof(Mode),
				typeof(TenantContext),
				typeof(WorkItemStatus),
				typeof(DateTime),
				typeof(List<SerializableException>),
				typeof(SerializableException),
				typeof(FileSyncWorkItem),
				typeof(SyncWorkItem),
				typeof(UnifiedPolicyErrorCode),
				typeof(Dictionary<ConfigurationObjectType, List<SyncChangeInfo>>),
				typeof(KeyValuePair<ConfigurationObjectType, List<SyncChangeInfo>>),
				typeof(List<ConfigurationObjectType>),
				typeof(List<SyncChangeInfo>),
				typeof(ChangeType),
				typeof(KeyValuePair<string, string>),
				Type.GetType("System.Collections.Generic.GenericEqualityComparer`1[[System.String]]")
			};
			try
			{
				if (!SafeSerialization.IsSafeBinaryFormatterStreamWithAllowList(serializationStream, array, allowAllEnums: false, null, "BytesToObject"))
				{
					ULS.SendTraceTag(51701531u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: Error while deserializing Byte to Object unexpected type received");
					return null;
				}
			}
			catch (SafeSerialization.BlockedTypeException ex)
			{
				ULS.SendTraceTag(594899276u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: Error while deserializing Byte to Object unexpected type received :" + ex.Message + "Stack Trace :" + ex.StackTrace);
				return null;
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Binder = new SafeSerialization.ExplicitReferenceSerializationBinder<object>("Memory Stream Deserialization", array);
			binaryFormatter.AssemblyFormat = FormatterAssemblyStyle.Simple;
			BinaryFormatter binaryFormatter2 = binaryFormatter;
			result = binaryFormatter2.Deserialize(serializationStream);
		}
		return result;
	}

	public static bool IsUnifiedPolicySyncFlightEnabled()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPUnifiedPolicySync, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4788953u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: Check for IPUnifiedPolicySync flight failed. Exception: {0}", ex);
		}
		ULS.SendTraceTag(4788954u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicySyncInfo: Determine if IPUnifiedPolicySync flight is enabled : {0}", flag);
		return flag;
	}

	public static bool IsDLPExpressLaneMuxFlightEnabled()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPDLPExpressLaneMux, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17368466u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPO DLP Express Lane: Check for IPDLPExpressLaneMux flight failed. Exception: {0}", ex);
		}
		ULS.SendTraceTag(17368467u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPO DLP Express Lane: Determine if IPDLPExpressLaneMux flight is enabled : {0}", flag);
		return flag;
	}

	public static bool ShouldGIREmailIncludeContexts()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPDlpEmailIncludeContexts, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19792280u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to check flight IPDlpEmailIncludeContexts. Exception: {0}", ex);
		}
		ULS.SendTraceTag(19792281u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Determine if IPDlpEmailIncludeContexts flight is enabled : {0}", flag);
		return flag;
	}

	public static bool ShouldAuditRecordIncludeContexts()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPDlpAuditRecordIncludeContexts, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19978386u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to check flight IPDlpAuditRecordIncludeContexts. Exception: {0}", ex);
		}
		ULS.SendTraceTag(19978387u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Determine if IPDlpAuditRecordIncludeContexts flight is enabled : {0}", flag);
		return flag;
	}

	public static bool IsDlpApplicationNewScheduleEnabled()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.DlpApplicationNewSchedule, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19256279u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPO DLP Express Lane: Check for DlpApplicationNewSchedule flight failed. Exception: {0}", ex);
		}
		ULS.SendTraceTag(19256280u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Determine if DlpApplicationNewSchedule flight is enabled : {0}", flag);
		return flag;
	}

	public static bool IsIPDlpOnSubstrateFlightEnabled(SPSite site)
	{
		return IsFlightEnabledForTenant(site, ExpFeatureId.IPDlpOnSubstrate);
	}

	public static bool IsUnifiedDlpSendMailFlightEnabled()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPUnifiedDlpPolicySendMail, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6690817u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedDlpError: Check for IPUnifiedDlpPolicySendMail flight failed. Exception: {0}", ex);
		}
		ULS.SendTraceTag(6690818u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedDlpInfo: Determine if IPUnifiedDlpPolicySendMail flight is enabled : {0}", flag);
		return flag;
	}

	public static SPSyncAgentConfiguration GetPolicySyncConfiguration(SPSite site, string jobName, bool calledByCsom = false)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SyncTimerJobBase syncTimerJobBase = null;
		string text = "";
		bool flag = false;
		Exception innerException = null;
		try
		{
			switch (jobName)
			{
			case "UnifiedPolicySyncJob":
				syncTimerJobBase = ((SPPersistedObjectCollection<SPJobDefinition>)(object)site.WebApplication.JobDefinitions).GetValue<UnifiedPolicySyncTimerJob>("UnifiedPolicySyncJob");
				text = "Unified Policy Sync Timer Job is not provisioned";
				break;
			case "UnifiedPolicySyncStatusUpdateJob":
				syncTimerJobBase = ((SPPersistedObjectCollection<SPJobDefinition>)(object)site.WebApplication.JobDefinitions).GetValue<UnifiedPolicySyncStatusUpdateTimerJob>("UnifiedPolicySyncStatusUpdateJob");
				text = "Unified Policy Sync Status Update Timer Job is not provisioned";
				break;
			default:
				throw new NotSupportedException("Job" + jobName + "is not supported");
			}
		}
		catch (SqlException ex)
		{
			flag = ex.Number == 258;
			text = ex.Message;
			innerException = ex;
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)syncTimerJobBase)
		{
			ULS.SendTraceTag(4798273u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: " + text);
			if (calledByCsom)
			{
				throw new SPException(text);
			}
			throw flag ? ((SPPolicyException)new SPTransientPolicyException(text, innerException)) : ((SPPolicyException)new SPPermanentPolicyException(text, innerException));
		}
		return syncTimerJobBase.Configuration;
	}

	public static Guid? GetMsoTenantId(SPSite policyCenterSite)
	{
		return GetMsoTenantId(policyCenterSite, throwForInvalidId: false);
	}

	public static Guid? GetMsoTenantId(SPSite policyCenterSite, bool throwForInvalidId)
	{
		if (policyCenterSite == null)
		{
			throw new ArgumentNullException("policyCenterSite");
		}
		Guid result = GetMsoTenantIdInternal(policyCenterSite);
		if (result == Guid.Empty)
		{
			string authenticationRealm = SPFarm.LocalOrThrow.AuthenticationRealm;
			Guid.TryParse(authenticationRealm, out result);
			if (result == ((SPPersistedObject)SPFarm.LocalOrThrow).Id)
			{
				result = Guid.Empty;
			}
		}
		if (result == Guid.Empty)
		{
			ULS.SendTraceTag(20301724u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "GetMsoTenantId [SiteId={0}]: first attempt to get tenant Id failed. Will invalidate SPSite Cache and retry.", policyCenterSite.ID);
			SPSite.InvalidateCacheEntry(new Uri(policyCenterSite.Url), policyCenterSite.ID);
			result = GetMsoTenantIdInternal(policyCenterSite);
		}
		if (result == Guid.Empty && throwForInvalidId)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to get tenant id for SP Site {0}", new object[1] { policyCenterSite.ID }));
		}
		if (!(result == Guid.Empty))
		{
			return result;
		}
		return null;
	}

	private static Guid GetMsoTenantIdInternal(SPSite policyCenterSite)
	{
		Guid result = Guid.Empty;
		string input = null;
		SPServiceContext context = SPServiceContext.GetContext(policyCenterSite);
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
		if (settings != null)
		{
			settings.TryGetAdminProperty("MS.SP.AuthRealm", ref input);
			Guid.TryParse(input, out result);
		}
		return result;
	}

	private static Uri GetSiteUrlFromContainer(string containerSiteUrl, Guid containerSiteId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!SPKillSwitch.IsActivated(BindingRelativeUrlKillSwitch, "4/6/2018", "Binding_RelativeUrl"))
		{
			if (SPFarm.IsSPO)
			{
				return new Uri(containerSiteUrl);
			}
			return new SPSite(containerSiteId).PrimaryUri;
		}
		return new Uri(containerSiteUrl);
	}

	public static string GetUnifiedPolicyFileSyncSvcUrl(string policyCenterUrl, bool noCache)
	{
		if (policyCenterUrl == null)
		{
			throw new ArgumentNullException("policyCenterUrl");
		}
		using SPPolicyFileSyncTenantInfoProvider sPPolicyFileSyncTenantInfoProvider = new SPPolicyFileSyncTenantInfoProvider(policyCenterUrl);
		TenantInfo tenantInfo = (noCache ? null : sPPolicyFileSyncTenantInfoProvider.Load());
		return GetUnifiedPolicySyncSvcUrl(tenantInfo);
	}

	public static string GetUnifiedPolicyOnPremSyncSvcUrl(string policyCenterUrl)
	{
		if (policyCenterUrl == null)
		{
			throw new ArgumentNullException("policyCenterUrl");
		}
		using TenantInfoProvider tenantInfoProvider = new TenantInfoProvider(policyCenterUrl, Workload.SharePointOnPremises);
		return GetUnifiedPolicySyncSvcUrl(tenantInfoProvider.Load());
	}

	internal static string GetUnifiedPolicySyncSvcUrl(TenantInfo tenantInfo)
	{
		Uri uri = null;
		if (tenantInfo != null && !string.IsNullOrWhiteSpace(tenantInfo.SyncSvcUrl))
		{
			try
			{
				uri = new Uri(tenantInfo.SyncSvcUrl);
			}
			catch (UriFormatException)
			{
				ULS.SendTraceTag(19732624u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Cached SyncSvcUrl {0} is an invalid uri", tenantInfo.SyncSvcUrl);
			}
		}
		Uri uri2 = SPWebService.ContentService.ComplianceSettings.UnifiedPolicySyncServiceUri;
		if (uri2 != null)
		{
			ULS.SendTraceTag(19498908u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Got UnifiedPolicySyncSvcUrl {0} from compliance settings", uri2.ToString());
		}
		else
		{
			uri2 = new Uri("https://dataservice.protection.outlook.com/PolicySync/PolicySync.svc");
		}
		if (uri == null)
		{
			ULS.SendTraceTag(19732625u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "No cached svc url, return configured value {0}", uri2.ToString());
			return uri2.ToString();
		}
		if (uri2.HostNameType != UriHostNameType.Dns)
		{
			ULS.SendTraceTag(19732626u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Configured SyncSvcUrl {0} does not have a DNS type host, just return it", uri2.ToString());
			return uri2.ToString();
		}
		string[] array = uri2.Host.Split(DnsDomainSeperator, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = uri.Host.Split(DnsDomainSeperator, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length < 2 || array2.Length < 2)
		{
			ULS.SendTraceTag(19732627u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Configured ({0}) or cached ({1}) SyncSvcUrl seems having invalid hostname.", uri2.ToString(), uri.ToString());
			return uri2.ToString();
		}
		if (string.Equals(array[array.Length - 1], array2[array2.Length - 1], StringComparison.OrdinalIgnoreCase) && string.Equals(array[array.Length - 2], array2[array2.Length - 2], StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(19732628u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Return cached SyncSvcUrl {0}", uri.ToString());
			return uri.ToString();
		}
		return uri2.ToString();
	}

	public static bool IsEnableClientFilteringForDARFlightEnabled()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPDlpFromMemberOfClientFilteringTesting, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8738198u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicyError: Check for IPDlpFromMemberOfClientFilteringTesting flight failed. Exception: {0}", ex);
		}
		ULS.SendTraceTag(8738199u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicyInfo: Determine if IPDlpFromMemberOfClientFilteringTesting flight is enabled : {0}", flag);
		return flag;
	}

	public static bool IsIPDlpExceptionLocationFlightEnabled()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPDlpExceptionLocation, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8761677u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicyError: Check for IPDlpExceptionLocation flight failed. Exception: {0}", ex);
		}
		ULS.SendTraceTag(8761678u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicyInfo: Determine if IPDlpExceptionLocation flight is enabled : {0}", flag);
		return flag;
	}

	public static bool IsIPUnifiedRetentionFlightEnabled(SPSite site)
	{
		return IsFlightEnabledForTenant(site, ExpFeatureId.IPUnifiedRetention);
	}

	public static bool IsIPNewModifiedDateRetentionFlightEnabled(SPSite site)
	{
		return IsFlightEnabledForTenant(site, ExpFeatureId.IPNewModifiedDateRetention);
	}

	public static bool IsCleanUpExpiredItemsFlightEnabled(SPSite site)
	{
		return IsFlightEnabledForTenant(site, ExpFeatureId.IPCleanUpExpiredItems);
	}

	public static bool IsIPGlobalHoldStampingJobFlightEnabled()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPGlobalHoldStampingJob, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19768411u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicyError: Check for IPExpriationProcessingMuxJob flight failed. Exception: {0}", ex);
		}
		ULS.SendTraceTag(19768412u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicyInfo: Determine if IPExpriationProcessingMuxJob flight is enabled : {0}", flag);
		return flag;
	}

	public static bool IsIPUpdateListRetentionJobFlightEnabled()
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPUpdateListRetentionJob, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19175369u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicyError: Check for IPUpdateListRetentionJob flight failed. Exception: {0}", ex);
		}
		ULS.SendTraceTag(19175370u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicyInfo: Determine if IPUpdateListRetentionJob flight is enabled : {0}", flag);
		return flag;
	}

	internal static IList<ClassificationResult> ConvertClassificationResults(IEnumerable<SPDlpClassificationResult> spClassificationResults)
	{
		IList<ClassificationResult> list = new List<ClassificationResult>();
		if (spClassificationResults != null && spClassificationResults.Any())
		{
			foreach (SPDlpClassificationResult spClassificationResult in spClassificationResults)
			{
				Guid result = Guid.Empty;
				if (Guid.TryParse(spClassificationResult.ClassificationId, out result))
				{
					list.Add(new ClassificationResult(result, spClassificationResult.Count, spClassificationResult.Confidence));
					continue;
				}
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042210u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "ConvertClassificationResults: Error SPDlpClassificationResult has invalid ClassificationId: {0}.", spClassificationResult.ClassificationId);
			}
		}
		return list;
	}

	internal static IDictionary<Guid, ClassificationResult> CollectClassificationResults(IEnumerable<SPDlpClassificationResult> spClassificationResults)
	{
		IDictionary<Guid, ClassificationResult> dictionary = new Dictionary<Guid, ClassificationResult>();
		IList<ClassificationResult> list = ConvertClassificationResults(spClassificationResults);
		foreach (ClassificationResult item in list)
		{
			if (!dictionary.ContainsKey(item.ClassificationId))
			{
				dictionary.Add(item.ClassificationId, item);
			}
		}
		return dictionary;
	}

	internal static bool ResolveContainerId(SPContainerId containerId, bool throwOnError, bool validateOnly, out SPContainerId newContainerId, out SPComplianceItemContainer itemContainer)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		CodeToRunElevated val = null;
		CodeToRunElevated val2 = null;
		SPSite site = null;
		SPWeb val3 = null;
		SPList val4 = null;
		newContainerId = null;
		SPSiteComplianceItemContainer parentSite = null;
		SPWebComplianceItemContainer parent = null;
		SPListComplianceItemContainer sPListComplianceItemContainer = null;
		itemContainer = null;
		try
		{
			try
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_0011: Unknown result type (might be due to invalid IL or missing references)
						//IL_001b: Expected O, but got Unknown
						site = new SPSite(containerId.SiteUrl.ToString());
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4806430u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "ValidateAndGetContainer: Error finding Site with URL: {0}. Exception: {1}", containerId.SiteUrl, ex.ToString());
			}
			if (site == null)
			{
				try
				{
					if (containerId.SiteId != Guid.Empty)
					{
						if (val2 == null)
						{
							val2 = (CodeToRunElevated)delegate
							{
								//IL_000c: Unknown result type (might be due to invalid IL or missing references)
								//IL_0016: Expected O, but got Unknown
								site = new SPSite(containerId.SiteId);
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val2);
					}
				}
				catch (Exception ex2)
				{
					if (throwOnError)
					{
						throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_InvalidSiteId, containerId.SiteId, ex2));
					}
				}
			}
			if (site == null)
			{
				itemContainer = null;
				return false;
			}
			if (!validateOnly)
			{
				parentSite = (SPSiteComplianceItemContainer)(itemContainer = new SPSiteComplianceItemContainer(site));
			}
			if (containerId.ContainerType == SPContainerType.Site)
			{
				newContainerId = SPContainerId.CreateFromSite(site);
				return true;
			}
			try
			{
				if (containerId.WebId != Guid.Empty)
				{
					val3 = site.OpenWeb(containerId.WebId);
				}
			}
			catch (Exception ex3)
			{
				if (throwOnError)
				{
					throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_InvalidWebId, containerId.WebId, ex3));
				}
			}
			if (val3 == null)
			{
				itemContainer = null;
				return false;
			}
			if (!validateOnly)
			{
				parent = (SPWebComplianceItemContainer)(itemContainer = new SPWebComplianceItemContainer(parentSite, val3));
			}
			if (containerId.ContainerType == SPContainerType.Web)
			{
				newContainerId = SPContainerId.CreateFromWeb(val3);
				return true;
			}
			try
			{
				if (containerId.ListId != Guid.Empty)
				{
					val4 = val3.Lists[containerId.ListId];
				}
			}
			catch (Exception ex4)
			{
				if (throwOnError)
				{
					throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_InvalidListId, containerId.ListId, ex4));
				}
			}
			if (val4 == null)
			{
				itemContainer = null;
				return false;
			}
			if (!validateOnly)
			{
				sPListComplianceItemContainer = new SPListComplianceItemContainer(parent, val4);
				itemContainer = sPListComplianceItemContainer;
			}
			if (containerId.ContainerType == SPContainerType.List)
			{
				newContainerId = SPContainerId.CreateFromList(val4);
				return true;
			}
			itemContainer = null;
			return false;
		}
		finally
		{
			if (validateOnly)
			{
				if (val3 != null)
				{
					val3.Dispose();
				}
				if (site != null)
				{
					site.Dispose();
				}
			}
		}
	}

	internal static SPListItem GetListItem(SPList list, Guid fieldId, string value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "\r\n<Where>\r\n <Eq>\r\n  <FieldRef ID='{0}'/>\r\n  <Value Type='Text'>{1}</Value>\r\n </Eq>\r\n</Where>", new object[2]
		{
			fieldId.ToString(),
			value
		});
		val.RowLimit = 1u;
		SPListItemCollection items = list.GetItems(val);
		if (items != null && ((SPBaseCollection)items).Count == 1)
		{
			return items[0];
		}
		return null;
	}

	internal static void UnExecuteDlpRule(PolicyRule rule, SPComplianceItemContainer container, SPSite policyCenterSite, Guid policyDefinitionId)
	{
		AndCondition andCondition = new AndCondition();
		long num = RuleHashUtility.ComputeHashFromRuleDefinition(rule, RuleHashType.Rule);
		andCondition.SubConditions.Add(new TextQueryPredicate("PolicyTags:\"" + num + "\""));
		using ComplianceItemPagedReader complianceItemPagedReader = new SPSearchComplianceItemPagedReader(container);
		complianceItemPagedReader.Scenario = PolicyScenario.Dlp;
		complianceItemPagedReader.CustomizedCondition = andCondition;
		PolicyEvaluationContext policyEvaluationContext = PolicyEvaluationContext.Create(complianceItemPagedReader);
		policyEvaluationContext.ApplicationMode = PolicyApplicationMode.UnExecuteRule;
		policyEvaluationContext.ClassificationStore = new SPClassificationRuleStore(new SPExecutionLog(), policyCenterSite);
		policyEvaluationContext.CurrentPolicyId = policyDefinitionId;
		Guid? msoTenantId = GetMsoTenantId(policyCenterSite);
		policyEvaluationContext.TenantId = (msoTenantId.HasValue ? msoTenantId.Value.ToString() : Guid.Empty.ToString());
		policyEvaluationContext.ExecutionLog = new SPExecutionLog();
		SPPolicyEvaluationReporter sPPolicyEvaluationReporter = new SPPolicyEvaluationReporter();
		sPPolicyEvaluationReporter.EvaluationContext = policyEvaluationContext;
		IPolicyEvaluationReporter auditor = sPPolicyEvaluationReporter;
		policyEvaluationContext.Auditor = auditor;
		policyEvaluationContext.PolicyEvaluationMonitor = container.PolicyApplicationMonitor;
		policyEvaluationContext.PolicyLastModifiedUtc = container.PolicyApplicationContext.PolicyLastModifiedUtc;
		policyEvaluationContext.HostStateProvider = container.PolicyApplicationContext.HostStateProvider;
		IWorkloadExtensibility workloadExtensiblity = SPPolicyHelper.GetWorkloadExtensiblity();
		policyEvaluationContext.TypeRegistration = workloadExtensiblity.TypeRegistration;
		policyEvaluationContext.CreationContext = workloadExtensiblity.CreationContext;
		PolicyEngine.Instance.Execute(policyEvaluationContext, new PolicyRule[1] { rule });
	}

	internal static HashSet<string> ExtractSearchPropertiesFromCondition(Condition condition, ISet<string> metadataNames)
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (PolicyUtils.LookUpCondition(condition, typeof(ContentMetadataContainsPredicate)) is ContentMetadataContainsPredicate contentMetadataContainsPredicate)
		{
			metadataNames.UnionWith(contentMetadataContainsPredicate.MetadataPropertyNames);
			hashSet.UnionWith(contentMetadataContainsPredicate.MetadataPropertyNames);
		}
		if (PolicyUtils.LookUpCondition(condition, typeof(ContentContainsSensitiveInformationPredicate)) is ContentContainsSensitiveInformationPredicate)
		{
			hashSet.Add("ClassificationType");
			hashSet.Add("SensitiveMatchCount");
			hashSet.Add("SensitiveMatchConfidence");
			hashSet.Add("ClassificationLastScan");
			hashSet.Add("LastModifiedTime");
			hashSet.Add("ComplianceTag");
		}
		return hashSet;
	}

	public static PolicyScenario ToUpeScenario(this SPPolicyScenario scenario)
	{
		return scenario switch
		{
			SPPolicyScenario.Retention => PolicyScenario.Retention, 
			SPPolicyScenario.Hold => PolicyScenario.Hold, 
			SPPolicyScenario.CaseHold => PolicyScenario.CaseHold, 
			SPPolicyScenario.Dlp => PolicyScenario.Dlp, 
			SPPolicyScenario.DeviceSettings => PolicyScenario.DeviceSettings, 
			SPPolicyScenario.AuditSettings => PolicyScenario.AuditSettings, 
			SPPolicyScenario.DeviceConditionalAccess => PolicyScenario.DeviceConditionalAccess, 
			SPPolicyScenario.DeviceTenantConditionalAccess => PolicyScenario.DeviceTenantConditionalAccess, 
			_ => throw new NotSupportedException(string.Concat(scenario, " is not supported!")), 
		};
	}

	private static string SPDelegateForAccessScope(Value value, object parameter)
	{
		AccessScope accessScope = (AccessScope)value.ParsedValue;
		return accessScope switch
		{
			AccessScope.InternalUsersOnly => "false", 
			AccessScope.IncludeExternalUsers => "true", 
			_ => throw new NotSupportedException(accessScope.ToString() + " is not supported by SharePoint!"), 
		};
	}

	private static string SPDelegateForClassificationDiscovered(Value value, object parameter)
	{
		DataClassificationConfig dataClassificationConfig = (DataClassificationConfig)value.ParsedValue;
		RuleDefinitionDetails ruleDefinitionDetails = (RuleDefinitionDetails)parameter;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(dataClassificationConfig.Id.ToString());
		stringBuilder.Append("|");
		stringBuilder.Append(dataClassificationConfig.MinCount);
		stringBuilder.Append("..");
		if (dataClassificationConfig.MaxCount != DataClassificationConfig.IgnoreMaxCount)
		{
			stringBuilder.Append(dataClassificationConfig.MaxCount);
		}
		stringBuilder.Append("|");
		stringBuilder.Append((dataClassificationConfig.MinConfidence == DataClassificationConfig.UseRecommendedMinConfidence) ? ruleDefinitionDetails.RecommendedConfidence : dataClassificationConfig.MinConfidence);
		stringBuilder.Append("..");
		stringBuilder.Append(dataClassificationConfig.MaxConfidence);
		return stringBuilder.ToString();
	}

	internal static SPListItemComplianceItem GetSPListItemComplianceItem(PolicyEvaluationContext context)
	{
		if (!(context.SourceItem is SPListItemComplianceItem result))
		{
			ArgumentNullException ex = new ArgumentNullException("Unexpected Item type, must be SPListItemComplianceItem");
			context.TraceAndLogError(ex, "policyItem is null");
			throw ex;
		}
		return result;
	}

	internal static SPWeb GetSpWeb(PolicyEvaluationContext context, out SPListItem spItem)
	{
		if (!(context.SourceItem is SPListItemComplianceItem sPListItemComplianceItem))
		{
			ArgumentNullException ex = new ArgumentNullException("Unexpected Item type, must be SPListItemComplianceItem");
			context.TraceAndLogError(ex, "policyItem is null");
			throw ex;
		}
		if (sPListItemComplianceItem.ListItem == null)
		{
			ArgumentNullException ex2 = new ArgumentNullException("SPListItemComplianceItem - ListItem is null");
			context.TraceAndLogError(ex2, "ListItem is null");
			throw ex2;
		}
		spItem = sPListItemComplianceItem.ListItem;
		SPWeb web = spItem.Web;
		if (web == null)
		{
			ArgumentNullException ex3 = new ArgumentNullException("SPListItemComplianceItem - ListItem.Web is null");
			context.TraceAndLogError(ex3, "ListItem.Web is null");
			throw ex3;
		}
		return web;
	}

	internal static SPRuleOverrideOptions ConvertToSpOverrideOptions(RuleOverrideOptions options)
	{
		if (options != RuleOverrideOptions.None)
		{
			if ((options & RuleOverrideOptions.AllowOverrideWithJustification) != RuleOverrideOptions.AllowOverrideWithJustification)
			{
				return (SPRuleOverrideOptions)1;
			}
			return (SPRuleOverrideOptions)2;
		}
		return (SPRuleOverrideOptions)0;
	}

	internal static void CascadeMarkDelete(this PolicyConfigProvider dalProvider, PolicyDefinitionConfig policy)
	{
		IEnumerable<PolicyRuleConfig> enumerable = dalProvider.FindByPolicyDefinitionConfigId<PolicyRuleConfig>(policy.Identity);
		if (enumerable != null)
		{
			foreach (PolicyRuleConfig item in enumerable)
			{
				dalProvider.MarkDelete(item);
			}
		}
		IEnumerable<PolicyBindingSetConfig> enumerable2 = dalProvider.FindByPolicyDefinitionConfigId<PolicyBindingSetConfig>(policy.Identity);
		if (enumerable2 != null)
		{
			foreach (PolicyBindingSetConfig item2 in enumerable2)
			{
				if (item2.AppliedScopes == null)
				{
					continue;
				}
				foreach (PolicyBindingConfig appliedScope in item2.AppliedScopes)
				{
					dalProvider.MarkDelete(appliedScope);
				}
			}
		}
		dalProvider.MarkDelete(policy);
	}

	internal static void MarkDelete(this PolicyConfigProvider dalProvider, PolicyConfigBase obj)
	{
		obj.SetMode(Mode.Deleted);
		dalProvider.Save(obj, null);
	}

	internal static void FixCompliancePolicyCenterOwner(SPSite policyCenterSite)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (policyCenterSite == null)
		{
			throw new ArgumentNullException("policyCenterSite");
		}
		string text = string.Format(CultureInfo.InvariantCulture, "SPSite [ID={0}, URL={1}]", new object[2] { policyCenterSite.ID, policyCenterSite.Url });
		if ((int)policyCenterSite.RootWebTemplateId != 3500 && (int)policyCenterSite.RootWebTemplateId != 6000)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "{0} with root web template {1} is not a compliance policy center or review center.", new object[2] { text, policyCenterSite.RootWebTemplateId }));
		}
		if (policyCenterSite.SiteSubscription == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "{0} does not have a site subscription.", new object[1] { text }));
		}
		if (!SPGlobal.IsSPO)
		{
			ULS.SendTraceTag(18471117u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "FixCompliancePolicyCenterOwner() works only under SharePoint online.");
			return;
		}
		string value = ((SPPersistedObject)((SPPersistedObject)policyCenterSite.WebApplication).Farm).Properties["SPO-RoleProviderName"] as string;
		if (string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(18471118u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[SPO-RoleProviderName] is not configured on local farm.");
		}
	}

	internal static void UpdateDlpApplicationSchedule(SPDarTaskStore darTaskStore)
	{
		if (darTaskStore == null)
		{
			throw new ArgumentNullException("darTaskStore");
		}
		if (!IsDlpApplicationNewScheduleEnabled())
		{
			ULS.SendTraceTag(19256282u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skip updating DlpApplication task schedule due to DlpApplicationNewSchedule flighting hasn't been enabled for the current farm.");
			return;
		}
		DarTaskAggregate darTaskAggregate = darTaskStore.FindDarTaskAggregate("Common.DLPApplication");
		if (darTaskAggregate != null && darTaskAggregate.RecurrenceType == RecurrenceType.Recurrent)
		{
			int num = 0;
			switch (darTaskAggregate.RecurrenceFrequency)
			{
			case RecurrenceFrequency.Day:
				num = darTaskAggregate.RecurrenceInterval * 24 * 60;
				break;
			case RecurrenceFrequency.Hour:
				num = darTaskAggregate.RecurrenceInterval * 60;
				break;
			case RecurrenceFrequency.Minute:
				num = darTaskAggregate.RecurrenceInterval;
				break;
			}
			if (num > 15)
			{
				darTaskAggregate.RecurrenceInterval = 15;
				darTaskAggregate.RecurrenceFrequency = RecurrenceFrequency.Minute;
				darTaskStore.SaveDarTaskAggregate(darTaskAggregate);
				ULS.SendTraceTag(19256283u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "DAR task aggregate of task type '{0}' recurrent interval is updated from {1} to {2}.", "Common.DLPApplication", num, 15);
			}
		}
	}

	internal static bool NeedToRunHighPriorityDarTasksUnderExpressMode(SPPolicyStore policyStore)
	{
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		if (policyStore == null)
		{
			throw new ArgumentNullException("policyStore");
		}
		SPSite site = policyStore.PolicyStoreWeb.Site;
		SPSiteSubscriptionIdentifier val = ((site.SiteSubscription != null) ? site.SiteSubscription.Id : null);
		int highPriorityPolicyProcessingChangeCheckWindowInSeconds = SPWebService.ContentService.ComplianceSettings.HighPriorityPolicyProcessingChangeCheckWindowInSeconds;
		if (policyStore.HasCascadeSPPolicyChange(PolicyScenario.Dlp, highPriorityPolicyProcessingChangeCheckWindowInSeconds))
		{
			ULS.SendTraceTag(18474884u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Compliance policy store {0} has policy/rule/binding change. DlpApplication task should run.", policyStore.ComplianceUrl);
			return true;
		}
		ULS.SendTraceTag(18474885u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant does not have any policy/rule/binding change.");
		try
		{
			SPConfigurationDatabase local = SPConfigurationDatabase.Local;
			SPSiteLookupProvider siteLookupProvider = local.SiteLookupProvider;
			ISPSiteLookupProviderSiteSubscription val2 = (ISPSiteLookupProviderSiteSubscription)(object)((siteLookupProvider is ISPSiteLookupProviderSiteSubscription) ? siteLookupProvider : null);
			if (val2 == null)
			{
				ULS.SendTraceTag(18474886u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Site lookup provider is not available in the current farm.");
				return true;
			}
			List<Guid> contentDatabaseIds = val2.GetContentDatabaseIds((val != null) ? SPSiteSubscriptionIdentifier.op_Implicit(val) : Guid.Empty);
			SPWebApplication webApplication = site.ContentDatabase.WebApplication;
			SPContentDatabaseCollection contentDatabases = webApplication.ContentDatabases;
			Dictionary<Guid, SPContentDatabase> dictionary = new Dictionary<Guid, SPContentDatabase>();
			foreach (SPContentDatabase item in contentDatabases)
			{
				dictionary[((SPPersistedObject)item).Id] = item;
			}
			List<SPContentDatabase> list = new List<SPContentDatabase>();
			foreach (Guid item2 in contentDatabaseIds)
			{
				if (!dictionary.ContainsKey(item2))
				{
					ULS.SendTraceTag(18474887u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Content database wtih ID {0} is either not exist in the current farm, or not under the current web application. It is excluded from site change check.", item2);
					continue;
				}
				SPContentDatabase val3 = dictionary[item2];
				if ((int)((SPPersistedObject)val3).Status != 0)
				{
					ULS.SendTraceTag(18474888u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "SPContentDatabase [ID={0} Name={1}] is in [{2}] status. It is excluded from site change check.", item2, ((SPPersistedObject)val3).Name, ((SPPersistedObject)val3).Status);
					continue;
				}
				if (!val3.SupportsGetNumberOfChangedSites)
				{
					ULS.SendTraceTag(18474889u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "SPContentDatabase [ID={0} Name={1}] does not support getting number of changed sites. Assume tenant has changed sites.", item2, ((SPPersistedObject)val3).Name);
					return true;
				}
				list.Add(dictionary[item2]);
			}
			int highPriorityPolicyProcessingChangeCheckDatabaseCountThreshold = SPWebService.ContentService.ComplianceSettings.HighPriorityPolicyProcessingChangeCheckDatabaseCountThreshold;
			if (list.Count > highPriorityPolicyProcessingChangeCheckDatabaseCountThreshold)
			{
				ULS.SendTraceTag(18474890u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Number of tenant content databases {0} is higher than threshold {1}. Assume tenant has changed sites.", contentDatabaseIds.Count, highPriorityPolicyProcessingChangeCheckDatabaseCountThreshold);
				return true;
			}
			bool result = false;
			foreach (SPContentDatabase item3 in list)
			{
				int numberOfChangedSites = item3.GetNumberOfChangedSites(val, highPriorityPolicyProcessingChangeCheckWindowInSeconds, SPComplianceConstants.ChangeCheckExcludeRootWebTemplateIds);
				if (numberOfChangedSites > 0)
				{
					ULS.SendTraceTag(18474891u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPContentDatabase [ID={0}, Name={1}] has {2} sites changed within the last {3} seconds.", ((SPPersistedObject)item3).Id, ((SPPersistedObject)item3).Name, numberOfChangedSites, highPriorityPolicyProcessingChangeCheckWindowInSeconds);
					result = true;
					break;
				}
				ULS.SendTraceTag(18474892u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPContentDatabase [ID={0}, Name={1}] has no site changed within the last {2} seconds.", ((SPPersistedObject)item3).Id, ((SPPersistedObject)item3).Name, highPriorityPolicyProcessingChangeCheckWindowInSeconds);
			}
			return result;
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendExceptionTag(18474893u, ULSCat.msoulscat_DLC_Policy, ex, "Failed to check whether tenant [SiteSubscriptionId={0}, PolicyCenterUrl={1}] needs to run high priority tasks.", val, policyStore.ComplianceUrl);
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(18474894u, ULSCat.msoulscat_DLC_Policy, ex2, "Failed to check whether tenant [SiteSubscriptionId={0}, PolicyCenterUrl={1}] needs to run high priority tasks.", val, policyStore.ComplianceUrl);
		}
		return true;
	}

	internal static void ValidateComplianceTimerJob(SPJobDefinition jobDefinition)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)jobDefinition == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("jobDefinition");
		}
		if (((SPPersistedObject)jobDefinition).WasCreated && jobDefinition.IsDisabled)
		{
			if (!((SPPersistedObject)(object)SPWebService.ContentService == (SPPersistedObject)null) && !SPWebService.ContentService.ComplianceSettings.AllowDisableComplianceTimerJobs)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "JobCannotBeDisabled", new object[1] { ((SPPersistedObject)jobDefinition).Name }));
			}
			ULS.SendTraceWithCallStackTag(18961872u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Updating compliance timer job [{0}] with IsDisabled = true by user [domain={1}, name={2}].", ((SPPersistedObject)jobDefinition).Name, Environment.UserDomainName, Environment.UserName);
		}
	}

	internal static void NotifySavingClassificationContext(SPPolicyStore policyStore)
	{
		if (policyStore == null)
		{
			throw new ArgumentNullException("policyStore");
		}
		IExpFeatureToggle expFeature = VariantConfiguration.GetGlobalSnapshot().GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPDLPClassificationContext, new KeyValuePair<string, string>[0]);
		if (expFeature == null || !expFeature.Enabled)
		{
			ULS.SendTraceTag(19718723u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "NotifySavingClassificationContext: IPDLPClassificationContext flighting hasn't been enabled in the current farm.");
			return;
		}
		SPSite site = policyStore.PolicyStoreWeb.Site;
		SearchServiceApplicationProxy searchApplicationProxy = Microsoft.Office.DocumentManagement.CommonUtility.GetSearchApplicationProxy(site);
		if ((SPPersistedObject)(object)searchApplicationProxy == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("No search service application serving site: " + policyStore.ComplianceUrl);
		}
		Guid guid = GetMsoTenantId(site) ?? Guid.Empty;
		Guid guid2 = ((site.SiteSubscription == null) ? Guid.Empty : site.SiteSubscription.Id.Id);
		TenantClassificationConfiguration tenantClassificationConfiguration = searchApplicationProxy.GetTenantClassificationConfiguration(guid, guid2);
		bool flag = false;
		if (tenantClassificationConfiguration == null)
		{
			ULS.SendTraceTag(19718724u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "No classification configuration exist for tenant {0}.", guid);
		}
		else
		{
			ULS.SendTraceTag(19718725u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Current classification configuration: {0}.", tenantClassificationConfiguration);
			flag = tenantClassificationConfiguration.SaveContext;
		}
		bool shouldSaveClassificationContext = policyStore.ShouldSaveClassificationContext;
		if (shouldSaveClassificationContext != flag)
		{
			if (tenantClassificationConfiguration == null)
			{
				TenantClassificationConfiguration tenantClassificationConfiguration2 = new TenantClassificationConfiguration();
				tenantClassificationConfiguration2.TenantId = guid;
				tenantClassificationConfiguration2.SiteSubscriptionId = guid2;
				tenantClassificationConfiguration = tenantClassificationConfiguration2;
			}
			tenantClassificationConfiguration.SaveContext = shouldSaveClassificationContext;
			searchApplicationProxy.UpdateTenantClassification(tenantClassificationConfiguration);
		}
	}

	internal static string GetTenantProperty(SPSiteSubscription siteSubscription, string propertyName)
	{
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
		string result = default(string);
		if (!settings.TryGetProperty(propertyName, ref result))
		{
			return string.Empty;
		}
		return result;
	}

	internal static void SetTenantProperty(SPSiteSubscription siteSubscription, string propertyName, string propertyValue)
	{
		SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
		if (local != null)
		{
			SPSiteSubscriptionPropertyCollection properties = local.GetProperties(siteSubscription);
			properties.SetValue(propertyName, propertyValue);
			((SPSiteSubscriptionSettingsObject)properties).Update();
			return;
		}
		ULS.SendTraceTag(18494368u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "SPSiteSubscriptionSettingsManager.Local in tenant {0} is null", siteSubscription.Id);
		throw new SPPermanentPolicyException("SPSiteSubscriptionSettingsManager.Local is null");
	}

	internal static void EnsureTenantTagBasedPolicy(SPSiteSubscription siteSubscription)
	{
		if (siteSubscription == null)
		{
			return;
		}
		string tenantProperty = GetTenantProperty(siteSubscription, "TenantComplianceSetting");
		try
		{
			if (string.IsNullOrEmpty(tenantProperty))
			{
				ULS.SendTraceTag(22045827u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Set the  TenantComplianceSetting : {0}", ((object)siteSubscription).ToString());
				SetTenantProperty(siteSubscription, "TenantComplianceSetting", "1");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19146965u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error Set the  TenantComplianceSetting for tenant {1} : {0}", ex.ToString(), ((object)siteSubscription).ToString());
		}
	}

	internal static void EnsureTenantReviewBasedTagBasedPolicy(SPSite policystoreSite)
	{
		if (policystoreSite == null)
		{
			return;
		}
		SPSiteSubscription siteSubscription = policystoreSite.SiteSubscription;
		string tenantProperty = GetTenantProperty(siteSubscription, SPComplianceConstants.TenantEnableReviewBasedTag);
		try
		{
			if (string.IsNullOrEmpty(tenantProperty))
			{
				SetTenantProperty(siteSubscription, SPComplianceConstants.TenantEnableReviewBasedTag, "1");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21782749u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error Set the  TenantEnableReviewBasedTag : {0}", ex.ToString());
		}
	}

	internal static bool SafeToRemoveHalfProvisionedSite(SPWeb web, out bool shouldtreatasfail)
	{
		bool flag = false;
		shouldtreatasfail = false;
		if (web == null)
		{
			flag = true;
			shouldtreatasfail = false;
		}
		else
		{
			try
			{
				TimeSpan timeSpan = DateTime.UtcNow - web.Created;
				string webTemplate = web.WebTemplate;
				flag = !web.Provisioned && timeSpan.TotalHours >= 1.0 && (string.IsNullOrEmpty(webTemplate) || webTemplate.StartsWith("REVIEWCTR") || webTemplate.StartsWith("STS"));
				if (!flag)
				{
					shouldtreatasfail = timeSpan.TotalHours >= 1.0;
				}
			}
			catch (DirectoryNotFoundException ex)
			{
				ULS.SendTraceTag(34407266u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Site should have been removed already : {0}", ex.ToString());
				flag = true;
				shouldtreatasfail = false;
			}
		}
		return flag;
	}

	internal static void EnsureReviewCenter(SPSite policystoreSite, string tagName, string reviewerEmails = null)
	{
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Expected O, but got Unknown
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Expected O, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected O, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected O, but got Unknown
		string text = null;
		SPSite val = null;
		if (policystoreSite == null)
		{
			return;
		}
		string text2 = policystoreSite.Url.TrimEnd('/');
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("EnsureReviewCenter", TaggingUtilities.ReserveTag(23667847u), TaggingUtilities.ReserveTag(23667848u), TaggingUtilities.ReserveTag(23667849u), string.Empty, SPSiteSubscriptionIdentifier.op_Implicit(policystoreSite.SiteSubscription.Id), null, null, (SPLogType)1);
		try
		{
			string reviewCenterUrl = GetReviewCenterUrl(policystoreSite.RootWeb);
			int num = text2.LastIndexOf('/');
			text = text2.Substring(0, num + 1) + SPComplianceConstants.ReviewCenterSite;
			Uri uri = null;
			Uri uri2 = null;
			try
			{
				uri2 = new Uri(text);
			}
			catch (UriFormatException ex)
			{
				ULS.SendTraceTag(24126600u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Review center with ill formatted url {0} . Exception: {2}", text, ex.ToString());
				throw;
			}
			bool flag = false;
			if (string.IsNullOrEmpty(reviewCenterUrl))
			{
				flag = true;
			}
			else
			{
				try
				{
					uri = new Uri(reviewCenterUrl);
					if (uri != uri2)
					{
						flag = true;
					}
				}
				catch (UriFormatException ex2)
				{
					ULS.SendTraceTag(24126601u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Review center with ill formatted url {0} will be replaced by {1}. Exception: {2}", reviewCenterUrl, text, ex2.ToString());
					flag = true;
				}
				if (flag)
				{
					try
					{
						SetReviewCenterUrl(policystoreSite, null);
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(24126602u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error clear the  reviewcenterurl from tenant setting: {0}", ex3.ToString());
						throw;
					}
				}
			}
			if (flag)
			{
				string name = WindowsIdentity.GetCurrent().Name;
				if (SPSite.Exists(text))
				{
					SPSite val2 = new SPSite(text);
					try
					{
						bool shouldtreatasfail = false;
						if (!SafeToRemoveHalfProvisionedSite(val2.RootWeb, out shouldtreatasfail))
						{
							if (shouldtreatasfail)
							{
								string text3 = "ReviewCenter provisioning failure: a site with same name already exists " + text;
								sPReliabilityMonitor.UnexpectedFailure((Exception)new SPException(text3));
								ULS.SendTraceTag(24126603u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text3);
							}
							else
							{
								string text4 = "ReviewCenter provisioning failure:Another provision is happening " + text;
								ULS.SendTraceTag(24126604u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, text4);
								sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24126605u), text4);
							}
							return;
						}
						val2.Delete();
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				SPSiteCollectionAddParameters val3 = new SPSiteCollectionAddParameters();
				val3.CompatibilityLevel = 15;
				val3.SiteSubscription = policystoreSite.SiteSubscription;
				val3.SiteUrl = text;
				val3.Title = Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.ReviewCenterTitle);
				val3.Description = Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.ReviewCenterDescription);
				val3.WebTemplate = "REVIEWCTR#0";
				val3.LCID = policystoreSite.RootWeb.Language;
				val3.OwnerLogin = name;
				val3.OwnerName = name;
				val3.OwnerEmail = name;
				val3.SecondaryContactEmail = null;
				val3.SecondaryContactLogin = null;
				val3.SecondaryContactName = null;
				val3.UseHostHeaderAsSiteName = policystoreSite.HostHeaderIsSiteName;
				val3.CreateFromSiteMaster = false;
				val3.ContentDatabase = policystoreSite.ContentDatabase;
				SPSiteCollectionAddParameters val4 = val3;
				val = policystoreSite.WebApplication.Sites.Add(val4);
				try
				{
					SetReviewCenterUrl(val, uri2);
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(24126606u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error set the tenant setting for  review center url  {0}", ex4.ToString());
					val.RootWeb.Provisioned = false;
					val.RootWeb.Update();
					throw;
				}
				FixCompliancePolicyCenterOwner(val);
			}
			else
			{
				val = new SPSite(text);
			}
			if (!string.IsNullOrEmpty(tagName))
			{
				SPWeb rootWeb = val.RootWeb;
				SPList list = EcmCommonUrls.GetList(rootWeb, EcmCommonUrls.Id.ReviewItemsList);
				EnsureReviewItemsTagFolder(list, tagName, reviewerEmails, null, bThrowException: true);
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(21782750u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "EnsureReviewCenter failed for PolicyCenter {0}. Exception: {1}", text2, ex5.ToString());
			sPReliabilityMonitor.UnexpectedFailure(ex5);
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
		}
	}

	public static string EncodeForSubFolder(string tagName)
	{
		string result = string.Empty;
		if (tagName != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in tagName)
			{
				if (c == '_' || !char.IsLetterOrDigit(c))
				{
					stringBuilder.Append("_");
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0:x2}", new object[1] { (int)c });
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			result = stringBuilder.ToString();
		}
		return result;
	}

	private static SPFolder EnsureReviewItemsTagFolder(SPList reviewitemsList, string tagName, string reviewerMails, SPSite site, bool bThrowException)
	{
		SPFolder val = null;
		SPFolder val2 = null;
		SPFolder result = null;
		if (reviewitemsList == null)
		{
			return null;
		}
		try
		{
			if (!string.IsNullOrEmpty(tagName))
			{
				if (!reviewitemsList.EnableFolderCreation)
				{
					ULS.SendTraceTag(21782751u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "EnsureReviewCenter 's ReviewItems list does not enable folder for ReviewCenter {0}.", reviewitemsList.RootFolderUrl);
					reviewitemsList.EnableFolderCreation = true;
					reviewitemsList.Update();
				}
				string text = EncodeForSubFolder(tagName);
				SPResourcePath rootFolderPath = reviewitemsList.RootFolderPath;
				SPResourcePath val3 = SPUrlUtility.CombineUrl(rootFolderPath, SPResourcePath.FromDecodedUrl(text));
				val = reviewitemsList.ParentWeb.GetFolder(val3);
				if (val.Item == null)
				{
					SPListItem val4 = reviewitemsList.AddItem(rootFolderPath, (SPFileSystemObjectType)1, SPResourcePath.FromDecodedUrl(text));
					((SPItem)val4)["Title"] = tagName;
					((SPItem)val4).Update();
					val = val4.Folder;
				}
				if (site != null)
				{
					string serverRelativeUrl = site.ServerRelativeUrl;
					SPResourcePath val5 = SPResourcePath.FromDecodedUrl(EncodeForSubFolder(serverRelativeUrl));
					SPResourcePath val6 = SPUrlUtility.CombineUrl(val3, val5);
					val2 = reviewitemsList.ParentWeb.GetFolder(val6);
					if (val2.Item == null)
					{
						SPListItem val7 = reviewitemsList.AddItem(val3, (SPFileSystemObjectType)1, val5);
						((SPItem)val7)["Title"] = serverRelativeUrl;
						((SPItem)val7).Update();
						val2 = val7.Folder;
					}
					result = val2;
				}
				else
				{
					result = val;
				}
				if (!string.IsNullOrWhiteSpace(reviewerMails))
				{
					EnsureReviewItemsTagFolderPermissions(val.Item, tagName, reviewerMails);
				}
			}
		}
		catch (Exception ex)
		{
			result = null;
			ULS.SendTraceTag(21782752u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "EnsureReviewItemsTagFolder failed for Tag {0}. Exception: {1}", tagName, ex.ToString());
			if (bThrowException)
			{
				throw;
			}
		}
		return result;
	}

	private static string GetServerRelativeUrl(SPListItem originalListItem)
	{
		SPResourcePath serverRelativePath = originalListItem.Web.ServerRelativePath;
		serverRelativePath = ((!(serverRelativePath.DecodedUrl == "/")) ? SPResourcePath.Concat(serverRelativePath, SPResourcePath.DirectorySeparator, originalListItem.Path) : SPResourcePath.Concat(serverRelativePath, originalListItem.Path));
		return ((object)serverRelativePath).ToString();
	}

	private static void FillReviewListItem(SPListItem reviewlistItem, SPListItem originalListItem, string tagId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		if (reviewlistItem == null)
		{
			throw new SPPerObjectPolicyException("reviewlistItem");
		}
		if (originalListItem == null)
		{
			throw new SPPerObjectPolicyException("originalListItem");
		}
		string text = null;
		string text2;
		if ((int)originalListItem.ParentList.BaseType == 1)
		{
			text2 = (string)originalListItem[SPBuiltInFieldId.EncodedAbsUrl];
			text = GetDecodedUserName((string)((SPItem)originalListItem)["Created_x0020_By"]);
		}
		else
		{
			SPWeb web = originalListItem.Web;
			Uri fullUrlFromUrl = web.GetFullUrlFromUrl(originalListItem.ParentList.DefaultDisplayFormPath, false, false);
			text2 = fullUrlFromUrl.ToString() + "?ID=" + ((SPItem)originalListItem).ID.ToString(CultureInfo.InvariantCulture);
			SPFieldLookupValue val = new SPFieldLookupValue((string)((SPItem)originalListItem)["Author"]);
			if (val.LookupValue != null)
			{
				text = GetDecodedUserName(val.LookupValue);
			}
		}
		string url = reviewlistItem.ParentList.ParentWeb.Url;
		reviewlistItem[IPFieldIds.ReviewItem_OriginalItemSiteId] = originalListItem.Web.Site.ID.ToString();
		reviewlistItem[IPFieldIds.ReviewItem_OriginalItemWebId] = originalListItem.Web.ID.ToString();
		reviewlistItem[IPFieldIds.ReviewItem_OriginalItemDocId] = originalListItem.UniqueId.ToString();
		string text3 = GetServerRelativeUrl(originalListItem);
		if (text3.Length > 255)
		{
			ULS.SendTraceTag(23392660u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, $"Orignal item Url is longer than 255 char : {text3}.");
			text3 = text3.Substring(0, 255);
		}
		reviewlistItem[IPFieldIds.ReviewItem_OriginalItemUrl] = text3;
		reviewlistItem[IPFieldIds.ReviewItem_OriginalItemAuthor] = text;
		reviewlistItem[IPFieldIds.ReviewItem_OriginalItemCreatedDate] = ((SPItem)originalListItem)["Created_x0020_Date"];
		reviewlistItem[IPFieldIds.ReviewItem_OriginalItemComplianceTag] = ((SPItem)originalListItem)["_ComplianceTag"];
		reviewlistItem[IPFieldIds.ReviewItem_OriginalItemComplianceFlags] = ((SPItem)originalListItem)["_ComplianceFlags"];
		reviewlistItem[IPFieldIds.ReviewItem_ExpirationDate] = DateTime.UtcNow;
		string text4 = (string)((SPItem)originalListItem)["Title"];
		if (string.IsNullOrEmpty(text4))
		{
			text4 = originalListItem.Name;
		}
		((SPItem)reviewlistItem)["Title"] = text4;
		try
		{
			if (((SPItem)reviewlistItem).Fields.Contains(IPFieldIds.ReviewItem_OriginalItemTaggedDate))
			{
				object obj = ((SPItem)originalListItem)["_ComplianceTagWrittenTime"];
				if (obj != null)
				{
					reviewlistItem[IPFieldIds.ReviewItem_OriginalItemTaggedDate] = (DateTime)SPFieldDateTime.GetDateTimeFromObject(originalListItem.ParentList.ParentWeb, (SPDateFormat)0, obj, true);
				}
			}
			else
			{
				ULS.SendTraceTag(23070427u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, $"cannot find OriginalItemTaggedDate field  for Url : {url}.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23070428u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, $"cannot fill in the ReviewItem_OriginalItemTaggedDate for Url : {text2}. Exception: {ex.ToString()}");
		}
		try
		{
			if (((SPItem)reviewlistItem).Fields.Contains(IPFieldIds.ReviewItem_OriginalItemTaggedBy))
			{
				object obj2 = ((SPItem)originalListItem)["_ComplianceTagUserId"];
				if (obj2 != null)
				{
					int result = 0;
					if (int.TryParse(obj2.ToString(), out result) && result != 0)
					{
						SPUser byIDNoThrow = originalListItem.ParentList.ParentWeb.SiteUsers.GetByIDNoThrow(result);
						if (byIDNoThrow != null)
						{
							string loginName = ((SPPrincipal)byIDNoThrow).LoginName;
							reviewlistItem[IPFieldIds.ReviewItem_OriginalItemTaggedBy] = loginName;
						}
					}
				}
			}
			else
			{
				ULS.SendTraceTag(23070429u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, $"cannot find OriginalItemTaggedBy field  for Url : {url}.");
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(23070430u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, $"cannot fill in the ReviewItem_OriginalItemTaggedBy for Url : {text2}. Exception: {ex2.ToString()}");
		}
		string text5 = null;
		try
		{
			if (((SPItem)originalListItem).Fields.ContainsField("ComplianceAssetId"))
			{
				text5 = (string)((SPItem)originalListItem)["ComplianceAssetId"];
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(24938568u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, $"cannot fill in the ComplianceAssetId for Url : {text2}. Exception: {ex3.ToString()}");
		}
		ReviewItemExtendedProperties reviewItemExtendedProperties = new ReviewItemExtendedProperties();
		reviewItemExtendedProperties.OriginalItemFullUrl = text2;
		if (!string.IsNullOrWhiteSpace(text5))
		{
			reviewItemExtendedProperties.OriginalItemAssetId = text5;
		}
		if (!string.IsNullOrWhiteSpace(tagId))
		{
			reviewItemExtendedProperties.OriginalItemTagId = tagId;
		}
		reviewlistItem[IPFieldIds.ReviewItem_ItemBlob] = JsonSerializer.ToJson<ReviewItemExtendedProperties>(reviewItemExtendedProperties);
	}

	private static SPListItem GetReviewCenterListItem(SPList reviewitemsList, SPListItem originalListItem, bool bCreateIfNotExists, string tagId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		string text = originalListItem.UniqueId.ToString();
		string text2 = originalListItem.Web.Site.ID.ToString();
		SPSite site = originalListItem.Web.Site;
		string complianceTag = originalListItem.ComplianceInfo.ComplianceTag;
		if (string.IsNullOrEmpty(complianceTag))
		{
			return null;
		}
		SPFolder val2 = EnsureReviewItemsTagFolder(reviewitemsList, complianceTag, null, site, bThrowException: false);
		if (val2 == null)
		{
			return null;
		}
		SPResourcePath path = val2.Path;
		val.Folder = val2;
		val.Query = string.Format(CultureInfo.InvariantCulture, "\r\n        <Where>\r\n        <And>\r\n        <Eq>\r\n        <FieldRef ID='{0}'/>\r\n        <Value Type='Text'>{1}</Value>\r\n        </Eq>\r\n        <Eq>\r\n        <FieldRef ID='{2}'/>\r\n        <Value Type='Text'>{3}</Value>\r\n        </Eq>\r\n        </And>\r\n        </Where>", IPFieldIds.ReviewItem_OriginalItemDocId.ToString(), text, IPFieldIds.ReviewItem_OriginalItemSiteId.ToString(), text2);
		val.RowLimit = 1u;
		SPListItemCollection items = reviewitemsList.GetItems(val);
		if (items != null && ((SPBaseCollection)items).Count == 1)
		{
			return items[0];
		}
		if (bCreateIfNotExists)
		{
			SPListItem val3 = reviewitemsList.AddItem(path, (SPFileSystemObjectType)0, (SPResourcePath)null);
			FillReviewListItem(val3, originalListItem, tagId);
			((SPItem)val3).Update();
			return val3;
		}
		return null;
	}

	internal static bool StartReviewProcess(SPWeb reviewcenterRootWeb, SPListItem originalListItem, string tagName, bool bSetPendingReview, string tagId)
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		if (originalListItem == null)
		{
			throw new SPPerObjectPolicyException("originalListItem");
		}
		if (tagName == null)
		{
			throw new SPPerObjectPolicyException("tagName");
		}
		if (reviewcenterRootWeb == null)
		{
			throw new SPPerObjectPolicyException("reviewcenterRootWeb");
		}
		string complianceTag = originalListItem.ComplianceInfo.ComplianceTag;
		if (originalListItem.ComplianceInfo.TagPolicyReviewed || string.Compare(complianceTag, tagName, StringComparison.OrdinalIgnoreCase) != 0)
		{
			ULS.SendTraceTag(21782753u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "TagName {0}, ItemTagName {1} , SiteId:{2}, WebId:{3}, ListId:{4} item {5}  cannot start review  since it has different ComplianceTags or has Complete review)", tagName, complianceTag, originalListItem.Web.Site.ID, originalListItem.Web.ID, originalListItem.ParentList.ID, ((SPItem)originalListItem).ID);
			return false;
		}
		SPList list = EcmCommonUrls.GetList(reviewcenterRootWeb, EcmCommonUrls.Id.ReviewItemsList);
		SPListItem reviewCenterListItem = GetReviewCenterListItem(list, originalListItem, bCreateIfNotExists: true, tagId);
		if (reviewCenterListItem != null)
		{
			if (bSetPendingReview && !originalListItem.ComplianceInfo.TagPolicyReviewing)
			{
				originalListItem.ComplianceInfo.TagPolicyReviewing = true;
				originalListItem.ComplianceInfo.Update();
			}
			if (originalListItem.ComplianceInfo.TagPolicyReviewing && (DateTime)reviewCenterListItem[IPFieldIds.ReviewItem_ExpirationDate] <= DateTime.UtcNow)
			{
				return true;
			}
			return false;
		}
		throw new SPException("Failed to create the ReviewItems List item");
	}

	internal static void CompleteReviewProcess(SPWeb reviewcenterRootWeb, SPListItem originalListItem, string tagName)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		if (originalListItem == null)
		{
			throw new SPPerObjectPolicyException("originalListItem");
		}
		if (tagName == null)
		{
			throw new SPPerObjectPolicyException("tagName");
		}
		if (reviewcenterRootWeb == null)
		{
			throw new SPPerObjectPolicyException("reviewcenterRootWeb");
		}
		string complianceTag = originalListItem.ComplianceInfo.ComplianceTag;
		if (!originalListItem.ComplianceInfo.TagPolicyReviewed || string.Compare(complianceTag, tagName, StringComparison.OrdinalIgnoreCase) != 0)
		{
			ULS.SendTraceTag(21782754u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "TagName {0}, ItemTagName {1} , SiteId:{2}, WebId:{3}, ListId:{4} item {5}  cannot start review  since it has different ComplianceTags or has Complete review", tagName, complianceTag, originalListItem.Web.Site.ID, originalListItem.Web.ID, originalListItem.ParentList.ID, ((SPItem)originalListItem).ID);
			return;
		}
		Guid[] array = new Guid[1];
		SPWeb web = originalListItem.Web;
		SPList list = EcmCommonUrls.GetList(reviewcenterRootWeb, EcmCommonUrls.Id.ReviewItemsList);
		SPListItem reviewCenterListItem = GetReviewCenterListItem(list, originalListItem, bCreateIfNotExists: false, null);
		SPFile file = originalListItem.File;
		bool tagPolicyRecord = originalListItem.ComplianceInfo.TagPolicyRecord;
		Guid empty = Guid.Empty;
		if (file == null)
		{
			if (tagPolicyRecord)
			{
				SPFile.WriteFileActivityLog(originalListItem.Web, originalListItem.UniqueId, originalListItem.ParentList.ID, ((SPItem)originalListItem).ID.ToString(CultureInfo.InvariantCulture), originalListItem.FileSystemObjectType, (string)null, originalListItem.Url, originalListItem.Web.WebTemplateId, ((SPPrincipal)originalListItem.Web.CurrentUser).LoginName, (string)null, (string)null, (SharePointAuditOperation)179, default(Guid), default(Guid), originalListItem.Web.ID, (string)null, tagName, tagName, 0L);
			}
			empty = originalListItem.RecycleByRetention();
		}
		else
		{
			if (tagPolicyRecord)
			{
				SPFile.WriteFileActivityLogWithLabel(file, (SharePointAuditOperation)179, file.Path, tagName, tagName);
			}
			empty = file.RecyclebyRetention();
		}
		array[0] = empty;
		web.RecycleBin.MoveToSecondStage(array);
		if (reviewCenterListItem != null)
		{
			reviewCenterListItem.Recycle();
		}
	}

	public static List<SPComplianceTag> GetAvailableSPComplianceTagsForSite(string siteUrl)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		SPSite val = null;
		try
		{
			val = new SPSite(siteUrl);
			return GetAvailableSPComplianceTagsForSite(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18719966u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, $"GetAvailableSPComplianceTagsForSite: Error finding Site with URL: {siteUrl}. Exception: {ex.ToString()}", ex.ToString());
			return null;
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
		}
	}

	public static List<SPComplianceTag> GetAvailableSPComplianceTagsForSite(SPSite site)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		Dictionary<Guid, SPComplianceTag> tagDict = new Dictionary<Guid, SPComplianceTag>();
		IEnumerable<Guid> PolicyIds = new List<Guid>();
		string siteUrl = site.Url;
		SPPolicyStore sPPolicyStore = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected O, but got Unknown
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Expected O, but got Unknown
			SPReliabilityMonitor val = new SPReliabilityMonitor("GetAvailableSPComplianceTagsForSite", TaggingUtilities.ReserveTag(21291273u), TaggingUtilities.ReserveTag(21291274u), TaggingUtilities.ReserveTag(21291275u), (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				try
				{
					ULS.SendTraceTag(18958113u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "GetAvailableSPComplianceTagsForSite: SiteUrl: {0}", siteUrl);
					string policyCenterUrl = GetPolicyCenterUrl(SPSiteSubscriptionIdentifier.op_Implicit(site.SiteSubscription.Id), site.ContentDatabase.WebApplication);
					sPPolicyStore = new SPPolicyStore(policyCenterUrl);
					Dictionary<Guid, SPComplianceTag> complianceTagsForRetention = sPPolicyStore.GetComplianceTagsForRetention();
					if (complianceTagsForRetention == null || complianceTagsForRetention.Count == 0)
					{
						ULS.SendTraceTag(19146966u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, $"The PolicyStore with url  {policyCenterUrl} does not have defined tags");
						((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					}
					else
					{
						SPSite val2 = new SPSite(site.ID);
						try
						{
							PolicyIds = sPPolicyStore.FindPolicyIdsForSite(val2);
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
						foreach (Guid item in PolicyIds)
						{
							PolicyDefinitionConfig policyDefinition = sPPolicyStore.GetPolicyDefinition(item, throwIfNull: false);
							if (policyDefinition != null && policyDefinition.Enabled && policyDefinition.Mode != Mode.PendingDeletion && policyDefinition.Mode != Mode.Deleted)
							{
								List<SPPolicyRule> policyRules = sPPolicyStore.GetPolicyRules(item);
								if (policyRules != null)
								{
									foreach (SPPolicyRule item2 in policyRules)
									{
										if (item2.Enabled && item2.Scenario == PolicyScenario.Hold && item2.Mode != Mode.PendingDeletion && item2.Mode != Mode.Deleted)
										{
											try
											{
												Guid tagIdFromRule = GetTagIdFromRule(item2.Rule);
												if (tagIdFromRule != Guid.Empty)
												{
													SPComplianceTag sPComplianceTag = complianceTagsForRetention[tagIdFromRule];
													if (sPComplianceTag != null && !tagDict.ContainsKey(sPComplianceTag.TagId))
													{
														tagDict.Add(sPComplianceTag.TagId, sPComplianceTag);
													}
												}
											}
											catch (Exception ex)
											{
												ULS.SendTraceTag(18719968u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, $"Exception {ex.ToString()} parsing rule {item2.RuleBlob}. It is corrupted. Moving forward with the next rule");
											}
										}
									}
								}
							}
						}
						((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					}
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(19985635u, ULSCat.msoulscat_DLC_Policy, ex2, "Failed to get compliance tag for site {0}.", siteUrl);
					((SPReliabilityMonitorBase)val).UnexpectedFailure(ex2, (Dictionary<string, object>)null);
				}
				finally
				{
					if (sPPolicyStore != null)
					{
						sPPolicyStore.Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		List<SPComplianceTag> list = tagDict.Values.ToList();
		list.Sort((SPComplianceTag tag1, SPComplianceTag tag2) => string.Compare(tag1.TagName, tag2.TagName, StringComparison.CurrentCulture));
		return list;
	}

	public static List<SPComplianceTag> GetAllSPComplianceTagsForSite(SPSite site)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		new Dictionary<Guid, SPComplianceTag>();
		string siteUrl = site.Url;
		SPPolicyStore sPPolicyStore = null;
		List<SPComplianceTag> tagList = new List<SPComplianceTag>();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected O, but got Unknown
			SPReliabilityMonitor val = new SPReliabilityMonitor("GetAllSPComplianceTagsForSite", TaggingUtilities.ReserveTag(37003654u), TaggingUtilities.ReserveTag(37003655u), TaggingUtilities.ReserveTag(37003656u), (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				try
				{
					ULS.SendTraceTag(37003657u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "GetAllSPComplianceTagsForSite: SiteUrl: {0}", siteUrl);
					string policyCenterUrl = GetPolicyCenterUrl(SPSiteSubscriptionIdentifier.op_Implicit(site.SiteSubscription.Id), site.ContentDatabase.WebApplication);
					sPPolicyStore = new SPPolicyStore(policyCenterUrl);
					tagList = (List<SPComplianceTag>)sPPolicyStore.GetComplianceTags();
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(37003658u, ULSCat.msoulscat_DLC_Policy, ex, "Failed to get all the compliance tag for site {0}.", siteUrl);
					((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
				}
				finally
				{
					if (sPPolicyStore != null)
					{
						sPPolicyStore.Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return tagList;
	}

	public static SPComplianceTag GetListComplianceTag(SPList targetList)
	{
		SPSite site = targetList.ParentWeb.Site;
		string policyCenterUrl = GetPolicyCenterUrl(targetList.ParentWeb);
		if (string.IsNullOrEmpty(policyCenterUrl))
		{
			ULS.SendTraceTag(36528967u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, string.Format("The site does not have policy center. site: " + site.Url));
			return null;
		}
		using SPPolicyStore policyStore = new SPPolicyStore(policyCenterUrl);
		string defaultComplianceTag = targetList.DefaultComplianceTag;
		if (string.IsNullOrEmpty(defaultComplianceTag))
		{
			return null;
		}
		return GetComplianceTagByName(defaultComplianceTag, policyStore);
	}

	public static Dictionary<Guid, List<BindingScopeInfo>> GetBindingsForTag(SPPolicyStore policyStore)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		Dictionary<Guid, List<BindingScopeInfo>> tagDict = new Dictionary<Guid, List<BindingScopeInfo>>();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			try
			{
				List<SPPolicyDefinition> policyDefinitions = policyStore.GetPolicyDefinitions(PolicyScenario.Hold);
				if (policyDefinitions == null)
				{
					ULS.SendTraceTag(22836304u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, $"The PolicyStore with url {policyStore.ComplianceUrl.AbsolutePath} does not have any hold policies");
				}
				else
				{
					Dictionary<Guid, SPComplianceTag> complianceTagsForRetention = policyStore.GetComplianceTagsForRetention();
					if (complianceTagsForRetention != null && complianceTagsForRetention.Count != 0)
					{
						foreach (SPPolicyDefinition item in policyDefinitions)
						{
							List<BindingScopeInfo> list = null;
							if (item != null && item.Enabled && item.Mode == Mode.Enforce)
							{
								List<SPPolicyRule> policyRules = policyStore.GetPolicyRules(item.Identity);
								if (policyRules != null)
								{
									foreach (SPPolicyRule item2 in policyRules)
									{
										if (item2.Enabled && item2.Scenario == PolicyScenario.Hold && item2.Mode == Mode.Enforce)
										{
											try
											{
												Guid tagIdFromRule = GetTagIdFromRule(item2.Rule);
												if (tagIdFromRule != Guid.Empty)
												{
													SPComplianceTag value = null;
													if (complianceTagsForRetention.TryGetValue(tagIdFromRule, out value) && value != null)
													{
														list = GetBindingInfoFromPolicy(policyStore, item.Identity);
														if (list == null || list.Count <= 0)
														{
															ULS.SendTraceTag(22836306u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, $"Policy {item.Identity} doesn't have any binding. Moving forward with the next policy");
															break;
														}
														if (tagDict.ContainsKey(value.TagId))
														{
															tagDict[value.TagId].AddRange(list.Where((BindingScopeInfo b) => !b.IsExempt));
														}
														else
														{
															tagDict.Add(value.TagId, list.Where((BindingScopeInfo b) => !b.IsExempt).ToList());
														}
													}
												}
											}
											catch (Exception ex)
											{
												ULS.SendTraceTag(22836307u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, $"Exception {ex.ToString()} parsing rule {item2.RuleBlob}. It is corrupted. Moving forward with the next rule");
											}
										}
									}
								}
							}
						}
						return;
					}
					ULS.SendTraceTag(22836305u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, $"The PolicyStore with url  {policyStore.ComplianceUrl.AbsolutePath} does not have defined tags");
				}
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(22836308u, ULSCat.msoulscat_DLC_Policy, ex2, "Failed to get binding info for tag in policy center {0}.", policyStore.ComplianceUrl.AbsolutePath);
			}
		});
		return tagDict;
	}

	public static SPComplianceTag ConvertComplianceTagRuleToSPTag(SPPolicyRule sPPolicyRule)
	{
		PolicyRule rule = sPPolicyRule.Rule;
		if (sPPolicyRule.Scenario != PolicyScenario.ComplianceTag)
		{
			return null;
		}
		return ConvertComplianceTagRuleToSPTag(rule);
	}

	public static SPComplianceTag ConvertComplianceTagRuleToSPTag(PolicyRule rule)
	{
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		bool tagIsRecord = false;
		bool tagHasRetentionAction = true;
		string text = $"Rule Id: {rule.StorageId} Rule name:{rule.Name} ";
		SPComplianceTag complianceTag = null;
		bool flag = false;
		bool autoDelete = false;
		if (!string.IsNullOrEmpty(PolicyUtils.GetSingleValueRuleTagValue(rule, "compliancetagMetaInfo")))
		{
			try
			{
				if (getTagMetadataFromRuleTagd(rule, out var tagIDMetaData, out var tagNameMetaData, out var tagRuleAction, out tagIsRecord, out tagHasRetentionAction, out var tagReviewerEmail, out var tagNotes))
				{
					if (string.IsNullOrEmpty(tagIDMetaData) || string.IsNullOrEmpty(tagNameMetaData))
					{
						return null;
					}
					flag = ConvertActionToBlockDelete(tagRuleAction);
					autoDelete = ConvertActionToAutoDelete(tagRuleAction);
					if (tagIsRecord && !flag)
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "Rule Id: {0} Rule name:{1} Set BlockEdit but no BlockDelete", new object[2] { rule.StorageId, rule.Name });
						ULS.SendTraceTag(21291276u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text2);
						throw new SPException(text2);
					}
					complianceTag = new SPComplianceTag(new Guid(tagIDMetaData), tagNameMetaData, flag, autoDelete, tagIsRecord, tagHasRetentionAction, tagReviewerEmail, tagNotes, "");
					Type type = rule.Condition.GetType();
					if (!(type == typeof(QueryPredicate)))
					{
						string text3 = string.Format(CultureInfo.InvariantCulture, "Rule Id: {0} Rule name :{1} The first condition in a tag based rule should be a 'QueryPredicate'", new object[2] { rule.StorageId, rule.Name });
						ULS.SendTraceTag(18719970u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text3);
						throw new SPException(text3);
					}
					QueryPredicate queryPredicate = rule.Condition as QueryPredicate;
					type = queryPredicate.SubCondition.GetType();
					if (!(type == typeof(AndCondition)))
					{
						string text4 = string.Format(CultureInfo.InvariantCulture, "Rule Id: {0} Rule name:{1} The first sub condition in a Query Predicate in a tag based rule should be 'and'", new object[2] { rule.StorageId, rule.Name });
						ULS.SendTraceTag(18719969u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text4);
						throw new SPException(text4);
					}
					AndCondition and = queryPredicate.SubCondition as AndCondition;
					GetTagRetentionFromAndCondition(and, complianceTag, text);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19445659u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to get Compliance tag for Rule  {0}. Exception {1}", text, ex.ToString());
				complianceTag = null;
			}
		}
		else
		{
			string name = rule.Name;
			Guid immutableId = rule.ImmutableId;
			string displayName = null;
			if (rule.Settings != null && rule.Settings.Count > 0)
			{
				foreach (KeyValuePair<string, string> setting in rule.Settings)
				{
					if (string.Compare(setting.Key, "displayname", StringComparison.OrdinalIgnoreCase) == 0)
					{
						displayName = setting.Value;
						break;
					}
				}
			}
			if (rule.LabelActions != null && rule.LabelActions.Count > 0)
			{
				int result = 0;
				string text5 = string.Empty;
				string reviewerEmail = string.Empty;
				IList<object> labelActions = rule.LabelActions;
				LabelAction labelAction = null;
				LabelAction siteLabelAction = null;
				LabelAction encryptionLabelAction = null;
				foreach (object item in labelActions)
				{
					if (item is LabelAction labelAction2)
					{
						if (labelAction2.Type == "retention")
						{
							labelAction = labelAction2;
						}
						else if (labelAction2.Type == "sitelabel")
						{
							siteLabelAction = labelAction2;
						}
						else if (labelAction2.Type == "encrypt")
						{
							encryptionLabelAction = labelAction2;
						}
					}
				}
				if (labelAction != null)
				{
					bool result2 = true;
					bool result3 = false;
					foreach (KeyValuePair<string, string> setting2 in labelAction.Settings)
					{
						if (string.Compare(setting2.Key, "isrecordlabel", StringComparison.OrdinalIgnoreCase) == 0)
						{
							bool.TryParse(setting2.Value, out tagIsRecord);
						}
						else if (string.Compare(setting2.Key, "retentioncomplianceaction", StringComparison.OrdinalIgnoreCase) == 0)
						{
							flag = string.Compare(setting2.Value, RetentionComplianceAction.Keep.ToString(), StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(setting2.Value, RetentionComplianceAction.KeepAndDelete.ToString(), StringComparison.OrdinalIgnoreCase) == 0;
							autoDelete = string.Compare(setting2.Value, RetentionComplianceAction.Delete.ToString(), StringComparison.OrdinalIgnoreCase) == 0;
						}
						else if (string.Compare(setting2.Key, "retentionduration", StringComparison.OrdinalIgnoreCase) == 0)
						{
							if (!int.TryParse(setting2.Value, out result))
							{
								result = 0;
							}
						}
						else if (string.Compare(setting2.Key, "retentiontype", StringComparison.OrdinalIgnoreCase) == 0)
						{
							text5 = setting2.Value;
						}
						else if (string.Compare(setting2.Key, "revieweremail", StringComparison.OrdinalIgnoreCase) == 0)
						{
							reviewerEmail = setting2.Value;
						}
						else if (string.Compare(setting2.Key, "enabled", StringComparison.OrdinalIgnoreCase) == 0)
						{
							if (!bool.TryParse(setting2.Value, out result2))
							{
								result2 = true;
							}
						}
						else if (string.Compare(setting2.Key, "disabled", StringComparison.OrdinalIgnoreCase) == 0 && !bool.TryParse(setting2.Value, out result3))
						{
							result3 = false;
						}
					}
					if (result3)
					{
						result2 = false;
					}
					if (result2)
					{
						if (tagIsRecord && !flag)
						{
							string text6 = string.Format(CultureInfo.InvariantCulture, "Rule Id: {0} Rule name:{1} Set BlockEdit but no BlockDelete", new object[2] { rule.StorageId, rule.Name });
							ULS.SendTraceTag(23876043u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text6);
							throw new SPException(text6);
						}
						complianceTag = new SPComplianceTag(immutableId, name, flag, autoDelete, tagIsRecord, result2, reviewerEmail, "", displayName);
						if (result >= 0 && !string.IsNullOrEmpty(text5))
						{
							complianceTag.TagDuration = result;
							complianceTag.TagRetentionBasedOn = text5;
						}
						else
						{
							string output = string.Format(CultureInfo.InvariantCulture, "Rule Id: {0} Rule name:{1} Cannot find the duration and based on", new object[2] { rule.StorageId, rule.Name });
							ULS.SendTraceTag(23914496u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, output);
							complianceTag.TagDuration = 0;
							complianceTag.HasRetentionAction = false;
							complianceTag.TagRetentionBasedOn = TagRetentionBasedOn.TaggedAgeInDays.ToString();
						}
						if (rule.Condition is OrCondition)
						{
							complianceTag.ApplyTagCondition = (OrCondition)rule.Condition;
						}
					}
				}
				ConvertProtectionLabelRuleToComplianceTag(siteLabelAction, encryptionLabelAction, ref complianceTag, immutableId, name, displayName);
				if (complianceTag == null)
				{
					complianceTag = new SPComplianceTag(immutableId, name, containsSiteLabel: false, null, null, null, requireSenderAuthenticationEnabled: false, acceptMessagesOnlyFromSendersOrMembers: false, displayName, null);
				}
			}
			else if (rule.Actions == null || rule.Actions.Count == 0 || !rule.Actions.Where((Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action x) => x is ApplyLabelAction).Any())
			{
				complianceTag = new SPComplianceTag(immutableId, name, containsSiteLabel: false, null, null, null, requireSenderAuthenticationEnabled: false, acceptMessagesOnlyFromSendersOrMembers: false, "", null);
			}
		}
		return complianceTag;
	}

	public static void ConvertProtectionLabelRuleToComplianceTag(LabelAction siteLabelAction, LabelAction encryptionLabelAction, ref SPComplianceTag complianceTag, Guid tagID, string tagName, string displayName)
	{
		if (siteLabelAction == null && encryptionLabelAction == null)
		{
			return;
		}
		string allowAccessFromUnmanagedDevice = null;
		string sharingCapabilities = null;
		string accessType = null;
		bool result = false;
		bool result2 = false;
		bool result3 = siteLabelAction != null;
		bool result4 = false;
		string text = null;
		string strA = null;
		bool flag = false;
		if (encryptionLabelAction != null)
		{
			foreach (KeyValuePair<string, string> setting in encryptionLabelAction.Settings)
			{
				if (string.Compare(setting.Key, "protectiontype", StringComparison.OrdinalIgnoreCase) == 0)
				{
					strA = setting.Value;
				}
				else if (string.Compare(setting.Key, "templateid", StringComparison.OrdinalIgnoreCase) == 0)
				{
					text = setting.Value;
				}
				else if (string.Compare(setting.Key, "disabled", StringComparison.OrdinalIgnoreCase) == 0 && !bool.TryParse(setting.Value, out result4))
				{
					flag = false;
				}
			}
			if (flag || string.Compare(strA, "Template", StringComparison.OrdinalIgnoreCase) != 0)
			{
				text = null;
			}
		}
		if (siteLabelAction != null)
		{
			foreach (KeyValuePair<string, string> setting2 in siteLabelAction.Settings)
			{
				if (string.Compare(setting2.Key, "allowaccessfromunmanageddevice", StringComparison.OrdinalIgnoreCase) == 0)
				{
					allowAccessFromUnmanagedDevice = setting2.Value;
				}
				else if (string.Compare(setting2.Key, "sharingcapabilities", StringComparison.OrdinalIgnoreCase) == 0)
				{
					sharingCapabilities = setting2.Value;
				}
				else if (string.Compare(setting2.Key, "accesstype", StringComparison.OrdinalIgnoreCase) == 0)
				{
					accessType = setting2.Value;
				}
				else if (string.Compare(setting2.Key, "requiresenderauthenticationenabled", StringComparison.OrdinalIgnoreCase) == 0)
				{
					if (!bool.TryParse(setting2.Value, out result))
					{
						result = false;
					}
				}
				else if (string.Compare(setting2.Key, "acceptmessagesonlyfromsendersormembers", StringComparison.OrdinalIgnoreCase) == 0)
				{
					if (!bool.TryParse(setting2.Value, out result2))
					{
						result2 = false;
					}
				}
				else if (string.Compare(setting2.Key, "enabled", StringComparison.OrdinalIgnoreCase) == 0)
				{
					if (!bool.TryParse(setting2.Value, out result3))
					{
						result3 = true;
					}
				}
				else if (string.Compare(setting2.Key, "disabled", StringComparison.OrdinalIgnoreCase) == 0 && !bool.TryParse(setting2.Value, out result4))
				{
					result4 = false;
				}
			}
			if (result4)
			{
				result3 = false;
			}
		}
		if (complianceTag == null)
		{
			complianceTag = new SPComplianceTag(tagID, tagName, result3, allowAccessFromUnmanagedDevice, sharingCapabilities, accessType, result, result2, displayName, text);
			return;
		}
		if (result3)
		{
			complianceTag.ContainsSiteLabel = true;
			complianceTag.AllowAccessFromUnmanagedDevice = allowAccessFromUnmanagedDevice;
			complianceTag.SharingCapabilities = sharingCapabilities;
			complianceTag.AccessType = accessType;
			complianceTag.RequireSenderAuthenticationEnabled = result;
			complianceTag.AcceptMessagesOnlyFromSendersOrMembers = result2;
			complianceTag.DisplayName = displayName;
		}
		if (!string.IsNullOrEmpty(text))
		{
			complianceTag.EncryptionRMSTemplateId = text;
		}
	}

	internal static int[] MarkReviewItemsForDeletion(SPWeb reviewCenterWeb, int[] itemIds)
	{
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		if (reviewCenterWeb == null)
		{
			throw new ArgumentNullException("reviewCenterWeb");
		}
		if (itemIds == null || itemIds.Length == 0)
		{
			throw new ArgumentNullException("itemIds");
		}
		if (itemIds.Length > 200)
		{
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "The batch size {0}. Don't pass a batch with size greater than {1}", new object[2] { itemIds.Length, 200 }));
		}
		string userSid;
		string tenantidstring;
		string username = GetCurrentUserInfo(reviewCenterWeb, out userSid, out tenantidstring);
		string scenarioName = string.Format(CultureInfo.InvariantCulture, "MarkReviewItemsForDeletion - siteSubscriptionId {0}, toBeProcessedItems: {1}", new object[2]
		{
			reviewCenterWeb.Site.SiteSubscription.Id,
			string.Join(",", itemIds)
		});
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, TaggingUtilities.ReserveTag(21860384u), TaggingUtilities.ReserveTag(21860385u), TaggingUtilities.ReserveTag(21860386u), string.Empty, SPSiteSubscriptionIdentifier.op_Implicit(reviewCenterWeb.Site.SiteSubscription.Id), null, null, (SPLogType)1);
		List<int> failedItemIds;
		int notFoundItemsCount;
		List<SPListItem> reviewItems = GetReviewItems(reviewCenterWeb, itemIds, out failedItemIds, out notFoundItemsCount);
		Dictionary<string, List<SPListItem>> dictionary = GroupReviewItems(reviewItems);
		foreach (KeyValuePair<string, List<SPListItem>> pair in dictionary)
		{
			KeyValuePair<string, List<SPListItem>> keyValuePair = pair;
			string[] array = keyValuePair.Key.Split(':');
			Guid originalItemSiteId = Guid.Parse(array[0]);
			Guid originalItemWebId = Guid.Parse(array[1]);
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SPSite val = new SPSite(originalItemSiteId);
				try
				{
					SPWeb val2 = val.OpenWeb(originalItemWebId);
					try
					{
						KeyValuePair<string, List<SPListItem>> keyValuePair2 = pair;
						foreach (SPListItem item in keyValuePair2.Value)
						{
							try
							{
								if ((DateTime)item[IPFieldIds.ReviewItem_ExpirationDate] > DateTime.UtcNow)
								{
									throw new ArgumentException($"Retention of item {((SPItem)item).ID} has been extended to {item[IPFieldIds.ReviewItem_ExpirationDate]}");
								}
								SPListItem val3 = null;
								string text = (string)item[IPFieldIds.ReviewItem_OriginalItemDocId];
								if (Guid.TryParse(text, out var result))
								{
									try
									{
										SPResourcePath serverRelativePathFromUniqueId = val2.GetServerRelativePathFromUniqueId(result);
										if (SPResourcePath.IsNullOrEmpty(serverRelativePathFromUniqueId))
										{
											string message2 = "cannot find items with the Id  " + text;
											throw new ArgumentException(message2);
										}
										val3 = val2.GetListItem(serverRelativePathFromUniqueId);
									}
									catch (ArgumentException ex)
									{
										ULS.SendTraceTag(22357261u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "The original item {0} doesn't exist", (string)item[IPFieldIds.ReviewItem_OriginalItemUrl], ex.ToString());
										val3 = null;
										failedItemIds.Add(((SPItem)item).ID);
										notFoundItemsCount++;
									}
								}
								else
								{
									ULS.SendTraceTag(23392661u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "The original item {0} doesn't exist", text);
									val3 = null;
									failedItemIds.Add(((SPItem)item).ID);
									notFoundItemsCount++;
								}
								string strA = (string)item[IPFieldIds.ReviewItem_OriginalItemComplianceTag];
								if (val3 != null && val3.ComplianceInfo.TagPolicyReviewing && string.Compare(strA, val3.ComplianceInfo.ComplianceTag, StringComparison.OrdinalIgnoreCase) == 0)
								{
									AuditOverwriteUserScope val4 = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(username, userSid, (UserType)0, tenantidstring);
									try
									{
										val3.ComplianceInfo.TagPolicyReviewed = true;
										val3.ComplianceInfo.TagPolicyReviewing = false;
										val3.ComplianceInfo.Update();
									}
									finally
									{
										((IDisposable)val4)?.Dispose();
									}
								}
								item.Recycle();
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(21860387u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to process the review item: {0}. Error: {1}", ((SPItem)item).ID, ex2.ToString());
								failedItemIds.Add(((SPItem)item).ID);
							}
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
		}
		if (failedItemIds.Count > notFoundItemsCount)
		{
			string message = string.Format("Failed to process the following items: {0}", string.Join(",", failedItemIds.ToArray()));
			sPReliabilityMonitor.UnexpectedFailure(new Exception(message));
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
		return (failedItemIds.Count > 0) ? failedItemIds.ToArray() : null;
	}

	internal static int[] RetagReviewItems(SPWeb reviewCenterWeb, int[] itemIds, string newTagName, bool newTagIsRecord, bool newTagBlockDelete, bool newTagIsEventBased, string newassetId = null)
	{
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected O, but got Unknown
		if (reviewCenterWeb == null)
		{
			throw new ArgumentNullException("reviewCenterWeb");
		}
		if (itemIds == null || itemIds.Length == 0)
		{
			throw new ArgumentNullException("itemIds");
		}
		if (string.IsNullOrWhiteSpace(newTagName))
		{
			throw new ArgumentNullException("newTagName");
		}
		if (itemIds.Length > 200)
		{
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "The batch size {0}. Don't pass a batch with size greater than {1}", new object[2] { itemIds.Length, 200 }));
		}
		string userSid;
		string tenantidstring;
		string username = GetCurrentUserInfo(reviewCenterWeb, out userSid, out tenantidstring);
		string scenarioName = string.Format(CultureInfo.InvariantCulture, "RetagReviewItems - siteSubscriptionId {0}, toBeProcessedItems: {1}", new object[2]
		{
			reviewCenterWeb.Site.SiteSubscription.Id,
			string.Join(",", itemIds)
		});
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, TaggingUtilities.ReserveTag(21860416u), TaggingUtilities.ReserveTag(21860417u), TaggingUtilities.ReserveTag(21860418u), string.Empty, SPSiteSubscriptionIdentifier.op_Implicit(reviewCenterWeb.Site.SiteSubscription.Id), null, null, (SPLogType)1);
		List<int> failedItemIds;
		int notFoundItemsCount;
		List<SPListItem> reviewItems = GetReviewItems(reviewCenterWeb, itemIds, out failedItemIds, out notFoundItemsCount);
		Dictionary<string, List<SPListItem>> dictionary = GroupReviewItems(reviewItems);
		foreach (KeyValuePair<string, List<SPListItem>> pair in dictionary)
		{
			KeyValuePair<string, List<SPListItem>> keyValuePair = pair;
			string[] array = keyValuePair.Key.Split(':');
			Guid originalItemSiteId = Guid.Parse(array[0]);
			Guid originalItemWebId = Guid.Parse(array[1]);
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SPSite val = new SPSite(originalItemSiteId);
				try
				{
					SPWeb val2 = val.OpenWeb(originalItemWebId);
					try
					{
						SPUser val3 = null;
						try
						{
							val3 = val2.EnsureUser(((SPPrincipal)reviewCenterWeb.CurrentUser).LoginName);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(23953417u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to ensure user in web: {0}. Error: {1}", val2.Url, ex);
						}
						KeyValuePair<string, List<SPListItem>> keyValuePair2 = pair;
						foreach (SPListItem item in keyValuePair2.Value)
						{
							try
							{
								if ((DateTime)item[IPFieldIds.ReviewItem_ExpirationDate] > DateTime.UtcNow)
								{
									throw new ArgumentException($"Retention of item {((SPItem)item).ID} has been extended to {item[IPFieldIds.ReviewItem_ExpirationDate]}");
								}
								SPListItem val4 = null;
								string text = (string)item[IPFieldIds.ReviewItem_OriginalItemDocId];
								if (Guid.TryParse(text, out var result))
								{
									try
									{
										SPResourcePath serverRelativePathFromUniqueId = val2.GetServerRelativePathFromUniqueId(result);
										if (SPResourcePath.IsNullOrEmpty(serverRelativePathFromUniqueId))
										{
											string message2 = "cannot find items with the Id  " + text;
											throw new ArgumentException(message2);
										}
										val4 = val2.GetListItem(serverRelativePathFromUniqueId);
									}
									catch (ArgumentException ex2)
									{
										ULS.SendTraceTag(22357262u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "The original item {0} doesn't exist", (string)item[IPFieldIds.ReviewItem_OriginalItemUrl], ex2.ToString());
										val4 = null;
										failedItemIds.Add(((SPItem)item).ID);
										notFoundItemsCount++;
									}
								}
								else
								{
									ULS.SendTraceTag(23445856u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "The original item {0} doesn't exist", text);
									val4 = null;
									failedItemIds.Add(((SPItem)item).ID);
									notFoundItemsCount++;
								}
								string strA = (string)item[IPFieldIds.ReviewItem_OriginalItemComplianceTag];
								if (val4 != null && val4.ComplianceInfo.TagPolicyReviewing && string.Compare(strA, val4.ComplianceInfo.ComplianceTag, StringComparison.OrdinalIgnoreCase) == 0)
								{
									AuditOverwriteUserScope val5 = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(username, userSid, (UserType)0, tenantidstring);
									try
									{
										val4.ComplianceInfo.ComplianceTag = newTagName;
										val4.ComplianceInfo.TagPolicyHold = newTagBlockDelete;
										val4.ComplianceInfo.TagPolicyRecord = newTagIsRecord;
										val4.ComplianceInfo.TagPolicyReviewed = false;
										val4.ComplianceInfo.TagPolicyReviewing = false;
										if (val3 != null)
										{
											val4.ComplianceInfo.ComplianceTagUserId = ((SPMember)val3).ID;
										}
										val4.ComplianceInfo.Update();
										if (newTagIsEventBased && ((SPItem)val4).Fields.ContainsField("ComplianceAssetId") && !string.IsNullOrEmpty(newassetId) && string.Compare((string)((SPItem)val4)["ComplianceAssetId"], newassetId) != 0)
										{
											((SPItem)val4)["ComplianceAssetId"] = newassetId;
											((SPItem)val4).Update();
										}
									}
									finally
									{
										((IDisposable)val5)?.Dispose();
									}
								}
								item.Recycle();
							}
							catch (Exception ex3)
							{
								ULS.SendTraceTag(21860419u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to process the review item: {0}. Error: {1}", ((SPItem)item).ID, ex3.ToString());
								failedItemIds.Add(((SPItem)item).ID);
							}
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
		}
		if (failedItemIds.Count > notFoundItemsCount)
		{
			string message = string.Format("Failed to process the following items: {0}", string.Join(",", failedItemIds.ToArray()));
			sPReliabilityMonitor.UnexpectedFailure(new Exception(message));
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
		return (failedItemIds.Count > 0) ? failedItemIds.ToArray() : null;
	}

	internal static int[] RetagReviewItems(SPWeb reviewCenterWeb, int[] itemIds, string newTagName, string[] newTagMetas)
	{
		if (reviewCenterWeb == null)
		{
			throw new ArgumentNullException("reviewCenterWeb");
		}
		if (itemIds == null || itemIds.Length == 0)
		{
			throw new ArgumentNullException("itemIds");
		}
		if (string.IsNullOrWhiteSpace(newTagName))
		{
			throw new ArgumentNullException("newTagName");
		}
		if (newTagMetas == null || newTagMetas.Length == 0)
		{
			throw new ArgumentNullException("newTagMetas");
		}
		if (itemIds.Length > 200)
		{
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "The batch size {0}. Don't pass a batch with size greater than {1}", new object[2] { itemIds.Length, 200 }));
		}
		ConvertMetasToComplianceFlags(newTagMetas, out var blockDelete, out var isRecord, out var isEventBased, out var assetId);
		return RetagReviewItems(reviewCenterWeb, itemIds, newTagName, isRecord, blockDelete, isEventBased, assetId);
	}

	internal static int[] ExtendReviewItemsRetention(SPWeb reviewCenterWeb, int[] itemIds, DateTime extensionDate)
	{
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Expected O, but got Unknown
		if (reviewCenterWeb == null)
		{
			throw new ArgumentNullException("reviewCenterWeb");
		}
		if (itemIds == null || itemIds.Length == 0)
		{
			throw new ArgumentNullException("itemIds");
		}
		if (itemIds.Length > 200)
		{
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "The batch size {0}. Don't pass a batch with size greater than {1}", new object[2] { itemIds.Length, 200 }));
		}
		string userSid;
		string tenantidstring;
		string username = GetCurrentUserInfo(reviewCenterWeb, out userSid, out tenantidstring);
		string scenarioName = string.Format(CultureInfo.InvariantCulture, "ExtendReviewItemsRetention - siteSubscriptionId {0}, toBeProcessedItems: {1}", new object[2]
		{
			reviewCenterWeb.Site.SiteSubscription.Id,
			string.Join(",", itemIds)
		});
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, TaggingUtilities.ReserveTag(21860420u), TaggingUtilities.ReserveTag(21860421u), TaggingUtilities.ReserveTag(21860422u), string.Empty, SPSiteSubscriptionIdentifier.op_Implicit(reviewCenterWeb.Site.SiteSubscription.Id), null, null, (SPLogType)1);
		List<int> failedItemIds;
		int notFoundItemsCount;
		List<SPListItem> reviewItems = GetReviewItems(reviewCenterWeb, itemIds, out failedItemIds, out notFoundItemsCount);
		Dictionary<string, List<SPListItem>> dictionary = GroupReviewItems(reviewItems);
		foreach (KeyValuePair<string, List<SPListItem>> pair in dictionary)
		{
			KeyValuePair<string, List<SPListItem>> keyValuePair = pair;
			string[] array = keyValuePair.Key.Split(':');
			Guid originalItemSiteId = Guid.Parse(array[0]);
			Guid originalItemWebId = Guid.Parse(array[1]);
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				//IL_0227: Unknown result type (might be due to invalid IL or missing references)
				SPSite val = new SPSite(originalItemSiteId);
				try
				{
					SPWeb val2 = val.OpenWeb(originalItemWebId);
					try
					{
						KeyValuePair<string, List<SPListItem>> keyValuePair2 = pair;
						foreach (SPListItem item in keyValuePair2.Value)
						{
							try
							{
								SPListItem val3 = null;
								string text = (string)item[IPFieldIds.ReviewItem_OriginalItemDocId];
								if (Guid.TryParse(text, out var result))
								{
									try
									{
										SPResourcePath serverRelativePathFromUniqueId = val2.GetServerRelativePathFromUniqueId(result);
										if (SPResourcePath.IsNullOrEmpty(serverRelativePathFromUniqueId))
										{
											string message2 = "cannot find items with the Id  " + text;
											throw new ArgumentException(message2);
										}
										val3 = val2.GetListItem(serverRelativePathFromUniqueId);
									}
									catch (ArgumentException ex)
									{
										ULS.SendTraceTag(23652060u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "The original item {0} doesn't exist", (string)item[IPFieldIds.ReviewItem_OriginalItemUrl], ex.ToString());
										val3 = null;
										failedItemIds.Add(((SPItem)item).ID);
										notFoundItemsCount++;
									}
								}
								else
								{
									ULS.SendTraceTag(23652061u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "The original item {0} doesn't exist", text);
									val3 = null;
									failedItemIds.Add(((SPItem)item).ID);
									notFoundItemsCount++;
								}
								string text2 = (string)item[IPFieldIds.ReviewItem_OriginalItemComplianceTag];
								if (val3 != null && string.Equals(val3.ComplianceInfo.ComplianceTag, text2, StringComparison.OrdinalIgnoreCase))
								{
									AuditOverwriteUserScope val4 = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(username, userSid, (UserType)0, tenantidstring);
									try
									{
										item[IPFieldIds.ReviewItem_ExpirationDate] = extensionDate;
										((SPItem)item).Update();
										SPFile file = val3.File;
										if (file != null)
										{
											SPFile.WriteFileActivityLogWithLabel(file, (SharePointAuditOperation)145, file.Path, text2, text2);
										}
										else
										{
											SPFile.WriteFileActivityLog(val3.Web, val3.UniqueId, val3.ParentList.ID, ((SPItem)val3).ID.ToString(CultureInfo.InvariantCulture), val3.FileSystemObjectType, (string)null, val3.Url, val3.Web.WebTemplateId, ((SPPrincipal)val3.Web.CurrentUser).LoginName, (string)null, (string)null, (SharePointAuditOperation)145, default(Guid), default(Guid), val3.Web.ID, (string)null, text2, text2, 0L);
										}
									}
									finally
									{
										((IDisposable)val4)?.Dispose();
									}
								}
								else
								{
									ULS.SendTraceTag(23652062u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "The original item {0} doesn't exist or has a different tag", text);
									item.Recycle();
								}
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(21860423u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to process the review item: {0}. Error: {1}", ((SPItem)item).ID, ex2.ToString());
								failedItemIds.Add(((SPItem)item).ID);
							}
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
		}
		if (failedItemIds.Count > notFoundItemsCount)
		{
			string message = string.Format("Failed to process the following items: {0}", string.Join(",", failedItemIds.ToArray()));
			sPReliabilityMonitor.UnexpectedFailure(new Exception(message));
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
		return (failedItemIds.Count > 0) ? failedItemIds.ToArray() : null;
	}

	internal static List<int> SetComplianceTagsOnBulkItems(List<int> itemIds, string listUrl, SPWeb web, SPSite site, string complianceTagValue)
	{
		SPComplianceTag sPComplianceTag = null;
		if (!string.IsNullOrEmpty(complianceTagValue))
		{
			List<SPComplianceTag> availableSPComplianceTagsForSite = GetAvailableSPComplianceTagsForSite(site);
			foreach (SPComplianceTag item in availableSPComplianceTagsForSite)
			{
				if (string.Equals(complianceTagValue, item.TagName, StringComparison.OrdinalIgnoreCase))
				{
					sPComplianceTag = item;
					break;
				}
			}
			if (sPComplianceTag == null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Can not find compliance tag with value: {0}. SiteSubscriptionId: {1}", new object[2]
				{
					complianceTagValue,
					web.Site.SiteSubscription.Id
				});
				ULS.SendTraceTag(24646410u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
				throw new NotSupportedException(text);
			}
		}
		if (sPComplianceTag == null)
		{
			return SetComplianceTagsOnBulkItems(itemIds.ToArray(), listUrl, web, "", blockDelete: false, blockEdit: false);
		}
		return SetComplianceTagsOnBulkItems(itemIds.ToArray(), listUrl, web, complianceTagValue, sPComplianceTag.BlockDelete, sPComplianceTag.BlockEdit);
	}

	internal static List<int> SetComplianceTagsOnBulkItems(int[] itemIds, string listUrl, SPWeb web, string complianceTagValue, bool blockDelete, bool blockEdit)
	{
		validateInputs(itemIds, listUrl, complianceTagValue, blockDelete, blockEdit);
		string scenarioName = string.Format(CultureInfo.InvariantCulture, "SetComplianceTagsOnBulkItems - siteSubscriptionId {0}, item size: {1}", new object[2]
		{
			web.Site.SiteSubscription.Id,
			itemIds.Length
		});
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, TaggingUtilities.ReserveTag(24646411u), TaggingUtilities.ReserveTag(24646412u), TaggingUtilities.ReserveTag(24646413u), string.Empty, SPSiteSubscriptionIdentifier.op_Implicit(web.Site.SiteSubscription.Id), null, null, (SPLogType)1);
		List<int> failedItemIds;
		int notFoundItemsCount;
		List<SPListItem> items = GetItems(web, listUrl, itemIds, out failedItemIds, out notFoundItemsCount);
		foreach (SPListItem item in items)
		{
			if ((!string.IsNullOrEmpty(item.ComplianceInfo.ComplianceTag) || !string.IsNullOrEmpty(complianceTagValue)) && !string.Equals(complianceTagValue, item.ComplianceInfo.ComplianceTag, StringComparison.OrdinalIgnoreCase))
			{
				try
				{
					item.ComplianceInfo.ComplianceTag = complianceTagValue;
					item.ComplianceInfo.TagPolicyHold = blockDelete;
					item.ComplianceInfo.TagPolicyRecord = blockEdit;
					item.ComplianceInfo.Update();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24646414u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to process the item: {0}. Error: {1}", ((SPItem)item).ID, ex.ToString());
					failedItemIds.Add(((SPItem)item).ID);
				}
			}
		}
		if (failedItemIds.Count > notFoundItemsCount)
		{
			string message = $"Failed to process {failedItemIds.Count} items. {notFoundItemsCount} items cannot be found. SiteSubscriptionId: {web.Site.SiteSubscription.Id}";
			sPReliabilityMonitor.UnexpectedFailure(new Exception(message));
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
		return (failedItemIds.Count > 0) ? failedItemIds : null;
	}

	internal static Stream OpenBinaryStreamForOriginalItem(SPWeb reviewCenterWeb, int itemId)
	{
		throw new NotImplementedException();
	}

	internal static bool ConvertActionToBlockDelete(string tagRuleAction)
	{
		if (string.Compare(tagRuleAction, RetentionComplianceAction.Keep.ToString(), StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(tagRuleAction, RetentionComplianceAction.KeepAndDelete.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}

	internal static bool ConvertActionToAutoDelete(string tagRuleAction)
	{
		if (string.Compare(tagRuleAction, RetentionComplianceAction.Keep.ToString(), StringComparison.OrdinalIgnoreCase) != 0)
		{
			return true;
		}
		return false;
	}

	internal static bool getTagMetadataFromRuleTagd(PolicyRule rule, out string tagIDMetaData, out string tagNameMetaData, out string tagRuleAction, out bool tagIsRecord, out bool tagHasRetentionAction, out string tagReviewerEmail, out string tagNotes)
	{
		tagIDMetaData = string.Empty;
		tagNameMetaData = string.Empty;
		tagRuleAction = string.Empty;
		tagIsRecord = false;
		tagHasRetentionAction = true;
		tagReviewerEmail = string.Empty;
		tagNotes = string.Empty;
		bool flag = false;
		string singleValueRuleTagValue = PolicyUtils.GetSingleValueRuleTagValue(rule, "compliancetagMetaInfo");
		if (!string.IsNullOrEmpty(singleValueRuleTagValue))
		{
			string[] array = singleValueRuleTagValue.Split(',');
			if (array.Length >= 2)
			{
				tagIDMetaData = array[0];
				tagNameMetaData = array[1];
				flag = true;
			}
			else
			{
				string output = $"The compliancetagMetaInfo is not of the expected format.Rule Name {rule.Name} tagMetadata: {singleValueRuleTagValue} ";
				ULS.SendTraceTag(18719971u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, output);
				flag = false;
			}
		}
		else
		{
			string output = string.Format("The compliancetagMetaInfo is not of the expected format. missing tagMetadata", rule.Name, singleValueRuleTagValue);
			ULS.SendTraceTag(19146967u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, output);
		}
		if (flag)
		{
			tagRuleAction = PolicyUtils.GetSingleValueRuleTagValue(rule, "retentionComplianceAction");
			if (string.IsNullOrEmpty(tagRuleAction))
			{
				string output = $"The retentionComplianceAction is missing from the ruleTags for the rule. RuleName:{rule.Name} ";
				ULS.SendTraceTag(18720000u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, output);
			}
			string singleValueRuleTagValue2 = PolicyUtils.GetSingleValueRuleTagValue(rule, "IsRecordLabel");
			if (!string.IsNullOrEmpty(singleValueRuleTagValue2) && !bool.TryParse(singleValueRuleTagValue2, out tagIsRecord))
			{
				tagIsRecord = false;
			}
			string singleValueRuleTagValue3 = PolicyUtils.GetSingleValueRuleTagValue(rule, "HasRetentionAction");
			if (!string.IsNullOrEmpty(singleValueRuleTagValue3) && !bool.TryParse(singleValueRuleTagValue3, out tagHasRetentionAction))
			{
				tagHasRetentionAction = true;
			}
			tagReviewerEmail = PolicyUtils.GetSingleValueRuleTagValue(rule, "ReviewerEmail");
			tagNotes = PolicyUtils.GetSingleValueRuleTagValue(rule, "Notes");
		}
		return flag;
	}

	internal static void getLabelMetadataFromRule(PolicyRule rule, out string labelIDMetaData, out string labelNameMetaData, out string labelRuleAction, out string labelRuleActionBasedOn, out int labelRuleDuration, out bool labelIsRecord, out string labelReviewerEmail)
	{
		labelRuleDuration = 0;
		labelRuleActionBasedOn = string.Empty;
		labelReviewerEmail = string.Empty;
		labelIsRecord = false;
		labelRuleAction = string.Empty;
		labelNameMetaData = rule.Name;
		labelIDMetaData = rule.ImmutableId.ToString();
		IList<object> labelActions = rule.LabelActions;
		LabelAction labelAction = null;
		foreach (object item in labelActions)
		{
			if (item is LabelAction { Type: "retention" } labelAction2)
			{
				labelAction = labelAction2;
				break;
			}
		}
		if (labelAction == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> setting in labelAction.Settings)
		{
			if (setting.Key == "isrecordlabel")
			{
				bool.TryParse(setting.Value, out labelIsRecord);
			}
			else if (setting.Key == "retentioncomplianceaction")
			{
				labelRuleAction = setting.Value;
			}
			else if (setting.Key == "retentionduration")
			{
				int.TryParse(setting.Value, out labelRuleDuration);
			}
			else if (setting.Key == "retentiontype")
			{
				labelRuleActionBasedOn = setting.Value;
			}
			else if (setting.Key == "revieweremail")
			{
				labelReviewerEmail = setting.Value;
			}
		}
	}

	internal static void GetTagRetentionFromAndCondition(AndCondition and, SPComplianceTag spTag, string ruleInfoForLogs)
	{
		bool flag = false;
		bool flag2 = false;
		int result = 0;
		string empty = string.Empty;
		foreach (Condition subCondition in and.SubConditions)
		{
			Type type = subCondition.GetType();
			if (!(type == typeof(NameValuesPairConfigurationPredicate)))
			{
				continue;
			}
			NameValuesPairConfigurationPredicate nameValuesPairConfigurationPredicate = subCondition as NameValuesPairConfigurationPredicate;
			string name = nameValuesPairConfigurationPredicate.Property.Name;
			if (string.Compare(name, "Item.Retention", ignoreCase: true) != 0)
			{
				continue;
			}
			object parsedValue = nameValuesPairConfigurationPredicate.Value.ParsedValue;
			List<string> list = parsedValue as List<string>;
			if (list == null && parsedValue is string item)
			{
				List<string> list2 = new List<string>();
				list2.Add(item);
				list = list2;
			}
			foreach (string item2 in list)
			{
				if (string.IsNullOrEmpty(item2))
				{
					continue;
				}
				string[] array = item2.Split(':');
				if (array.Length >= 2)
				{
					empty = array[0];
					if (string.Compare(empty, "Item.TaggedAgeInDays", ignoreCase: true) == 0)
					{
						spTag.TagRetentionBasedOn = TagRetentionBasedOn.TaggedAgeInDays.ToString();
						flag2 = true;
					}
					else if (string.Compare(empty, "Item.CreationAgeInDays".ToString(), ignoreCase: true) == 0)
					{
						spTag.TagRetentionBasedOn = TagRetentionBasedOn.CreationAgeInDays.ToString();
						flag2 = true;
					}
					else if (string.Compare(empty, "Item.ModificationAgeInDays".ToString(), ignoreCase: true) == 0)
					{
						spTag.TagRetentionBasedOn = TagRetentionBasedOn.ModificationAgeInDays.ToString();
						flag2 = true;
					}
					else if (string.Compare(empty, "Item.EventAgeInDays".ToString(), ignoreCase: true) == 0)
					{
						spTag.TagRetentionBasedOn = TagRetentionBasedOn.EventAgeInDays.ToString();
						flag2 = true;
					}
					if (flag2 && int.TryParse(array[1], out result))
					{
						spTag.TagDuration = result;
						flag = true;
						break;
					}
				}
			}
			break;
		}
		if (!flag)
		{
			string text = $"The and condition in a tag based retention rule should have NameValuesPairConfigurationPredicate for Retention and an equal to predicate.RuleInfo:{ruleInfoForLogs}";
			ULS.SendTraceTag(18720003u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
			throw new Exception(text);
		}
	}

	internal static RetentionComplianceAction GetComplianceRetentionAction(PolicyRule rule, out bool legacyRule)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		string singleValueRuleTagValue = PolicyUtils.GetSingleValueRuleTagValue(rule, "retentionComplianceAction");
		RetentionComplianceAction result;
		if (string.IsNullOrEmpty(singleValueRuleTagValue))
		{
			result = RetentionComplianceAction.Keep;
			legacyRule = true;
		}
		else
		{
			if (!Enum.TryParse<RetentionComplianceAction>(singleValueRuleTagValue, out result))
			{
				string text = $"The rule action value: {singleValueRuleTagValue} is invalid";
				ULS.SendTraceTag(19206859u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
				throw new NotSupportedException(text);
			}
			legacyRule = false;
		}
		return result;
	}

	internal static bool IsHoldRule(PolicyRule rule)
	{
		if (!IsApplyTagRule(rule) && !IsTagBasedRule(rule))
		{
			string singleValueRuleTagValue = PolicyUtils.GetSingleValueRuleTagValue(rule, "retentionComplianceAction");
			RetentionComplianceAction result;
			if (string.IsNullOrEmpty(singleValueRuleTagValue))
			{
				if (rule != null && rule.Actions.FirstOrDefault((Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action a) => a is HoldAction) != null)
				{
					return true;
				}
			}
			else if (Enum.TryParse<RetentionComplianceAction>(singleValueRuleTagValue, out result) && (result == RetentionComplianceAction.Keep || result == RetentionComplianceAction.KeepAndDelete))
			{
				return true;
			}
		}
		return false;
	}

	internal static RetentionComplianceAction GetComplianceRetentionAction(PolicyRule rule)
	{
		bool legacyRule = false;
		return GetComplianceRetentionAction(rule, out legacyRule);
	}

	internal static void GetBasedFieldsForHold(PolicyRule rule, bool legacyRule, out HoldPeriodSourceColumn holdPeriodSourceColumn, out int holdInDays)
	{
		holdInDays = 0;
		holdPeriodSourceColumn = HoldPeriodSourceColumn.Modified;
		if (!legacyRule)
		{
			string propertyName = string.Empty;
			int propertyValue = int.MinValue;
			GetUnifiedRetentionProperty(rule, out propertyName, out propertyValue);
			if (!string.IsNullOrEmpty(propertyName))
			{
				if (propertyValue < 0)
				{
					throw new NotSupportedException("The holdInDays value should be bigger or equual to zero.");
				}
				holdInDays = propertyValue;
				switch (propertyName)
				{
				case "Item.CreatedAgeInDays":
				case "Item.CreationAgeInDays":
					holdPeriodSourceColumn = HoldPeriodSourceColumn.Created;
					break;
				case "Item.ModifiedAgeInDays":
				case "Item.ModificationAgeInDays":
					holdPeriodSourceColumn = HoldPeriodSourceColumn.Modified;
					break;
				default:
					throw new NotSupportedException(propertyName + " is not a supported hold retention property!");
				}
			}
		}
		else
		{
			IEnumerable<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action> source = rule.Actions.Where((Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action a) => a is HoldAction);
			if (source.Count() != 1)
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Rule {0} should only have one action for a binding whose Scenario is Hold.  Number of actions: {1}", new object[2]
				{
					rule.Name,
					source.Count()
				}));
			}
			if (source.First() is HoldAction holdAction)
			{
				holdInDays = holdAction.HoldDurationDays;
			}
		}
	}

	internal static string GetModernGroupSiteUrl(string groupId, Guid siteSubscriptionId)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		if (groupId == null)
		{
			throw new ArgumentNullException("groupId");
		}
		ULS.SendTraceTag(19964229u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Getting site url for modern group {0}, tenant {1}", groupId, siteSubscriptionId.ToString());
		Group val = null;
		SPSiteSubscriptionIdentifier siteSubscriptionIdentifier = new SPSiteSubscriptionIdentifier(siteSubscriptionId);
		SPServiceContextScope val2 = new SPServiceContextScope(GetServiceContext(siteSubscriptionIdentifier));
		try
		{
			DirectorySession val3 = new DirectorySession(ClientType.UnifiedComplianceAPI);
			GroupRequestSchema val4 = new GroupRequestSchema();
			((RequestSchema)val4).Resources.Add(Group.BuiltInSchema.Resources.SiteUrl);
			Guid result = Guid.Empty;
			try
			{
				if (Guid.TryParse(groupId, out result))
				{
					val = val3.GetGroup(result, val4);
				}
				else
				{
					List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>(4);
					list.Add(new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.Mail, groupId));
					IEnumerable<Group> groups = val3.GetGroups((IEnumerable<KeyValuePair<string, object>>)list, (MatchOption)0, val4);
					if (groups != null)
					{
						val = groups.FirstOrDefault();
					}
					else
					{
						ULS.SendTraceTag(19964230u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "No groups are found having mail address {0}", groupId);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19522952u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to get group for groupId {0}. Exception {1}", groupId, ex.ToString());
			}
			if (val == null)
			{
				ULS.SendTraceTag(20018635u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "No groups are found having Id: {0}", groupId);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (val == null)
		{
			return null;
		}
		return val.SiteUrl;
	}

	internal static bool IsTagBasedRule(PolicyRule rule)
	{
		string text = null;
		if (rule != null)
		{
			text = PolicyUtils.GetSingleValueRuleTagValue(rule, "compliancetagMetaInfo");
			if (string.IsNullOrEmpty(text) && (rule.LabelActions == null || rule.LabelActions.Count <= 0))
			{
				if (rule.Actions != null && rule.Actions.Count > 0)
				{
					return rule.Actions[0] is ApplyLabelAction;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static bool IsApplyTagRule(PolicyRule rule)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		bool result = false;
		if (rule.Actions != null && rule.Actions.Count != 0)
		{
			Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action action = rule.Actions[0];
			if (action is SPApplyTagAction || action is ApplyLabelAction)
			{
				result = true;
			}
		}
		return result;
	}

	internal static bool IsTagBasedReviewRule(SPPolicyRule rule, out string tagName, out string tagReviewerEmail)
	{
		tagReviewerEmail = null;
		tagName = null;
		bool result = false;
		try
		{
			SPComplianceTag sPComplianceTag = ConvertComplianceTagRuleToSPTag(rule);
			if (sPComplianceTag != null)
			{
				tagReviewerEmail = sPComplianceTag.ReviewerEmail;
				tagName = sPComplianceTag.TagName;
				if (!string.IsNullOrEmpty(tagReviewerEmail))
				{
					result = true;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23914497u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error happened on parse the rule: {0}, Error: {1}", rule.Name, ex.ToString());
		}
		return result;
	}

	internal static Guid GetLabelTagInfoFromRule(PolicyRule rule, out string tagName)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		Guid result = Guid.Empty;
		tagName = string.Empty;
		if (rule.Condition != null && rule.Condition is ContainsClassificationPredicate)
		{
			ContainsClassificationPredicate containsClassificationPredicate = rule.Condition as ContainsClassificationPredicate;
			if (containsClassificationPredicate.Value != null && containsClassificationPredicate.Value.ParsedValue != null && containsClassificationPredicate.Value.ParsedValue is List<List<KeyValuePair<string, string>>>)
			{
				List<List<KeyValuePair<string, string>>> list = containsClassificationPredicate.Value.ParsedValue as List<List<KeyValuePair<string, string>>>;
				if (list.Count > 0)
				{
					Guid.TryParse(list[0].FirstOrDefault((KeyValuePair<string, string> k) => k.Key == "label").Value, out result);
					tagName = list[0].FirstOrDefault((KeyValuePair<string, string> k) => k.Key == "labelname").Value;
				}
			}
		}
		return result;
	}

	public static Guid GetTagIdFromRule(PolicyRule rule)
	{
		Guid result = Guid.Empty;
		if (rule != null)
		{
			string singleValueRuleTagValue = PolicyUtils.GetSingleValueRuleTagValue(rule, "compliancetagMetaInfo");
			if (!string.IsNullOrEmpty(singleValueRuleTagValue))
			{
				string[] array = singleValueRuleTagValue.Split(',');
				if (array.Length >= 2)
				{
					result = new Guid(array[0]);
				}
			}
			else
			{
				result = GetLabelTagInfoFromRule(rule, out var _);
			}
		}
		return result;
	}

	internal static bool IsSiteCompatibleWithCompliancePolicyFeature(SPSite spSite, bool logWindowsEvent)
	{
		if (spSite == null)
		{
			throw new ArgumentNullException("spSite");
		}
		if (spSite.CompatibilityLevel < 15)
		{
			if (logWindowsEvent)
			{
				string @string = string.Format(CultureInfo.InvariantCulture, "SPSite [ID={0}, URL={1}]", new object[2] { spSite.ID, spSite.Url });
				string string2 = string.Format(CultureInfo.InvariantCulture, "Site compatibility level {0} is less than required level: 15.", new object[1] { spSite.CompatibilityLevel });
				ULSEvent.eventDlcUnifiedDlpPolicyPrerequisiteError_ssss.Send(spSite.ID.ToString("D"), "SPSite", @string, string2);
			}
			return false;
		}
		return true;
	}

	internal static bool IsActiveRetentionRule(SPPolicyRule rule)
	{
		if (rule != null && rule.Enabled && rule.Mode == Mode.Enforce)
		{
			return IsRetentionRule(rule, includeApplyTagRules: false, includeTagBasedRules: true);
		}
		return false;
	}

	internal static bool IsRetentionRule(SPPolicyRule rule)
	{
		return IsRetentionRule(rule, includeApplyTagRules: false, includeTagBasedRules: false);
	}

	internal static bool IsRetentionRule(SPPolicyRule rule, bool includeApplyTagRules, bool includeTagBasedRules)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		if (IsTagBasedRule(rule.Rule))
		{
			if (includeTagBasedRules)
			{
				return true;
			}
			return false;
		}
		IList<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action> actions = rule.Rule.Actions;
		if (actions != null)
		{
			foreach (Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action item in actions)
			{
				if (item is SPRecycleAction || item is SPDeleteAction || (includeApplyTagRules && item is SPApplyTagAction))
				{
					return true;
				}
			}
		}
		RetentionComplianceAction complianceRetentionAction = GetComplianceRetentionAction(rule.Rule);
		if (complianceRetentionAction != RetentionComplianceAction.KeepAndDelete)
		{
			return complianceRetentionAction == RetentionComplianceAction.Delete;
		}
		return true;
	}

	internal static bool IsDefaultRetentionRuleOrApplyTagRule(SPPolicyRule rule, Guid? DefaultRuleId, Dictionary<Guid, SPComplianceTag> tagsDict)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		bool flag = false;
		bool flag2 = false;
		if (IsTagBasedRule(rule.Rule))
		{
			bool result = false;
			SPComplianceTag value = null;
			try
			{
				Guid tagIdFromRule = GetTagIdFromRule(rule.Rule);
				if (tagIdFromRule != Guid.Empty && tagsDict != null && tagsDict.TryGetValue(tagIdFromRule, out value) && value.ApplyTagCondition != null)
				{
					result = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24126607u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to get the ApplyLabel action from rule . rule {0}, exception {1}", rule.Name, ex.ToString());
				result = false;
			}
			return result;
		}
		IList<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action> actions = rule.Rule.Actions;
		if (actions != null)
		{
			foreach (Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action item in actions)
			{
				if (item is SPRecycleAction || item is SPDeleteAction)
				{
					flag2 = true;
					break;
				}
				if (item is SPApplyTagAction)
				{
					return true;
				}
			}
		}
		RetentionComplianceAction complianceRetentionAction = GetComplianceRetentionAction(rule.Rule);
		if (complianceRetentionAction != RetentionComplianceAction.KeepAndDelete && complianceRetentionAction != RetentionComplianceAction.Delete)
		{
			if (flag2)
			{
				if (DefaultRuleId.HasValue)
				{
					return rule.Identity == DefaultRuleId.Value;
				}
				return false;
			}
			return false;
		}
		return true;
	}

	internal static IEnumerable<SPSiteInfo> GetPolicySites(SPContentDatabase contentDatabase)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_006f: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(18953414u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "GetPolicyCenterSitesInDatabase: Querying database: {0} [ID={1}, Name={2}] to list sites...", ((object)contentDatabase).GetType().Name, ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name);
			SPSiteQuery val = new SPSiteQuery(contentDatabase);
			val.TemplateId = 3500;
			return (IEnumerable<SPSiteInfo>)val.Execute();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendExceptionTag(18953415u, ULSCat.msoulscat_DLC_Policy, (Exception)(object)ex2, "GetPolicyCenterSitesInDatabase:[SharePoint] Failed to query {0} [ID={1}, Name={2}] to list policy center sites. Exception {3}.", ((object)contentDatabase).GetType().Name, ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name);
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(18953416u, ULSCat.msoulscat_DLC_Policy, ex3, "GetPolicyCenterSitesInDatabase:[General] Failed to query {0} [ID={1}, Name={2}] to list policy center sites. Exception {3}.", ((object)contentDatabase).GetType().Name, ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name);
		}
		return Enumerable.Empty<SPSiteInfo>();
	}

	internal static void ProcessPolicySites(IEnumerable<SPSiteInfo> policySiteInfos, string actionName, Action<SPSite> doWork)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		DateTime utcNow = DateTime.UtcNow;
		int num = 0;
		int num2 = 0;
		foreach (SPSiteInfo policySiteInfo in policySiteInfos)
		{
			num++;
			Guid siteId = policySiteInfo.SiteId;
			Guid siteSubscriptionId = policySiteInfo.SiteSubscriptionId;
			ULS.SendTraceTag(18953417u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[{0}] Processing policy site {1} on tenant {2}.", actionName, policySiteInfo.SiteId, siteSubscriptionId);
			try
			{
				SPSite val = new SPSite(siteId, SPUserToken.SystemAccount);
				try
				{
					if (val.IsReadLocked)
					{
						num2++;
						ULS.SendTraceTag(18953418u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[{0}] Site {1} is read locked while the action requires read/write. This site is skipped.", actionName, policySiteInfo.SiteId);
					}
					else
					{
						doWork(val);
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (FileNotFoundException ex)
			{
				num2++;
				ULS.SendTraceTag(18953419u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "[{0}] [NOT FOUND] Failed to open {1}. Exception: {2}", actionName, policySiteInfo.SiteId, ex);
			}
			catch (UnauthorizedAccessException ex2)
			{
				num2++;
				ULS.SendTraceTag(18953420u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "[{0}] [ACCESS DENIED] Failed to open {1}. Exception: {2}", actionName, policySiteInfo.SiteId, ex2);
			}
			catch (Exception ex3)
			{
				num2++;
				ULS.SendTraceTag(18953421u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "[{0}] [General] Failed to open {1}. Exception: {2}", actionName, policySiteInfo.SiteId, ex3);
			}
		}
		ULS.SendTraceTag(18953422u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[{0}] has finished. Total sites: {1}, failed sites: {2}. Time Spent: {3}.", actionName, num, num2, DateTime.UtcNow.Subtract(utcNow).ToString());
	}

	internal static bool IsValidUrl(string url)
	{
		if (Uri.TryCreate(url, UriKind.Absolute, out var result))
		{
			if (!(result.Scheme == Uri.UriSchemeHttps))
			{
				return result.Scheme == Uri.UriSchemeHttp;
			}
			return true;
		}
		return false;
	}

	internal static void EnsureReviewItemsTagFolderPermissions(SPListItem tagFolderItem, string tagName, string reviewerEmails)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		SPWeb parentWeb = tagFolderItem.ParentList.ParentWeb;
		SPRoleDefinition byType = parentWeb.RoleDefinitions.GetByType((SPRoleType)3);
		try
		{
			Dictionary<string, SPUser> dictionary = new Dictionary<string, SPUser>(StringComparer.OrdinalIgnoreCase);
			foreach (SPRoleAssignment item in (SPBaseCollection)((SPSecurableObject)tagFolderItem).RoleAssignments)
			{
				SPRoleAssignment val = item;
				if (val.RoleDefinitionBindings.Contains(byType))
				{
					SPPrincipal member = val.Member;
					SPUser val2 = (SPUser)(object)((member is SPUser) ? member : null);
					if (val2 != null)
					{
						dictionary.Add(((SPPrincipal)val2).LoginName, val2);
					}
				}
			}
			IEnumerable<SPUser> usersFromEmailAddresses = GetUsersFromEmailAddresses(parentWeb, reviewerEmails.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries));
			Dictionary<string, SPUser> dictionary2 = new Dictionary<string, SPUser>(StringComparer.OrdinalIgnoreCase);
			List<SPUser> list = new List<SPUser>();
			foreach (SPUser item2 in usersFromEmailAddresses)
			{
				if (!dictionary.ContainsKey(((SPPrincipal)item2).LoginName))
				{
					list.Add(item2);
				}
				if (!dictionary2.ContainsKey(((SPPrincipal)item2).LoginName))
				{
					dictionary2.Add(((SPPrincipal)item2).LoginName, item2);
				}
			}
			List<SPUser> list2 = new List<SPUser>();
			foreach (string key in dictionary.Keys)
			{
				if (!dictionary2.ContainsKey(key))
				{
					list2.Add(dictionary[key]);
				}
			}
			if (list2.Count == 0 && list.Count == 0)
			{
				ULS.SendTraceTag(22639873u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "No need to update tag folder permissions. SiteSubscriptionId: {0}, Tag: {1}, ReviewerEmails: {2}", parentWeb.Site.SiteSubscription.Id, tagName, reviewerEmails);
			}
			else
			{
				UpdateReviewItemsTagFolderPermissions(tagFolderItem, list, list2);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22856457u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error happened on ensuring review items tag folder permissions. SiteSubscriptionId: {0}, Tag: {1}, ReviewerEmails: {2}, Error: {3}", parentWeb.Site.SiteSubscription.Id, tagName, reviewerEmails, ex.ToString());
			throw;
		}
	}

	internal static void EnsureReviewItemsTagFolderPermissions(SPWeb reviewWeb, string tagName, string reviewerEmails)
	{
		SPList list = EcmCommonUrls.GetList(reviewWeb, EcmCommonUrls.Id.ReviewItemsList);
		string text = EncodeForSubFolder(tagName);
		SPResourcePath rootFolderPath = list.RootFolderPath;
		SPResourcePath val = SPUrlUtility.CombineUrl(rootFolderPath, SPResourcePath.FromDecodedUrl(text));
		SPFolder folder = list.ParentWeb.GetFolder(val);
		if (folder.Item == null)
		{
			ULS.SendTraceTag(22639874u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "No tag folder has been created for {0}", tagName);
		}
		else
		{
			EnsureReviewItemsTagFolderPermissions(folder.Item, tagName, reviewerEmails);
		}
	}

	internal static void EnsureReviewItemsTagFolderPermissions(SPWeb reviewWeb, string tagName)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPComplianceTag tag = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			string policyCenterUrl = GetPolicyCenterUrl(SPContext.Current.Web);
			using SPPolicyStore sPPolicyStore = new SPPolicyStore(policyCenterUrl);
			Dictionary<Guid, SPComplianceTag> complianceTagsForRetention = sPPolicyStore.GetComplianceTagsForRetention();
			tag = complianceTagsForRetention.Values.ToList().Find((SPComplianceTag t) => t.TagName.Equals(tagName, StringComparison.OrdinalIgnoreCase));
		});
		if (tag == null)
		{
			ULS.SendTraceTag(22639875u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "No tag found for {0}", tagName);
		}
		else
		{
			EnsureReviewItemsTagFolderPermissions(reviewWeb, tag.TagName, tag.ReviewerEmail);
		}
	}

	internal static List<BindingScopeInfo> GetBindingInfoFromPolicy(SPPolicyStore policyStore, Guid policyId)
	{
		List<BindingScopeInfo> list = new List<BindingScopeInfo>();
		IEnumerable<PolicyBindingConfig> bindingsForPolicyDefinition = policyStore.GetBindingsForPolicyDefinition(policyId);
		if (bindingsForPolicyDefinition != null && bindingsForPolicyDefinition.Any())
		{
			foreach (PolicyBindingConfig item2 in bindingsForPolicyDefinition)
			{
				SPPolicyBinding sPPolicyBinding = item2 as SPPolicyBinding;
				if (sPPolicyBinding.Workload != Workload.ModernGroup || string.Compare(sPPolicyBinding.Scope, string.Format("{0}{1}", "[SharePoint]", "All"), StringComparison.InvariantCultureIgnoreCase) != 0)
				{
					BindingScopeInfo item = ((sPPolicyBinding.Workload != Workload.ModernGroup || string.IsNullOrEmpty(sPPolicyBinding.AlternativeScope)) ? new BindingScopeInfo(sPPolicyBinding.Scope, sPPolicyBinding.Workload, sPPolicyBinding.IsExempt) : new BindingScopeInfo(sPPolicyBinding.AlternativeScope, sPPolicyBinding.Workload, sPPolicyBinding.IsExempt));
					list.Add(item);
				}
			}
		}
		return list;
	}

	internal static string CreateFieldXml(string displayName, string staticName, string internalName, Guid fieldGuid, string type, bool readOnly, bool sortable, bool required)
	{
		XmlDocument xmlDocument = null;
		XmlDocument xmlDocument2 = new XmlDocument();
		xmlDocument2.XmlResolver = null;
		xmlDocument = xmlDocument2;
		XmlElement xmlElement = xmlDocument.CreateElement("Field");
		xmlElement.SetAttribute("Type", type);
		xmlElement.SetAttribute("DisplayName", displayName);
		xmlElement.SetAttribute("StaticName", staticName);
		xmlElement.SetAttribute("Name", internalName);
		xmlElement.SetAttribute("ID", fieldGuid.ToString());
		xmlElement.SetAttribute("ReadOnly", readOnly.ToString());
		xmlElement.SetAttribute("Sortable", sortable.ToString());
		xmlElement.SetAttribute("Required", required.ToString());
		return xmlElement.OuterXml;
	}

	internal static void EnsureTagEventDateField(SPList list)
	{
		if (!list.Fields.ContainsFieldWithStaticName(SPComplianceConstants.TagEventDateProperty))
		{
			if (!list.ParentWeb.AvailableFields.ContainsFieldWithStaticName(SPComplianceConstants.TagEventDateProperty))
			{
				string text = CreateFieldXml("$Resources:core,doclib_TagEventDate;", SPComplianceConstants.TagEventDateProperty, SPComplianceConstants.TagEventDateProperty, SPComplianceConstants.TagEventDateFieldGuid, "DateTime", readOnly: true, sortable: true, required: false);
				list.Fields.AddFieldAsXml(text, false, (SPAddFieldOptions)8);
			}
			else
			{
				list.Fields.Add(list.ParentWeb.AvailableFields[SPComplianceConstants.TagEventDateFieldGuid]);
			}
		}
	}

	internal static SPOAuth2BearerCredentials GetOAuthApplicationCredentials(SPServiceContext serviceContext, string realm, string scopes)
	{
		//IL_005b: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		CodeToRunElevated val = null;
		SPOAuth2BearerCredentials credentials = null;
		try
		{
			SPServiceContextScope val2 = new SPServiceContextScope(serviceContext);
			try
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						credentials = SPOAuth2BearerCredentials.CreateESTSCredential(SPIdentityContext.Current, scopes, realm);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			credentials.ServiceAsserted = true;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(35399307u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[SPException]: Failed to get credentials for site subscription {0}, scope {1}. Exception {2}", serviceContext.SiteSubscriptionId, scopes, ((object)ex2).ToString());
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(35399308u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[GenericException] Failed to get credentials for site subscription {0}, scope {1}. Exception {2}", serviceContext.SiteSubscriptionId, scopes, ex3.ToString());
		}
		if (credentials != null)
		{
			ULS.SendTraceTag(35399309u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Credentials for sitesubscriptionId {0} is {1}", serviceContext.SiteSubscriptionId, ((object)credentials).ToString());
		}
		return credentials;
	}

	internal static string GetAuthenticationRealm(SPServiceContext context)
	{
		string result = string.Empty;
		if (!SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(context, ref result))
		{
			result = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(context);
		}
		return result;
	}

	internal static string ToString(this SPODataRetentionTableEntity entity)
	{
		return $"{entity.SiteId}:{entity.WebId}:{entity.ListId}:{entity.ItemUniqueId}:{entity.UnifiedRuleId}";
	}

	internal static string ToString(this SPListItem item)
	{
		return $"{item.UniqueId}:{item.ParentList.ID}:{item.ParentList.ParentWeb.ID}{item.ParentList.ParentWeb.Site.ID}";
	}

	internal static void WriteRequestBody(HttpWebRequest webRequest, string content)
	{
		webRequest.ContentType = "application/json";
		byte[] bytes = Encoding.UTF8.GetBytes(content);
		webRequest.ContentLength = bytes.Length;
		using Stream stream = webRequest.GetRequestStream();
		stream.Write(bytes, 0, bytes.Length);
	}

	internal static T ExecuteWithRetries<T>(Func<T> action, Func<Exception, bool> IsTransient, [CallerMemberName] string callingMethod = "", int numberOfRetries = 3, int timeBetweenRetries = 1)
	{
		int num = 0;
		while (num < numberOfRetries)
		{
			try
			{
				num++;
				return action();
			}
			catch (Exception ex)
			{
				if (num < numberOfRetries && IsTransient(ex))
				{
					ULS.SendTraceTag(36737350u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "[{0}] Failed to execute. Exception {1}", callingMethod, ex.ToString());
					Thread.Sleep(timeBetweenRetries);
					continue;
				}
				ULS.SendTraceTag(36737351u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[{0}] Exception is not retriable. Exception {1}", callingMethod, ex.ToString());
				Thread.Sleep(timeBetweenRetries);
				throw;
			}
		}
		return default(T);
	}

	internal static List<AzureConnectionAndTables> GetSubstrateAzureConnection(SPSite policySite, Guid msoTenantGuid, AzureConnectionAppName azureWorkload)
	{
		//IL_02af: Expected O, but got Unknown
		string item = (item = GetAppAzureTableName("OneDriveForBusiness"));
		string empty = string.Empty;
		AzureConnectionReq azureConnectionReq = new AzureConnectionReq();
		azureConnectionReq.AppName = azureWorkload.ToString();
		azureConnectionReq.AppTenantID = msoTenantGuid;
		azureConnectionReq.MailBoxGuid = msoTenantGuid;
		SPSiteSubscription siteSubscription = policySite.SiteSubscription;
		if (siteSubscription == null)
		{
			ULS.SendTraceTag(36795407u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SiteSubstription for site {0} is null", policySite.Url);
			return null;
		}
		Guid guid = ((siteSubscription == null) ? Guid.Empty : siteSubscription.Id.Id);
		List<AzureConnectionAndTables> list = new List<AzureConnectionAndTables>();
		try
		{
			empty = ((StringDictionary)(object)policySite.RootWeb.Properties)["IPAzureConnection"];
			if (string.IsNullOrEmpty(empty))
			{
				ULS.SendTraceTag(36795411u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Getting azure connection string for policy center {0} from Exchange webservice", policySite.Url);
				SPSiteSubscriptionIdentifier siteSubscriptionIdentifier = ((siteSubscription == null) ? SPSiteSubscriptionIdentifier.Default : siteSubscription.Id);
				SPServiceContext serviceContext = GetServiceContext(siteSubscriptionIdentifier);
				string authenticationRealm = GetAuthenticationRealm(serviceContext);
				ICredentials oAuthApplicationCredentials = (ICredentials)GetOAuthApplicationCredentials(serviceContext, authenticationRealm, "IPSubstrate.AzureConnection.Read");
				GetMsoTenantId(policySite);
				HttpWebRequest httpWebRequest = WebRequest.Create("https://substrate.office.com/IPSubstrate/v1/AzureStorageConnections") as HttpWebRequest;
				httpWebRequest.ContentType = "application/json";
				httpWebRequest.Credentials = oAuthApplicationCredentials;
				httpWebRequest.PreAuthenticate = true;
				httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
				httpWebRequest.Headers.Add("X-AnchorMailbox", $"tid:{authenticationRealm}");
				httpWebRequest.Headers.Add("client-request-id", ULS.CorrelationGetVisibleID().ToString());
				httpWebRequest.Method = "POST";
				WriteRequestBody(httpWebRequest, JsonConvert.SerializeObject((object)azureConnectionReq));
				ULS.SendTraceTag(36795412u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Azure request headers for tenant {0} is {1}", guid, GetRequestHeaderInfo(httpWebRequest.Headers));
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				string text = string.Empty;
				using (Stream stream = httpWebResponse.GetResponseStream())
				{
					using StreamReader streamReader = new StreamReader(stream);
					text = streamReader.ReadToEnd();
				}
				list = JsonConvert.DeserializeObject<List<AzureConnectionAndTables>>(text);
				if (list == null || list.Count == 0)
				{
					ULS.SendTraceTag(36795413u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "There is no Azure connection returned from Griffin web service in tenant {0}", guid);
				}
			}
			else
			{
				AzureConnectionAndTables azureConnectionAndTables = new AzureConnectionAndTables();
				azureConnectionAndTables.AzureTableStorageSASKey = empty;
				azureConnectionAndTables.AppTableNames = new List<string> { item };
				list.Add(azureConnectionAndTables);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(36795414u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[SPException]: Failed to get azure connection string for tenant {0}, policy center {1}. Exception: {2}", guid, policySite.Url, ((object)ex2).ToString());
			throw;
		}
		catch (WebException ex3)
		{
			string text2 = string.Empty;
			if (ex3.Response != null && ex3.Response.Headers != null)
			{
				text2 = GetRequestHeaderInfo(ex3.Response.Headers);
			}
			ULS.SendTraceTag(36795415u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[WebException]: Failed to get azure connection string for tenant {0}, policy center {1}. ResposeHeader: {2}, Exception: {3}", guid, policySite.Url, text2, ex3.ToString());
			throw;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(36795416u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[Exception]: Failed to get azure connection string for tenant {0}, policy center {1}. Exception: {2}", guid, policySite.Url, ex4.ToString());
			throw;
		}
		if (list != null)
		{
			foreach (AzureConnectionAndTables item2 in list)
			{
				ULS.SendTraceTag(36795417u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Azure connection string for tenant {0} is {1}", guid, item2.AzureTableStorageSASKey);
			}
		}
		return list;
	}

	internal static bool IsItemDeletingEventTriggeredByCrossLibraryMove(SPItemEventProperties properties)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		try
		{
			return (int)((SPEventPropertiesBase)properties).EventType == 3 && properties.IsMoveOperation && !SPResourcePath.IsNullOrEmpty(properties.AfterPath);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(587232789u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Exception thrown when checking whether the delete event is triggered by cross library move for {0}. Exception message:\"{1}\". StackTrace: {2}", (properties == null) ? string.Empty : properties.BeforeUrl, ex.Message, ex.StackTrace);
			return false;
		}
	}

	private static string GetRequestHeaderInfo(WebHeaderCollection headers)
	{
		string text = string.Empty;
		if (headers.AllKeys != null)
		{
			string[] allKeys = headers.AllKeys;
			foreach (string text2 in allKeys)
			{
				text = string.Join(",", text, $"{text2}:{headers[text2]}");
			}
		}
		return text;
	}

	private static string GetAppAzureTableName(string appName)
	{
		return $"{appName}{2018:0000}{1:00}{1:00}";
	}

	internal static SPComplianceTag GetComplianceTagByName(string tagName, SPPolicyStore policyStore)
	{
		if (policyStore == null)
		{
			ULS.SendTraceTag(36528968u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "PolicyStore cannot be null");
			throw new ArgumentNullException("policyStore");
		}
		new Dictionary<Guid, SPComplianceTag>();
		SPComplianceTag result = null;
		if (string.IsNullOrEmpty(tagName))
		{
			return null;
		}
		List<SPPolicyDefinition> policyDefinitions = policyStore.GetPolicyDefinitions(PolicyScenario.ComplianceTag);
		if (policyDefinitions != null && policyDefinitions.Count > 0)
		{
			if (policyDefinitions.Count > 1)
			{
				ULS.SendTraceTag(36528969u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "PolicyStore has more than 1 ComplianceTag Policies");
			}
			bool flag = false;
			foreach (SPPolicyDefinition item in policyDefinitions)
			{
				List<SPPolicyRule> policyRules = policyStore.GetPolicyRules(item.Identity);
				if (policyRules != null)
				{
					foreach (SPPolicyRule item2 in policyRules)
					{
						if (item2.Enabled && item2.Mode != Mode.PendingDeletion && item2.Mode != Mode.Deleted)
						{
							SPComplianceTag sPComplianceTag = null;
							try
							{
								sPComplianceTag = ConvertComplianceTagRuleToSPTag(item2);
							}
							catch (Exception ex)
							{
								sPComplianceTag = null;
								ULS.SendTraceTag(36528970u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to convert Policy Rule with Id: {0} to Tag, exception {1}.", item2.Identity, ex.ToString());
							}
							if (sPComplianceTag != null && string.Compare(sPComplianceTag.TagName, tagName, StringComparison.OrdinalIgnoreCase) == 0)
							{
								flag = true;
								result = sPComplianceTag;
								break;
							}
						}
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		return result;
	}

	internal static SPComplianceTag GetComplianceTagById(string LabelId, SPPolicyStore policyStore)
	{
		if (policyStore == null)
		{
			ULS.SendTraceTag(36776087u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "PolicyStore cannot be null");
			throw new ArgumentNullException("policyStore");
		}
		if (string.IsNullOrEmpty(LabelId) || !Guid.TryParse(LabelId, out var result))
		{
			ULS.SendTraceTag(36776088u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Label Id {0} is empty or not a good guid", LabelId);
			return null;
		}
		SPComplianceTag result2 = null;
		List<SPPolicyDefinition> policyDefinitions = policyStore.GetPolicyDefinitions(PolicyScenario.ComplianceTag);
		if (policyDefinitions != null && policyDefinitions.Count > 0)
		{
			bool flag = false;
			foreach (SPPolicyDefinition item in policyDefinitions)
			{
				List<SPPolicyRule> policyRules = policyStore.GetPolicyRules(item.Identity);
				if (policyRules != null)
				{
					foreach (SPPolicyRule item2 in policyRules)
					{
						if (item2.Enabled && item2.Mode != Mode.PendingDeletion && item2.Mode != Mode.Deleted)
						{
							SPComplianceTag sPComplianceTag = null;
							try
							{
								sPComplianceTag = ConvertComplianceTagRuleToSPTag(item2);
							}
							catch (Exception ex)
							{
								sPComplianceTag = null;
								ULS.SendTraceTag(36776089u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to convert Policy Rule with Id: {0} to Tag, exception {1}.", item2.Identity, ex.ToString());
							}
							if (sPComplianceTag != null && result == sPComplianceTag.TagId)
							{
								flag = true;
								result2 = sPComplianceTag;
								break;
							}
						}
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		return result2;
	}

	private static Guid DeSerializeGuid(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			if (Guid.TryParse(value, out var result))
			{
				return result;
			}
			throw new SPPermanentPolicyException("value cannot be null");
		}
		return Guid.Empty;
	}

	private static string GetConfiguredProperty(SPSite site, string propertyKey)
	{
		return GetConfiguredProperty(site.SiteSubscription, site.WebApplication, propertyKey);
	}

	private static string GetConfiguredProperty(SPSiteSubscription siteSubscription, SPWebApplication webApplication, string propertyKey)
	{
		string text = default(string);
		if (siteSubscription != null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			if (settings != null)
			{
				settings.TryGetProperty(propertyKey, ref text);
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(4018566u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.VerboseEx, "GetConfiguredProperty: Returning Site Subscription Property Key: {0} Value: {1}", propertyKey, text);
					return text;
				}
				ULS.SendTraceTag(4530524u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.VerboseEx, "GetConfiguredProperty: Null Site Subscription Setting property");
			}
			else
			{
				ULS.SendTraceTag(4530525u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.VerboseEx, "GetConfiguredProperty: Null Site Subscription Settings");
			}
			if ((SPPersistedObject)(object)webApplication == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(4018567u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.VerboseEx, "GetConfiguredProperty: Null Web Application");
				return null;
			}
		}
		else
		{
			ULS.SendTraceTag(4018568u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.VerboseEx, "GetConfiguredProperty: Null Site Subscription");
		}
		text = ((SPPersistedObject)webApplication).Properties[propertyKey] as string;
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(4018569u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.VerboseEx, "GetConfiguredProperty: Returning Web Application Property Key: {0} Value: {1}", propertyKey, text);
			return text;
		}
		ULS.SendTraceTag(4018570u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.VerboseEx, "GetConfiguredProperty: No Property Configured for {0}; returning null", propertyKey);
		return null;
	}

	private static void SetConfiguredProperty(SPSite site, string propertyKey, string propertyValue)
	{
		if (site != null && (SPPersistedObject)(object)site.WebApplication != (SPPersistedObject)null)
		{
			if (IsSPO(site.WebApplication))
			{
				SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
				if (local == null)
				{
					throw new SPPermanentPolicyException("SPSiteSubscriptionSettingsManager.Local is null");
				}
				int num = 3;
				while (num > 0)
				{
					num--;
					try
					{
						SPSiteSubscriptionPropertyCollection properties = local.GetProperties(site.SiteSubscription);
						properties.SetValue(propertyKey, propertyValue);
						((SPSiteSubscriptionSettingsObject)properties).Update();
						num = 0;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(23349027u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to Set Tenant setting for Tenant: {0}. Property {1}, Value {}2 , Error: {3}", site.SiteSubscription, propertyKey, propertyValue, ex.ToString());
						if (num <= 0)
						{
							throw ex;
						}
					}
				}
			}
			else
			{
				((SPPersistedObject)site.WebApplication).Properties[propertyKey] = propertyValue;
				((SPPersistedObject)site.WebApplication).Update();
			}
			return;
		}
		throw new SPPermanentPolicyException("Cannot reach WebApplication");
	}

	private static bool IsSPO(SPWebApplication webApplication)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		bool isSpoMarker = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			isSpoMarker = (SPPersistedObject)(object)((SPPersistedObject)webApplication).Farm.FeatureDefinitions[DlcFeatureIds.SPOMarker] != (SPPersistedObject)null;
		});
		return isSpoMarker;
	}

	private static bool MarkedAsHavingCompliancePolicyFields(SPList list)
	{
		object obj = list.RootFolder.Properties["ip_listHasCompliancePolicyFields"];
		if (obj != null)
		{
			return string.Equals(bool.TrueString, (string)obj, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static bool MarkAsHavingCompliancePolicyFields(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		ULS.SendTraceTag(6431125u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Marking compliance policy fields on list {0}", list.Title);
		if (!MarkedAsHavingCompliancePolicyFields(list))
		{
			list.RootFolder.Properties["ip_listHasCompliancePolicyFields"] = bool.TrueString;
			list.RootFolder.Update();
			ULS.SendTraceTag(6431126u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully marked compliance policy fields on list {0}, web {1}, site {2}.", list.Title, list.ParentWebUrl, list.ParentWeb.Site.Url);
			return true;
		}
		return false;
	}

	public static void GetUnifiedRetentionProperty(PolicyRule rule, out string propertyName, out int propertyValue)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		propertyName = string.Empty;
		propertyValue = int.MinValue;
		if (rule.Condition is QueryPredicate { SubCondition: AndCondition { SubConditions: not null } subCondition } && subCondition.SubConditions.FirstOrDefault((Condition a) => a is GreaterThanOrEqualPredicate) is GreaterThanOrEqualPredicate greaterThanOrEqualPredicate)
		{
			propertyName = greaterThanOrEqualPredicate.Property.Name;
			propertyValue = (int)greaterThanOrEqualPredicate.Value.ParsedValue;
		}
	}

	public static void GetRetentionProperties(PolicyRule rule, SPComplianceTag tag, out string retentionBasedOnField, out DateTime retentionBasedOnDateUTC)
	{
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		Condition condition = null;
		if (tag != null)
		{
			condition = new QueryPredicate(tag.Condition);
		}
		else if (rule != null && rule.Condition != null)
		{
			condition = rule.Condition;
		}
		if (condition is QueryPredicate { SubCondition: not null } queryPredicate)
		{
			if (queryPredicate.SubCondition is AndCondition)
			{
				AndCondition andCondition = queryPredicate.SubCondition as AndCondition;
				foreach (Condition subCondition in andCondition.SubConditions)
				{
					if (subCondition is GreaterThanPredicate || subCondition is GreaterThanOrEqualPredicate)
					{
						condition = subCondition;
						break;
					}
				}
			}
			else
			{
				condition = queryPredicate.SubCondition;
			}
		}
		retentionBasedOnField = string.Empty;
		retentionBasedOnDateUTC = DateTime.MaxValue;
		if (condition == null)
		{
			return;
		}
		string empty = string.Empty;
		int num = int.MinValue;
		GreaterThanPredicate greaterThanPredicate = null;
		GreaterThanOrEqualPredicate greaterThanOrEqualPredicate = null;
		greaterThanPredicate = condition as GreaterThanPredicate;
		greaterThanOrEqualPredicate = condition as GreaterThanOrEqualPredicate;
		if (greaterThanPredicate != null)
		{
			empty = greaterThanPredicate.Property.Name;
			num = (int)greaterThanPredicate.Value.ParsedValue;
		}
		else
		{
			if (greaterThanOrEqualPredicate == null)
			{
				throw new NotSupportedException($"The condition: {condition.ToString()} is not supported");
			}
			empty = greaterThanOrEqualPredicate.Property.Name;
			num = (int)greaterThanOrEqualPredicate.Value.ParsedValue;
		}
		SPSearchComplianceItemPagedReader.GetBackDate(empty, num, out retentionBasedOnDateUTC, out retentionBasedOnField);
		if (string.IsNullOrEmpty(retentionBasedOnField))
		{
			ULS.SendTraceTag(35399310u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPSearchComplianceItemPagedReader:Property cannot be translated to field name");
			throw new SPException("Property cannot be translated to field name");
		}
	}

	internal static SPServiceContext GetServiceContext(SPSiteSubscriptionIdentifier siteSubscriptionIdentifier)
	{
		if (siteSubscriptionIdentifier == (SPSiteSubscriptionIdentifier)null)
		{
			throw new ArgumentNullException("siteSubscriptionIdentifier");
		}
		return SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, siteSubscriptionIdentifier);
	}

	internal static ICredentials GetAppAuthCredentials(SPSite site)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ICredentials credentials = null;
		SPSiteSubscription siteSubscription = site.SiteSubscription;
		SPSiteSubscriptionIdentifier val2 = ((siteSubscription == null) ? SPSiteSubscriptionIdentifier.Default : siteSubscription.Id);
		SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, val2);
		SPServiceContextScope val3 = new SPServiceContextScope(context);
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					credentials = (ICredentials)SPOAuth2BearerCredentials.Create();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24487128u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Fail to get app credentials. Exception: {0}", ex.ToString());
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		if (credentials != null)
		{
			ULS.SendTraceTag(24487129u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Credentials: {0}", credentials.ToString());
		}
		return credentials;
	}

	private static List<SPListItem> GetReviewItems(SPWeb reviewCenterWeb, int[] itemIds, out List<int> failedItemIds, out int notFoundItemsCount)
	{
		notFoundItemsCount = 0;
		List<SPListItem> list = new List<SPListItem>();
		failedItemIds = new List<int>();
		SPList list2 = EcmCommonUrls.GetList(reviewCenterWeb, EcmCommonUrls.Id.ReviewItemsList);
		foreach (int num in itemIds)
		{
			try
			{
				SPListItem itemById = list2.GetItemById(num);
				if (!((SPSecurableObject)itemById).DoesUserHavePermissions((SPBasePermissions)12))
				{
					throw new UnauthorizedAccessException();
				}
				list.Add(itemById);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(22357264u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "The review item {0} doesn't exist", num, ex.ToString());
				failedItemIds.Add(num);
				notFoundItemsCount++;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(22118992u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to process the review item: {0}. Error: {1}", num, ex2.ToString());
				failedItemIds.Add(num);
			}
		}
		return list;
	}

	private static List<SPListItem> GetItems(SPWeb web, string listUrl, int[] itemIds, out List<int> failedItemIds, out int notFoundItemsCount)
	{
		notFoundItemsCount = 0;
		List<SPListItem> list = new List<SPListItem>();
		failedItemIds = new List<int>();
		SPList val = null;
		bool flag = false;
		string text = null;
		try
		{
			val = web.GetList(listUrl);
			if (val == null)
			{
				flag = true;
				text = "Wrong listUrl, the list returns null";
			}
		}
		catch (Exception ex)
		{
			flag = true;
			text = ex.Message;
		}
		if (flag)
		{
			ULS.SendTraceTag(24646415u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to get SPList: {0}. Error: {1}", listUrl, text);
			failedItemIds = itemIds.ToList();
			return list;
		}
		foreach (int num in itemIds)
		{
			try
			{
				SPListItem itemById = val.GetItemById(num);
				list.Add(itemById);
			}
			catch (ArgumentException ex2)
			{
				ULS.SendTraceTag(24646416u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "The item {0} doesn't exist", num, ex2.ToString());
				failedItemIds.Add(num);
				notFoundItemsCount++;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(24646417u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to process the item: {0}. Error: {1}", num, ex3.ToString());
				failedItemIds.Add(num);
			}
		}
		return list;
	}

	private static void validateInputs(int[] itemIds, string listUrl, string complianceTagValue, bool blockDelete, bool blockEdit)
	{
		if (itemIds == null || itemIds.Length == 0)
		{
			throw new ArgumentNullException("itemIds");
		}
		if (string.IsNullOrEmpty(listUrl))
		{
			throw new ArgumentNullException("listId");
		}
		if (complianceTagValue == null)
		{
			throw new ArgumentNullException("complianceTagValue");
		}
		if (itemIds.Length > 200)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "The batch size {0}. Don't pass a batch with size greater than {1}", new object[2] { itemIds.Length, 200 });
			ULS.SendTraceTag(24646418u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
			throw new NotSupportedException(text);
		}
		if (string.IsNullOrEmpty(complianceTagValue) && (blockDelete || blockEdit))
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "To untag, blockDelete and blockEdit have to be false");
			ULS.SendTraceTag(24646419u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text2);
			throw new NotSupportedException(text2);
		}
	}

	private static Dictionary<string, List<SPListItem>> GroupReviewItems(List<SPListItem> reviewItems)
	{
		Dictionary<string, List<SPListItem>> dictionary = new Dictionary<string, List<SPListItem>>(StringComparer.OrdinalIgnoreCase);
		foreach (SPListItem reviewItem in reviewItems)
		{
			string text = (string)reviewItem[IPFieldIds.ReviewItem_OriginalItemSiteId];
			string text2 = (string)reviewItem[IPFieldIds.ReviewItem_OriginalItemWebId];
			string key = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { text, text2 });
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = new List<SPListItem>();
				dictionary.Add(key, value);
			}
			value.Add(reviewItem);
		}
		return dictionary;
	}

	private static string GetDecodedUserName(string userName)
	{
		if (!string.IsNullOrWhiteSpace(userName) && SPClaimProviderManager.IsEncodedClaim(userName))
		{
			SPClaim val = SPClaimProviderManager.Local.DecodeClaim(userName);
			if (val != null)
			{
				return val.Value;
			}
		}
		return userName;
	}

	private static void ConvertMetasToComplianceFlags(string[] tagMetas, out bool blockDelete, out bool isRecord, out bool isEventBased, out string assetId)
	{
		blockDelete = false;
		isRecord = false;
		isEventBased = false;
		assetId = null;
		foreach (string text in tagMetas)
		{
			string[] array = text.Split(':');
			if (array.Length != 2)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The meta {0} is not in the [Name]:[Value] format", new object[1] { text }));
			}
			if (string.Equals(array[0], "RetentionAction", StringComparison.OrdinalIgnoreCase) && (string.Equals(array[1], RetentionComplianceAction.Keep.ToString(), StringComparison.OrdinalIgnoreCase) || string.Equals(array[1], RetentionComplianceAction.KeepAndDelete.ToString(), StringComparison.OrdinalIgnoreCase)))
			{
				blockDelete = true;
				continue;
			}
			if (string.Equals(array[0], "RetentionType", StringComparison.OrdinalIgnoreCase) && string.Equals(array[1], TagRetentionBasedOn.EventAgeInDays.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				isEventBased = true;
				continue;
			}
			if (string.Equals(array[0], "IsRecordLabel", StringComparison.OrdinalIgnoreCase))
			{
				isRecord = bool.Parse(array[1]);
			}
			if (string.Equals(array[0], "ComplianceAssetId", StringComparison.OrdinalIgnoreCase))
			{
				assetId = array[1];
			}
		}
	}

	private static SPUser GetUserFromEmailAddress(SPWeb web, string emailAddress)
	{
		SPPrincipalInfo val = SPUtility.ResolvePrincipal(web, emailAddress, (SPPrincipalType)15, (SPPrincipalSource)15, (SPUserCollection)null, false);
		if (val == null)
		{
			val = SPUtility.ResolvePrincipal(web, emailAddress, (SPPrincipalType)15, (SPPrincipalSource)15, (SPUserCollection)null, true);
			if (val == null)
			{
				ULS.SendTraceTag(24749279u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "The email addresss {0} can't be resolved", emailAddress);
				return null;
			}
		}
		if (val.PrincipalId < 0)
		{
			web.SiteUsers.Add(val.LoginName, val.Email, val.DisplayName, string.Empty);
		}
		return web.SiteUsers[val.LoginName];
	}

	private static IEnumerable<SPUser> GetUsersFromEmailAddresses(SPWeb web, IEnumerable<string> emailAddresses)
	{
		List<SPUser> list = new List<SPUser>();
		foreach (string emailAddress in emailAddresses)
		{
			SPUser userFromEmailAddress = GetUserFromEmailAddress(web, emailAddress);
			list.Add(userFromEmailAddress);
		}
		return list;
	}

	private static void UpdateReviewItemsTagFolderPermissions(SPListItem folderItem, IEnumerable<SPUser> contributorsToAdd, IEnumerable<SPUser> contributorsToRemove)
	{
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected O, but got Unknown
		SPWeb parentWeb = folderItem.ParentList.ParentWeb;
		string scenarioName = string.Format(CultureInfo.InvariantCulture, "UpdateReviewItemsTagFolderPermissions - siteSubscriptionId {0}, folderName: {1}, contributosToAdd: {2}, contributorsToRemove: {3}", folderItem.ParentList.ParentWeb.Site.SiteSubscription.Id, folderItem.Name, (contributorsToAdd != null) ? string.Join(";", contributorsToAdd.Select((SPUser x) => ((SPPrincipal)x).LoginName)) : string.Empty, (contributorsToRemove != null) ? string.Join(";", contributorsToRemove.Select((SPUser x) => ((SPPrincipal)x).LoginName)) : string.Empty);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, TaggingUtilities.ReserveTag(22639876u), TaggingUtilities.ReserveTag(22639877u), TaggingUtilities.ReserveTag(22639878u), string.Empty, SPSiteSubscriptionIdentifier.op_Implicit(parentWeb.Site.SiteSubscription.Id), null, null, (SPLogType)1);
		try
		{
			SPRoleDefinition byType = parentWeb.RoleDefinitions.GetByType((SPRoleType)3);
			if (!((SPSecurableObject)folderItem).HasUniqueRoleAssignments)
			{
				((SPSecurableObject)folderItem).BreakRoleInheritance(true);
			}
			if (contributorsToRemove != null)
			{
				foreach (SPUser item in contributorsToRemove)
				{
					SPRoleAssignment assignmentByPrincipal = ((SPSecurableObject)folderItem).RoleAssignments.GetAssignmentByPrincipal((SPPrincipal)(object)item);
					assignmentByPrincipal.RoleDefinitionBindings.Remove(byType);
					assignmentByPrincipal.Update();
				}
			}
			if (contributorsToAdd != null)
			{
				foreach (SPUser item2 in contributorsToAdd)
				{
					try
					{
						SPRoleAssignment assignmentByPrincipal2 = ((SPSecurableObject)folderItem).RoleAssignments.GetAssignmentByPrincipal((SPPrincipal)(object)item2);
						assignmentByPrincipal2.RoleDefinitionBindings.Add(byType);
						assignmentByPrincipal2.Update();
					}
					catch (ArgumentException)
					{
						SPRoleAssignment val = new SPRoleAssignment((SPPrincipal)(object)item2);
						val.RoleDefinitionBindings.Add(byType);
						((SPSecurableObject)folderItem).RoleAssignments.Add(val);
					}
				}
			}
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
		sPReliabilityMonitor.Success();
	}

	private static string GetCurrentUserInfo(SPWeb web, out string userSid, out string tenantIdString)
	{
		userSid = null;
		tenantIdString = null;
		SPUser currentUser = web.CurrentUser;
		if (currentUser == null)
		{
			throw new NotSupportedException("Can not get the current user");
		}
		userSid = currentUser.SystemUserKey;
		tenantIdString = GetTenantIdAsString(web.Site);
		return ((SPPrincipal)currentUser).Name;
	}
}
