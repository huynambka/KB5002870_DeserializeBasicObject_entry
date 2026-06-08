using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Claims;
using System.IdentityModel.Tokens;
using System.ServiceModel;
using System.Web.Security;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

public sealed class SPFormsUserNameSecurityTokenHandler : UserNameSecurityTokenHandler
{
	private static readonly Guid s_UseTokenUlsCategoryKillSwitch = new Guid("D3D45D1A-2B30-4A03-8B57-F777AD73E87F");

	private static Guid GenevaLog4OIDCKillSwitch = new Guid("e1605c2d-1f17-4cee-93bc-8f827b35b892");

	public override bool CanValidateToken => true;

	private static ULSCat Category
	{
		get
		{
			ULSCat result = ULSCat.msoulscat_WSS_ClaimsAuthentication;
			if (!SPKillSwitch.IsActivated(s_UseTokenUlsCategoryKillSwitch, "7/5/2017", "Use token uls category."))
			{
				result = ULSCat.msoulscat_WSS_SecurityTokenHandler;
			}
			return result;
		}
	}

	private MembershipProvider GetMembershipProvider(UserNameSecurityToken userToken)
	{
		MembershipProvider membershipProvider = null;
		string membershipProviderName = GetMembershipProviderName(userToken, string.Empty);
		if ((membershipProvider = Membership.Providers[membershipProviderName]) == null)
		{
			SPUserUtility.ReportMissingProvider(membershipProviderName, false);
			throw new ArgumentException(SPResource.GetString("MembershipProviderNotConfigured", new object[1] { membershipProviderName }));
		}
		return membershipProvider;
	}

	private RoleProvider GetRoleProvider(UserNameSecurityToken userToken, SPFormOperation operationType)
	{
		RoleProvider result = null;
		string logMessagePrefixForOperationType = GetLogMessagePrefixForOperationType(operationType);
		string roleProviderName = GetRoleProviderName(userToken, logMessagePrefixForOperationType);
		if (roleProviderName != null && (result = Roles.Providers[roleProviderName]) == null)
		{
			SPUserUtility.ReportMissingProvider(roleProviderName, true);
			throw new ArgumentException(SPResource.GetString("RoleManagerNotConfigured", new object[1] { roleProviderName }));
		}
		return result;
	}

