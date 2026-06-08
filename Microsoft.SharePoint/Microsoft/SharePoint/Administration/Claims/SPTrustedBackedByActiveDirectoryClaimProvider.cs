using System;
using System.Collections.Generic;
using System.IdentityModel.Claims;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001039 RID: 4153
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPTrustedBackedByActiveDirectoryClaimProvider : SPTrustedCustomClaimProvider
	{
		// Token: 0x0600A851 RID: 43089 RVA: 0x00441618 File Offset: 0x0043F818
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
				this.m_IdentityValueType = SPTrustedBackedByActiveDirectoryIdentityType.WindowsAccountName;
			}
			else if (SPClaimTypes.Equals(global::System.IdentityModel.Claims.ClaimTypes.Email, identityClaimTypeInformation.MappedClaimType))
			{
				this.m_IdentityValueType = SPTrustedBackedByActiveDirectoryIdentityType.Email;
			}
			else
			{
				if (!SPClaimTypes.Equals(global::System.IdentityModel.Claims.ClaimTypes.Upn, identityClaimTypeInformation.MappedClaimType))
				{
					throw new InvalidOperationException();
				}
				this.m_IdentityValueType = SPTrustedBackedByActiveDirectoryIdentityType.UserPrincipalName;
			}
			if (provider.ClaimInformation.GetClaimTypeInformationFromMappedClaimType(SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimType) == null)
			{
				throw new InvalidOperationException();
			}
			if (provider.ClaimInformation.GetClaimTypeInformationFromMappedClaimType(SPActiveDirectoryClaimProvider.SecurityGroupClaimType) == null)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17003315 RID: 13077
		// (get) Token: 0x0600A852 RID: 43090 RVA: 0x004416C8 File Offset: 0x0043F8C8
		public override bool SupportsUserKey
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17003316 RID: 13078
		// (get) Token: 0x0600A853 RID: 43091 RVA: 0x004416CB File Offset: 0x0043F8CB
		public override bool SupportsEntityInformation
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003317 RID: 13079
		// (get) Token: 0x0600A854 RID: 43092 RVA: 0x004416CE File Offset: 0x0043F8CE
		public override bool SupportsHierarchy
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003318 RID: 13080
		// (get) Token: 0x0600A855 RID: 43093 RVA: 0x004416D1 File Offset: 0x0043F8D1
		public override bool SupportsResolve
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17003319 RID: 13081
		// (get) Token: 0x0600A856 RID: 43094 RVA: 0x004416D4 File Offset: 0x0043F8D4
		public override bool SupportsSearch
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700331A RID: 13082
		// (get) Token: 0x0600A857 RID: 43095 RVA: 0x004416D7 File Offset: 0x0043F8D7
		internal SPTrustedBackedByActiveDirectoryIdentityType IdentityType
		{
			get
			{
				return this.m_IdentityValueType;
			}
		}

		// Token: 0x1700331B RID: 13083
		// (get) Token: 0x0600A858 RID: 43096 RVA: 0x004416DF File Offset: 0x0043F8DF
		private bool IsUpnIdentity
		{
			get
			{
				return this.m_IdentityValueType == SPTrustedBackedByActiveDirectoryIdentityType.UserPrincipalName;
			}
		}

		// Token: 0x1700331C RID: 13084
		// (get) Token: 0x0600A859 RID: 43097 RVA: 0x004416EC File Offset: 0x0043F8EC
		internal string UserClaimType
		{
			get
			{
				string text;
				switch (this.m_IdentityValueType)
				{
				case SPTrustedBackedByActiveDirectoryIdentityType.Email:
					text = global::System.IdentityModel.Claims.ClaimTypes.Email;
					break;
				case SPTrustedBackedByActiveDirectoryIdentityType.UserPrincipalName:
					text = global::System.IdentityModel.Claims.ClaimTypes.Upn;
					break;
				case SPTrustedBackedByActiveDirectoryIdentityType.WindowsAccountName:
					text = SPClaimTypes.WindowsAccountName;
					break;
				default:
					throw new InvalidOperationException();
				}
				return text;
			}
		}

		// Token: 0x1700331D RID: 13085
		// (get) Token: 0x0600A85A RID: 43098 RVA: 0x00441735 File Offset: 0x0043F935
		internal static string UserClaimValueType
		{
			get
			{
				return SPClaimValueTypes.String;
			}
		}

		// Token: 0x1700331E RID: 13086
		// (get) Token: 0x0600A85B RID: 43099 RVA: 0x0044173C File Offset: 0x0043F93C
		internal static string UserKeyClaimType
		{
			get
			{
				return SPClaimTypes.PrimarySid;
			}
		}

		// Token: 0x1700331F RID: 13087
		// (get) Token: 0x0600A85C RID: 43100 RVA: 0x00441743 File Offset: 0x0043F943
		internal static string UserKeyClaimValueType
		{
			get
			{
				return SPClaimValueTypes.String;
			}
		}

		// Token: 0x0600A85D RID: 43101 RVA: 0x0044174C File Offset: 0x0043F94C
		public static bool IsValidLoginProvider(SPTrustedLoginProvider provider)
		{
			if (null == provider)
			{
				throw new ArgumentNullException("provider");
			}
			bool flag = false;
			SPTrustedClaimTypeInformation identityClaimTypeInformation = provider.IdentityClaimTypeInformation;
			SPTrustedClaimTypeInformation claimTypeInformationFromMappedClaimType = provider.ClaimInformation.GetClaimTypeInformationFromMappedClaimType(SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimType);
			SPTrustedClaimTypeInformation claimTypeInformationFromMappedClaimType2 = provider.ClaimInformation.GetClaimTypeInformationFromMappedClaimType(SPActiveDirectoryClaimProvider.SecurityGroupClaimType);
			if (identityClaimTypeInformation != null && (SPClaimTypes.Equals(SPClaimTypes.WindowsAccountName, identityClaimTypeInformation.MappedClaimType) || SPClaimTypes.Equals(global::System.IdentityModel.Claims.ClaimTypes.Email, identityClaimTypeInformation.MappedClaimType) || SPClaimTypes.Equals(global::System.IdentityModel.Claims.ClaimTypes.Upn, identityClaimTypeInformation.MappedClaimType)) && claimTypeInformationFromMappedClaimType != null && claimTypeInformationFromMappedClaimType2 != null)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600A85E RID: 43102 RVA: 0x004417DC File Offset: 0x0043F9DC
		private SPClaim CreateUserKeyClaim(string primarySid)
		{
			if (primarySid == null)
			{
				throw new ArgumentNullException("primarySid");
			}
			return new SPClaim(SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimType, primarySid, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name));
		}

		// Token: 0x0600A85F RID: 43103 RVA: 0x00441ABC File Offset: 0x0043FCBC
		private IEnumerable<SPWebApplication> GetWebApplicaitonsToResolveEmail()
		{
			foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
			{
				if (webApplication.UseClaimsAuthentication && webApplication.PeoplePickerSettings != null && webApplication.PeoplePickerSettings.SearchActiveDirectoryDomains != null && webApplication.PeoplePickerSettings.SearchActiveDirectoryDomains.Count != 0)
				{
					foreach (SPIisSettings settings in webApplication.IisSettings.Values)
					{
						if (settings.UseTrustedClaimsAuthenticationProvider && settings.GetTrustedAuthenticationProvider(base.TrustedLoginProvider.Name) != null)
						{
							yield return webApplication;
						}
					}
				}
			}
			yield break;
		}

		// Token: 0x0600A860 RID: 43104 RVA: 0x00441ADC File Offset: 0x0043FCDC
		private SPPrincipalInfo ResolveWindowsPrincipalByEmail(SPWebApplication webApplication, string windowsLegacyUsername)
		{
			SPPrincipalInfo spprincipalInfo = SPUtility.ResolveWindowsPrincipal(null, webApplication, windowsLegacyUsername, SPPrincipalType.User, true, false);
			if (spprincipalInfo == null)
			{
				ULS.SendTraceTag(5325890U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "No match for email using trusted AD servers. User: '{0}'.", new object[] { windowsLegacyUsername });
			}
			else if (string.IsNullOrEmpty(spprincipalInfo.LoginName))
			{
				ULS.SendTraceTag(5325891U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Found a match but it doesn't have login name. User: '{0}'.", new object[] { windowsLegacyUsername });
				spprincipalInfo = null;
			}
			else if (MatchType.EmailAddress != spprincipalInfo.MatchType)
			{
				ULS.SendTraceTag(5325892U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Found a match but it isn't on email. User: '{0}' MatchType: '{0}'.", new object[] { windowsLegacyUsername, spprincipalInfo.MatchType });
				spprincipalInfo = null;
			}
			return spprincipalInfo;
		}

		// Token: 0x0600A861 RID: 43105 RVA: 0x00441B8C File Offset: 0x0043FD8C
		private SPPrincipalInfo ResolveWindowsPrincipalByEmail(string windowsLegacyUsername)
		{
			SPPrincipalInfo spprincipalInfo = this.ResolveWindowsPrincipalByEmail(null, windowsLegacyUsername);
			if (spprincipalInfo == null)
			{
				foreach (SPWebApplication spwebApplication in this.GetWebApplicaitonsToResolveEmail())
				{
					SPPrincipalInfo spprincipalInfo2 = this.ResolveWindowsPrincipalByEmail(spwebApplication, windowsLegacyUsername);
					if (spprincipalInfo2 != null)
					{
						if (spprincipalInfo == null)
						{
							spprincipalInfo = spprincipalInfo2;
						}
						else if (!string.Equals(spprincipalInfo.LoginName, spprincipalInfo2.LoginName, StringComparison.OrdinalIgnoreCase))
						{
							ULS.SendTraceTag(5592902U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Found multiple matches. Input: '{0}', Match: '{1}', Match: '{2}'.", new object[] { windowsLegacyUsername, spprincipalInfo.LoginName, spprincipalInfo2.LoginName });
							spprincipalInfo = null;
							break;
						}
					}
				}
			}
			return spprincipalInfo;
		}

		// Token: 0x0600A862 RID: 43106 RVA: 0x00441C48 File Offset: 0x0043FE48
		protected override SPClaim GetUserKeyForEntity(SPClaim entity)
		{
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			SPClaim spclaim = null;
			if (SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, entity.ClaimType))
			{
				entity = SPClaimProviderManager.DecodeUserIdentifierClaim(entity.ClaimType, entity.Value, entity.ValueType, entity.OriginalIssuer);
			}
			if (this.m_IdentityValueType == SPTrustedBackedByActiveDirectoryIdentityType.Email)
			{
				SPPrincipalInfo spprincipalInfo = this.ResolveWindowsPrincipalByEmail(entity.Value);
				if (spprincipalInfo == null)
				{
					ULS.SendTraceTag(5592903U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't find a match for user email. User: '{0}'.", new object[] { entity.Value });
					throw new NotSupportedException();
				}
				string value = new NTAccount(spprincipalInfo.LoginName).Translate(typeof(SecurityIdentifier)).Value;
				spclaim = this.CreateUserKeyClaim(value);
			}
			else if (SPClaimTypes.Equals(this.UserClaimType, entity.ClaimType) && SPClaimValueTypes.Equals(SPTrustedBackedByActiveDirectoryClaimProvider.UserClaimValueType, entity.ValueType) && SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name), entity.OriginalIssuer))
			{
				string value2 = new NTAccount(entity.Value).Translate(typeof(SecurityIdentifier)).Value;
				spclaim = this.CreateUserKeyClaim(value2);
			}
			else if (SPClaimTypes.Equals(SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimType, entity.ClaimType))
			{
				spclaim = this.CreateUserKeyClaim(entity.Value);
			}
			return spclaim;
		}

		// Token: 0x0600A863 RID: 43107 RVA: 0x00441D99 File Offset: 0x0043FF99
		public override string GetClaimTypeForUserKey()
		{
			return SPTrustedBackedByActiveDirectoryClaimProvider.UserKeyClaimType;
		}

		// Token: 0x0600A864 RID: 43108 RVA: 0x00441DA0 File Offset: 0x0043FFA0
		private bool IsClaimResolvable(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			bool flag = false;
			bool flag2 = SPClaimTypes.Equals(claim.ClaimType, global::System.IdentityModel.Claims.ClaimTypes.Email);
			if (flag2 && this.m_IdentityValueType == SPTrustedBackedByActiveDirectoryIdentityType.Email)
			{
				string text = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name);
				flag = SPOriginalIssuers.Equals(text, claim.OriginalIssuer);
			}
			else if (flag2)
			{
				flag = SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claim.OriginalIssuer);
			}
			else if (base.TrustedLoginProvider.ClaimInformation.GetClaimTypeInformationFromMappedClaimType(claim.ClaimType) != null && (SPClaimTypes.Equals(this.UserClaimType, claim.ClaimType) || SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.SecurityGroupClaimType, claim.ClaimType)))
			{
				string text2 = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name);
				flag = SPOriginalIssuers.Equals(text2, claim.OriginalIssuer);
			}
			return flag;
		}

		// Token: 0x0600A865 RID: 43109 RVA: 0x00441E6C File Offset: 0x0044006C
		private SPPrincipalType ConvertEntityTypeToPrincipalTypes(string entityType)
		{
			SPPrincipalType spprincipalType = SPPrincipalType.None;
			if (entityType == null)
			{
				throw new ArgumentNullException("entityType");
			}
			if (SPClaimEntityTypes.Equals(SPClaimEntityTypes.User, entityType))
			{
				spprincipalType = SPPrincipalType.User;
			}
			else if (SPClaimEntityTypes.Equals(SPTrustedClaimProvider.TrustedEntityType, entityType))
			{
				spprincipalType = SPPrincipalType.SecurityGroup;
			}
			return spprincipalType;
		}

		// Token: 0x0600A866 RID: 43110 RVA: 0x00441EAC File Offset: 0x004400AC
		private SPPrincipalType ConvertEntityTypeToPrincipalTypes(string[] entityTypes)
		{
			SPPrincipalType spprincipalType = SPPrincipalType.None;
			if (entityTypes == null)
			{
				spprincipalType = SPPrincipalType.User | SPPrincipalType.SecurityGroup;
			}
			else
			{
				foreach (string text in entityTypes)
				{
					spprincipalType |= this.ConvertEntityTypeToPrincipalTypes(text);
				}
			}
			return spprincipalType;
		}

		// Token: 0x0600A867 RID: 43111 RVA: 0x00441EE4 File Offset: 0x004400E4
		private bool AreClaimTypeAndPrincipalTypeCompatible(string claimType, SPPrincipalType pricipalType)
		{
			bool flag = false;
			if ((pricipalType & SPPrincipalType.User) == SPPrincipalType.User && (SPClaimTypes.Equals(claimType, this.UserClaimType) || SPClaimTypes.Equals(claimType, global::System.IdentityModel.Claims.ClaimTypes.Email)))
			{
				flag = true;
			}
			else if ((pricipalType & SPPrincipalType.SecurityGroup) == SPPrincipalType.SecurityGroup && SPClaimTypes.Equals(claimType, SPActiveDirectoryClaimProvider.SecurityGroupClaimType))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600A868 RID: 43112 RVA: 0x00441F30 File Offset: 0x00440130
		internal SPClaim CreateUserClaim(SPPrincipalInfo principal)
		{
			if (principal == null)
			{
				throw new ArgumentNullException("principal");
			}
			SPClaim spclaim = null;
			switch (this.m_IdentityValueType)
			{
			case SPTrustedBackedByActiveDirectoryIdentityType.Email:
				if (!string.IsNullOrEmpty(principal.Email))
				{
					spclaim = new SPClaim(this.UserClaimType, principal.Email, SPTrustedBackedByActiveDirectoryClaimProvider.UserClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name));
				}
				else
				{
					ULS.SendTraceTag(5325895U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "User SPPrincipalInfo doesn't seem to have an email value. User: '{0}', ID: '{1}'", new object[] { principal.LoginName, principal.PrincipalId });
				}
				break;
			case SPTrustedBackedByActiveDirectoryIdentityType.UserPrincipalName:
				if (!string.IsNullOrEmpty(principal.UserPrincipalName))
				{
					spclaim = new SPClaim(this.UserClaimType, principal.UserPrincipalName, SPTrustedBackedByActiveDirectoryClaimProvider.UserClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name));
				}
				else
				{
					ULS.SendTraceTag(5325896U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "User SPPrincipalInfo doesn't seem to have an user principal name value. User: '{0}', ID: '{1}'", new object[] { principal.LoginName, principal.PrincipalId });
				}
				break;
			case SPTrustedBackedByActiveDirectoryIdentityType.WindowsAccountName:
				spclaim = new SPClaim(this.UserClaimType, principal.LoginName, SPTrustedBackedByActiveDirectoryClaimProvider.UserClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name));
				break;
			default:
				throw new InvalidOperationException();
			}
			return spclaim;
		}

		// Token: 0x0600A869 RID: 43113 RVA: 0x00442084 File Offset: 0x00440284
		private SPClaim CreateSecurityGroupClaim(string securityGroupSid)
		{
			if (securityGroupSid == null)
			{
				throw new ArgumentNullException("securityGroupSid");
			}
			SPClaim spclaim;
			if (securityGroupSid.Equals("S-1-5-11", StringComparison.OrdinalIgnoreCase))
			{
				spclaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, base.TrustedLoginProvider.Name);
			}
			else
			{
				spclaim = new SPClaim(SPActiveDirectoryClaimProvider.SecurityGroupClaimType, securityGroupSid, SPActiveDirectoryClaimProvider.SecurityGroupClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, base.TrustedLoginProvider.Name));
			}
			return spclaim;
		}

		// Token: 0x0600A86A RID: 43114 RVA: 0x004420EC File Offset: 0x004402EC
		internal PickerEntity CreatePickerEntity(SPPrincipalInfo principal)
		{
			if (principal == null)
			{
				throw new ArgumentNullException("principal");
			}
			PickerEntity pickerEntity = null;
			if (principal.PrincipalType == SPPrincipalType.User)
			{
				SPClaim spclaim = this.CreateUserClaim(principal);
				if (spclaim != null)
				{
					pickerEntity = base.CreatePickerEntity();
					SPActiveDirectoryClaimProvider.PopulateUserPickerEntity(principal, pickerEntity);
					pickerEntity.Claim = spclaim;
				}
			}
			else if (principal.PrincipalType == SPPrincipalType.SecurityGroup)
			{
				SPClaim spclaim2 = null;
				string text = principal.SID;
				if (string.IsNullOrEmpty(text))
				{
					text = new NTAccount(principal.LoginName).Translate(typeof(SecurityIdentifier)).Value;
				}
				if (!string.IsNullOrEmpty(text))
				{
					spclaim2 = this.CreateSecurityGroupClaim(text);
				}
				if (spclaim2 != null)
				{
					pickerEntity = base.CreatePickerEntity();
					SPActiveDirectoryClaimProvider.PopulateSecurityGroupPickerEntity(principal, pickerEntity);
					pickerEntity.Claim = spclaim2;
				}
			}
			else
			{
				ULS.SendTraceTag(5325897U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Unknown principal type '{0}'.", new object[] { Enum.GetName(typeof(SPPrincipalType), principal.PrincipalType) });
			}
			return pickerEntity;
		}

		// Token: 0x0600A86B RID: 43115 RVA: 0x004421E0 File Offset: 0x004403E0
		protected override void FillSchema(SPProviderSchema schema)
		{
			schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.Email, SPResource.GetString("ClaimProvider_SchemaElementNames_Email", new object[0]), SPSchemaElementType.TableViewOnly));
			schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.JobTitle, SPResource.GetString("ClaimProvider_SchemaElementNames_JobTitle", new object[0]), SPSchemaElementType.Both));
			schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.Department, SPResource.GetString("ClaimProvider_SchemaElementNames_Department", new object[0]), SPSchemaElementType.Both));
			schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.SIPAddress, SPResource.GetString("ClaimProvider_SchemaElementNames_SIPAddress", new object[0]), SPSchemaElementType.TableViewOnly));
			schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.WorkPhone, SPResource.GetString("ClaimProvider_SchemaElementNames_WorkPhone", new object[0]), SPSchemaElementType.TableViewOnly));
			schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.Location, SPResource.GetString("ClaimProvider_SchemaElementNames_Location", new object[0]), SPSchemaElementType.TableViewOnly));
		}

		// Token: 0x0600A86C RID: 43116 RVA: 0x004422B4 File Offset: 0x004404B4
		protected override void FillClaimTypes(List<string> claimTypes)
		{
			foreach (SPTrustedClaimTypeInformation sptrustedClaimTypeInformation in base.TrustedLoginProvider.ClaimTypeInformation)
			{
				claimTypes.Add(sptrustedClaimTypeInformation.MappedClaimType);
			}
		}

		// Token: 0x0600A86D RID: 43117 RVA: 0x0044230C File Offset: 0x0044050C
		protected override void FillClaimValueTypes(List<string> claimValueTypes)
		{
			claimValueTypes.Add(SPClaimValueTypes.String);
		}

		// Token: 0x0600A86E RID: 43118 RVA: 0x00442319 File Offset: 0x00440519
		protected override void FillEntityTypes(List<string> entityTypes)
		{
			entityTypes.Add(SPClaimEntityTypes.User);
			entityTypes.Add(SPTrustedClaimProvider.TrustedEntityType);
		}

		// Token: 0x0600A86F RID: 43119 RVA: 0x00442331 File Offset: 0x00440531
		protected override void FillClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> claims)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600A870 RID: 43120 RVA: 0x00442338 File Offset: 0x00440538
		protected override void FillHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels, SPProviderHierarchyTree hierarchy)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600A871 RID: 43121 RVA: 0x00442340 File Offset: 0x00440540
		protected void FillResolve(Uri context, string[] entityTypes, bool inputIsEmailOnly, string resolveInput, List<PickerEntity> resolved)
		{
			SPPrincipalType spprincipalType = this.ConvertEntityTypeToPrincipalTypes(entityTypes);
			bool flag = false;
			IList<SPPrincipalInfo> list = SPActiveDirectoryClaimProvider.ResolvePrincipalInfo(context, spprincipalType, false, false, this.IsUpnIdentity, resolveInput, out flag);
			if (list == null)
			{
				return;
			}
			PickerEntity pickerEntity;
			if (flag && 1 == list.Count && (pickerEntity = this.CreatePickerEntity(list[0])) != null)
			{
				resolved.Add(pickerEntity);
				ULS.SendTraceTag(5325898U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Returning AD resolve match '{0}' for input '{1}'.", new object[] { pickerEntity.Key, resolveInput });
				return;
			}
			if (!inputIsEmailOnly)
			{
				List<PickerEntity> list2 = new List<PickerEntity>();
				foreach (SPPrincipalInfo spprincipalInfo in list)
				{
					pickerEntity = this.CreatePickerEntity(spprincipalInfo);
					if (pickerEntity != null)
					{
						list2.Add(pickerEntity);
					}
				}
				if (list2.Count == 1 && list2[0].Claim != null && SPClaim.EqualClaimValues(list2[0].Claim.Value, resolveInput))
				{
					resolved.Add(list2[0]);
					ULS.SendTraceTag(5325899U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Returning AD resolve match '{0}' for input '{1}'.", new object[]
					{
						list2[0].Key,
						resolveInput
					});
					return;
				}
				if (list2.Count > 0)
				{
					pickerEntity = base.CreatePickerEntity();
					pickerEntity.IsResolved = false;
					pickerEntity.DisplayText = resolveInput;
					pickerEntity.MultipleMatches.AddRange(list2);
					resolved.Add(pickerEntity);
				}
			}
		}

		// Token: 0x0600A872 RID: 43122 RVA: 0x004424D8 File Offset: 0x004406D8
		protected override void FillResolve(Uri context, string[] entityTypes, string resolveInput, List<PickerEntity> resolved)
		{
			this.FillResolve(context, entityTypes, false, resolveInput, resolved);
		}

		// Token: 0x0600A873 RID: 43123 RVA: 0x004424E8 File Offset: 0x004406E8
		protected override void FillResolve(Uri context, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved)
		{
			if (this.IsClaimResolvable(resolveInput))
			{
				SPPrincipalType spprincipalType = this.ConvertEntityTypeToPrincipalTypes(entityTypes);
				if (this.AreClaimTypeAndPrincipalTypeCompatible(resolveInput.ClaimType, spprincipalType))
				{
					bool flag = SPClaimTypes.Equals(global::System.IdentityModel.Claims.ClaimTypes.Email, resolveInput.ClaimType);
					this.FillResolve(context, entityTypes, flag, resolveInput.Value, resolved);
				}
			}
		}

		// Token: 0x0600A874 RID: 43124 RVA: 0x00442538 File Offset: 0x00440738
		protected override void FillSearch(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount, SPProviderHierarchyTree searchTree)
		{
			SPPrincipalType spprincipalType = this.ConvertEntityTypeToPrincipalTypes(entityTypes);
			IList<SPPrincipalInfo> list = SPActiveDirectoryClaimProvider.SearchPrincipalInfo(context, spprincipalType, searchPattern, this.IsUpnIdentity, hierarchyNodeID, maxCount);
			foreach (SPPrincipalInfo spprincipalInfo in list)
			{
				PickerEntity pickerEntity = this.CreatePickerEntity(spprincipalInfo);
				if (pickerEntity != null)
				{
					searchTree.AddEntity(pickerEntity);
				}
			}
		}

		// Token: 0x040060CB RID: 24779
		private SPTrustedBackedByActiveDirectoryIdentityType m_IdentityValueType;
	}
}
