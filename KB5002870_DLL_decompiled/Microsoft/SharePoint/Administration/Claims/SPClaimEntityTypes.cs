using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPClaimEntityTypes
{
	public static string User => Enum.GetName(typeof(PeopleEditor.AccountType), PeopleEditor.AccountType.User);

	public static string DistributionList => Enum.GetName(typeof(PeopleEditor.AccountType), PeopleEditor.AccountType.DL);

	public static string SecurityGroup => Enum.GetName(typeof(PeopleEditor.AccountType), PeopleEditor.AccountType.SecGroup);

	public static string System => "System";

	public static string FormsRole => "FormsRole";

	public static string Trusted => "Trusted";

	public static bool Equals(string entityTypeOne, string entityTypeTwo)
	{
		bool flag = false;
		if (entityTypeOne == null)
		{
			throw new ArgumentNullException("entityTypeOne");
		}
		if (entityTypeTwo == null)
		{
			throw new ArgumentNullException("entityTypeTwo");
		}
		return string.Equals(entityTypeOne, entityTypeTwo, StringComparison.Ordinal);
	}

	public static bool ArePrincipalTypeAndEntityTypeConsistent(SPPrincipalType principalType, string[] entityTypes)
	{
		bool result = true;
		SPPrincipalType sPPrincipalType = ConvertToPrincipalType(entityTypes, includeSharePointGroup: false);
		if ((principalType & SPPrincipalType.SharePointGroup) == SPPrincipalType.SharePointGroup)
		{
			principalType ^= SPPrincipalType.SharePointGroup;
		}
		if (sPPrincipalType != principalType)
		{
			ULS.SendTraceTag(6165279u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "The principalType and entityTypes don't match. PrincipalType: '{0}', EntityTypesAsPrincipalType.", principalType, sPPrincipalType);
			result = false;
		}
		return result;
	}

	internal static string[] ConvertFromPrincipalType(SPWeb web, SPPrincipalType principalType)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		string[] array = null;
		Uri uri = null;
		if (null == (uri = SPUtility.GetClaimsOperationUri(web, null, null)))
		{
			ULS.SendTraceTag(6165280u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not load URI for SPWeb. SPWeb: '{0}'.", web.ID);
			throw new InvalidOperationException();
		}
		return ConvertFromPrincipalType(uri, principalType);
	}

	public static string[] ConvertFromPrincipalType(Uri contextUri, SPPrincipalType principalType)
	{
		List<string> list = new List<string>();
		if ((principalType & SPPrincipalType.User) != SPPrincipalType.None)
		{
			list.Add(User);
		}
		if ((principalType & SPPrincipalType.DistributionList) != SPPrincipalType.None)
		{
			list.Add(DistributionList);
		}
		if ((principalType & SPPrincipalType.SecurityGroup) != SPPrincipalType.None)
		{
			list.Add(SecurityGroup);
			list.AddRange(GetEntityTypesForSecurityGroupPrincipalType(contextUri));
		}
		return list.ToArray();
	}

	internal static string[] GetEntityTypesForSecurityGroupPrincipalType(Uri contextUri)
	{
		if (contextUri == null)
		{
			ULS.SendTraceTag(7939146u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "contextUri is null");
			throw new ArgumentNullException("contextUri");
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenCentralAdminPeoplePickerResolveRoleClaims))
		{
			SPClaimProviderOperationOptions sPClaimProviderOperationOptions = SPClaimProviderOperationOptions.OverrideDefaultFlag | SPClaimProviderOperationOptions.AllZones | SPClaimProviderOperationOptions.OverrideVisibleConfiguration;
			ULS.SendTraceTag(7939147u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "AuthZenCentralAdminPeoplePickerResolveRoleClaims flight is enabled.  Mode: '{0}'", sPClaimProviderOperationOptions);
			return GetEntityTypesForSecurityGroupPrincipalType(contextUri, sPClaimProviderOperationOptions);
		}
		List<string> list = new List<string>();
		string[] array = SPClaimProviderOperations.EntityTypes(contextUri, SPClaimProviderOperationOptions.OverrideDefaultFlag | SPClaimProviderOperationOptions.AllZones, null);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!Equals(User, text) && !Equals(DistributionList, text))
			{
				list.Add(text);
			}
		}
		return list.ToArray();
	}

	internal static string[] GetEntityTypesForSecurityGroupPrincipalType(Uri contextUri, SPClaimProviderOperationOptions mode)
	{
		if (contextUri == null)
		{
			ULS.SendTraceTag(7939148u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "contextUri is null");
			throw new ArgumentNullException("contextUri");
		}
		List<string> list = new List<string>();
		if (SPClaimProviderOperationOptions.OverrideContextRules != (mode & SPClaimProviderOperationOptions.OverrideContextRules))
		{
			SPWebApplication webApplication = null;
			SPUrlZone? zone = null;
			SPClaimProviderManager.GetWebApplicationAndZoneForContext(contextUri, out webApplication, out zone);
			if (null != webApplication && webApplication is SPAdministrationWebApplication)
			{
				ULS.SendTraceTag(7939149u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Web application is Central Admin.  Adding 'SPClaimProviderOperationOptions.OverrideContextRules' to mode.");
				mode |= SPClaimProviderOperationOptions.OverrideContextRules;
			}
		}
		string[] array = SPClaimProviderOperations.EntityTypes(contextUri, mode, null);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!Equals(User, text) && !Equals(DistributionList, text))
			{
				list.Add(text);
			}
		}
		return list.ToArray();
	}

	public static SPPrincipalType ConvertToPrincipalType(string entityType)
	{
		if (entityType == null)
		{
			throw new ArgumentNullException("entityType");
		}
		SPPrincipalType sPPrincipalType = SPPrincipalType.None;
		if (Equals(User, entityType))
		{
			return SPPrincipalType.User;
		}
		if (Equals(DistributionList, entityType))
		{
			return SPPrincipalType.DistributionList;
		}
		if (Equals(SecurityGroup, entityType))
		{
			return SPPrincipalType.SecurityGroup;
		}
		if (Equals("SPGroup", entityType))
		{
			return SPPrincipalType.SharePointGroup;
		}
		return SPPrincipalType.SecurityGroup;
	}

	internal static SPPrincipalType ConvertToPrincipalType(string[] entityTypes, bool includeSharePointGroup)
	{
		SPPrincipalType sPPrincipalType = SPPrincipalType.None;
		if (entityTypes == null)
		{
			sPPrincipalType = ((!includeSharePointGroup) ? (SPPrincipalType.User | SPPrincipalType.DistributionList | SPPrincipalType.SecurityGroup) : SPPrincipalType.All);
		}
		else
		{
			foreach (string text in entityTypes)
			{
				if (!string.IsNullOrEmpty(text) && (includeSharePointGroup || !Equals("SPGroup", text)))
				{
					sPPrincipalType |= ConvertToPrincipalType(text);
				}
			}
		}
		return sPPrincipalType;
	}
}
