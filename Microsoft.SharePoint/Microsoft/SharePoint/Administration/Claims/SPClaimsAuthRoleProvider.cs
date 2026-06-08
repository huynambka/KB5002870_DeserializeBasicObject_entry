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

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001DDF RID: 7647
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPClaimsAuthRoleProvider : RoleProvider
	{
		// Token: 0x17005B28 RID: 23336
		// (get) Token: 0x06012E1B RID: 77339 RVA: 0x007433BF File Offset: 0x007415BF
		public override string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x06012E1C RID: 77340 RVA: 0x007433C7 File Offset: 0x007415C7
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
			this.m_Name = name;
		}

		// Token: 0x17005B29 RID: 23337
		// (get) Token: 0x06012E1D RID: 77341 RVA: 0x007433EC File Offset: 0x007415EC
		// (set) Token: 0x06012E1E RID: 77342 RVA: 0x007433F4 File Offset: 0x007415F4
		public override string ApplicationName
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x06012E1F RID: 77343 RVA: 0x007433FD File Offset: 0x007415FD
		public override bool RoleExists(string roleName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012E20 RID: 77344 RVA: 0x00743404 File Offset: 0x00741604
		public override string[] GetRolesForUser(string username)
		{
			IClaimsIdentity claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity;
			if (claimsIdentity == null)
			{
				claimsIdentity = SPUtilityInternal.CurrentUserIdentity as IClaimsIdentity;
			}
			if (claimsIdentity != null && !claimsIdentity.Name.Equals(username, StringComparison.OrdinalIgnoreCase))
			{
				claimsIdentity = null;
			}
			if (claimsIdentity != null)
			{
				return SPClaimsAuthRoleProvider.GetRolesForUser(claimsIdentity);
			}
			return SPClaimsAuthRoleProvider.GetRolesForUserBestEffort(username);
		}

		// Token: 0x06012E21 RID: 77345 RVA: 0x0074355C File Offset: 0x0074175C
		internal static string[] GetRolesForUserBestEffort(string username)
		{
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
				SPOriginalIssuerType sporiginalIssuerType = issuerType;
				if (sporiginalIssuerType != SPOriginalIssuerType.Forms)
				{
					if (sporiginalIssuerType == SPOriginalIssuerType.TrustedProvider)
					{
						goto IL_03D6;
					}
					if (sporiginalIssuerType != SPOriginalIssuerType.Windows)
					{
						ULS.SendTraceTag(1698195255U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimsAuthRoleProvider.GetRolesForUserBestEffort() encountered a username '{0}' with unsupported original issuer type '{1}'.", new object[] { username, issuerType });
						throw new InvalidOperationException();
					}
					string text;
					string text2;
					string text3;
					using (PrincipalContext principalContext = SPClaimsAuthRoleProvider.GetPrincipalContextForUserName(entity.Value, out text, out text2, out text3))
					{
						SecurityIdentifier userSecurityIdentifier = null;
						SPAdvApi32.SPLogonUserSafeHandle splogonUserSafeHandle;
						if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3) && SPAdvApi32.UnsafeNativeMethods.LogonUser(text2, text, text3, SPAdvApi32.LogonType.LOGON32_LOGON_NEW_CREDENTIALS, SPAdvApi32.LogonProvider.LOGON32_PROVIDER_DEFAULT, out splogonUserSafeHandle))
						{
							try
							{
								try
								{
									using (WindowsIdentity windowsIdentity = new WindowsIdentity(splogonUserSafeHandle.DangerousGetHandle()))
									{
										using (windowsIdentity.Impersonate())
										{
											if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenImprovedGetRolesForUserBestEffort))
											{
												SPClaimsAuthRoleProvider.GetTokenGroupsForUser(principalContext, entity, result);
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
													foreach (Principal principal in userPrincipal.GetAuthorizationGroups())
													{
														result.Add(SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(SPClaimTypes.GroupSid, principal.Sid.Value, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Windows)));
													}
												}
											}
										}
									}
								}
								catch
								{
									throw;
								}
								goto IL_0222;
							}
							finally
							{
								splogonUserSafeHandle.Dispose();
							}
						}
						SecurityContext.RunAsProcess(delegate
						{
							if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenImprovedGetRolesForUserBestEffort))
							{
								SPClaimsAuthRoleProvider.GetTokenGroupsForUser(principalContext, entity, result);
								return;
							}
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
								foreach (Principal principal2 in userPrincipal2.GetAuthorizationGroups())
								{
									result.Add(SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(SPClaimTypes.GroupSid, principal2.Sid.Value, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Windows)));
								}
							}
						});
						IL_0222:
						if (userSecurityIdentifier != null)
						{
							list.Add(new Claim(SPClaimTypes.PrimarySid, userSecurityIdentifier.ToString(), SPClaimValueTypes.String, entity.OriginalIssuer));
						}
						goto IL_03D6;
					}
				}
				RoleProvider roleProvider = null;
				foreach (object obj in Roles.Providers)
				{
					RoleProvider roleProvider2 = (RoleProvider)obj;
					if (!(roleProvider2 is SPClaimsAuthRoleProvider))
					{
						roleProvider = roleProvider2;
						break;
					}
				}
				if (roleProvider != null)
				{
					string text4 = null;
					uint num;
					SPSecurity.GetRolesForUser(roleProvider.Name, entity.Value, out num, out text4);
					if (text4 != null)
					{
						foreach (string text5 in text4.Split(new char[] { ',' }))
						{
							result.Add(SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(SPClaimTypes.Role, text5.Substring(roleProvider.Name.Length + 1), SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, roleProvider.Name)));
						}
					}
					else
					{
						ULS.SendTraceTag(3470754U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "GetRolesForUser returned null for role provider '{0}' and username '{1}'.", new object[] { roleProvider.Name, entity.Value });
					}
				}
				IL_03D6:;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1731685688U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimsAuthRoleProvider.GetRolesForUserBestEffort() failed to load groups for '{0}': {1}.", new object[] { username, ex });
			}
			Claim claim = new Claim(entity.ClaimType, entity.Value, entity.ValueType, "SharePoint", entity.OriginalIssuer);
			List<Claim> list2;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAnonymousUsesSid))
			{
				ClaimsIdentity claimsIdentity = new ClaimsIdentity(list);
				SPClaim spclaim;
				list2 = SPSecurityTokenServiceManager.EnsureSharePointLogonRequestClaims(claim, claimsIdentity, out spclaim);
			}
			else
			{
				SPClaim spclaim;
				list2 = SPSecurityTokenServiceManager.EnsureSharePointLogonRequestClaims(claim, out spclaim);
			}
			try
			{
				foreach (Claim claim2 in list2)
				{
					string text6 = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(claim2.ClaimType, claim2.Value, claim2.ValueType, claim2.OriginalIssuer);
					if (text6 != null)
					{
						result.Add(text6);
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1717776497U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimsAuthRoleProvider.GetRolesForUser(\"{0}\") encountered an error: {1}.", new object[] { username, ex2 });
			}
			if (uri != null)
			{
				foreach (SPClaimProvider spclaimProvider in SPClaimProviderManager.Local.GetClaimProvidersForContext(uri))
				{
					if (spclaimProvider.SupportsEntityInformation)
					{
						SPClaim[] claimsForEntity = spclaimProvider.GetClaimsForEntity(uri, entity);
						if (SPKillSwitch.IsActivated(SPClaimsAuthRoleProvider.s_SkipUnencodableClaims, "3/22/2018", "SPIN_Auth_SkipUnencodableClaims"))
						{
							try
							{
								foreach (SPClaim spclaim2 in claimsForEntity)
								{
									string text7 = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(spclaim2.ClaimType, spclaim2.Value, spclaim2.ValueType, spclaim2.OriginalIssuer);
									if (text7 != null)
									{
										result.Add(text7);
									}
								}
								continue;
							}
							catch (Exception ex3)
							{
								ULS.SendTraceTag(1717776498U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimsAuthRoleProvider.GetRolesForUser(\"{0}\") encountered an error: {1}.", new object[] { username, ex3 });
								continue;
							}
						}
						try
						{
							foreach (SPClaim spclaim3 in claimsForEntity)
							{
								try
								{
									string text8 = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(spclaim3.ClaimType, spclaim3.Value, spclaim3.ValueType, spclaim3.OriginalIssuer);
									if (text8 != null)
									{
										result.Add(text8);
									}
								}
								catch (Exception ex4)
								{
									ULS.SendTraceTag(36705294U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "GetRolesForUserBestEffort skips claim that could not be encoded or stored. User: '{0}', Claim: '{1}', Exception: '{2}'", new object[]
									{
										username,
										spclaim3.ToString(true),
										ex4
									});
								}
							}
						}
						catch (Exception ex5)
						{
							ULS.SendTraceTag(36705295U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "GetRolesForUserBestEffort fails. User: '{0}', Exception: {1}.", new object[] { username, ex5 });
						}
					}
				}
			}
			return result.ToArray();
		}

		// Token: 0x06012E22 RID: 77346 RVA: 0x00743DB4 File Offset: 0x00741FB4
		internal static bool TryGetRolesForPublishingCacheSuperReader(string userName, out string[] claims)
		{
			bool flag = false;
			claims = null;
			try
			{
				SPClaim spclaim = null;
				if (SPClaimsAuthRoleProvider.TryGetEntityClaimFromUsername(userName, out spclaim))
				{
					List<string> list = new List<string>();
					Claim claim = new Claim(spclaim.ClaimType, spclaim.Value, spclaim.ValueType, "SharePoint", spclaim.OriginalIssuer);
					SPClaim spclaim2 = null;
					List<Claim> list2 = SPSecurityTokenServiceManager.EnsureSharePointLogonRequestClaims(claim, out spclaim2);
					foreach (Claim claim2 in list2)
					{
						string text = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(claim2.ClaimType, claim2.Value, claim2.ValueType, claim2.OriginalIssuer);
						if (string.IsNullOrEmpty(text))
						{
							string text2 = string.Format(CultureInfo.InvariantCulture, "Failed to encode a claim. Username: '{0}', Type: '{1}', Value: '{2}', Value type: '{3}', Issuer: '{4}'.", new object[] { userName, claim2.ClaimType, claim2.Value, claim2.ValueType, claim2.OriginalIssuer });
							ULS.SendTraceTag(17961422U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, text2);
							throw new InvalidOperationException(text2);
						}
						ULS.SendTraceTag(17961423U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Adding encoded claim. Value: '{0}'.", new object[] { text });
						list.Add(text);
					}
					if (list.Count < 1)
					{
						ULS.SendTraceTag(17961424U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "No SharePoint login claims were generated. Username: '{0}'.", new object[] { userName });
					}
					else
					{
						ULS.SendTraceTag(17961425U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Got SharePoint login claims. Username: '{0}', Count: '{1}'.", new object[]
						{
							userName,
							list.Count.ToString(CultureInfo.InvariantCulture)
						});
						list.Add(userName);
						claims = list.ToArray();
						flag = true;
					}
				}
			}
			catch (Exception ex)
			{
				flag = false;
				claims = null;
				ULS.SendTraceTag(17961426U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryGetRolesForPublishingCacheSuperReader failed. Username: '{0}', Exception: '{1}'.", new object[]
				{
					userName ?? "Null",
					ex
				});
			}
			return flag;
		}

		// Token: 0x06012E23 RID: 77347 RVA: 0x00743FF4 File Offset: 0x007421F4
		private static bool TryGetEntityClaimFromUsername(string username, out SPClaim claim)
		{
			bool flag = false;
			claim = null;
			try
			{
				if (string.IsNullOrEmpty(username))
				{
					ULS.SendTraceTag(17961427U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Supplied 'username' is null or empty. Username: '{0}'.", new object[] { username ?? "Null" });
				}
				else if (!SPClaimUserUtility.IsClaimUserNameSuffix(username))
				{
					ULS.SendTraceTag(17961428U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Supplied 'username' is not a claim user name suffix. Username: '{0}'.", new object[] { username });
				}
				else
				{
					claim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(username);
					flag = true;
					ULS.SendTraceTag(17961429U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Got claim from username. Claim: '{0}'.", new object[] { claim.ToString(true) });
				}
			}
			catch (Exception ex)
			{
				flag = false;
				claim = null;
				ULS.SendTraceTag(17961430U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "TryGetEntityClaimFromUsername failed. Username: '{0}', Exception: '{1}'.", new object[]
				{
					username ?? "Null",
					ex
				});
			}
			return flag;
		}

		// Token: 0x06012E24 RID: 77348 RVA: 0x007440EC File Offset: 0x007422EC
		private static void GetTokenGroupsForUser(PrincipalContext principalContext, SPClaim entity, List<string> result)
		{
			if (principalContext == null)
			{
				ULS.SendTraceTag(7684869U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() null argument: principalContext");
				throw new ArgumentNullException("principalContext");
			}
			if (entity == null)
			{
				ULS.SendTraceTag(7684870U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() null argument: entity");
				throw new ArgumentNullException("entity");
			}
			if (result == null)
			{
				ULS.SendTraceTag(7684871U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() null argument: result");
				throw new ArgumentNullException("result");
			}
			string text = "tokenGroups";
			try
			{
				ULS.SendTraceTag(7684872U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() attempting to retrieve UserPrinicpal from principalContext. User: {0}", new object[] { entity.Value });
				using (UserPrincipal userPrincipal = UserPrincipal.FindByIdentity(principalContext, IdentityType.SamAccountName, entity.Value))
				{
					if (userPrincipal == null)
					{
						ULS.SendTraceTag(7684873U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() Retrieve UserPrinicpal from principalContext for user {0}: Failure.", new object[] { entity.Value });
					}
					else
					{
						ULS.SendTraceTag(7684874U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPCLaimsAuthRoleProvider.GetTokenGroupsForUser() Retrieve UserPrinicpal from principalContext for user {0}: Success.", new object[] { entity.Value });
						DirectoryEntry directoryEntry = userPrincipal.GetUnderlyingObject() as DirectoryEntry;
						if (directoryEntry == null)
						{
							ULS.SendTraceTag(7684875U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() Retrieve DirectoryEntry from UserPrincipal for user {0}: Failure.", new object[] { entity.Value });
						}
						else
						{
							ULS.SendTraceTag(7684876U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() Retrieve DirectoryEntry from UserPrincipal for user {0}: Success.", new object[] { entity.Value });
							directoryEntry.RefreshCache(new string[] { text });
							ULS.SendTraceTag(7684877U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() loaded {0} values for user {1}.", new object[] { text, entity.Value });
							foreach (object obj in directoryEntry.Properties[text])
							{
								byte[] array = (byte[])obj;
								SecurityIdentifier securityIdentifier = new SecurityIdentifier(array, 0);
								try
								{
									IdentityReference identityReference = securityIdentifier.Translate(typeof(NTAccount));
									if (identityReference == null)
									{
										ULS.SendTraceTag(7684878U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser: Unable to obtain GroupPrincipal object for group. SID: '{0}'.", new object[] { securityIdentifier.ToString() });
									}
									else
									{
										ULS.SendTraceTag(7684879U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser: Adding group '{0}' with SID '{1}'. ", new object[]
										{
											identityReference.Value,
											securityIdentifier.ToString()
										});
										result.Add(SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(SPClaimTypes.GroupSid, securityIdentifier.Value, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Windows)));
									}
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(7684880U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider.GetTokenGroupsForUser() Exception trying to obtain GroupPrincipal object for group SID {0}. Exception: {1}", new object[]
									{
										securityIdentifier.ToString(),
										ex
									});
								}
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				if (!(ex2 is MultipleMatchesException))
				{
					ULS.SendTraceTag(7684882U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Exception encountered in GetTokenGroupsForUser(). Exception: {0}", new object[] { ex2 });
					throw;
				}
				ULS.SendTraceTag(7684881U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Encountered a MultiplMatchesException while requesting a principal object. Exception: {0}", new object[] { ex2 });
			}
		}

		// Token: 0x06012E25 RID: 77349 RVA: 0x007444A8 File Offset: 0x007426A8
		internal static string[] GetRolesForUser(IClaimsIdentity identity)
		{
			if (identity == null)
			{
				ULS.SendTraceTag(8206557U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The identity is null.");
				throw new ArgumentException();
			}
			List<string> list = new List<string>();
			string text = null;
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseEnhancedGetRolesForUserCode))
			{
				using (IEnumerator<Claim> enumerator = identity.Claims.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Claim claim = enumerator.Current;
						if (SPClaimEncodingManager.IsClaimEncodable(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer))
						{
							text = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
							if (text != null)
							{
								list.Add(text);
							}
						}
					}
					goto IL_0185;
				}
			}
			using (new SPMonitoredScope("GetRolesForUser", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				SPClaimEncodingManager local = SPClaimEncodingManager.Local;
				if (null == local)
				{
					ULS.SendTraceTag(19949252U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not acquire SPClaimEncodingManager.");
				}
				else
				{
					foreach (Claim claim2 in identity.Claims)
					{
						if (local.TryToEncodeClaimIntoFormsSuffix(claim2.ClaimType, claim2.Value, claim2.ValueType, claim2.OriginalIssuer, out text) && text != null)
						{
							list.Add(text);
						}
					}
					ULS.SendTraceTag(8206558U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Got roles for identity. RoleCount: '{0}'.", new object[] { list.Count });
				}
			}
			IL_0185:
			return list.ToArray();
		}

		// Token: 0x06012E26 RID: 77350 RVA: 0x00744668 File Offset: 0x00742868
		public override bool IsUserInRole(string username, string roleName)
		{
			username = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(username);
			roleName = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(roleName);
			return SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().IsUserInRole(username, roleName);
		}

		// Token: 0x06012E27 RID: 77351 RVA: 0x00744686 File Offset: 0x00742886
		public override void CreateRole(string roleName)
		{
			roleName = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(roleName);
			SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().CreateRole(roleName);
		}

		// Token: 0x06012E28 RID: 77352 RVA: 0x0074469B File Offset: 0x0074289B
		public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
		{
			roleName = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(roleName);
			return SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().DeleteRole(roleName, throwOnPopulatedRole);
		}

		// Token: 0x06012E29 RID: 77353 RVA: 0x007446B1 File Offset: 0x007428B1
		public override void AddUsersToRoles(string[] usernames, string[] roleNames)
		{
			usernames = SPClaimsAuthProviderUtility.GetPassthroughPrincipalNames(usernames);
			roleNames = SPClaimsAuthProviderUtility.GetPassthroughPrincipalNames(roleNames);
			SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().AddUsersToRoles(usernames, roleNames);
		}

		// Token: 0x06012E2A RID: 77354 RVA: 0x007446CF File Offset: 0x007428CF
		public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
		{
			usernames = SPClaimsAuthProviderUtility.GetPassthroughPrincipalNames(usernames);
			roleNames = SPClaimsAuthProviderUtility.GetPassthroughPrincipalNames(roleNames);
			SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().RemoveUsersFromRoles(usernames, roleNames);
		}

		// Token: 0x06012E2B RID: 77355 RVA: 0x007446ED File Offset: 0x007428ED
		public override string[] GetUsersInRole(string roleName)
		{
			roleName = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(roleName);
			return SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().GetUsersInRole(roleName);
		}

		// Token: 0x06012E2C RID: 77356 RVA: 0x00744702 File Offset: 0x00742902
		public override string[] GetAllRoles()
		{
			return SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().GetAllRoles();
		}

		// Token: 0x06012E2D RID: 77357 RVA: 0x0074470E File Offset: 0x0074290E
		public override string[] FindUsersInRole(string roleName, string usernameToMatch)
		{
			roleName = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(roleName);
			usernameToMatch = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(usernameToMatch);
			return SPClaimsAuthProviderUtility.GetPassthroughRoleProvider().FindUsersInRole(roleName, usernameToMatch);
		}

		// Token: 0x06012E2E RID: 77358 RVA: 0x0074472C File Offset: 0x0074292C
		private static PrincipalContext GetPrincipalContextForUserName(string username, out string strDomain, out string strUserName, out string strPassword)
		{
			PrincipalContext principalContext = null;
			strDomain = null;
			strUserName = null;
			strPassword = null;
			if (!string.IsNullOrEmpty(username))
			{
				int num = username.IndexOf('\\');
				int num2 = username.IndexOf('@');
				string text;
				if (-1 != num)
				{
					text = username.Substring(0, num);
				}
				else if (-1 != num2)
				{
					if (num2 < username.Length - 1)
					{
						text = username.Substring(num2 + 1);
					}
					else
					{
						text = null;
					}
				}
				else
				{
					text = null;
				}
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

		// Token: 0x06012E2F RID: 77359 RVA: 0x00744824 File Offset: 0x00742A24
		private bool IsDistributionListClaim(SPWeb web, SPClaim roleClaim)
		{
			bool flag = false;
			if (SPActiveDirectoryClaimProvider.IsDistributionListClaim(roleClaim))
			{
				flag = true;
			}
			else if (SPClaimTypes.Equals(SPClaimTypes.GroupSid, roleClaim.ClaimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, roleClaim.ValueType) && web != null && web.Site != null && null != web.Site.WebApplication && web.Site.WebApplication.UseClaimsAuthentication && web.Site.WebApplication.IisSettings != null && web.Site.WebApplication.IisSettings.Values != null)
			{
				foreach (SPIisSettings spiisSettings in web.Site.WebApplication.IisSettings.Values)
				{
					if (spiisSettings.UseWindowsClaimsAuthenticationProvider && !string.IsNullOrEmpty(spiisSettings.WindowsClaimsAuthenticationProvider.ClaimProviderName))
					{
						string text = SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, spiisSettings.WindowsClaimsAuthenticationProvider.ClaimProviderName);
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

		// Token: 0x06012E30 RID: 77360 RVA: 0x00744964 File Offset: 0x00742B64
		private void GetUsersInActiveDirectoryObject(SPWeb web, string roleName, SPClaim roleClaim, int maxCount, out bool reachedMaxCount, List<SPPrincipalInfo> principals)
		{
			reachedMaxCount = false;
			if (!SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(roleClaim) && !SPActiveDirectoryClaimProvider.IsDistributionListClaim(roleClaim))
			{
				return;
			}
			if (SPUtility.ShouldUseSidResolver(null, web.Site.WebApplication, false))
			{
				try
				{
					SPClaim spclaim = null;
					SecurityIdentifier securityIdentifier = new SecurityIdentifier(roleClaim.Value);
					List<SPPrincipalInfo> principalsInSecurityGroup = SPUserUtility.GetPrincipalsInSecurityGroup(web, securityIdentifier, maxCount, out reachedMaxCount);
					foreach (SPPrincipalInfo spprincipalInfo in principalsInSecurityGroup)
					{
						spclaim = null;
						if (spprincipalInfo.PrincipalType == SPPrincipalType.User)
						{
							spclaim = SPActiveDirectoryClaimProvider.CreateUserClaim(spprincipalInfo.LoginName);
						}
						else if (spprincipalInfo.PrincipalType == SPPrincipalType.SecurityGroup)
						{
							spclaim = SPActiveDirectoryClaimProvider.CreateSecurityGroupClaim(spprincipalInfo.SID);
						}
						if (spclaim != null)
						{
							string text = null;
							try
							{
								text = SPClaimEncodingManager.EncodeClaim(spclaim);
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(1734423861U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPClaimsAuthRoleProvider.GetUsersInSecurityGroup() failed to encode claim for role '{0}' with type '{1}', value '{2}', value type '{3}', original issuer'{4}': {5}.", new object[] { roleName, spclaim.ClaimType, spclaim.Value, spclaim.ValueType, spclaim.OriginalIssuer, ex });
							}
							if (text != null)
							{
								principals.Add(new SPPrincipalInfo(spprincipalInfo.MatchType, spprincipalInfo.PrincipalType, text, spprincipalInfo.PrincipalId, spprincipalInfo.Email, spprincipalInfo.SIPAddress, spprincipalInfo.Mobile, spprincipalInfo.DisplayName, spprincipalInfo.Department, spprincipalInfo.JobTitle, spprincipalInfo.IsShareByEmailGuestUser, spprincipalInfo.SID));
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
		}

		// Token: 0x06012E31 RID: 77361 RVA: 0x00744B44 File Offset: 0x00742D44
		private void GetUsersInFormsLoginRole(SPWeb web, SPClaim roleClaim, int maxCount, out bool reachedMaxCount, List<SPPrincipalInfo> principals)
		{
			reachedMaxCount = false;
			string issuerIdentifier;
			if (!SPClaimTypes.Equals(SPClaimTypes.Role, roleClaim.ClaimType) || (issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(roleClaim.OriginalIssuer)) == null)
			{
				throw new ArgumentException(null, "roleClaim");
			}
			RoleProvider roleProvider;
			if (!Roles.Enabled || (roleProvider = Roles.Providers[issuerIdentifier]) == null)
			{
				SPUserUtility.ReportMissingProvider(issuerIdentifier, true);
				return;
			}
			string[] usersInRole = roleProvider.GetUsersInRole(roleClaim.Value);
			int num = 0;
			Uri claimsOperationUri = SPUtility.GetClaimsOperationUri(web, null, null);
			SPClaimProviderOperationOptions claimsOperationMode = SPUtility.GetClaimsOperationMode(web, null, null);
			string[] array = new List<string>(SPClaimProviderManager.Local.GetFormsAuthClaimProvidersNamesForContext(claimsOperationUri, claimsOperationMode, issuerIdentifier)).ToArray();
			string[] array2 = SPClaimEntityTypes.ConvertFromPrincipalType(claimsOperationUri, SPPrincipalType.All);
			foreach (string text in usersInRole)
			{
				PickerEntity[] array4 = SPClaimProviderOperations.Resolve(claimsOperationUri, claimsOperationMode, array, array2, text);
				if (array4 != null && array4.Length == 1 && array4[0].MultipleMatches.Count == 0)
				{
					SPPrincipalInfo principalInfoFromPickerEntity = SPUtility.GetPrincipalInfoFromPickerEntity(null, false, array4[0]);
					if (principalInfoFromPickerEntity != null)
					{
						principals.Add(principalInfoFromPickerEntity);
						num++;
					}
					if (num >= maxCount)
					{
						reachedMaxCount = true;
						return;
					}
				}
			}
		}

		// Token: 0x06012E32 RID: 77362 RVA: 0x00744C78 File Offset: 0x00742E78
		public virtual SPPrincipalInfo[] GetUsersInRole(SPWeb web, string roleName, int maxCount, out bool reachedMaxCount)
		{
			if (roleName == null)
			{
				throw new ArgumentNullException("roleName");
			}
			SPClaim spclaim = null;
			try
			{
				spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(roleName);
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1734423862U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPClaimsAuthRoleProvider.GetUsersInRole(string roleName) encountered a role '{0}' with unsupported format.", new object[] { roleName });
				throw;
			}
			List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer);
			reachedMaxCount = false;
			SPOriginalIssuerType sporiginalIssuerType = issuerType;
			if (sporiginalIssuerType <= SPOriginalIssuerType.Forms)
			{
				if (sporiginalIssuerType != SPOriginalIssuerType.ClaimProvider)
				{
					if (sporiginalIssuerType == SPOriginalIssuerType.Forms)
					{
						this.GetUsersInFormsLoginRole(web, spclaim, maxCount, out reachedMaxCount, list);
						goto IL_014C;
					}
				}
				else
				{
					if (!this.IsDistributionListClaim(web, spclaim))
					{
						ULS.SendTraceTag(898139U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimsAuthRoleProvider.GetUsersInRole(string roleName) encountered a claim role '{0}' that is not a distribution list.", new object[] { roleName });
						throw new InvalidOperationException();
					}
					this.GetUsersInActiveDirectoryObject(web, roleName, spclaim, maxCount, out reachedMaxCount, list);
					goto IL_014C;
				}
			}
			else
			{
				if (sporiginalIssuerType == SPOriginalIssuerType.TrustedProvider)
				{
					goto IL_014C;
				}
				if (sporiginalIssuerType == SPOriginalIssuerType.Windows)
				{
					if (!SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(spclaim))
					{
						ULS.SendTraceTag(898138U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimsAuthRoleProvider.GetUsersInRole(string roleName) encountered a role '{0}' with windows original issuer that is not a security group.", new object[] { roleName });
						throw new InvalidOperationException();
					}
					this.GetUsersInActiveDirectoryObject(web, roleName, spclaim, maxCount, out reachedMaxCount, list);
					goto IL_014C;
				}
			}
			ULS.SendTraceTag(1734423863U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimsAuthRoleProvider.GetUsersInRole(string roleName) encountered a role '{0}' with unsupported original issuer type '{1}'.", new object[] { roleName, issuerType });
			throw new InvalidOperationException();
			IL_014C:
			return list.ToArray();
		}

		// Token: 0x0400C633 RID: 50739
		private string m_Name = string.Empty;

		// Token: 0x0400C634 RID: 50740
		private static readonly Guid s_SkipUnencodableClaims = new Guid("5CBF3286-F618-4A2E-BEE0-C0E00DB21A4C");
	}
}
