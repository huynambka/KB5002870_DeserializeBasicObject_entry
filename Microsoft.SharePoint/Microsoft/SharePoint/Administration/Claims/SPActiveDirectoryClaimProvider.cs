using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Claims;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001031 RID: 4145
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPActiveDirectoryClaimProvider : SPClaimProvider
	{
		// Token: 0x0600A785 RID: 42885 RVA: 0x0043D1B8 File Offset: 0x0043B3B8
		public SPActiveDirectoryClaimProvider(string displayName)
			: base(displayName)
		{
		}

		// Token: 0x0600A786 RID: 42886 RVA: 0x0043D1C4 File Offset: 0x0043B3C4
		private static bool FilterUserNonServiceAccount(SPPrincipalInfo principal)
		{
			return false;
		}

		// Token: 0x0600A787 RID: 42887 RVA: 0x0043D1D4 File Offset: 0x0043B3D4
		private static bool IsEmailResolveDisabled()
		{
			bool flag = false;
			if (SPActiveDirectoryClaimProvider.s_DisableEmailResolveSet)
			{
				flag = SPActiveDirectoryClaimProvider.s_DisableEmailResolve;
			}
			else
			{
				lock (SPActiveDirectoryClaimProvider.s_DisableEmailResolveLockOject)
				{
					if (SPActiveDirectoryClaimProvider.s_DisableEmailResolveSet)
					{
						flag = SPActiveDirectoryClaimProvider.s_DisableEmailResolve;
					}
					else if (SPActiveDirectoryClaimProvider.s_DisableEmailResolveSet = SPClaimProvider.TryGetBooleanConfigurationSwitch(SPFarm.Local, "disable-active-directory-resolve", out SPActiveDirectoryClaimProvider.s_DisableEmailResolve))
					{
						flag = SPActiveDirectoryClaimProvider.s_DisableEmailResolve;
					}
					else
					{
						ULS.SendTraceTag(9244883U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "The {0} property is not set at the farm level.", new object[] { "disable-active-directory-resolve" });
					}
				}
			}
			return flag;
		}

		// Token: 0x0600A788 RID: 42888 RVA: 0x0043D278 File Offset: 0x0043B478
		internal static bool IsEmailResolveDisabled(SPWebApplication webApplication)
		{
			bool flag = SPActiveDirectoryClaimProvider.IsEmailResolveDisabled();
			bool flag2 = false;
			if (null == webApplication)
			{
				ULS.SendTraceTag(9244884U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "IsEmailResolveDisabled: Did not recieve web application, deciding based on farm setting only.");
				return flag;
			}
			SPActiveDirectoryClaimProvider.s_WebAppDisableEmailResolveSet = SPClaimProvider.TryGetBooleanConfigurationSwitch(webApplication, "disable-active-directory-resolve", out flag2);
			bool flag3;
			if (SPActiveDirectoryClaimProvider.s_WebAppDisableEmailResolveSet && flag2)
			{
				ULS.SendTraceTag(9244885U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Disabling email resolve for active directory based on SPWebapplication configuration. SPWebApplication: '{0}'", new object[] { webApplication.Id });
				flag3 = true;
			}
			else if (SPActiveDirectoryClaimProvider.s_WebAppDisableEmailResolveSet && !flag2)
			{
				ULS.SendTraceTag(9244886U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Enabling email resolve for active directory based on SPWebapplication configuration. SPWebApplication: '{0}'", new object[] { webApplication.Id });
				flag3 = false;
			}
			else if (SPActiveDirectoryClaimProvider.s_DisableEmailResolveSet && flag)
			{
				ULS.SendTraceTag(9244887U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Disabling email resolve for active directory based on SPFarm configuration.");
				flag3 = true;
			}
			else if (SPActiveDirectoryClaimProvider.s_DisableEmailResolveSet && !flag)
			{
				ULS.SendTraceTag(9244888U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Enabling email resolve for active directory based on SPFarm configuration.");
				flag3 = false;
			}
			else
			{
				ULS.SendTraceTag(9244889U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Defaulting to enabling email resolve for active directory due to lack of configuration on SPFarm and SPWebapplication. SPWebApplication: '{0}'", new object[] { webApplication.Id });
				flag3 = false;
			}
			return flag3;
		}

		// Token: 0x0600A789 RID: 42889 RVA: 0x0043D3B8 File Offset: 0x0043B5B8
		private static bool IsNT4StyleAccountName(string input)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(input))
			{
				flag = false;
			}
			else
			{
				string[] array = input.Split(new char[] { '\\' });
				if (2 == array.Length && 0 < array[0].Length && 0 < array[1].Length)
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600A78A RID: 42890 RVA: 0x0043D408 File Offset: 0x0043B608
		private static void GetSiteAndWebForContext(Uri context, out SPSite site, out SPWeb web)
		{
			bool flag = !SPThreadContext.Items.Contains("SPActiveDirectoryClaimProviderIgnoreContext");
			string text = context.AbsoluteUri;
			site = null;
			web = null;
			if (!flag && SPClaimsOperationContext.Current != null && SPClaimsOperationSource.SiteWithSiteSubscription == SPClaimsOperationContext.Current.Source)
			{
				flag = true;
				text = SPClaimsOperationContext.Current.Uri.AbsoluteUri;
			}
			if (flag)
			{
				bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
				try
				{
					try
					{
						SPSecurity.CatchAccessDeniedException = false;
						site = new SPSite(text);
						if (site != null)
						{
							web = site.OpenWeb();
						}
						if (!web.Exists)
						{
							web = null;
						}
					}
					catch
					{
						if (site != null)
						{
							site.Dispose();
							web = null;
						}
					}
					return;
				}
				finally
				{
					SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
					ULS.SendTraceTag(4776130U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Using the SPWeb and SPSite. Uri: '{0}', SPSite: '{1}', SPWeb: '{2}'.", new object[]
					{
						context,
						(site == null) ? Guid.Empty : site.ID,
						(web == null) ? Guid.Empty : web.ID
					});
				}
			}
			ULS.SendTraceTag(4776131U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Ingnoring the SPWeb context due to thread flag. Uri: '{0}'.", new object[] { context });
		}

		// Token: 0x0600A78B RID: 42891 RVA: 0x0043D548 File Offset: 0x0043B748
		private static bool AreClaimTypeAndPrincipalTypeCompatible(string claimType, SPPrincipalType pricipalType)
		{
			bool flag = false;
			if ((SPClaimTypes.Equals(claimType, SPActiveDirectoryClaimProvider.UserClaimType) || SPClaimTypes.Equals(claimType, SPActiveDirectoryClaimProvider.EmailClaimType)) && (pricipalType & SPPrincipalType.User) == SPPrincipalType.User)
			{
				flag = true;
			}
			else if (SPClaimTypes.Equals(claimType, SPActiveDirectoryClaimProvider.DistributionListClaimType) && (pricipalType & SPPrincipalType.DistributionList) == SPPrincipalType.DistributionList)
			{
				flag = true;
			}
			else if (SPClaimTypes.Equals(claimType, SPActiveDirectoryClaimProvider.SecurityGroupClaimType) && (pricipalType & SPPrincipalType.SecurityGroup) == SPPrincipalType.SecurityGroup)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600A78C RID: 42892 RVA: 0x0043D5A8 File Offset: 0x0043B7A8
		private PickerEntity CreateUserPickerEntity(SPPrincipalInfo principal)
		{
			if (principal == null)
			{
				throw new ArgumentNullException("principal");
			}
			PickerEntity pickerEntity = base.CreatePickerEntity();
			SPActiveDirectoryClaimProvider.PopulateUserPickerEntity(principal, pickerEntity);
			return pickerEntity;
		}

		// Token: 0x0600A78D RID: 42893 RVA: 0x0043D5D4 File Offset: 0x0043B7D4
		internal static void PopulateUserPickerEntity(SPPrincipalInfo principal, PickerEntity entity)
		{
			if (principal == null)
			{
				throw new ArgumentNullException("principal");
			}
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			entity.Claim = SPActiveDirectoryClaimProvider.CreateUserClaim(principal.LoginName);
			entity.EntityType = SPActiveDirectoryClaimProvider.UserEntityType;
			entity.EntityGroupName = SPResource.GetString("ClaimProvider_EntityGroupDisplayName_User", new object[0]);
			entity.DisplayText = principal.DisplayName;
			entity.Description = principal.LoginName;
			entity.HierarchyIdentifier = principal.LoginName;
			entity.EntityData[PeopleEditorEntityDataKeys.JobTitle] = principal.JobTitle;
			entity.EntityData[PeopleEditorEntityDataKeys.Email] = principal.Email;
			entity.EntityData[PeopleEditorEntityDataKeys.SIPAddress] = principal.SIPAddress;
			entity.EntityData[PeopleEditorEntityDataKeys.Department] = principal.Department;
			entity.EntityData[PeopleEditorEntityDataKeys.MobilePhone] = principal.Mobile;
			entity.IsResolved = true;
		}

		// Token: 0x0600A78E RID: 42894 RVA: 0x0043D6C8 File Offset: 0x0043B8C8
		private PickerEntity CreateDistributionListPickerEntity(SPPrincipalInfo principal)
		{
			if (principal == null)
			{
				throw new ArgumentNullException("principal");
			}
			PickerEntity pickerEntity = base.CreatePickerEntity();
			SPActiveDirectoryClaimProvider.PopulateDistributionListPickerEntity(principal, pickerEntity);
			return pickerEntity;
		}

		// Token: 0x0600A78F RID: 42895 RVA: 0x0043D6F4 File Offset: 0x0043B8F4
		internal static void PopulateDistributionListPickerEntity(SPPrincipalInfo principal, PickerEntity entity)
		{
			if (principal == null)
			{
				throw new ArgumentNullException("principal");
			}
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			entity.Claim = SPActiveDirectoryClaimProvider.CreateDistributionListClaim(principal.SID);
			entity.EntityType = SPActiveDirectoryClaimProvider.DistributionListEntityType;
			entity.EntityGroupName = SPResource.GetString("ClaimProvider_EntityGroupDisplayName_DistributionList", new object[0]);
			entity.DisplayText = principal.DisplayName;
			entity.Description = principal.LoginName;
			entity.EntityData[PeopleEditorEntityDataKeys.Email] = principal.Email;
			entity.IsResolved = true;
		}

		// Token: 0x0600A790 RID: 42896 RVA: 0x0043D784 File Offset: 0x0043B984
		private PickerEntity CreateSecurityGroupPickerEntity(Uri context, SPPrincipalInfo principal)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(34203290U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "principal", principal);
			PickerEntity pickerEntity = base.CreatePickerEntity();
			SPActiveDirectoryClaimProvider.PopulateSecurityGroupPickerEntity(principal, pickerEntity);
			return pickerEntity;
		}

		// Token: 0x0600A791 RID: 42897 RVA: 0x0043D7BC File Offset: 0x0043B9BC
		internal static void PopulateSecurityGroupPickerEntity(SPPrincipalInfo principal, PickerEntity entity)
		{
			if (principal == null)
			{
				throw new ArgumentNullException("principal");
			}
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			string text = principal.SID;
			if (string.IsNullOrEmpty(text))
			{
				text = new NTAccount(principal.LoginName).Translate(typeof(SecurityIdentifier)).Value;
			}
			entity.Claim = SPActiveDirectoryClaimProvider.CreateSecurityGroupClaim(text);
			entity.EntityType = SPActiveDirectoryClaimProvider.SecurityGroupEntityType;
			entity.EntityGroupName = SPResource.GetString("ClaimProvider_EntityGroupDisplayName_SecurityGroup", new object[0]);
			entity.DisplayText = principal.DisplayName;
			entity.Description = principal.LoginName;
			entity.EntityData[PeopleEditorEntityDataKeys.Email] = principal.Email;
			entity.IsResolved = true;
		}

		// Token: 0x0600A792 RID: 42898 RVA: 0x0043D878 File Offset: 0x0043BA78
		private PickerEntity CreatePickerEntity(Uri context, SPPrincipalInfo principal)
		{
			if (principal == null)
			{
				throw new ArgumentNullException("principal");
			}
			PickerEntity pickerEntity = null;
			if (principal.PrincipalType == SPPrincipalType.User)
			{
				pickerEntity = this.CreateUserPickerEntity(principal);
			}
			else if (principal.PrincipalType == SPPrincipalType.DistributionList)
			{
				pickerEntity = this.CreateDistributionListPickerEntity(principal);
			}
			else if (principal.PrincipalType == SPPrincipalType.SecurityGroup)
			{
				pickerEntity = this.CreateSecurityGroupPickerEntity(context, principal);
			}
			else
			{
				ULS.SendTraceTag(1634481526U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Unknown principal type. Value: '{0}'.", new object[] { principal.PrincipalType });
			}
			return pickerEntity;
		}

		// Token: 0x0600A793 RID: 42899 RVA: 0x0043D8FC File Offset: 0x0043BAFC
		private static SPPrincipalType ConvertEntityTypeToPrincipalTypes(string entityType)
		{
			SPPrincipalType spprincipalType = SPPrincipalType.None;
			if (entityType == null)
			{
				throw new ArgumentNullException("entityTypes");
			}
			if (SPClaimEntityTypes.Equals(SPActiveDirectoryClaimProvider.UserEntityType, entityType))
			{
				spprincipalType = SPPrincipalType.User;
			}
			else if (SPClaimEntityTypes.Equals(SPActiveDirectoryClaimProvider.DistributionListEntityType, entityType))
			{
				spprincipalType = SPPrincipalType.DistributionList;
			}
			else if (SPClaimEntityTypes.Equals(SPActiveDirectoryClaimProvider.SecurityGroupEntityType, entityType))
			{
				spprincipalType = SPPrincipalType.SecurityGroup;
			}
			return spprincipalType;
		}

		// Token: 0x0600A794 RID: 42900 RVA: 0x0043D94C File Offset: 0x0043BB4C
		private static SPPrincipalType ConvertEntityTypeToPrincipalTypes(string[] entityTypes)
		{
			SPPrincipalType spprincipalType = SPPrincipalType.None;
			if (entityTypes == null)
			{
				spprincipalType = SPPrincipalType.All;
			}
			else
			{
				foreach (string text in entityTypes)
				{
					spprincipalType |= SPActiveDirectoryClaimProvider.ConvertEntityTypeToPrincipalTypes(text);
				}
			}
			return spprincipalType;
		}

		// Token: 0x0600A795 RID: 42901 RVA: 0x0043D981 File Offset: 0x0043BB81
		internal static bool IsClaimResolvable(SPClaim claim)
		{
			return SPActiveDirectoryClaimProvider.IsClaimResolvable(null, claim);
		}

		// Token: 0x0600A796 RID: 42902 RVA: 0x0043D98C File Offset: 0x0043BB8C
		internal static bool IsClaimResolvable(SPWebApplication webApplication, SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			bool flag = false;
			if (SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.UserClaimType, claim.ClaimType) && SPClaimValueTypes.Equals(SPActiveDirectoryClaimProvider.UserClaimValueType, claim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Windows, claim.OriginalIssuer))
			{
				flag = true;
			}
			if (!flag && SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.DistributionListClaimType, claim.ClaimType) && SPClaimValueTypes.Equals(SPActiveDirectoryClaimProvider.DistributionListClaimValueType, claim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.ClaimProvider, claim.OriginalIssuer) && string.Equals(SPOriginalIssuers.GetIssuerIdentifier(claim.OriginalIssuer), SPClaimProviderNames.ActiveDirectory, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			if (!flag && SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.SecurityGroupClaimType, claim.ClaimType) && SPClaimValueTypes.Equals(SPActiveDirectoryClaimProvider.SecurityGroupClaimValueType, claim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Windows, claim.OriginalIssuer))
			{
				flag = true;
			}
			if (!flag && SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.EmailClaimType, claim.ClaimType) && SPClaimValueTypes.Equals(SPActiveDirectoryClaimProvider.EmailClaimValueType, claim.ValueType))
			{
				if (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Windows, claim.OriginalIssuer))
				{
					flag = true;
				}
				else if (!SPGlobal.GetIsSPO(true) && SPActiveDirectoryClaimProvider.IsEmailResolveDisabled(webApplication))
				{
					flag = false;
				}
				else if (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claim.OriginalIssuer))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600A797 RID: 42903 RVA: 0x0043DAC8 File Offset: 0x0043BCC8
		private static SPWeb GetCachedWebIfPossible(Uri context, SPSite site)
		{
			Uri uri = null;
			SPWeb spweb = null;
			if (context == null)
			{
				ULS.SendTraceTag(1079197U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "No context for web.");
				return null;
			}
			if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				spweb = SPContext.Current.Web;
				string url = spweb.Url;
				if (!string.IsNullOrEmpty(url))
				{
					uri = new Uri(url);
				}
				if (uri != null && uri.IsAbsoluteUri && Uri.Compare(uri, context, UriComponents.AbsoluteUri, UriFormat.SafeUnescaped, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return spweb;
				}
			}
			if (site != null)
			{
				spweb = site.OpenWeb();
			}
			if (spweb != null && !spweb.Exists)
			{
				spweb = null;
			}
			return spweb;
		}

		// Token: 0x0600A798 RID: 42904 RVA: 0x0043DB6C File Offset: 0x0043BD6C
		protected override void FillDefaultLocalizedDisplayName(CultureInfo culture, out string localizedName)
		{
			if (culture == null)
			{
				throw new ArgumentNullException("culture");
			}
			localizedName = SPResource.GetString(culture, "ClaimProvider_ActiveDirectory_DisplayName", new object[0]);
		}

		// Token: 0x0600A799 RID: 42905 RVA: 0x0043DB90 File Offset: 0x0043BD90
		protected override void FillSchema(SPProviderSchema schema)
		{
			schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.Email, SPResource.GetString("ClaimProvider_SchemaElementNames_Email", new object[0]), SPSchemaElementType.TableViewOnly));
			schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.JobTitle, SPResource.GetString("ClaimProvider_SchemaElementNames_JobTitle", new object[0]), SPSchemaElementType.Both));
			schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.Department, SPResource.GetString("ClaimProvider_SchemaElementNames_Department", new object[0]), SPSchemaElementType.Both));
			schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.SIPAddress, SPResource.GetString("ClaimProvider_SchemaElementNames_SIPAddress", new object[0]), SPSchemaElementType.TableViewOnly));
			schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.WorkPhone, SPResource.GetString("ClaimProvider_SchemaElementNames_WorkPhone", new object[0]), SPSchemaElementType.TableViewOnly));
			schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.Location, SPResource.GetString("ClaimProvider_SchemaElementNames_Location", new object[0]), SPSchemaElementType.TableViewOnly));
		}

		// Token: 0x0600A79A RID: 42906 RVA: 0x0043DC63 File Offset: 0x0043BE63
		protected override void FillClaimTypes(List<string> claimTypes)
		{
			claimTypes.Add(SPActiveDirectoryClaimProvider.DistributionListClaimType);
			claimTypes.Add(SPActiveDirectoryClaimProvider.SecurityGroupClaimType);
			claimTypes.Add(SPActiveDirectoryClaimProvider.UserClaimType);
		}

		// Token: 0x0600A79B RID: 42907 RVA: 0x0043DC86 File Offset: 0x0043BE86
		protected override void FillClaimValueTypes(List<string> claimValueTypes)
		{
			claimValueTypes.Add(SPActiveDirectoryClaimProvider.DistributionListClaimValueType);
			claimValueTypes.Add(SPActiveDirectoryClaimProvider.SecurityGroupClaimValueType);
			claimValueTypes.Add(SPActiveDirectoryClaimProvider.UserClaimValueType);
		}

		// Token: 0x0600A79C RID: 42908 RVA: 0x0043DCA9 File Offset: 0x0043BEA9
		protected override void FillEntityTypes(List<string> entityTypes)
		{
			entityTypes.Add(SPActiveDirectoryClaimProvider.DistributionListEntityType);
			entityTypes.Add(SPActiveDirectoryClaimProvider.SecurityGroupEntityType);
			entityTypes.Add(SPActiveDirectoryClaimProvider.UserEntityType);
		}

		// Token: 0x0600A79D RID: 42909 RVA: 0x0043DCCC File Offset: 0x0043BECC
		protected override void FillClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> claims)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600A79E RID: 42910 RVA: 0x0043DCD3 File Offset: 0x0043BED3
		protected override void FillHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels, SPProviderHierarchyTree hierarchy)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600A79F RID: 42911 RVA: 0x0043DCDC File Offset: 0x0043BEDC
		internal static IList<SPPrincipalInfo> ResolvePrincipalInfo(Uri context, SPPrincipalType principalType, bool inputIsEmailOnly, bool disableEmailResolve, bool resolveIncludesUpnProperty, string resolveInput, out bool resolved)
		{
			ULS.SendTraceTag(4776132U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Calling AD FillResolve. Context: '{0}', InputIsEmailOnly: '{1}', ResolveInput: '<name>{2}</name>'.", new object[] { context, inputIsEmailOnly, resolveInput });
			IList<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
			SPSite spsite = null;
			SPWeb spweb = null;
			resolved = false;
			if (SPGlobal.IsSPO && SPActiveDirectoryClaimProvider.IsNT4StyleAccountName(resolveInput))
			{
				spweb = null;
				spsite = null;
				ULS.SendTraceTag(4776133U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "The input is windows account name so we are discarding web level scoping for AD resolve. Uri: '{0}', ResolveInput: '<name>{1}</name>'.", new object[] { context, resolveInput });
			}
			else
			{
				SPActiveDirectoryClaimProvider.GetSiteAndWebForContext(context, out spsite, out spweb);
			}
			try
			{
				SPWebApplication spwebApplication = SPWebApplication.Lookup(context);
				SPPrincipalInfo spprincipalInfo = SPUtility.ResolveWindowsPrincipal(spweb, spwebApplication, resolveInput, principalType, inputIsEmailOnly, resolveIncludesUpnProperty);
				if (spprincipalInfo != null)
				{
					if (inputIsEmailOnly && MatchType.EmailAddress == spprincipalInfo.MatchType && disableEmailResolve)
					{
						ULS.SendTraceTag(2466693U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Dicarding match for input because it is email match and feature is disabled. Match: '<name>{0}</name>', ResolveInput: '<name>{1}</name>'.", new object[] { spprincipalInfo.LoginName, resolveInput });
					}
					else
					{
						resolved = true;
						list.Add(spprincipalInfo);
					}
				}
				else if (!inputIsEmailOnly)
				{
					int num = 10;
					bool flag = false;
					if (spweb != null)
					{
						list = SPUtility.SearchPrincipals(spweb, resolveInput, resolveIncludesUpnProperty, principalType, SPPrincipalSource.Windows, null, num, out flag);
					}
					else
					{
						list = SPUtility.SearchWindowsPrincipals(spwebApplication, resolveInput, resolveIncludesUpnProperty, principalType, num, out flag);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16861320U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Error resolving principal. ResolveInput: '<name>{0}</name>', Exception: '{1}'.", new object[] { resolveInput, ex });
				throw;
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Dispose();
				}
			}
			return list;
		}

		// Token: 0x0600A7A0 RID: 42912 RVA: 0x0043DE74 File Offset: 0x0043C074
		private void FillResolve(Uri context, string[] entityTypes, bool inputIsEmailOnly, string resolveInput, List<PickerEntity> resolved)
		{
			this.FillResolve(context, null, entityTypes, inputIsEmailOnly, resolveInput, resolved);
		}

		// Token: 0x0600A7A1 RID: 42913 RVA: 0x0043DE84 File Offset: 0x0043C084
		private void FillResolve(Uri context, SPWebApplication webApplication, string[] entityTypes, bool inputIsEmailOnly, string resolveInput, List<PickerEntity> resolved)
		{
			SPPrincipalType spprincipalType = SPActiveDirectoryClaimProvider.ConvertEntityTypeToPrincipalTypes(entityTypes);
			bool flag = false;
			bool flag2 = false;
			if (!SPGlobal.GetIsSPO(true))
			{
				if (webApplication == null)
				{
					webApplication = SPWebApplication.Lookup(context);
				}
				flag2 = SPActiveDirectoryClaimProvider.IsEmailResolveDisabled(webApplication);
				ULS.SendTraceTag(9244890U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Email resolve disable value is '{0}'", new object[] { flag2 });
			}
			IList<SPPrincipalInfo> list = SPActiveDirectoryClaimProvider.ResolvePrincipalInfo(context, spprincipalType, inputIsEmailOnly, flag2, false, resolveInput, out flag);
			if (list == null)
			{
				return;
			}
			PickerEntity pickerEntity;
			if (!flag || 1 != list.Count || (pickerEntity = this.CreatePickerEntity(context, list[0])) == null)
			{
				if (!inputIsEmailOnly)
				{
					List<PickerEntity> list2 = new List<PickerEntity>();
					foreach (SPPrincipalInfo spprincipalInfo in list)
					{
						if (inputIsEmailOnly && MatchType.EmailAddress == spprincipalInfo.MatchType && flag2)
						{
							ULS.SendTraceTag(2466694U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Dicarding AD suggested resolve match because it is email match and feature is disabled. Match: '<name>{0}</name>', ResolveInput: '<name>{1}</name>'.", new object[] { spprincipalInfo.LoginName, resolveInput });
						}
						else if (SPActiveDirectoryClaimProvider.FilterUserNonServiceAccount(spprincipalInfo))
						{
							ULS.SendTraceTag(35733977U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Dicarding AD suggested resolve match because it is being filtered. Match: '<name>{0}</name>', ResolveInput: '<name>{1}</name>'.", new object[] { spprincipalInfo.LoginName, resolveInput });
						}
						else
						{
							pickerEntity = this.CreatePickerEntity(context, spprincipalInfo);
							if (pickerEntity != null)
							{
								list2.Add(pickerEntity);
								ULS.SendTraceTag(1634481713U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Returning AD suggested resolve match. Match: '<name>{0}</name>', ResolveInput: '<name>{1}</name>'.", new object[] { pickerEntity.Key, resolveInput });
							}
						}
					}
					if (list2.Count == 1 && list2[0].Claim != null && SPClaim.EqualClaimValues(list2[0].Claim.Value, resolveInput))
					{
						resolved.Add(list2[0]);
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
				return;
			}
			if (SPActiveDirectoryClaimProvider.FilterUserNonServiceAccount(list[0]))
			{
				ULS.SendTraceTag(35733976U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Dicarding AD suggested resolve match because it is being filtered. Match: '<name>{0}</name>', ResolveInput: '<name>{1}</name>'.", new object[]
				{
					list[0].LoginName,
					resolveInput
				});
				return;
			}
			resolved.Add(pickerEntity);
			ULS.SendTraceTag(1634481712U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Returning AD resolve match. Match: '<name>{0}</name>', ResolveInput: '<name>{1}</name>'.", new object[] { pickerEntity.Key, resolveInput });
		}

		// Token: 0x0600A7A2 RID: 42914 RVA: 0x0043E150 File Offset: 0x0043C350
		protected override void FillResolve(Uri context, string[] entityTypes, string resolveInput, List<PickerEntity> resolved)
		{
			this.FillResolve(context, entityTypes, false, resolveInput, resolved);
		}

		// Token: 0x0600A7A3 RID: 42915 RVA: 0x0043E160 File Offset: 0x0043C360
		protected override void FillResolve(Uri context, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved)
		{
			SPWebApplication spwebApplication = null;
			if (!SPGlobal.GetIsSPO(true))
			{
				spwebApplication = SPWebApplication.Lookup(context);
			}
			if (SPActiveDirectoryClaimProvider.IsClaimResolvable(spwebApplication, resolveInput))
			{
				SPPrincipalType spprincipalType = SPActiveDirectoryClaimProvider.ConvertEntityTypeToPrincipalTypes(entityTypes);
				if (SPActiveDirectoryClaimProvider.AreClaimTypeAndPrincipalTypeCompatible(resolveInput.ClaimType, spprincipalType))
				{
					bool flag = SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.EmailClaimType, resolveInput.ClaimType);
					this.FillResolve(context, spwebApplication, entityTypes, flag, resolveInput.Value, resolved);
				}
			}
		}

		// Token: 0x0600A7A4 RID: 42916 RVA: 0x0043E1C0 File Offset: 0x0043C3C0
		internal static IList<SPPrincipalInfo> SearchPrincipalInfo(Uri context, SPPrincipalType principalType, string searchPattern, bool searchUpnProperty, string hierarchyNodeID, int maxCount)
		{
			SPWeb spweb = null;
			SPSite spsite = null;
			IList<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
			if (!SPThreadContext.Items.Contains("SPActiveDirectoryClaimProviderIgnoreContext"))
			{
				bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
				try
				{
					SPSecurity.CatchAccessDeniedException = false;
					spsite = new SPSite(context.AbsoluteUri);
					spweb = SPActiveDirectoryClaimProvider.GetCachedWebIfPossible(context, spsite);
				}
				catch
				{
					if (spsite != null)
					{
						spsite.Dispose();
						spweb = null;
					}
				}
				finally
				{
					SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
				}
			}
			try
			{
				bool flag = false;
				if (spweb != null)
				{
					list = SPUtility.SearchPrincipals(spweb, searchPattern, searchUpnProperty, principalType, SPPrincipalSource.Windows, null, maxCount, out flag);
				}
				else
				{
					SPWebApplication spwebApplication = SPWebApplication.Lookup(context);
					list = SPUtility.SearchWindowsPrincipals(spwebApplication, searchPattern, searchUpnProperty, principalType, maxCount, out flag);
				}
			}
			catch
			{
				throw;
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Dispose();
				}
			}
			return list;
		}

		// Token: 0x0600A7A5 RID: 42917 RVA: 0x0043E298 File Offset: 0x0043C498
		protected override void FillSearch(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount, SPProviderHierarchyTree searchTree)
		{
			SPPrincipalType spprincipalType = SPActiveDirectoryClaimProvider.ConvertEntityTypeToPrincipalTypes(entityTypes);
			IList<SPPrincipalInfo> list = SPActiveDirectoryClaimProvider.SearchPrincipalInfo(context, spprincipalType, searchPattern, false, hierarchyNodeID, maxCount);
			foreach (SPPrincipalInfo spprincipalInfo in list)
			{
				if (SPActiveDirectoryClaimProvider.FilterUserNonServiceAccount(spprincipalInfo))
				{
					ULS.SendTraceTag(35733978U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Discarding match because it is being filtered. Match: '<name>{0}</name>', Input: '<name>{1}</name>'.", new object[] { spprincipalInfo.LoginName, searchPattern });
				}
				else
				{
					PickerEntity pickerEntity = this.CreatePickerEntity(context, spprincipalInfo);
					if (pickerEntity != null)
					{
						searchTree.AddEntity(pickerEntity);
					}
				}
			}
		}

		// Token: 0x170032E6 RID: 13030
		// (get) Token: 0x0600A7A6 RID: 42918 RVA: 0x0043E348 File Offset: 0x0043C548
		private static string UserClaimType
		{
			get
			{
				return SPClaimTypes.UserLogonName;
			}
		}

		// Token: 0x170032E7 RID: 13031
		// (get) Token: 0x0600A7A7 RID: 42919 RVA: 0x0043E34F File Offset: 0x0043C54F
		private static string UserClaimValueType
		{
			get
			{
				return SPClaimValueTypes.String;
			}
		}

		// Token: 0x170032E8 RID: 13032
		// (get) Token: 0x0600A7A8 RID: 42920 RVA: 0x0043E356 File Offset: 0x0043C556
		private static string UserEntityType
		{
			get
			{
				return SPClaimEntityTypes.User;
			}
		}

		// Token: 0x170032E9 RID: 13033
		// (get) Token: 0x0600A7A9 RID: 42921 RVA: 0x0043E35D File Offset: 0x0043C55D
		internal static string EmailClaimType
		{
			get
			{
				return global::System.IdentityModel.Claims.ClaimTypes.Email;
			}
		}

		// Token: 0x170032EA RID: 13034
		// (get) Token: 0x0600A7AA RID: 42922 RVA: 0x0043E364 File Offset: 0x0043C564
		internal static string EmailClaimValueType
		{
			get
			{
				return SPClaimValueTypes.String;
			}
		}

		// Token: 0x170032EB RID: 13035
		// (get) Token: 0x0600A7AB RID: 42923 RVA: 0x0043E36B File Offset: 0x0043C56B
		internal static string DistributionListClaimType
		{
			get
			{
				return SPClaimTypes.GroupSid;
			}
		}

		// Token: 0x170032EC RID: 13036
		// (get) Token: 0x0600A7AC RID: 42924 RVA: 0x0043E372 File Offset: 0x0043C572
		internal static string DistributionListClaimValueType
		{
			get
			{
				return SPClaimValueTypes.String;
			}
		}

		// Token: 0x170032ED RID: 13037
		// (get) Token: 0x0600A7AD RID: 42925 RVA: 0x0043E379 File Offset: 0x0043C579
		private static string DistributionListEntityType
		{
			get
			{
				return SPClaimEntityTypes.DistributionList;
			}
		}

		// Token: 0x170032EE RID: 13038
		// (get) Token: 0x0600A7AE RID: 42926 RVA: 0x0043E380 File Offset: 0x0043C580
		internal static string SecurityGroupClaimType
		{
			get
			{
				return SPClaimTypes.GroupSid;
			}
		}

		// Token: 0x170032EF RID: 13039
		// (get) Token: 0x0600A7AF RID: 42927 RVA: 0x0043E387 File Offset: 0x0043C587
		internal static string SecurityGroupClaimValueType
		{
			get
			{
				return SPClaimValueTypes.String;
			}
		}

		// Token: 0x170032F0 RID: 13040
		// (get) Token: 0x0600A7B0 RID: 42928 RVA: 0x0043E38E File Offset: 0x0043C58E
		private static string SecurityGroupEntityType
		{
			get
			{
				return SPClaimEntityTypes.SecurityGroup;
			}
		}

		// Token: 0x170032F1 RID: 13041
		// (get) Token: 0x0600A7B1 RID: 42929 RVA: 0x0043E395 File Offset: 0x0043C595
		public override string Name
		{
			get
			{
				return SPClaimProviderNames.ActiveDirectory;
			}
		}

		// Token: 0x170032F2 RID: 13042
		// (get) Token: 0x0600A7B2 RID: 42930 RVA: 0x0043E39C File Offset: 0x0043C59C
		public override bool SupportsEntityInformation
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170032F3 RID: 13043
		// (get) Token: 0x0600A7B3 RID: 42931 RVA: 0x0043E39F File Offset: 0x0043C59F
		public override bool SupportsHierarchy
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170032F4 RID: 13044
		// (get) Token: 0x0600A7B4 RID: 42932 RVA: 0x0043E3A2 File Offset: 0x0043C5A2
		public override bool SupportsResolve
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170032F5 RID: 13045
		// (get) Token: 0x0600A7B5 RID: 42933 RVA: 0x0043E3A5 File Offset: 0x0043C5A5
		public override bool SupportsSearch
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600A7B6 RID: 42934 RVA: 0x0043E3A8 File Offset: 0x0043C5A8
		public static bool IsUserClaim(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			return SPActiveDirectoryClaimProvider.IsUserClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x0600A7B7 RID: 42935 RVA: 0x0043E3D8 File Offset: 0x0043C5D8
		public static bool IsUserClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (claimValue == null)
			{
				throw new ArgumentNullException("claimValue");
			}
			if (claimValueType == null)
			{
				throw new ArgumentNullException("claimValueType");
			}
			if (claimOriginalIssuer == null)
			{
				throw new ArgumentNullException("claimOriginalIssuer");
			}
			bool flag = false;
			if (SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.UserClaimType, claimType) && SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.UserClaimValueType, claimValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Windows, claimOriginalIssuer))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600A7B8 RID: 42936 RVA: 0x0043E446 File Offset: 0x0043C646
		public static SPClaim CreateUserClaim(string samAccountName)
		{
			if (samAccountName == null)
			{
				throw new ArgumentNullException("samAccountName");
			}
			return new SPClaim(SPActiveDirectoryClaimProvider.UserClaimType, samAccountName, SPActiveDirectoryClaimProvider.UserClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.Windows));
		}

		// Token: 0x0600A7B9 RID: 42937 RVA: 0x0043E46D File Offset: 0x0043C66D
		internal static bool IsUserKeyClaim(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			return SPActiveDirectoryClaimProvider.IsUserKeyClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x0600A7BA RID: 42938 RVA: 0x0043E49C File Offset: 0x0043C69C
		internal static bool IsUserKeyClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (claimValue == null)
			{
				throw new ArgumentNullException("claimValue");
			}
			if (claimValueType == null)
			{
				throw new ArgumentNullException("claimValueType");
			}
			if (claimOriginalIssuer == null)
			{
				throw new ArgumentNullException("claimOriginalIssuer");
			}
			bool flag = false;
			if (SPClaimTypes.Equals(SPClaimTypes.PrimarySid, claimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Windows, claimOriginalIssuer))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600A7BB RID: 42939 RVA: 0x0043E50A File Offset: 0x0043C70A
		public static bool IsDistributionListClaim(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			return SPActiveDirectoryClaimProvider.IsDistributionListClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x0600A7BC RID: 42940 RVA: 0x0043E537 File Offset: 0x0043C737
		internal static SPClaim CreateGroupKeyClaim(string groupSid)
		{
			if (groupSid == null)
			{
				throw new ArgumentNullException("groupSid");
			}
			return new SPClaim(SPClaimTypes.GroupSid, groupSid, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Windows));
		}

		// Token: 0x0600A7BD RID: 42941 RVA: 0x0043E560 File Offset: 0x0043C760
		public static string GetFullGroupKeyFromGroupSid(string groupSid)
		{
			if (groupSid == null)
			{
				throw new ArgumentNullException("groupSid");
			}
			SPClaim spclaim = SPActiveDirectoryClaimProvider.CreateGroupKeyClaim(groupSid);
			return SPClaimEncodingManager.ConvertClaimToRole(spclaim.ClaimType, spclaim.Value, spclaim.ValueType, spclaim.OriginalIssuer);
		}

		// Token: 0x0600A7BE RID: 42942 RVA: 0x0043E5A3 File Offset: 0x0043C7A3
		internal static SPClaim CreateUserKeyClaim(string userSid)
		{
			if (userSid == null)
			{
				throw new ArgumentNullException("userSid");
			}
			return new SPClaim(SPClaimTypes.PrimarySid, userSid, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Windows));
		}

		// Token: 0x0600A7BF RID: 42943 RVA: 0x0043E5CC File Offset: 0x0043C7CC
		public static string GetFullUserKeyFromUserSid(string userSid)
		{
			if (userSid == null)
			{
				throw new ArgumentNullException("userSid");
			}
			SPClaim spclaim = SPActiveDirectoryClaimProvider.CreateUserKeyClaim(userSid);
			return SPClaimEncodingManager.ConvertClaimToMembership(spclaim.ClaimType, spclaim.Value, spclaim.ValueType, spclaim.OriginalIssuer);
		}

		// Token: 0x0600A7C0 RID: 42944 RVA: 0x0043E610 File Offset: 0x0043C810
		public static bool IsDistributionListClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (claimValue == null)
			{
				throw new ArgumentNullException("claimValue");
			}
			if (claimValueType == null)
			{
				throw new ArgumentNullException("claimValueType");
			}
			if (claimOriginalIssuer == null)
			{
				throw new ArgumentNullException("claimOriginalIssuer");
			}
			bool flag = false;
			if (SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.DistributionListClaimType, claimType) && SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.DistributionListClaimValueType, claimValueType) && SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, SPClaimProviderNames.ActiveDirectory), claimOriginalIssuer))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600A7C1 RID: 42945 RVA: 0x0043E688 File Offset: 0x0043C888
		public static SPClaim CreateDistributionListClaim(string distributionListSid)
		{
			if (distributionListSid == null)
			{
				throw new ArgumentNullException("distributionListSid");
			}
			return new SPClaim(SPActiveDirectoryClaimProvider.DistributionListClaimType, distributionListSid, SPActiveDirectoryClaimProvider.DistributionListClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, SPClaimProviderNames.ActiveDirectory));
		}

		// Token: 0x0600A7C2 RID: 42946 RVA: 0x0043E6B4 File Offset: 0x0043C8B4
		public static bool IsSecurityGroupClaim(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			return SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x0600A7C3 RID: 42947 RVA: 0x0043E6E4 File Offset: 0x0043C8E4
		public static bool IsSecurityGroupClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (claimValue == null)
			{
				throw new ArgumentNullException("claimValue");
			}
			if (claimValueType == null)
			{
				throw new ArgumentNullException("claimValueType");
			}
			if (claimOriginalIssuer == null)
			{
				throw new ArgumentNullException("claimOriginalIssuer");
			}
			bool flag = false;
			if (SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.SecurityGroupClaimType, claimType) && SPClaimTypes.Equals(SPActiveDirectoryClaimProvider.SecurityGroupClaimValueType, claimValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Windows, claimOriginalIssuer))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600A7C4 RID: 42948 RVA: 0x0043E754 File Offset: 0x0043C954
		public static SPClaim CreateSecurityGroupClaim(string securityGroupSid)
		{
			if (securityGroupSid == null)
			{
				throw new ArgumentNullException("securityGroupSid");
			}
			if (securityGroupSid.Equals("S-1-5-11", StringComparison.OrdinalIgnoreCase))
			{
				return SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
			}
			return new SPClaim(SPActiveDirectoryClaimProvider.SecurityGroupClaimType, securityGroupSid, SPActiveDirectoryClaimProvider.SecurityGroupClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.Windows));
		}

		// Token: 0x0600A7C5 RID: 42949 RVA: 0x0043E7A0 File Offset: 0x0043C9A0
		public static NTAccount GetNTAccountFromClaim(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			if (!SPActiveDirectoryClaimProvider.IsUserClaim(claim) && !SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(claim))
			{
				throw new ArgumentException(null, "claim");
			}
			return SPActiveDirectoryClaimProvider.GetNTAccountFromClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x0600A7C6 RID: 42950 RVA: 0x0043E7F8 File Offset: 0x0043C9F8
		public static NTAccount GetNTAccountFromClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
		{
			if (!SPActiveDirectoryClaimProvider.IsUserClaim(claimType, claimValue, claimValueType, claimOriginalIssuer) && !SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(claimType, claimValue, claimValueType, claimOriginalIssuer))
			{
				throw new ArgumentException(null, "claim");
			}
			return new NTAccount(claimValue);
		}

		// Token: 0x0600A7C7 RID: 42951 RVA: 0x0043E830 File Offset: 0x0043CA30
		public static SecurityIdentifier GetSecurityIdentifierFromClaim(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			if (!SPActiveDirectoryClaimProvider.IsUserClaim(claim) && !SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(claim))
			{
				throw new ArgumentException(null, "claim");
			}
			return SPActiveDirectoryClaimProvider.GetSecurityIdentifierFromClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x0600A7C8 RID: 42952 RVA: 0x0043E888 File Offset: 0x0043CA88
		public static SecurityIdentifier GetSecurityIdentifierFromClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
		{
			if (!SPActiveDirectoryClaimProvider.IsUserClaim(claimType, claimValue, claimValueType, claimOriginalIssuer) && !SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(claimType, claimValue, claimValueType, claimOriginalIssuer))
			{
				throw new ArgumentException(null, "claim");
			}
			NTAccount ntaccount = new NTAccount(claimValue);
			return ntaccount.Translate(typeof(SecurityIdentifier)) as SecurityIdentifier;
		}

		// Token: 0x040060B8 RID: 24760
		internal const string IgnoreContext = "SPActiveDirectoryClaimProviderIgnoreContext";

		// Token: 0x040060B9 RID: 24761
		private static object s_DisableEmailResolveLockOject = new object();

		// Token: 0x040060BA RID: 24762
		private static bool s_DisableEmailResolveSet = false;

		// Token: 0x040060BB RID: 24763
		private static bool s_WebAppDisableEmailResolveSet = false;

		// Token: 0x040060BC RID: 24764
		private static bool s_DisableEmailResolve = false;
	}
}
