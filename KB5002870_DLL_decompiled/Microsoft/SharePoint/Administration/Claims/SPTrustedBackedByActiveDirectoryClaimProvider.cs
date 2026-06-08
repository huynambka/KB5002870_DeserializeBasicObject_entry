using System;
using System.Collections.Generic;
using System.IdentityModel.Claims;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPTrustedBackedByActiveDirectoryClaimProvider : SPTrustedCustomClaimProvider
{
	private SPTrustedBackedByActiveDirectoryIdentityType m_IdentityValueType;

	public override bool SupportsUserKey => true;

	public override bool SupportsEntityInformation => false;

	public override bool SupportsHierarchy => false;

	public override bool SupportsResolve => true;

	public override bool SupportsSearch => true;

	internal SPTrustedBackedByActiveDirectoryIdentityType IdentityType => m_IdentityValueType;

	private bool IsUpnIdentity => m_IdentityValueType == SPTrustedBackedByActiveDirectoryIdentityType.UserPrincipalName;

	internal string UserClaimType
	{
		get
		{
			string text = null;
			return m_IdentityValueType switch
			{
				SPTrustedBackedByActiveDirectoryIdentityType.WindowsAccountName => SPClaimTypes.WindowsAccountName, 
				SPTrustedBackedByActiveDirectoryIdentityType.Email => System.IdentityModel.Claims.ClaimTypes.Email, 
				SPTrustedBackedByActiveDirectoryIdentityType.UserPrincipalName => System.IdentityModel.Claims.ClaimTypes.Upn, 
				_ => throw new InvalidOperationException(), 
			};
		}
	}

	internal static string UserClaimValueType => SPClaimValueTypes.String;

	internal static string UserKeyClaimType => SPClaimTypes.PrimarySid;

	internal static string UserKeyClaimValueType => SPClaimValueTypes.String;

	public SPTrustedBackedByActiveDirectoryClaimProvider(string displayName, SPTrustedLoginProvider provider)
		: base(displayName, provider)
	{
		SPTrustedClaimTypeInformation identityClaimTypeInformation = provider.IdentityClaimTypeInformation;
		if (identityClaimTypeInformation == null)
		{
			throw new InvalidOperationException();
		}
		if (SPClaimTypes.Equals(SPClaimTypes.WindowsAccountName, identityClaimTypeInformation.MappedClaimType))
		{
			m_IdentityValueType = SPTrustedBackedByActiveDirectoryIdentityType.WindowsAccountName;
		}
		else if (SPClaimTypes.Equals(System.IdentityModel.Claims.ClaimTypes.Email, identityClaimTypeInformation.MappedClaimType))
		{
			m_IdentityValueType = SPTrustedBackedByActiveDirectoryIdentityType.Email;
		}
		else
		{
			if (!SPClaimTypes.Equals(System.IdentityModel.Claims.ClaimTypes.Upn, identityClaimTypeInformation.MappedClaimType))
			{
				throw new InvalidOperationException();
			}
			m_IdentityValueType = SPTrustedBackedByActiveDirectoryIdentityType.UserPrincipalName;
		}
		SPTrustedClaimTypeInformation claimTypeInformationFromMappedClaimType = provider.ClaimInformation.GetClaimTypeInformationFromMappedClaimType(UserKeyClaimType);
		if (claimTypeInformationFromMappedClaimType == null)
		{
			throw new InvalidOperationException();
		}
		SPTrustedClaimTypeInformation claimTypeInformationFromMappedClaimType2 = provider.ClaimInformation.GetClaimTypeInformationFromMappedClaimType(SPActiveDirectoryClaimProvider.SecurityGroupClaimType);
		if (claimTypeInformationFromMappedClaimType2 == null)
		{
			throw new InvalidOperationException();
		}
	}

	public static bool IsValidLoginProvider(SPTrustedLoginProvider provider)
	{
		if (null == provider)
		{
			throw new ArgumentNullException("provider");
		}
		bool result = false;
		SPTrustedClaimTypeInformation identityClaimTypeInformation = provider.IdentityClaimTypeInformation;
		SPTrustedClaimTypeInformation claimTypeInformationFromMappedClaimType = provider.ClaimInformation.GetClaimTypeInformationFromMappedClaimType(UserKeyClaimType);
		SPTrustedClaimTypeInformation claimTypeInformationFromMappedClaimType2 = provider.ClaimInformation.GetClaimTypeInformationFromMappedClaimType(SPActiveDirectoryClaimProvider.SecurityGroupClaimType);
		if (identityClaimTypeInformation != null && (SPClaimTypes.Equals(SPClaimTypes.WindowsAccountName, identityClaimTypeInformation.MappedClaimType) || SPClaimTypes.Equals(System.IdentityModel.Claims.ClaimTypes.Email, identityClaimTypeInformation.MappedClaimType) || SPClaimTypes.Equals(System.IdentityModel.Claims.ClaimTypes.Upn, identityClaimTypeInformation.MappedClaimType)) && claimTypeInformationFromMappedClaimType != null && claimTypeInformationFromMappedClaimType2 != null)
		{
			result = true;
		}
		return result;
	}

	private SPClaim CreateUserKeyClaim(string primarySid)
	{
		if (primarySid == null)
		{
			throw new ArgumentNullException("primarySid");
		}
		return new SPClaim(UserKeyClaimType, primarySid, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name));
	}

	private IEnumerable<SPWebApplication> GetWebApplicaitonsToResolveEmail()
	{
		foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
		{
			if (!webApplication.UseClaimsAuthentication || webApplication.PeoplePickerSettings == null || webApplication.PeoplePickerSettings.SearchActiveDirectoryDomains == null || webApplication.PeoplePickerSettings.SearchActiveDirectoryDomains.Count == 0)
			{
				continue;
			}
			foreach (SPIisSettings settings in webApplication.IisSettings.Values)
			{
				if (settings.UseTrustedClaimsAuthenticationProvider && settings.GetTrustedAuthenticationProvider(base.TrustedLoginProvider.Name) != null)
				{
					yield return webApplication;
				}
			}
		}
	}

	private SPPrincipalInfo ResolveWindowsPrincipalByEmail(SPWebApplication webApplication, string windowsLegacyUsername)
	{
		SPPrincipalInfo sPPrincipalInfo = SPUtility.ResolveWindowsPrincipal(null, webApplication, windowsLegacyUsername, SPPrincipalType.User, inputIsEmailOnly: true, includeUpnInOperations: false);
		if (sPPrincipalInfo == null)
		{
			ULS.SendTraceTag(5325890u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "No match for email using trusted AD servers. User: '{0}'.", windowsLegacyUsername);
		}
		else if (string.IsNullOrEmpty(sPPrincipalInfo.LoginName))
		{
			ULS.SendTraceTag(5325891u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Found a match but it doesn't have login name. User: '{0}'.", windowsLegacyUsername);
			sPPrincipalInfo = null;
		}
		else if (MatchType.EmailAddress != sPPrincipalInfo.MatchType)
		{
			ULS.SendTraceTag(5325892u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Found a match but it isn't on email. User: '{0}' MatchType: '{0}'.", windowsLegacyUsername, sPPrincipalInfo.MatchType);
			sPPrincipalInfo = null;
		}
		return sPPrincipalInfo;
	}

	private SPPrincipalInfo ResolveWindowsPrincipalByEmail(string windowsLegacyUsername)
	{
		SPPrincipalInfo sPPrincipalInfo = ResolveWindowsPrincipalByEmail(null, windowsLegacyUsername);
		if (sPPrincipalInfo == null)
		{
			SPPrincipalInfo sPPrincipalInfo2 = null;
			foreach (SPWebApplication item in GetWebApplicaitonsToResolveEmail())
			{
				sPPrincipalInfo2 = ResolveWindowsPrincipalByEmail(item, windowsLegacyUsername);
				if (sPPrincipalInfo2 != null)
				{
					if (sPPrincipalInfo == null)
					{
						sPPrincipalInfo = sPPrincipalInfo2;
					}
					else if (!string.Equals(sPPrincipalInfo.LoginName, sPPrincipalInfo2.LoginName, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(5592902u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Found multiple matches. Input: '{0}', Match: '{1}', Match: '{2}'.", windowsLegacyUsername, sPPrincipalInfo.LoginName, sPPrincipalInfo2.LoginName);
						sPPrincipalInfo = null;
						break;
					}
				}
			}
		}
		return sPPrincipalInfo;
	}

	protected override SPClaim GetUserKeyForEntity(SPClaim entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		SPClaim result = null;
		if (SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, entity.ClaimType))
		{
			entity = SPClaimProviderManager.DecodeUserIdentifierClaim(entity.ClaimType, entity.Value, entity.ValueType, entity.OriginalIssuer);
		}
		if (m_IdentityValueType == SPTrustedBackedByActiveDirectoryIdentityType.Email)
		{
			SPPrincipalInfo sPPrincipalInfo = ResolveWindowsPrincipalByEmail(entity.Value);
			if (sPPrincipalInfo == null)
			{
				ULS.SendTraceTag(5592903u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't find a match for user email. User: '{0}'.", entity.Value);
				throw new NotSupportedException();
			}
			string value = new NTAccount(sPPrincipalInfo.LoginName).Translate(typeof(SecurityIdentifier)).Value;
			result = CreateUserKeyClaim(value);
		}
		else if (SPClaimTypes.Equals(UserClaimType, entity.ClaimType) && SPClaimValueTypes.Equals(UserClaimValueType, entity.ValueType) && SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name), entity.OriginalIssuer))
		{
			string value2 = new NTAccount(entity.Value).Translate(typeof(SecurityIdentifier)).Value;
			result = CreateUserKeyClaim(value2);
		}
		else if (SPClaimTypes.Equals(UserKeyClaimType, entity.ClaimType))
		{
			result = CreateUserKeyClaim(entity.Value);
		}
		return result;
	}

	public override string GetClaimTypeForUserKey()
	{
		return UserKeyClaimType;
	}

	private bool IsClaimResolvable(SPClaim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		bool result = false;
		bool flag = SPClaimTypes.Equals(claim.ClaimType, System.IdentityModel.Claims.ClaimTypes.Email);
		if (flag && m_IdentityValueType == SPTrustedBackedByActiveDirectoryIdentityType.Email)
		{
			string issuerOne = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name);
			result = SPOriginalIssuers.Equals(issuerOne, claim.OriginalIssuer);
		}
		else if (flag)
		{
			result = SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claim.OriginalIssuer);
		}
		else if (base.TrustedLoginProvider.ClaimInformation.GetClaimTypeInformationFromMappedClaimType(claim.ClaimType) != null && (SPClaimTypes.Equals(UserClaimType, claim.ClaimType) || SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.SecurityGroupClaimType, claim.ClaimType)))
		{
			string issuerOne2 = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name);
			result = SPOriginalIssuers.Equals(issuerOne2, claim.OriginalIssuer);
		}
		return result;
	}

	private SPPrincipalType ConvertEntityTypeToPrincipalTypes(string entityType)
	{
		SPPrincipalType result = SPPrincipalType.None;
		if (entityType == null)
		{
			throw new ArgumentNullException("entityType");
		}
		if (SPClaimEntityTypes.Equals(SPClaimEntityTypes.User, entityType))
		{
			result = SPPrincipalType.User;
		}
		else if (SPClaimEntityTypes.Equals(SPTrustedClaimProvider.TrustedEntityType, entityType))
		{
			result = SPPrincipalType.SecurityGroup;
		}
		return result;
	}

	private SPPrincipalType ConvertEntityTypeToPrincipalTypes(string[] entityTypes)
	{
		SPPrincipalType sPPrincipalType = SPPrincipalType.None;
		if (entityTypes == null)
		{
			sPPrincipalType = SPPrincipalType.User | SPPrincipalType.SecurityGroup;
		}
		else
		{
			foreach (string entityType in entityTypes)
			{
				sPPrincipalType |= ConvertEntityTypeToPrincipalTypes(entityType);
			}
		}
		return sPPrincipalType;
	}

	private bool AreClaimTypeAndPrincipalTypeCompatible(string claimType, SPPrincipalType pricipalType)
	{
		bool result = false;
		if ((pricipalType & SPPrincipalType.User) == SPPrincipalType.User && (SPClaimTypes.Equals(claimType, UserClaimType) || SPClaimTypes.Equals(claimType, System.IdentityModel.Claims.ClaimTypes.Email)))
		{
			result = true;
		}
		else if ((pricipalType & SPPrincipalType.SecurityGroup) == SPPrincipalType.SecurityGroup && SPClaimTypes.Equals(claimType, SPActiveDirectoryClaimProvider.SecurityGroupClaimType))
		{
			result = true;
		}
		return result;
	}

	internal SPClaim CreateUserClaim(SPPrincipalInfo principal)
	{
		if (principal == null)
		{
			throw new ArgumentNullException("principal");
		}
		SPClaim result = null;
		switch (m_IdentityValueType)
		{
		case SPTrustedBackedByActiveDirectoryIdentityType.WindowsAccountName:
			result = new SPClaim(UserClaimType, principal.LoginName, UserClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name));
			break;
		case SPTrustedBackedByActiveDirectoryIdentityType.Email:
			if (!string.IsNullOrEmpty(principal.Email))
			{
				result = new SPClaim(UserClaimType, principal.Email, UserClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name));
				break;
			}
			ULS.SendTraceTag(5325895u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "User SPPrincipalInfo doesn't seem to have an email value. User: '{0}', ID: '{1}'", principal.LoginName, principal.PrincipalId);
			break;
		case SPTrustedBackedByActiveDirectoryIdentityType.UserPrincipalName:
			if (!string.IsNullOrEmpty(principal.UserPrincipalName))
			{
				result = new SPClaim(UserClaimType, principal.UserPrincipalName, UserClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name));
				break;
			}
			ULS.SendTraceTag(5325896u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "User SPPrincipalInfo doesn't seem to have an user principal name value. User: '{0}', ID: '{1}'", principal.LoginName, principal.PrincipalId);
			break;
		default:
			throw new InvalidOperationException();
		}
		return result;
	}

	private SPClaim CreateSecurityGroupClaim(string securityGroupSid)
	{
		if (securityGroupSid == null)
		{
			throw new ArgumentNullException("securityGroupSid");
		}
		SPClaim sPClaim = null;
		if (securityGroupSid.Equals("S-1-5-11", StringComparison.OrdinalIgnoreCase))
		{
			return SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, base.TrustedLoginProvider.Name);
		}
		return new SPClaim(SPActiveDirectoryClaimProvider.SecurityGroupClaimType, securityGroupSid, SPActiveDirectoryClaimProvider.SecurityGroupClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name));
	}

	internal PickerEntity CreatePickerEntity(SPPrincipalInfo principal)
	{
		if (principal == null)
		{
			throw new ArgumentNullException("principal");
		}
		PickerEntity pickerEntity = null;
		if (principal.PrincipalType == SPPrincipalType.User)
		{
			SPClaim sPClaim = CreateUserClaim(principal);
			if (sPClaim != null)
			{
				pickerEntity = CreatePickerEntity();
				SPActiveDirectoryClaimProvider.PopulateUserPickerEntity(principal, pickerEntity);
				pickerEntity.Claim = sPClaim;
			}
		}
		else if (principal.PrincipalType == SPPrincipalType.SecurityGroup)
		{
			SPClaim sPClaim2 = null;
			string text = principal.SID;
			if (string.IsNullOrEmpty(text))
			{
				text = new NTAccount(principal.LoginName).Translate(typeof(SecurityIdentifier)).Value;
			}
			if (!string.IsNullOrEmpty(text))
			{
				sPClaim2 = CreateSecurityGroupClaim(text);
			}
			if (sPClaim2 != null)
			{
				pickerEntity = CreatePickerEntity();
				SPActiveDirectoryClaimProvider.PopulateSecurityGroupPickerEntity(principal, pickerEntity);
				pickerEntity.Claim = sPClaim2;
			}
		}
		else
		{
			ULS.SendTraceTag(5325897u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Unknown principal type '{0}'.", Enum.GetName(typeof(SPPrincipalType), principal.PrincipalType));
		}
		return pickerEntity;
	}

	protected override void FillSchema(SPProviderSchema schema)
	{
		schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.Email, SPResource.GetString("ClaimProvider_SchemaElementNames_Email"), SPSchemaElementType.TableViewOnly));
		schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.JobTitle, SPResource.GetString("ClaimProvider_SchemaElementNames_JobTitle"), SPSchemaElementType.Both));
		schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.Department, SPResource.GetString("ClaimProvider_SchemaElementNames_Department"), SPSchemaElementType.Both));
		schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.SIPAddress, SPResource.GetString("ClaimProvider_SchemaElementNames_SIPAddress"), SPSchemaElementType.TableViewOnly));
		schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.WorkPhone, SPResource.GetString("ClaimProvider_SchemaElementNames_WorkPhone"), SPSchemaElementType.TableViewOnly));
		schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.Location, SPResource.GetString("ClaimProvider_SchemaElementNames_Location"), SPSchemaElementType.TableViewOnly));
	}

	protected override void FillClaimTypes(List<string> claimTypes)
	{
		foreach (SPTrustedClaimTypeInformation item in base.TrustedLoginProvider.ClaimTypeInformation)
		{
			claimTypes.Add(item.MappedClaimType);
		}
	}

	protected override void FillClaimValueTypes(List<string> claimValueTypes)
	{
		claimValueTypes.Add(SPClaimValueTypes.String);
	}

	protected override void FillEntityTypes(List<string> entityTypes)
	{
		entityTypes.Add(SPClaimEntityTypes.User);
		entityTypes.Add(SPTrustedClaimProvider.TrustedEntityType);
	}

	protected override void FillClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> claims)
	{
		throw new NotSupportedException();
	}

	protected override void FillHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels, SPProviderHierarchyTree hierarchy)
	{
		throw new NotImplementedException();
	}

	protected void FillResolve(Uri context, string[] entityTypes, bool inputIsEmailOnly, string resolveInput, List<PickerEntity> resolved)
	{
		SPPrincipalType principalType = ConvertEntityTypeToPrincipalTypes(entityTypes);
		bool resolved2 = false;
		IList<SPPrincipalInfo> list = SPActiveDirectoryClaimProvider.ResolvePrincipalInfo(context, principalType, inputIsEmailOnly: false, disableEmailResolve: false, IsUpnIdentity, resolveInput, out resolved2);
		PickerEntity pickerEntity = null;
		if (list == null)
		{
			return;
		}
		if (resolved2 && 1 == list.Count && (pickerEntity = CreatePickerEntity(list[0])) != null)
		{
			resolved.Add(pickerEntity);
			ULS.SendTraceTag(5325898u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Returning AD resolve match '{0}' for input '{1}'.", pickerEntity.Key, resolveInput);
		}
		else
		{
			if (inputIsEmailOnly)
			{
				return;
			}
			List<PickerEntity> list2 = new List<PickerEntity>();
			foreach (SPPrincipalInfo item in list)
			{
				pickerEntity = CreatePickerEntity(item);
				if (pickerEntity != null)
				{
					list2.Add(pickerEntity);
				}
			}
			if (list2.Count == 1 && list2[0].Claim != null && SPClaim.EqualClaimValues(list2[0].Claim.Value, resolveInput))
			{
				resolved.Add(list2[0]);
				ULS.SendTraceTag(5325899u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Returning AD resolve match '{0}' for input '{1}'.", list2[0].Key, resolveInput);
			}
			else if (list2.Count > 0)
			{
				pickerEntity = CreatePickerEntity();
				pickerEntity.IsResolved = false;
				pickerEntity.DisplayText = resolveInput;
				pickerEntity.MultipleMatches.AddRange(list2);
				resolved.Add(pickerEntity);
			}
		}
	}

	protected override void FillResolve(Uri context, string[] entityTypes, string resolveInput, List<PickerEntity> resolved)
	{
		FillResolve(context, entityTypes, inputIsEmailOnly: false, resolveInput, resolved);
	}

	protected override void FillResolve(Uri context, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved)
	{
		if (IsClaimResolvable(resolveInput))
		{
			SPPrincipalType pricipalType = ConvertEntityTypeToPrincipalTypes(entityTypes);
			if (AreClaimTypeAndPrincipalTypeCompatible(resolveInput.ClaimType, pricipalType))
			{
				bool inputIsEmailOnly = SPClaimTypes.Equals(System.IdentityModel.Claims.ClaimTypes.Email, resolveInput.ClaimType);
				FillResolve(context, entityTypes, inputIsEmailOnly, resolveInput.Value, resolved);
			}
		}
	}

	protected override void FillSearch(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount, SPProviderHierarchyTree searchTree)
	{
		SPPrincipalType principalType = ConvertEntityTypeToPrincipalTypes(entityTypes);
		IList<SPPrincipalInfo> list = SPActiveDirectoryClaimProvider.SearchPrincipalInfo(context, principalType, searchPattern, IsUpnIdentity, hierarchyNodeID, maxCount);
		PickerEntity pickerEntity = null;
		foreach (SPPrincipalInfo item in list)
		{
			pickerEntity = CreatePickerEntity(item);
			if (pickerEntity != null)
			{
				searchTree.AddEntity(pickerEntity);
			}
		}
	}
}