	private Exception CreateFailureException()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		Exception ex = null;
		return new FaultException<FailedAuthenticationException>(new FailedAuthenticationException(SPResource.GetString("UserSecurityTokenUsernamePasswordValidateFailed", new object[0])), SPResource.GetString("UserSecurityTokenUsernamePasswordValidateFailed", new object[0]), new FaultCode("FailedToValidateUserNamePassword"));
	}

	private string GetLogMessagePrefixForOperationType(SPFormOperation operationType)
	{
		string text = null;
		switch (operationType)
		{
		case SPFormOperation.SignIn:
			return "Token Handler: Claims Forms Sign-In: ";
		case SPFormOperation.Rebuild:
			return "Token Handler: Claims Forms Rebuild: ";
		default:
			ULS.SendTraceTag(1431051u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Token Handler: Unkown operation type found. Type: '{0}'.", new object[1] { operationType });
			throw new ArgumentException(SPResource.GetString("ArgumentEnumUnsupportedValue", new object[0]), "operationType");
		}
	}

	private bool IsSignInRequest(UserNameSecurityToken userToken)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19278033u), Category, "userToken", userToken);
		bool flag = false;
		if (string.IsNullOrWhiteSpace(userToken.Password))
		{
			return true;
		}
		return false;
	}

	private void SetupUserValidationType(UserNameSecurityToken userToken, MembershipProvider membershipProvider, out SPClaim userNameClaim, out SPClaim userKeyClaim, out string userNameSuffix, out SPFormOperation operationType, out DateTime? incomingValidFromTimeUtc)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501516u), Category, "userToken", userToken);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501517u), Category, "membershipProvider", membershipProvider);
		userNameClaim = null;
		userKeyClaim = null;
		userNameSuffix = null;
		incomingValidFromTimeUtc = null;
		operationType = SPFormOperation.SignIn;
		ISPSessionSecurityTokenCookieValue resultCookie = SPClaimsUtility.GetCookieValueHandler();
		if (resultCookie == null)
		{
			ULS.SendTraceTag(914565u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Token Handler: Failed to get cookie value handler object so rejecting the request because we can't process it.");
			throw CreateFailureException();
		}
		if (string.IsNullOrEmpty(userToken.Password))
		{
			ULS.SendTraceTag(18985804u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "SetupUserValidationType: Password not set. Defaulting to sign-in operation. Username: <name>{0}</name>.", new object[1] { userToken.UserName ?? "Null" });
			string text = SPUtility.FormatAccountName(membershipProvider.Name, userToken.UserName);
			userNameClaim = SPFormsClaimProvider.CreateMembershipClaim(text);
			operationType = SPFormOperation.SignIn;
		}
		else if (IsSignInRequest(userToken))
		{
			ULS.SendTraceTag(19278034u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "SetupUserValidationType: Sign-in operation. Username: <name>{0}</name>.", new object[1] { userToken.UserName ?? "Null" });
			string text2 = SPUtility.FormatAccountName(membershipProvider.Name, userToken.UserName);
			userNameClaim = SPFormsClaimProvider.CreateMembershipClaim(text2);
			operationType = SPFormOperation.SignIn;
		}
		else if (InitializeAndValidateCookieValueFromToken(userToken, out resultCookie))
		{
			operationType = SPFormOperation.Rebuild;
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			userNameSuffix = userToken.UserName;
			userNameClaim = local.DecodeClaimFromFormsSuffix(userToken.UserName);
			userKeyClaim = SPClaimProviderManager.GetProviderUserKeyClaim(userNameClaim);
			string b = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(userKeyClaim.ClaimType, userKeyClaim.Value, userKeyClaim.ValueType, userKeyClaim.OriginalIssuer);
			if (!string.Equals(resultCookie.UserKey, b, StringComparison.OrdinalIgnoreCase))
			{
				string logMessagePrefixForOperationType = GetLogMessagePrefixForOperationType(operationType);
				ULS.SendTraceTag(914566u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, logMessagePrefixForOperationType + "User keys failed to match for user '{0}' so rejecting the request as invalid.", new object[1] { userToken.UserName });
				throw CreateFailureException();
			}
			incomingValidFromTimeUtc = resultCookie.AuthenticationValidFromUtc;
			ULS.SendTraceTag(6113417u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "SetupUserValidationType: Incoming cookie authentication valid-from time. User: '{0}' Cookie time: '{1}', OperationType: '{2}'.", new object[3]
			{
				userToken.UserName ?? "Null",
				incomingValidFromTimeUtc.HasValue ? incomingValidFromTimeUtc.Value.ToString() : "No value",
				operationType
			});
		}
		else
		{
			ULS.SendTraceTag(18695385u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "SetupUserValidationType: Cookie validation failed. Defaulting to sign-in operation. Username: <name>'{0}'</name>.", new object[1] { userToken.UserName ?? "Null" });
			string text3 = SPUtility.FormatAccountName(membershipProvider.Name, userToken.UserName);
			userNameClaim = SPFormsClaimProvider.CreateMembershipClaim(text3);
			operationType = SPFormOperation.SignIn;
		}
	}

	private bool InitializeAndValidateCookieValueFromToken(UserNameSecurityToken userToken, out ISPSessionSecurityTokenCookieValue resultCookie)
	{
		bool result = false;
		resultCookie = null;
		if (userToken == null)
		{
			ULS.SendTraceTag(18712586u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "ValidateOriginalCookie: Received null userToken.");
		}
		else if (!SPSessionSecurityTokenCookieValue.CreateAndValidateCookieValue(userToken.Password, out resultCookie))
		{
			ULS.SendTraceTag(18712587u, (ULSCatBase)(object)Category, (ULSTraceLevel)20, "ValidateOriginalCookie: Cookie string is corrupt/invalid/expired.");
		}
		else if (!string.Equals(resultCookie.UserName, userToken.UserName, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(18712588u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "ValidateOriginalCookie: Inconsistent cookie, username does not match. Token username: <name>{0}</name>. Cookie username: <name>{1}</name>.", new object[2] { userToken.UserName, resultCookie.UserName });
		}
		else
		{
			ULS.SendTraceTag(18712589u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "ValidateOriginalCookie: Success.");
			result = true;
		}
		return result;
	}

	private void ValidateUserStatus(SPFormOperation operationType, MembershipProvider provider, string userName)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501518u), Category, "provider", provider);
		SPArgumentHelper.LogAndThrowOnEmpty(TaggingUtilities.ReserveTag(19501519u), Category, "userName", userName);
		bool flag = false;
		string text = string.Empty;
		string empty = string.Empty;
		ULSTraceLevel val = (ULSTraceLevel)50;
		try
		{
			text = GetLogMessagePrefixForOperationType(operationType);
			MembershipUser user = provider.GetUser(userName, userIsOnline: false);
			if (user == null)
			{
				flag = true;
				empty = string.Format(CultureInfo.InvariantCulture, "Membership Provider '{0}' validation of user '{1}' failed. User not found.", new object[2] { provider.Name, userName });
			}
			else if (!user.IsApproved)
			{
				flag = true;
				empty = string.Format(CultureInfo.InvariantCulture, "Membership Provider '{0}' validation of user '{1}' failed. User is not approved.", new object[2] { provider.Name, userName });
			}
			else if (user.IsLockedOut)
			{
				flag = true;
				empty = string.Format(CultureInfo.InvariantCulture, "Membership Provider '{0}' validation of user '{1}' failed. User is locked out.", new object[2] { provider.Name, userName });
			}
			else
			{
				flag = false;
				val = (ULSTraceLevel)100;
				empty = string.Format(CultureInfo.InvariantCulture, "Membership Provider '{0}' validation of user '{1}' succeeded.", new object[2] { provider.Name, userName });
			}
		}
		catch (Exception ex)
		{
			flag = true;
			empty = string.Format(CultureInfo.InvariantCulture, "Membership Provider '{0}' validation for user '{1}' failed genereating an exception. Exception: '{2}'.", new object[3]
			{
				provider.Name,
				userName,
				ex.ToString()
			});
			val = (ULSTraceLevel)10;
		}
		ULS.SendTraceTag(1431052u, (ULSCatBase)(object)Category, val, text + empty);
		if (flag)
		{
			throw CreateFailureException();
		}
	}

	private bool CallValidateUser(SPFormOperation operationType, MembershipProvider provider, string userName, string password, List<Claim> claims)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501520u), Category, "provider", provider);
		SPArgumentHelper.LogAndThrowOnEmpty(TaggingUtilities.ReserveTag(19501521u), Category, "userName", userName);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501522u), Category, "password", password);
		bool flag = false;
		string logMessagePrefixForOperationType = GetLogMessagePrefixForOperationType(operationType);
		IMembershipProviderEnhancedValidateUserMethod val = (IMembershipProviderEnhancedValidateUserMethod)(object)((provider is IMembershipProviderEnhancedValidateUserMethod) ? provider : null);
		if (val != null)
		{
			MembershipUser membershipUser = null;
			Hashtable hashtable = new Hashtable();
			flag = val.ValidateUser(userName, password, ref membershipUser, hashtable);
			if (!flag)
			{
				ULS.SendTraceTag(6157121u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, logMessagePrefixForOperationType + "Enhanced username-password check for user failed. MembershipProvider: '{0}', UserName: <name>'{1}'</name>.", new object[2] { provider.Name, userName });
			}
			else
			{
				ULS.SendTraceTag(6157122u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, logMessagePrefixForOperationType + "Enhanced username-password check for user succeeded. MembershipProvider: '{0}', UserName: <name>'{1}'</name>.", new object[2] { provider.Name, userName });
			}
			AddDateTimeClaimFromProperties(SPClaimTypes.AuthenticationInstantUtc, operationType, hashtable, claims);
		}
		else
		{
			flag = provider.ValidateUser(userName, password);
		}
		return flag;
	}

	private void ValidateUsernamePassword(SPFormOperation operationType, MembershipProvider provider, string userName, string password, List<Claim> claims)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501523u), Category, "provider", provider);
		SPArgumentHelper.LogAndThrowOnEmpty(TaggingUtilities.ReserveTag(19501524u), Category, "userName", userName);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501525u), Category, "password", password);
		bool flag = true;
		string text = string.Empty;
		try
		{
			bool flag2 = false;
			text = GetLogMessagePrefixForOperationType(operationType);
			if (!CallValidateUser(operationType, provider, userName, password, claims))
			{
				flag = true;
				ULS.SendTraceTag(898062u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, text + "Membership Provider '{0}' username-password check for user '{1}' failed.", new object[2] { provider.Name, userName });
			}
			else
			{
				flag = false;
				ULS.SendTraceTag(1431053u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, text + "Membership Provider '{0}' username-password check for user '{1}' succeeded.", new object[2] { provider.Name, userName });
			}
		}
		catch (Exception ex)
		{
			flag = true;
			ULS.SendTraceTag(898063u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, text + "Membership Provider '{0}' username-password check for user '{1}' generated exception. Exception: '{2}'.", new object[3]
			{
				(provider == null) ? string.Empty : provider.Name,
				userName,
				ex.ToString()
			});
		}
		if (flag)
		{
			throw CreateFailureException();
		}
	}

	private void AddClaimsForRolesIfNeeded(SPFormOperation operationType, UserNameSecurityToken userToken, string userName, List<Claim> claims)
	{
		bool flag = true;
		string logMessagePrefixForOperationType = GetLogMessagePrefixForOperationType(operationType);
		if (flag)
		{
			AddClaimsForRoles(operationType, userToken, userName, claims);
		}
		else
		{
			ULS.SendTraceTag(18424598u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, logMessagePrefixForOperationType + "Not adding role claims.");
		}
	}

	private void AddClaimsForRoles(SPFormOperation operationType, UserNameSecurityToken userToken, string userName, List<Claim> claims)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501526u), Category, "userToken", userToken);
		SPArgumentHelper.LogAndThrowOnEmpty(TaggingUtilities.ReserveTag(19501527u), Category, "userName", userName);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501528u), Category, "claims", claims);
		string text = null;
		RoleProvider roleProvider = null;
		try
		{
			text = GetLogMessagePrefixForOperationType(operationType);
			roleProvider = GetRoleProvider(userToken, operationType);
			if (roleProvider == null)
			{
				return;
			}
			string[] rolesForUser = roleProvider.GetRolesForUser(userName);
			if (rolesForUser != null && rolesForUser.Length != 0)
			{
				ULS.SendTraceTag(1431054u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, text + "Role Provider '{0}' adding '{1}' role based claims for user '{1}'.", new object[3] { roleProvider.Name, rolesForUser.Length, userName });
				Claim val = null;
				string[] array = rolesForUser;
				foreach (string text2 in array)
				{
					val = new Claim(SPClaimTypes.Role, text2, SPClaimValueTypes.String, (string)null, (string)null);
					claims.Add(val);
					ULS.SendTraceTag(1431055u, (ULSCatBase)(object)Category, (ULSTraceLevel)200, text + "Role Provider '{0}' adding role '{1}' as claims for user '{2}'.", new object[3] { roleProvider.Name, text2, userName });
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1431056u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, text + "Role Provider '{0}' adding role based claims for user '{1}' generated exception. Exception: '{2}'.", new object[3]
			{
				(roleProvider == null) ? string.Empty : roleProvider.Name,
				userName,
				ex.ToString()
			});
		}
	}

	private void AddDateTimeClaimFromProperties(string claimType, SPFormOperation operationType, Hashtable properties, List<Claim> claims)
	{
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(20992772u), Category, "claimType", claimType);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20992773u), Category, "properties", properties);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20992774u), Category, "claims", claims);
		if (operationType != SPFormOperation.SignIn)
		{
			ULS.SendTraceTag(20992775u, (ULSCatBase)(object)Category, (ULSTraceLevel)15, "AddClaimFromProperties called for non sign-in request. ClaimType: '{0}'. OperationType: '{1}'.", new object[2] { claimType, operationType });
		}
		if (!properties.ContainsKey(claimType))
		{
			ULS.SendTraceTag(20992776u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "AddClaimFromProperties: No claim on request with that claim type. ClaimType: '{0}'.", new object[1] { claimType });
			return;
		}
		if (properties[claimType] == null)
		{
			ULS.SendTraceTag(20992777u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "AddClaimFromProperties: Item is null. ClaimType: '{0}'.", new object[1] { claimType });
			return;
		}
		if (!(properties[claimType] is DateTime))
		{
			ULS.SendTraceTag(20992778u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "AddClaimFromProperties: Item is not datetime. ClaimType: '{0}'.", new object[1] { claimType });
			return;
		}
		try
		{
			DateTime dateTime = (DateTime)properties[claimType];
			ULS.SendTraceTag(20992779u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "AddClaimFromProperties: Found valid datetime claim so adding claim. ClaimType: '{0}', ClaimValue(UTC): '{1}'.", new object[2]
			{
				claimType,
				SPUtility.GetDateTimeString(dateTime)
			});
			Claim item = new Claim(claimType, dateTime.ToFileTimeUtc().ToString(CultureInfo.InvariantCulture), SPClaimValueTypes.Integer);
			claims.Add(item);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20992780u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "AddClaimFromProperties: Encountered exception while trying to add claim. Ex: '{0}'. ClaimType: '{1}'.", new object[2]
			{
				ex.ToString(),
				claimType
			});
		}
	}

	private static void AddStringClaimFromProperties(string claimType, Hashtable properties, List<Claim> claims)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(22095692u), Category, "claimType", claimType);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22095693u), Category, "properties", properties);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22095694u), Category, "claims", claims);
		if (!properties.ContainsKey(claimType))
		{
			ULS.SendTraceTag(22095695u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "AddClaimFromProperties: No claim on request with that claim type. ClaimType: '{0}'.", new object[1] { claimType });
			return;
		}
		if (properties[claimType] == null)
		{
			ULS.SendTraceTag(22095696u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "AddClaimFromProperties: Item is null. ClaimType: '{0}'.", new object[1] { claimType });
			return;
		}
		try
		{
			string text = properties[claimType].ToString();
			ULS.SendTraceTag(22095697u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "AddClaimFromProperties: Found valid claim. ClaimType: '{0}', Value: '{1}'.", new object[2] { claimType, text });
			Claim item = new Claim(claimType, text, SPClaimValueTypes.String);
			claims.Add(item);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22095698u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "AddClaimFromProperties: Encountered exception while trying to add claim. Ex: '{0}'. ClaimType: '{1}'.", new object[2]
			{
				ex.ToString(),
				claimType
			});
		}
	}

	private void AddFormOperationClaim(SPFormOperation operationType, List<Claim> claims)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(7702687u), Category, "claims", claims);
		ULS.SendTraceTag(7702688u, (ULSCatBase)(object)Category, (ULSTraceLevel)200, "Adding form operation claim. Type: '{0}'.", new object[1] { operationType });
		Claim item = new Claim(SPClaimTypes.SPFormOperation, operationType.ToString(), SPClaimValueTypes.String);
		claims.Add(item);
	}

	private void AddIncomingValidFromTimeClaim(SPFormOperation operationType, DateTime? incomingValidFromTimeUtc, List<Claim> claims)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501531u), Category, "claims", claims);
		if (operationType == SPFormOperation.SignIn)
		{
			ULS.SendTraceTag(6113418u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "AddIncomingValidFromTimeClaim: This is a sign in request. Not adding this claim because we will get a new value from the token.");
			return;
		}
		if (!incomingValidFromTimeUtc.HasValue || incomingValidFromTimeUtc.Value == DateTime.MinValue)
		{
			ULS.SendTraceTag(6113419u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "AddIncomingValidFromTimeClaim: No or invalid valid-from time on the incoming cookie. Not adding this claim.");
			return;
		}
		try
		{
			ULS.SendTraceTag(6113420u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "AddIncomingValidFromTimeClaim: Incoming cookie has an authentication valid-from time. Adding claim. Time (UTC): '{0}'.", new object[1] { incomingValidFromTimeUtc.Value.ToString() });
			Claim item = new Claim(SPClaimTypes.CookieAuthenticationValidFromUtc, incomingValidFromTimeUtc.Value.ToUniversalTime().ToFileTimeUtc().ToString(CultureInfo.InvariantCulture), SPClaimValueTypes.Integer);
			claims.Add(item);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18905232u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "AddIncomingValidFromTimeClaim: Exception encountered while adding claim. Ex: '{0}'.", new object[1] { ex.ToString() });
		}
	}

	private void AddNameClaims(SPFormOperation operationType, SPClaim userLogonNameClaim, string userNameSuffix, List<Claim> claims)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		Claim val = null;
		if (true)
		{
			val = new Claim(ClaimTypes.Name, userLogonNameClaim.Value, SPClaimValueTypes.String, (string)null, (string)null);
			claims.Add(val);
			val = new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", userLogonNameClaim.Value, SPClaimValueTypes.String, (string)null, (string)null);
			claims.Add(val);
		}
	}

	public override ClaimsIdentityCollection ValidateToken(SecurityToken token)
	{
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected O, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501532u), Category, "token", token);
		if (!(token is UserNameSecurityToken userNameSecurityToken))
		{
			ULS.SendTraceTag(19501533u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is not a UserNameSecurityToken object.");
			throw new ArgumentException(SPResource.GetString("SecurityTokenIsInvalidType", new object[2]
			{
				token.GetType().ToString(),
				"UserNameSecurityToken"
			}));
		}
		SPClaim userNameClaim = null;
		SPClaim userKeyClaim = null;
		string userNameSuffix = null;
		DateTime? incomingValidFromTimeUtc = null;
		List<Claim> list = new List<Claim>();
		MembershipProvider membershipProvider = GetMembershipProvider(userNameSecurityToken);
		SetupUserValidationType(userNameSecurityToken, membershipProvider, out userNameClaim, out userKeyClaim, out userNameSuffix, out var operationType, out incomingValidFromTimeUtc);
		if (operationType == SPFormOperation.SignIn)
		{
			ValidateUsernamePassword(operationType, membershipProvider, userNameClaim.Value, userNameSecurityToken.Password, list);
		}
		else
		{
			if (SPFormOperation.Rebuild != operationType)
			{
				ULS.SendTraceTag(1431057u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Token Handler: Unkown operation type '{0}' found.", new object[1] { operationType });
				throw CreateFailureException();
			}
			ValidateUserStatus(operationType, membershipProvider, userNameClaim.Value);
		}
		Claim val = null;
		AddClaimsForRolesIfNeeded(operationType, userNameSecurityToken, userNameClaim.Value, list);
		AddFormOperationClaim(operationType, list);
		AddIncomingValidFromTimeClaim(operationType, incomingValidFromTimeUtc, list);
		AddNameClaims(operationType, userNameClaim, userNameSuffix, list);
		if (userKeyClaim == null)
		{
			userKeyClaim = SPClaimProviderManager.GetProviderUserKeyClaim(userNameClaim);
		}
		val = new Claim(userKeyClaim.ClaimType, userKeyClaim.Value, userKeyClaim.ValueType, (string)null, (string)null);
		list.Add(val);
		IClaimsIdentity val2 = (IClaimsIdentity)new ClaimsIdentity((IEnumerable<Claim>)list, "Forms");
		return new ClaimsIdentityCollection((IEnumerable<IClaimsIdentity>)(object)new IClaimsIdentity[1] { val2 });
	}

	public static UserNameSecurityToken CreateSecurityToken(string membershipProviderName, string username, string password)
	{
		return CreateSecurityToken(membershipProviderName, null, username, password);
	}

	public static UserNameSecurityToken CreateSecurityToken(string membershipProviderName, string roleProviderName, string username, string password)
	{
		SPArgumentHelper.LogAndThrowOnEmpty(TaggingUtilities.ReserveTag(19501534u), Category, "membershipProviderName", membershipProviderName);
		UserNameSecurityToken userNameSecurityToken = null;
		return new UserNameSecurityToken(username, password, SPUtility.FormatAccountName(membershipProviderName, roleProviderName));
	}

	private static string GetMembershipProviderName(UserNameSecurityToken token, string logPrefix)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501535u), Category, "token", token);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501536u), Category, "logPrefix", logPrefix);
		SPArgumentHelper.LogAndThrowOnEmpty(TaggingUtilities.ReserveTag(19501537u), Category, "token.Id", token.Id);
		int num = token.Id.IndexOf(':');
		string text = ((-1 != num) ? token.Id.Substring(0, num) : token.Id);
		ULS.SendTraceTag(898064u, (ULSCatBase)(object)Category, (ULSTraceLevel)200, logPrefix + "Using membership provider. Name: '{0}'.", new object[1] { text });
		return text;
	}

	private static string GetRoleProviderName(UserNameSecurityToken token, string logPrefix)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501538u), Category, "token", token);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501539u), Category, "logPrefix", logPrefix);
		SPArgumentHelper.LogAndThrowOnEmpty(TaggingUtilities.ReserveTag(19501568u), Category, "token.Id", token.Id);
		string text = null;
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		if (-1 == (num = token.Id.IndexOf(':')))
		{
			text = null;
			ULS.SendTraceTag(898065u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, logPrefix + "Not using a role provider because we could not find first separator.");
		}
		else if (num == token.Id.Length - 1)
		{
			text = null;
			ULS.SendTraceTag(898066u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, logPrefix + "Not using a role provider because first separator ends string.");
		}
		else if (-1 == (num2 = token.Id.IndexOf(':', num + 1)))
		{
			text = token.Id.Substring(num + 1);
			ULS.SendTraceTag(898067u, (ULSCatBase)(object)Category, (ULSTraceLevel)200, logPrefix + "Using role provider. Name: '{0}'.", new object[1] { text });
		}
		else if (0 < (num3 = num2 - num - 1))
		{
			text = token.Id.Substring(num + 1, num3);
			ULS.SendTraceTag(898068u, (ULSCatBase)(object)Category, (ULSTraceLevel)200, logPrefix + "Using role provider.  Name: '{0}'.", new object[1] { text });
		}
		else
		{
			text = null;
			ULS.SendTraceTag(898069u, (ULSCatBase)(object)Category, (ULSTraceLevel)200, logPrefix + "Not using a role provider.");
		}
		return text;
	}

	internal static string GetMembershipProviderName(UserNameSecurityToken token)
	{
		return GetMembershipProviderName(token, string.Empty);
	}

	internal static string GetRoleProviderName(UserNameSecurityToken token)
	{
		return GetRoleProviderName(token, string.Empty);
	}

	internal static bool GetIsPersisted(UserNameSecurityToken token)
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501569u), Category, "token", token);
		SPArgumentHelper.LogAndThrowOnEmpty(TaggingUtilities.ReserveTag(19501570u), Category, "token.Id", token.Id);
		bool flag = false;
		int num = -1;
		int num2 = -1;
		if (-1 == (num = token.Id.IndexOf(':')))
		{
			flag = false;
			ULS.SendTraceTag(898070u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "No persisted flag because we could not find first separator.");
		}
		else if (num == token.Id.Length - 1)
		{
			flag = false;
			ULS.SendTraceTag(898071u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "No persisted flag because first separator ends string.");
		}
		else if (-1 == (num2 = token.Id.IndexOf(':', num + 1)))
		{
			flag = false;
			ULS.SendTraceTag(898072u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "No persisted flag because we could not find second separator.");
		}
		else if (num2 == token.Id.Length - 1)
		{
			flag = false;
			ULS.SendTraceTag(898073u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "No persisted flag because second separator ends string.");
		}
		else
		{
			bool flag2 = false;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenUseOptionInFormsToken))
			{
				SPFormsAuthenticationOption? optionFromTokenId = GetOptionFromTokenId(token);
				if (!optionFromTokenId.HasValue)
				{
					ULS.SendTraceTag(18424599u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Could not obtain forms authentication option for checking persistence.");
					flag2 = false;
				}
				else
				{
					flag = ((Enum)optionFromTokenId.Value).HasFlag((Enum)(object)(SPFormsAuthenticationOption)1);
					ULS.SendTraceTag(18424600u, (ULSCatBase)(object)Category, (ULSTraceLevel)200, "Persisted flag is '{0}'.", new object[1] { flag.ToString() });
					flag2 = true;
				}
			}
			if (!flag2)
			{
				string text = token.Id.Substring(num2 + 1);
				try
				{
					flag = Convert.ToBoolean(text, CultureInfo.InvariantCulture);
					ULS.SendTraceTag(898074u, (ULSCatBase)(object)Category, (ULSTraceLevel)200, "Persisted flag is '{0}'.", new object[1] { flag ? bool.TrueString : bool.FalseString });
				}
				catch (FormatException)
				{
					flag = false;
					ULS.SendTraceTag(898075u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "No persisted flag because we could not convert '{0}' to boolean.", new object[1] { text });
				}
			}
		}
		return flag;
	}

	private static SPFormsAuthenticationOption? GetOptionFromTokenId(UserNameSecurityToken token)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18424601u), Category, "token", token);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18424602u), Category, "token.Id", token.Id);
		SPFormsAuthenticationOption? val = null;
		int num = token.Id.IndexOf(":", StringComparison.OrdinalIgnoreCase);
		int num2 = token.Id.IndexOf(":", num + 1, StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			val = null;
			ULS.SendTraceTag(18424604u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Could not find the first separator in the token ID.");
		}
		else if (num == token.Id.Length - 1)
		{
			val = null;
			ULS.SendTraceTag(18424605u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The first separator in the token ID ends the string.");
		}
		else if (num2 == -1)
		{
			val = null;
			ULS.SendTraceTag(18424606u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Could not find the second separator in the token ID.");
		}
		else if (num2 == token.Id.Length - 1)
		{
			val = null;
			ULS.SendTraceTag(18424607u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The second separator in the token ID ends the string.");
		}
		else
		{
			string text = token.Id.Substring(num2 + 1);
			try
			{
				int num3 = Convert.ToInt32(text, CultureInfo.InvariantCulture);
				return (SPFormsAuthenticationOption)num3;
			}
			catch (Exception)
			{
				ULS.SendTraceTag(18424608u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Could not convert value into a forms authentication option. Value: '{0}'.", new object[1] { text });
				val = null;
			}
		}
		return val;
	}
}
