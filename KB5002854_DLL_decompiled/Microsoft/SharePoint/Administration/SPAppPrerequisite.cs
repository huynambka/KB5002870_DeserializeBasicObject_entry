using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace;

namespace Microsoft.SharePoint.Administration;

internal class SPAppPrerequisite
{
	private string capabilityId;

	private Version capabilityVersion;

	private bool shouldLog;

	private AppPrerequisiteType type;

	internal string CapabilityId => capabilityId;

	internal Version CapabilityVersion
	{
		get
		{
			return capabilityVersion;
		}
		private set
		{
			capabilityVersion = value;
		}
	}

	internal AppPrerequisiteType Type => type;

	internal bool ShouldLog
	{
		get
		{
			return shouldLog;
		}
		set
		{
			shouldLog = value;
		}
	}

	private SPCapabilityType CapabilityType => Type switch
	{
		AppPrerequisiteType.AutoProvisioning => SPCapabilityType.AutoProvisioning, 
		AppPrerequisiteType.Feature => SPCapabilityType.Feature, 
		AppPrerequisiteType.Capability => SPCapabilityType.Capability, 
		_ => SPCapabilityType.Unknown, 
	};

	internal SPAppPrerequisite(XElement xelement, bool shouldLog)
	{
		if (xelement == null)
		{
			throw new ArgumentNullException("xelement");
		}
		XAttribute xAttribute = xelement.Attribute("ID");
		if (xAttribute == null || string.IsNullOrWhiteSpace(xAttribute.Value))
		{
			ULS.SendTraceTag(1360283u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Attribute ID is missing.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_PrerequisiteIdMissing"));
		}
		XAttribute xAttribute2 = xelement.Attribute("Type");
		if (xAttribute2 == null || string.IsNullOrWhiteSpace(xAttribute2.Value))
		{
			ULS.SendTraceTag(1979537u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Attribute Type is missing.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_PrerequisiteTypeMissing"));
		}
		string value = xAttribute.Value;
		Guid empty = Guid.Empty;
		string value2 = xAttribute2.Value;
		switch (value2)
		{
		case "Feature":
			capabilityId = ParseGuid(value).ToString("B");
			type = AppPrerequisiteType.Feature;
			break;
		case "AutoProvisioning":
			capabilityId = value;
			type = AppPrerequisiteType.AutoProvisioning;
			break;
		case "Capability":
			capabilityId = ParseGuid(value).ToString("B");
			type = AppPrerequisiteType.Capability;
			break;
		default:
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_InvalidTypeValue", value2));
		}
		XAttribute xAttribute3 = xelement.Attribute("MinimumVersion");
		if (xAttribute3 == null || string.IsNullOrWhiteSpace(xAttribute3.Value))
		{
			CapabilityVersion = null;
		}
		else
		{
			string value3 = xAttribute3.Value;
			if (!Version.TryParse(value3, out capabilityVersion))
			{
				ULS.SendTraceTag(1360285u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid capability version {0}", value3);
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_InvalidPrerequisiteVersion", value3));
			}
		}
		this.shouldLog = shouldLog;
	}

	private static Guid ParseGuid(string idString)
	{
		if (!Guid.TryParse(idString, out var result))
		{
			ULS.SendTraceTag(1360284u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid App prerequisite ID {0}", idString);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_InvalidPrerequisiteId", idString));
		}
		return result;
	}

	internal SPAppPrerequisite(string capabilityId, Version capabilityVersion, AppPrerequisiteType type, bool shouldLog)
	{
		this.capabilityId = capabilityId;
		this.capabilityVersion = capabilityVersion;
		this.type = type;
		this.shouldLog = shouldLog;
	}

	internal virtual List<SPCapability> CheckMissingCapabilities(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext)
	{
		List<SPCapability> missingCapabilities = new List<SPCapability>();
		bool flag = false;
		if (Type switch
		{
			AppPrerequisiteType.Feature => RunFeatureCheckers(prerequisitesCheckingContext, out missingCapabilities) ? 1 : 0, 
			AppPrerequisiteType.AutoProvisioning => RunDeploymentCheckers(prerequisitesCheckingContext, out missingCapabilities) ? 1 : 0, 
			_ => RunCapabilityCheckers(prerequisitesCheckingContext, out missingCapabilities) ? 1 : 0, 
		} == 0 && missingCapabilities.Count == 0)
		{
			ULS.SendTraceTag(1979546u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: CheckMissingCapabilities: No matching capability was found for pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[3] { CapabilityId, Type, CapabilityVersion }));
			missingCapabilities.Add(new SPCapability(CapabilityId, null, CapabilityVersion, SPCapabilityStatus.Unavailable, CapabilityType));
		}
		return missingCapabilities;
	}

	private bool RunDeploymentCheckers(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext, out List<SPCapability> missingCapabilities)
	{
		missingCapabilities = new List<SPCapability>();
		SPCapability value = null;
		if (prerequisitesCheckingContext.DeploymentCapabilities.TryGetValue(CapabilityId, out value))
		{
			ULS.SendTraceTag(2368290u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: RunDeploymentCheckers: Found capability for pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[3] { CapabilityId, Type, CapabilityVersion }));
			if (value.Status != SPCapabilityStatus.Enabled)
			{
				missingCapabilities.Add(value);
				return false;
			}
			return true;
		}
		ULS.SendTraceTag(2368291u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: RunDeploymentCheckers: No matching capability was found for pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[3] { CapabilityId, Type, CapabilityVersion }));
		return false;
	}

	internal bool RunFeatureCheckers(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext, out List<SPCapability> missingCapabilities)
	{
		missingCapabilities = new List<SPCapability>();
		string text = null;
		SPCapability matchingCapability = GetMatchingCapability(prerequisitesCheckingContext.EnabledFeatureDictionary);
		if (matchingCapability != null)
		{
			if (IsCompatible(matchingCapability))
			{
				return true;
			}
			text = matchingCapability.Name;
		}
		SPCapability matchingCapability2 = GetMatchingCapability(prerequisitesCheckingContext.DisabledFeatureDictionary);
		if (matchingCapability2 != null)
		{
			if (IsCompatible(matchingCapability2))
			{
				missingCapabilities.Add(matchingCapability2);
				return false;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = matchingCapability2.Name;
			}
		}
		SPCapability matchingCapability3 = GetMatchingCapability(prerequisitesCheckingContext.UnavailableFeatureDictionary);
		if (matchingCapability3 != null)
		{
			if (IsCompatible(matchingCapability3))
			{
				missingCapabilities.Add(matchingCapability3);
				return false;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = matchingCapability3.Name;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			missingCapabilities.Add(new SPCapability(CapabilityId, text, capabilityVersion, SPCapabilityStatus.Unavailable, CapabilityType));
		}
		return false;
	}

	private bool IsCompatible(SPCapability capability)
	{
		if (!(CapabilityVersion == null) && !(capability.Version == null))
		{
			return CapabilityVersion <= capability.Version;
		}
		return true;
	}

	private SPCapability GetCompatibleCapability(List<SPCapability> capabilityList)
	{
		if (capabilityList != null)
		{
			foreach (SPCapability capability in capabilityList)
			{
				if (IsCompatible(capability))
				{
					return capability;
				}
			}
		}
		return null;
	}

	private SPCapability GetMatchingCapability(Dictionary<string, List<SPCapability>> capabilityDictioanry)
	{
		SPCapability sPCapability = null;
		List<SPCapability> value = null;
		if (capabilityDictioanry.TryGetValue(CapabilityId, out value))
		{
			sPCapability = GetCompatibleCapability(value);
			if (sPCapability != null)
			{
				ULS.SendTraceTag(2368320u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: GetMatchingCapability: Found capability matching pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[3] { CapabilityId, Type, CapabilityVersion }));
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Cannot find a compatible version of the capability with Id = '{0}', Type='{1}'. ", new object[2] { CapabilityId, CapabilityVersion });
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Expected version: {0}; available version: ", new object[1] { CapabilityVersion });
				foreach (SPCapability item in value)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} ", new object[1] { item.Version });
				}
				ULS.SendTraceTag(1869662u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, stringBuilder.ToString());
				if (value.Count > 0)
				{
					sPCapability = value[0];
				}
			}
		}
		else
		{
			ULS.SendTraceTag(2368321u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: GetMatchingCapability: No capability was found that matches pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[3] { CapabilityId, Type, CapabilityVersion }));
		}
		return sPCapability;
	}

	private bool RunCapabilityCheckers(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext, out List<SPCapability> missingCapabilities)
	{
		missingCapabilities = new List<SPCapability>();
		List<SPCapability> value = null;
		if (prerequisitesCheckingContext.KnownCapabilityCheckerResults.TryGetValue(CapabilityId, out value))
		{
			SPCapability compatibleCapability = GetCompatibleCapability(value);
			ULS.SendTraceTag(2368322u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: RunCapabilityCheckers: Found known custom capability matching pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[3] { CapabilityId, Type, CapabilityVersion }));
			if (compatibleCapability.Status == SPCapabilityStatus.Enabled)
			{
				return true;
			}
			missingCapabilities.AddRange(compatibleCapability.SubCapabilities);
			return false;
		}
		ULS.SendTraceTag(2368323u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: RunCapabilityCheckers: no known custom capability was found that matches pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[3] { CapabilityId, Type, CapabilityVersion }));
		SPCapabilityChecker capabilityChecker = prerequisitesCheckingContext.GetCapabilityChecker(CapabilityId);
		if (capabilityChecker != null)
		{
			ULS.SendTraceTag(2368324u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: RunCapabilityCheckers: Found a capability checker that can check the capability matching pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[3] { CapabilityId, Type, CapabilityVersion }));
			try
			{
				missingCapabilities = capabilityChecker.GetMissingCapabilities(prerequisitesCheckingContext, ShouldLog);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2424986u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Caught an exception while calling SPCapabilityChecker.GetMissingCapabilities(): {0}", ex.ToString());
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_CapabilityCheckerOrPermissionProviderError"), ex);
			}
			SPCapability sPCapability = new SPCapability(capabilityChecker.CapabilityID, string.Empty, CapabilityVersion, (missingCapabilities.Count == 0) ? SPCapabilityStatus.Enabled : SPCapabilityStatus.Unavailable);
			SPAppPrerequisitesCheckingContext.AddCapability(prerequisitesCheckingContext.KnownCapabilityCheckerResults, sPCapability);
			if (missingCapabilities.Count == 0)
			{
				return true;
			}
			sPCapability.SubCapabilities.AddRange(missingCapabilities);
			return false;
		}
		ULS.SendTraceTag(2368325u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: RunCapabilityCheckers: No capability checker was found that can check the capability matching pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[3] { CapabilityId, Type, CapabilityVersion }));
		return false;
	}
}
