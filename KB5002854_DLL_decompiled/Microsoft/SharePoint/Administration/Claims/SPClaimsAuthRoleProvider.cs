using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using System.Web;
using System.Web.Security;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration.Claims;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPClaimsAuthRoleProvider : RoleProvider
{
	private string m_Name = string.Empty;

	private static readonly Guid s_SkipUnencodableClaims = new Guid("5CBF3286-F618-4A2E-BEE0-C0E00DB21A4C");

	public override string Name => m_Name;

	public override string ApplicationName
	{
		get
		{
			return m_Name;
		}
		set
		{
			m_Name = value;
		}
	}

	public override void Initialize(string name, NameValueCollection config)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		m_Name = name;
	}

	public override bool RoleExists(string roleName)
	{
		throw new NotImplementedException();
	}

	public override string[] GetRolesForUser(string username)
	{
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val == null)
		{
			IIdentity currentUserIdentity = SPUtilityInternal.CurrentUserIdentity;
			val = (IClaimsIdentity)((currentUserIdentity is IClaimsIdentity) ? currentUserIdentity : null);
		}
		if (val != null && !((IIdentity)val).Name.Equals(username, StringComparison.OrdinalIgnoreCase))
		{
			val = null;
		}
		if (val != null)
		{
			return GetRolesForUser(val);
		}
		return GetRolesForUserBestEffort(username);
	}

	internal static string[] GetRolesForUserBestEffort(string username)
	{
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Expected O, but got Unknown
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Expected O, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Expected O, but got Unknown
		List<string> result = new List<string>();
		result.Add(username);
		SPClaim entity = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(username);
		Uri uri = null;
		if (SPClaimsOperationContext.Current != null)
		{
			uri = SPClaimsOperationContext.Current.Uri;
		}
		else if (HttpContext.Current != null)
		{
			uri = SPAlternateUrl.ContextUri;
		}
		List<Claim> list = new List<Claim>();
		try
		{
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(entity.OriginalIssuer);
			switch (issuerType)
			{
			case SPOriginalIssuerType.Windows:
			{
				string strDomain;
				string strUserName;
				string strPassword;
				PrincipalContext principalContext = GetPrincipalContextForUserName(entity.Value, out strDomain, out strUserName, out strPassword);
				try
				{
					SecurityIdentifier userSecurityIdentifier = null;
					if (!string.IsNullOrEmpty(strDomain) && !string.IsNullOrEmpty(strUserName) && !string.IsNullOrEmpty(strPassword) && SPAdvApi32.UnsafeNativeMethods.LogonUser(strUserName, strDomain, strPassword, SPAdvApi32.LogonType.LOGON32_LOGON_NEW_CREDENTIALS, SPAdvApi32.LogonProvider.LOGON32_PROVIDER_DEFAULT, out var phToken))
					{
						try
						{
							using WindowsIdentity windowsIdentity = new WindowsIdentity(phToken.DangerousGetHandle());
							using (windowsIdentity.Impersonate())
							{
								if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenImprovedGetRolesForUserBestEffort))
								{
									GetTokenGroupsForUser(principalContext, entity, result);
								}
								else
								{
									UserPrincipal userPrincipal = null;
									try
									{
										userPrincipal = UserPrincipal.FindByIdentity(principalContext, entity.Value);
									}
									catch
									{
										userPrincipal = null;
									}
									if (userPrincipal != null)
									{
										userSecurityIdentifier = userPrincipal.Sid;
										foreach (Principal authorizationGroup in userPrincipal.GetAuthorizationGroups())
										{
											result.Add(SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(SPClaimTypes.GroupSid, authorizationGroup.Sid.Value, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Windows)));
										}
									}
								}
							}
						}
						catch
						{
							throw;
						}
						finally
						{
							phToken.Dispose();
						}
					}
					else
					{
						SecurityContext.RunAsProcess(delegate
						{
							if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenImprovedGetRolesForUserBestEffort))
							{
								GetTokenGroupsForUser(principalContext, entity, result);
							}
							else
							{
								UserPrincipal userPrincipal2 = null;
								try
								{
									userPrincipal2 = UserPrincipal.FindByIdentity(principalContext, entity.Value);
								}
								catch
								{
									userPrincipal2 = null;
								}
								if (userPrincipal2 != null)
								{
									userSecurityIdentifier = userPrincipal2.Sid;
									foreach (Principal authorizationGroup2 in userPrincipal2.GetAuthorizationGroups())
									{
										result.Add(SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(SPClaimTypes.GroupSid, authorizationGroup2.Sid.Value, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Windows)));
									}
								}
							}
						});
					}
					if (userSecurityIdentifier != null)
					{
						list.Add(new Claim(SPClaimTypes.PrimarySid, userSecurityIdentifier.ToString(), SPClaimValueTypes.String, entity.OriginalIssuer));
					}
				}
				finally
				{
					if (principalContext != null)
					{
						((IDisposable)principalContext).Dispose();
					}
				}
				break;
			}
			case SPOriginalIssuerType.Forms:
			{
				RoleProvider roleProvider = null;
				foreach (RoleProvider provider in Roles.Providers)
				{
					if (!(provider is SPClaimsAuthRoleProvider))
					{
						roleProvider = provider;
						break;
					}
				}
				if (roleProvider == null)
				{
					break;
				}
				string roles = null;
				SPSecurity.GetRolesForUser(roleProvider.Name, entity.Value, out var _, out roles);
				if (roles != null)
				{
					string[] array = roles.Split(',');
					foreach (string text in array)
					{
						result.Add(SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(SPClaimTypes.Role, text.Substring(roleProvider.Name.Length + 1), SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, roleProvider.Name)));
					}
				}
				else
				{
					ULS.SendTraceTag(3470754u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "GetRolesForUser returned null for role provider '{0}' and username '{1}'.", roleProvider.Name, entity.Value);
				}
				break;
			}
			default:
				ULS.SendTraceTag(1698195255u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimsAuthRoleProvider.GetRolesForUserBestEffort() encountered a username '{0}' with unsupported original issuer type '{1}'.", username, issuerType);
				throw new InvalidOperationException();
			case SPOriginalIssuerType.TrustedProvider:
				break;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731685688u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimsAuthRoleProvider.GetRolesForUserBestEffort() failed to load groups for '{0}': {1}.", username, ex);
		}
		Claim logonIdentityClaim = new Claim(entity.ClaimType, entity.Value, entity.ValueType, "SharePoint", entity.OriginalIssuer);
		List<Claim> list2 = null;
		SPClaim sharePointIdentityClaim;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAnonymousUsesSid))
		{
			ClaimsIdentity inputIdentity = new ClaimsIdentity((IEnumerable<Claim>)list);
			list2 = SPSecurityTokenServiceManager.EnsureSharePointLogonRequestClaims(logonIdentityClaim, (IClaimsIdentity)(object)inputIdentity, out sharePointIdentityClaim);
		}
		else
		{
			list2 = SPSecurityTokenServiceManager.EnsureSharePointLogonRequestClaims(logonIdentityClaim, out sharePointIdentityClaim);
		}
		try
		{
			foreach (Claim item in list2)
			{
				string text2 = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(item.ClaimType, item.Value, item.ValueType, item.OriginalIssuer);
				if (text2 != null)
				{
					result.Add(text2);
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1717776497u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimsAuthRoleProvider.GetRolesForUser(\"{0}\") encountered an error: {1}.", username, ex2);
		}
		if (uri != null)
		{
			foreach (SPClaimProvider item2 in SPClaimProviderManager.Local.GetClaimProvidersForContext(uri))
			{
				if (!item2.SupportsEntityInformation)
				{
					continue;
				}
				SPClaim[] claimsForEntity = item2.GetClaimsForEntity(uri, entity);
				if (SPKillSwitch.IsActivated(s_SkipUnencodableClaims, "3/22/2018", "SPIN_Auth_SkipUnencodableClaims"))
				{
					try
					{
						SPClaim[] array2 = claimsForEntity;
						foreach (SPClaim sPClaim in array2)
						{
							string text3 = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(sPClaim.ClaimType, sPClaim.Value, sPClaim.ValueType, sPClaim.OriginalIssuer);
							if (text3 != null)
							{
								result.Add(text3);
							}
						}
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(1717776498u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimsAuthRoleProvider.GetRolesForUser(\"{0}\") encountered an error: {1}.", username, ex3);
					}
					continue;
				}
				try
				{
					SPClaim[] array3 = claimsForEntity;
					foreach (SPClaim sPClaim2 in array3)
					{
						try
						{
							string text4 = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(sPClaim2.ClaimType, sPClaim2.Value, sPClaim2.ValueType, sPClaim2.OriginalIssuer);
							if (text4 != null)
							{
								result.Add(text4);
							}
						}
						catch (Exception ex4)
						{
							ULS.SendTraceTag(36705294u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "GetRolesForUserBestEffort skips claim that could not be encoded or stored. User: '{0}', Claim: '{1}', Exception: '{2}'", username, sPClaim2.ToString(full: true), ex4);
						}
					}
				}
				catch (Exception ex5)
				{
					ULS.SendTraceTag(36705295u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "GetRolesForUserBestEffort fails. User: '{0}', Exception: {1}.", username, ex5);
				}
			}
		}
		return result.ToArray();
	}

	internal static bool TryGetRolesForPublishingCacheSuperReader(string userName, out string[] claims)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		bool result = false;
		claims = null;
		try
		{
			SPClaim claim = null;
			if (TryGetEntityClaimFromUsername(userName, out claim))
			{
				List<string> list = new List<string>();
				Claim logonIdentityClaim = new Claim(claim.ClaimType, claim.Value, claim.ValueType, "SharePoint", claim.OriginalIssuer);
				SPClaim sharePointIdentityClaim = null;
				List<Claim> list2 = SPSecurityTokenServiceManager.EnsureSharePointLogonRequestClaims(logonIdentityClaim, out sharePointIdentityClaim);
				foreach (Claim item in list2)
				{
					string text = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(item.ClaimType, item.Value, item.ValueType, item.OriginalIssuer);
					if (string.IsNullOrEmpty(text))
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "Failed to encode a claim. Username: '{0}', Type: '{1}', Value: '{2}', Value type: '{3}', Issuer: '{4}'.", userName, item.ClaimType, item.Value, item.ValueType, item.OriginalIssuer);
						ULS.SendTraceTag(17961422u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, text2);
						throw new InvalidOperationException(text2);
					}
					ULS.SendTraceTag(17961423u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Adding encoded claim. Value: '{0}'.", text);
					list.Add(text);
				}
				if (list.Count < 1)
				{
					ULS.SendTraceTag(17961424u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "No SharePoint login claims were generated. Username: '{0}'.", userName);
				}
				else
				{
					ULS.SendTraceTag(17961425u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Got SharePoint login claims. Username: '{0}', Count: '{1}'.", userName, list.Count.ToString(CultureInfo.InvariantCulture));
					list.Add(userName);
					claims = list.ToArray();
					result = true;
				}
			}
		}
		catch (Exception ex)
		{
			result = false;
			claims = null;
			ULS.SendTraceTag(17961426u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryGetRolesForPublishingCacheSuperReader failed. Username: '{0}', Exception: '{1}'.", userName ?? "Null", ex);
		}
		return result;
	}

	private static bool TryGetEntityClaimFromUsername(string username, out SPClaim claim)
	{
		bool result = false;
		claim = null;
		try
		{
			if (string.IsNullOrEmpty(username))
			{
				ULS.SendTraceTag(17961427u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Supplied 'username' is null or empty. Username: '{0}'.", username ?? "Null");
			}
			else if (!SPClaimUserUtility.IsClaimUserNameSuffix(username))
			{
				ULS.SendTraceTag(17961428u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Supplied 'username' is not a claim user name suffix. Username: '{0}'.", username);
			}
			else
			{
				claim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(username);
				result = true;
				ULS.SendTraceTag(17961429u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Got claim from username. Claim: '{0}'.", claim.ToString(full: true));
			}
		}
		catch (Exception ex)
		{
			result = false;
			claim = null;
			ULS.SendTraceTag(17961430u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryGetEntityClaimFromUsername failed. Username: '{0}', Exception: '{1}'.", username ?? "Null", ex);
		}
		return result;
	}

	private static void GetTokenGroupsForUser(PrincipalContext principalContext, SPClaim entity, List<string> result)
	{
		if (principalContext == null)
		{
			ULS.SendTraceTag(7684869u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() null argument: principalContext");
			throw new ArgumentNullException("principalContext");
		}
		if (entity == null)
		{
			ULS.SendTraceTag(7684870u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() null argument: entity");
			throw new ArgumentNullException("entity");
		}
		if (result == null)
		{
			ULS.SendTraceTag(7684871u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() null argument: result");
			throw new ArgumentNullException("result");
		}
		string text = "tokenGroups";
		try
		{
			ULS.SendTraceTag(7684872u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() attempting to retrieve UserPrinicpal from principalContext. User: {0}", entity.Value);
			using UserPrincipal userPrincipal = UserPrincipal.FindByIdentity(principalContext, System.DirectoryServices.AccountManagement.IdentityType.SamAccountName, entity.Value);
			if (userPrincipal == null)
			{
				ULS.SendTraceTag(7684873u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() Retrieve UserPrinicpal from principalContext for user {0}: Failure.", entity.Value);
				return;
			}
			ULS.SendTraceTag(7684874u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPCLaimsAuthRoleProvider.GetTokenGroupsForUser() Retrieve UserPrinicpal from principalContext for user {0}: Success.", entity.Value);
			if (!(userPrincipal.GetUnderlyingObject() is DirectoryEntry directoryEntry))
			{
				ULS.SendTraceTag(7684875u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() Retrieve DirectoryEntry from UserPrincipal for user {0}: Failure.", entity.Value);
				return;
			}
			ULS.SendTraceTag(7684876u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() Retrieve DirectoryEntry from UserPrincipal for user {0}: Success.", entity.Value);
			directoryEntry.RefreshCache(new string[1] { text });
			ULS.SendTraceTag(7684877u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() loaded {0} values for user {1}.", text, entity.Value);
			foreach (byte[] item in directoryEntry.Properties[text])
			{
				SecurityIdentifier securityIdentifier = new SecurityIdentifier(item, 0);
				try
				{
					IdentityReference identityReference = securityIdentifier.Translate(typeof(NTAccount));
					if (identityReference == null)
					{
						ULS.SendTraceTag(7684878u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser: Unable to obtain GroupPrincipal object for group. SID: '{0}'.", securityIdentifier.ToString());
						continue;
					}
					ULS.SendTraceTag(7684879u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser: Adding group '{0}' with SID '{1}'. ", identityReference.Value, securityIdentifier.ToString());
					result.Add(SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(SPClaimTypes.GroupSid, securityIdentifier.Value, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Windows)));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7684880u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() Exception trying to obtain GroupPrincipal object for group SID {0}. Exception: {1}", securityIdentifier.ToString(), ex);
				}
			}
		}
		catch (Exception ex2)
		{
			if (ex2 is MultipleMatchesException)
			{
				ULS.SendTraceTag(7684881u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Encountered a MultiplMatchesException while requesting a principal object. Exception: {0}", ex2);
				return;
			}
			ULS.SendTraceTag(7684882u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Exception encountered in GetTokenGroupsForUser(). Exception: {0}", ex2);
			throw;
		}
	}

	internal static string[] GetRolesForUser(IClaimsIdentity identity)
	{
		if (identity == null)
		{
			ULS.SendTraceTag(8206557u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The identity is null.");
			throw new ArgumentException();
		}
		List<string> list = new List<string>();
		string encodeClaimIntoFormsSuffix = null;
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseEnhancedGetRolesForUserCode))
		{
			foreach (Claim claim in identity.Claims)
			{
				if (SPClaimEncodingManager.IsClaimEncodable(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer))
				{
					encodeClaimIntoFormsSuffix = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
					if (encodeClaimIntoFormsSuffix != null)
					{
						list.Add(encodeClaimIntoFormsSuffix);
					}
				}
			}
		}
		else
		{
			using (new SPMonitoredScope("GetRolesForUser", TraceSeverity.Medium))
			{
				SPClaimEncodingManager local = SPClaimEncodingManager.Local;
				if (null == local)
				{
					ULS.SendTraceTag(19949252u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not acquire SPClaimEncodingManager.");
				}
				else
				{
					foreach (Claim claim2 in identity.Claims)
					{
						if (local.TryToEncodeClaimIntoFormsSuffix(claim2.ClaimType, claim2.Value, claim2.ValueType, claim2.OriginalIssuer, out encodeClaimIntoFormsSuffix) && encodeClaimIntoFormsSuffix != null)
						{
							list.Add(encodeClaimIntoFormsSuffix);
						}
					}
					ULS.SendTraceTag(8206558u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Got roles for identity. RoleCount: '{0}'.", list.Count);
				}
			}
		}
		return list.ToArray();
	}

	public override bool IsUserInRole(string username, string roleName)
	{
		username = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(username);
		roleName = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(roleName);
		return SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().IsUserInRole(username, roleName);
	}

	public override void CreateRole(string roleName)
	{
		roleName = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(roleName);
		SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().CreateRole(roleName);
	}

	public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
	{
		roleName = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(roleName);
		return SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().DeleteRole(roleName, throwOnPopulatedRole);
	}

	public override void AddUsersToRoles(string[] usernames, string[] roleNames)
	{
		usernames = SPClaimsAuthProviderUtility.GetPassthroughPrincipalNames(usernames);
		roleNames = SPClaimsAuthProviderUtility.GetPassthroughPrincipalNames(roleNames);
		SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().AddUsersToRoles(usernames, roleNames);
	}

	public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
	{
		usernames = SPClaimsAuthProviderUtility.GetPassthroughPrincipalNames(usernames);
		roleNames = SPClaimsAuthProviderUtility.GetPassthroughPrincipalNames(roleNames);
		SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().RemoveUsersFromRoles(usernames, roleNames);
	}

	public override string[] GetUsersInRole(string roleName)
	{
		roleName = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(roleName);
		return SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().GetUsersInRole(roleName);
	}

	public override string[] GetAllRoles()
	{
		return SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().GetAllRoles();
	}

	public override string[] FindUsersInRole(string roleName, string usernameToMatch)
	{
		roleName = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(roleName);
		usernameToMatch = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(usernameToMatch);
		return SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().FindUsersInRole(roleName, usernameToMatch);
	}

	private static PrincipalContext GetPrincipalContextForUserName(string username, out string strDomain, out string strUserName, out string strPassword)
	{
		PrincipalContext principalContext = null;
		strDomain = null;
		strUserName = null;
		strPassword = null;
		if (!string.IsNullOrEmpty(username))
		{
			string text = null;
			int num = username.IndexOf('\\');
			int num2 = username.IndexOf('@');
			text = ((-1 != num) ? username.Substring(0, num) : ((-1 == num2) ? null : ((num2 >= username.Length - 1) ? null : username.Substring(num2 + 1))));
			if (text != null)
			{
				strDomain = text;
				if (SPClaimsOperationContext.Current != null)
				{
					SPWebApplication webApplication = SPClaimsOperationContext.Current.GetWebApplication();
					if (webApplication != null)
					{
						SPActiveDirectoryDomain domainControllerToSearch = SPUserUtility.GetDomainControllerToSearch(webApplication, text);
						if (domainControllerToSearch != null && !string.IsNullOrEmpty(domainControllerToSearch.LoginName) && domainControllerToSearch.Password != null)
						{
							strUserName = domainControllerToSearch.LoginName;
							strPassword = SPSecureString.ToString(domainControllerToSearch.Password);
							principalContext = new PrincipalContext(ContextType.Domain, text, domainControllerToSearch.LoginName, strPassword);
						}
					}
				}
				if (principalContext == null)
				{
					principalContext = new PrincipalContext(ContextType.Domain, text);
				}
			}
			else
			{
				principalContext = new PrincipalContext(ContextType.Domain);
			}
		}
		else
		{
			principalContext = new PrincipalContext(ContextType.Domain);
		}
		return principalContext;
	}

	private bool IsDistributionListClaim(SPWeb web, SPClaim roleClaim)
	{
		bool flag = false;
		if (SPActiveDirectoryClaimProvider.IsDistributionListClaim(roleClaim))
		{
			flag = true;
		}
		else if (SPClaimTypes.Equals(SPClaimTypes.GroupSid, roleClaim.ClaimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, roleClaim.ValueType) && web != null && web.Site != null && null != web.Site.WebApplication && web.Site.WebApplication.UseClaimsAuthentication && web.Site.WebApplication.IisSettings != null && web.Site.WebApplication.IisSettings.Values != null)
		{
			string text = null;
			foreach (SPIisSettings value in web.Site.WebApplication.IisSettings.Values)
			{
				if (value.UseWindowsClaimsAuthenticationProvider && !string.IsNullOrEmpty(value.WindowsClaimsAuthenticationProvider.ClaimProviderName))
				{
					text = SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, value.WindowsClaimsAuthenticationProvider.ClaimProviderName);
					flag = SPOriginalIssuers.Equals(roleClaim.OriginalIssuer, text);
				}
				if (flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	private void GetUsersInActiveDirectoryObject(SPWeb web, string roleName, SPClaim roleClaim, int maxCount, out bool reachedMaxCount, List<SPPrincipalInfo> principals)
	{
		reachedMaxCount = false;
		if ((!SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(roleClaim) && !SPActiveDirectoryClaimProvider.IsDistributionListClaim(roleClaim)) || !SPUtility.ShouldUseSidResolver(null, web.Site.WebApplication))
		{
			return;
		}
		try
		{
			SPClaim sPClaim = null;
			List<SPPrincipalInfo> list = null;
			SecurityIdentifier sid = new SecurityIdentifier(roleClaim.Value);
			list = SPUserUtility.GetPrincipalsInSecurityGroup(web, sid, maxCount, out reachedMaxCount);
			foreach (SPPrincipalInfo item in list)
			{
				sPClaim = null;
				if (item.PrincipalType == SPPrincipalType.User)
				{
					sPClaim = SPActiveDirectoryClaimProvider.CreateUserClaim(item.LoginName);
				}
				else if (item.PrincipalType == SPPrincipalType.SecurityGroup)
				{
					sPClaim = SPActiveDirectoryClaimProvider.CreateSecurityGroupClaim(item.SID);
				}
				if (sPClaim != null)
				{
					string text = null;
					try
					{
						text = SPClaimEncodingManager.EncodeClaim(sPClaim);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1734423861u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPClaimsAuthRoleProvider.GetUsersInSecurityGroup() failed to encode claim for role '{0}' with type '{1}', value '{2}', value type '{3}', original issuer'{4}': {5}.", roleName, sPClaim.ClaimType, sPClaim.Value, sPClaim.ValueType, sPClaim.OriginalIssuer, ex);
					}
					if (text != null)
					{
						principals.Add(new SPPrincipalInfo(item.MatchType, item.PrincipalType, text, item.PrincipalId, item.Email, item.SIPAddress, item.Mobile, item.DisplayName, item.Department, item.JobTitle, item.IsShareByEmailGuestUser, item.SID));
					}
				}
			}
		}
		catch (IdentityNotMappedException)
		{
		}
		catch (Exception)
		{
		}
	}

	private void GetUsersInFormsLoginRole(SPWeb web, SPClaim roleClaim, int maxCount, out bool reachedMaxCount, List<SPPrincipalInfo> principals)
	{
		RoleProvider roleProvider = null;
		string text = null;
		reachedMaxCount = false;
		if (!SPClaimTypes.Equals(SPClaimTypes.Role, roleClaim.ClaimType) || (text = SPOriginalIssuers.GetIssuerIdentifier(roleClaim.OriginalIssuer)) == null)
		{
			throw new ArgumentException(null, "roleClaim");
		}
		if (!Roles.Enabled || (roleProvider = Roles.Providers[text]) == null)
		{
			SPUserUtility.ReportMissingProvider(text, isRole: true);
			return;
		}
		string[] usersInRole = roleProvider.GetUsersInRole(roleClaim.Value);
		int num = 0;
		Uri claimsOperationUri = SPUtility.GetClaimsOperationUri(web, null, null);
		SPClaimProviderOperationOptions claimsOperationMode = SPUtility.GetClaimsOperationMode(web, null, null);
		string[] providerNames = new List<string>(SPClaimProviderManager.Local.GetFormsAuthClaimProvidersNamesForContext(claimsOperationUri, claimsOperationMode, text)).ToArray();
		string[] entityTypes = SPClaimEntityTypes.ConvertFromPrincipalType(claimsOperationUri, SPPrincipalType.All);
		PickerEntity[] array = null;
		SPPrincipalInfo sPPrincipalInfo = null;
		string[] array2 = usersInRole;
		foreach (string resolveInput in array2)
		{
			array = SPClaimProviderOperations.Resolve(claimsOperationUri, claimsOperationMode, providerNames, entityTypes, resolveInput);
			if (array != null && array.Length == 1 && array[0].MultipleMatches.Count == 0)
			{
				sPPrincipalInfo = SPUtility.GetPrincipalInfoFromPickerEntity(null, inputIsEmailOnly: false, array[0]);
				if (sPPrincipalInfo != null)
				{
					principals.Add(sPPrincipalInfo);
					num++;
				}
				if (num >= maxCount)
				{
					reachedMaxCount = true;
					break;
				}
			}
		}
	}

	public virtual SPPrincipalInfo[] GetUsersInRole(SPWeb web, string roleName, int maxCount, out bool reachedMaxCount)
	{
		if (roleName == null)
		{
			throw new ArgumentNullException("roleName");
		}
		SPClaim sPClaim = null;
		try
		{
			sPClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(roleName);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1734423862u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPClaimsAuthRoleProvider.GetUsersInRole(string roleName) encountered a role '{0}' with unsupported format.", roleName);
			throw;
		}
		List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
		SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(sPClaim.OriginalIssuer);
		reachedMaxCount = false;
		switch (issuerType)
		{
		case SPOriginalIssuerType.Windows:
			if (!SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(sPClaim))
			{
				ULS.SendTraceTag(898138u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimsAuthRoleProvider.GetUsersInRole(string roleName) encountered a role '{0}' with windows original issuer that is not a security group.", roleName);
				throw new InvalidOperationException();
			}
			GetUsersInActiveDirectoryObject(web, roleName, sPClaim, maxCount, out reachedMaxCount, list);
			break;
		case SPOriginalIssuerType.Forms:
			GetUsersInFormsLoginRole(web, sPClaim, maxCount, out reachedMaxCount, list);
			break;
		case SPOriginalIssuerType.ClaimProvider:
			if (!IsDistributionListClaim(web, sPClaim))
			{
				ULS.SendTraceTag(898139u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimsAuthRoleProvider.GetUsersInRole(string roleName) encountered a claim role '{0}' that is not a distribution list.", roleName);
				throw new InvalidOperationException();
			}
			GetUsersInActiveDirectoryObject(web, roleName, sPClaim, maxCount, out reachedMaxCount, list);
			break;
		default:
			ULS.SendTraceTag(1734423863u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimsAuthRoleProvider.GetUsersInRole(string roleName) encountered a role '{0}' with unsupported original issuer type '{1}'.", roleName, issuerType);
			throw new InvalidOperationException();
		case SPOriginalIssuerType.TrustedProvider:
			break;
		}
		return list.ToArray();
	}
}
