using System;
using System.Collections.Generic;
using System.Configuration.Provider;
using System.Globalization;
using System.IdentityModel.Claims;
using System.Security.Permissions;
using System.ServiceModel;
using System.Web;
using System.Web.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001035 RID: 4149
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFormsClaimProvider : SPClaimProvider
	{
		// Token: 0x0600A802 RID: 43010 RVA: 0x0043FCB1 File Offset: 0x0043DEB1
		public SPFormsClaimProvider(string displayName)
			: base(displayName)
		{
		}

		// Token: 0x0600A803 RID: 43011 RVA: 0x0043FCBC File Offset: 0x0043DEBC
		private void FillResolve(Uri context, bool allZones, string[] entityTypes, string resolveInput, List<PickerEntity> resolved)
		{
			bool flag = SPClaimProvider.EntityTypesContain(entityTypes, SPFormsClaimProvider.FormsUserEntityType);
			bool flag2 = SPClaimProvider.EntityTypesContain(entityTypes, SPFormsClaimProvider.FormsRoleEntityType);
			if (flag)
			{
				IEnumerable<SPMembershipProviderPrincipalResolver> resolversForContext = SPFormsClaimProvider.GetResolversForContext<SPMembershipProviderPrincipalResolver>(context, allZones);
				if (resolversForContext != null)
				{
					foreach (SPMembershipProviderPrincipalResolver spmembershipProviderPrincipalResolver in resolversForContext)
					{
						try
						{
							this.Resolve(spmembershipProviderPrincipalResolver, false, SPPrincipalSource.MembershipProvider, SPPrincipalType.User, resolveInput, resolved);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1714975076U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error resolving {0} from membership provider {1}: {2}", new object[] { resolveInput, spmembershipProviderPrincipalResolver.ProviderName, ex });
						}
					}
				}
			}
			if (flag2)
			{
				IEnumerable<SPRoleProviderPrincipalResolver> resolversForContext2 = SPFormsClaimProvider.GetResolversForContext<SPRoleProviderPrincipalResolver>(context, allZones);
				if (resolversForContext2 != null)
				{
					foreach (SPRoleProviderPrincipalResolver sproleProviderPrincipalResolver in resolversForContext2)
					{
						try
						{
							this.Resolve(sproleProviderPrincipalResolver, false, SPPrincipalSource.RoleProvider, SPPrincipalType.SecurityGroup, resolveInput, resolved);
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(1714975077U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error resolving {0} from role provider {1}: {2}", new object[] { resolveInput, sproleProviderPrincipalResolver.ProviderName, ex2 });
						}
					}
				}
			}
		}

		// Token: 0x0600A804 RID: 43012 RVA: 0x0043FE20 File Offset: 0x0043E020
		private void FillResolve(Uri context, bool allZones, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved)
		{
			if (SPFormsClaimProvider.IsClaimResolvable(resolveInput))
			{
				bool flag = SPClaimProvider.EntityTypesContain(entityTypes, SPFormsClaimProvider.FormsUserEntityType);
				bool flag2 = SPClaimProvider.EntityTypesContain(entityTypes, SPFormsClaimProvider.FormsRoleEntityType);
				bool flag3 = SPClaimTypes.Equals(SPFormsClaimProvider.FormsUserClaimType, resolveInput.ClaimType);
				bool flag4 = SPClaimTypes.Equals(global::System.IdentityModel.Claims.ClaimTypes.Email, resolveInput.ClaimType);
				if (flag && (flag3 || flag4))
				{
					IEnumerable<SPMembershipProviderPrincipalResolver> resolversForContext = SPFormsClaimProvider.GetResolversForContext<SPMembershipProviderPrincipalResolver>(context, allZones);
					if (resolversForContext != null)
					{
						foreach (SPMembershipProviderPrincipalResolver spmembershipProviderPrincipalResolver in resolversForContext)
						{
							try
							{
								bool flag5 = SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Forms, resolveInput.OriginalIssuer) && SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, spmembershipProviderPrincipalResolver.ProviderName), resolveInput.OriginalIssuer);
								if ((flag3 && flag5) || (flag4 && (flag5 || SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, resolveInput.OriginalIssuer))))
								{
									this.Resolve(spmembershipProviderPrincipalResolver, flag4, SPPrincipalSource.MembershipProvider, SPPrincipalType.User, resolveInput.Value, resolved);
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(1714975078U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error resolving {0} from membership provider {1}: {2}", new object[] { resolveInput, spmembershipProviderPrincipalResolver.ProviderName, ex });
							}
						}
					}
					if (!flag4 && resolved.Count == 0)
					{
						bool flag6 = HttpContext.Current == null && OperationContext.Current == null;
						if (flag6)
						{
							resolved.Add(new PickerEntity
							{
								Claim = resolveInput,
								EntityType = SPClaimEntityTypes.User,
								DisplayText = resolveInput.Value,
								IsResolved = true
							});
						}
					}
				}
				if (flag2 && SPClaimTypes.Equals(SPFormsClaimProvider.FormsRoleClaimType, resolveInput.ClaimType))
				{
					IEnumerable<SPRoleProviderPrincipalResolver> resolversForContext2 = SPFormsClaimProvider.GetResolversForContext<SPRoleProviderPrincipalResolver>(context, allZones);
					if (resolversForContext2 != null)
					{
						foreach (SPRoleProviderPrincipalResolver sproleProviderPrincipalResolver in resolversForContext2)
						{
							try
							{
								if (SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, sproleProviderPrincipalResolver.ProviderName), resolveInput.OriginalIssuer))
								{
									this.Resolve(sproleProviderPrincipalResolver, false, SPPrincipalSource.RoleProvider, SPPrincipalType.SecurityGroup, resolveInput.Value, resolved);
								}
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(1714975079U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error resolving {0} from role provider {1}: {2}", new object[] { resolveInput, sproleProviderPrincipalResolver.ProviderName, ex2 });
							}
						}
					}
				}
			}
		}

		// Token: 0x0600A805 RID: 43013 RVA: 0x004400BC File Offset: 0x0043E2BC
		private void FillSearch(Uri context, bool allZones, string[] entityTypes, string searchPattern, int maxCount, SPProviderHierarchyTree searchTree)
		{
			List<PickerEntity> list = null;
			bool flag = SPClaimProvider.EntityTypesContain(entityTypes, SPFormsClaimProvider.FormsUserEntityType);
			bool flag2 = SPClaimProvider.EntityTypesContain(entityTypes, SPFormsClaimProvider.FormsRoleEntityType);
			if (flag)
			{
				IEnumerable<SPMembershipProviderPrincipalResolver> resolversForContext = SPFormsClaimProvider.GetResolversForContext<SPMembershipProviderPrincipalResolver>(context, allZones);
				if (resolversForContext != null)
				{
					list = new List<PickerEntity>();
					foreach (SPMembershipProviderPrincipalResolver spmembershipProviderPrincipalResolver in resolversForContext)
					{
						try
						{
							this.Search(spmembershipProviderPrincipalResolver, SPPrincipalSource.MembershipProvider, SPPrincipalType.User, searchPattern, maxCount, list);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1714975080U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error searching for {0} from membership provider {1}: {2}", new object[] { searchPattern, spmembershipProviderPrincipalResolver.ProviderName, ex });
						}
					}
					searchTree.AddEntities(list);
					maxCount -= list.Count;
				}
			}
			if (flag2)
			{
				IEnumerable<SPRoleProviderPrincipalResolver> resolversForContext2 = SPFormsClaimProvider.GetResolversForContext<SPRoleProviderPrincipalResolver>(context, allZones);
				if (resolversForContext2 != null)
				{
					list = new List<PickerEntity>();
					foreach (SPRoleProviderPrincipalResolver sproleProviderPrincipalResolver in resolversForContext2)
					{
						try
						{
							this.Search(sproleProviderPrincipalResolver, SPPrincipalSource.RoleProvider, SPPrincipalType.SecurityGroup, searchPattern, maxCount, list);
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(1714975081U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error searching for {0} from role provider {1}: {2}", new object[] { searchPattern, sproleProviderPrincipalResolver.ProviderName, ex2 });
						}
					}
					searchTree.AddEntities(list);
				}
			}
		}

		// Token: 0x0600A806 RID: 43014 RVA: 0x00440258 File Offset: 0x0043E458
		private PickerEntity CreateFormsUserPickerEntity(SPPrincipalInfo principal)
		{
			if (principal == null)
			{
				throw new ArgumentNullException("principal");
			}
			PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(principal);
			pickerEntity.Claim = SPFormsClaimProvider.CreateMembershipClaim(principal.LoginName);
			pickerEntity.EntityType = SPFormsClaimProvider.FormsUserEntityType;
			pickerEntity.EntityGroupName = SPResource.GetString("ClaimProvider_EntityGroupDisplayName_User", new object[0]);
			pickerEntity.IsResolved = true;
			return pickerEntity;
		}

		// Token: 0x0600A807 RID: 43015 RVA: 0x004402B4 File Offset: 0x0043E4B4
		private PickerEntity CreateFormsRolePickerEntity(SPPrincipalInfo principal)
		{
			if (principal == null)
			{
				throw new ArgumentNullException("principal");
			}
			PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(principal);
			pickerEntity.Claim = SPFormsClaimProvider.CreateRoleClaim(principal.LoginName);
			pickerEntity.EntityType = SPFormsClaimProvider.FormsRoleEntityType;
			pickerEntity.EntityGroupName = SPResource.GetString("ClaimProvider_EntityGroupDisplayName_FormsRole", new object[0]);
			pickerEntity.IsResolved = true;
			return pickerEntity;
		}

		// Token: 0x0600A808 RID: 43016 RVA: 0x00440310 File Offset: 0x0043E510
		private PickerEntity CreatePickerEntity(SPPrincipalInfo principal)
		{
			if (principal == null)
			{
				throw new ArgumentNullException("principal");
			}
			PickerEntity pickerEntity = null;
			if (principal.PrincipalType == SPPrincipalType.User)
			{
				pickerEntity = this.CreateFormsUserPickerEntity(principal);
			}
			else if (principal.PrincipalType == SPPrincipalType.SecurityGroup)
			{
				pickerEntity = this.CreateFormsRolePickerEntity(principal);
			}
			else
			{
				ULS.SendTraceTag(1651139633U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unknown principal type '{0}'.", new object[] { Enum.GetName(typeof(SPPrincipalType), principal.PrincipalType) }));
			}
			if (pickerEntity != null)
			{
				pickerEntity.ProviderName = this.Name;
				pickerEntity.ProviderDisplayName = base.GetLocalizedDisplayName();
			}
			return pickerEntity;
		}

		// Token: 0x0600A809 RID: 43017 RVA: 0x004403B4 File Offset: 0x0043E5B4
		private static void AddZoneResolver<T>(SPIisSettings iisSettings, Dictionary<string, T> resolvers) where T : SPPrincipalResolver
		{
			SPFormsAuthenticationProvider formsClaimsAuthenticationProvider = iisSettings.FormsClaimsAuthenticationProvider;
			if (formsClaimsAuthenticationProvider != null)
			{
				string text = null;
				if (typeof(T) == typeof(SPMembershipProviderPrincipalResolver))
				{
					text = formsClaimsAuthenticationProvider.MembershipProvider;
				}
				else if (typeof(T) == typeof(SPRoleProviderPrincipalResolver))
				{
					text = formsClaimsAuthenticationProvider.RoleProvider;
				}
				if (!resolvers.ContainsKey(text))
				{
					bool flag = false;
					string text2 = null;
					T t = default(T);
					bool flag2 = false;
					if (typeof(T) == typeof(SPMembershipProviderPrincipalResolver))
					{
						SPMembershipProviderPrincipalResolver spmembershipProviderPrincipalResolver = new SPMembershipProviderPrincipalResolver(text);
						flag = spmembershipProviderPrincipalResolver != null && null != spmembershipProviderPrincipalResolver.Provider;
						text2 = spmembershipProviderPrincipalResolver.ProviderName;
						t = spmembershipProviderPrincipalResolver as T;
					}
					else if (typeof(T) == typeof(SPRoleProviderPrincipalResolver))
					{
						SPRoleProviderPrincipalResolver sproleProviderPrincipalResolver = new SPRoleProviderPrincipalResolver(text);
						flag = Roles.Enabled && sproleProviderPrincipalResolver != null && null != sproleProviderPrincipalResolver.Provider;
						text2 = sproleProviderPrincipalResolver.ProviderName;
						t = sproleProviderPrincipalResolver as T;
						flag2 = true;
					}
					if (t != null)
					{
						if (!flag)
						{
							SPUserUtility.ReportMissingProvider(text, flag2);
							return;
						}
						resolvers.Add(text2, t);
					}
				}
			}
		}

		// Token: 0x0600A80A RID: 43018 RVA: 0x004404F8 File Offset: 0x0043E6F8
		private static void AddAllZonesResolvers<T>(SPWebApplication webApplication, Dictionary<string, T> resolvers) where T : SPPrincipalResolver
		{
			foreach (SPIisSettings spiisSettings in webApplication.IisSettings.Values)
			{
				SPFormsClaimProvider.AddZoneResolver<T>(spiisSettings, resolvers);
			}
		}

		// Token: 0x0600A80B RID: 43019 RVA: 0x00440550 File Offset: 0x0043E750
		private static void AddAllFarmResolvers<T>(SPWebApplication webApplication, Dictionary<string, T> resolvers) where T : SPPrincipalResolver
		{
			ProviderCollection providerCollection = null;
			List<string> list;
			if (typeof(T) == typeof(SPMembershipProviderPrincipalResolver))
			{
				list = SPClaimProviderManager.Local.FarmMembershipProviderNames;
				providerCollection = Membership.Providers;
			}
			else
			{
				list = SPClaimProviderManager.Local.FarmRoleManagerNames;
				if (Roles.Enabled)
				{
					providerCollection = Roles.Providers;
				}
			}
			if (list != null && providerCollection != null && list.Count > 0 && null != webApplication && webApplication.IsAdministrationWebApplication)
			{
				T t = default(T);
				foreach (object obj in providerCollection)
				{
					ProviderBase providerBase = (ProviderBase)obj;
					if (list.Contains(providerBase.Name) && !resolvers.ContainsKey(providerBase.Name))
					{
						if (typeof(T) == typeof(SPMembershipProviderPrincipalResolver))
						{
							t = new SPMembershipProviderPrincipalResolver(providerBase.Name) as T;
						}
						else
						{
							t = new SPRoleProviderPrincipalResolver(providerBase.Name) as T;
						}
						if (t != null)
						{
							resolvers.Add(providerBase.Name, t);
						}
					}
				}
			}
		}

		// Token: 0x0600A80C RID: 43020 RVA: 0x004408B8 File Offset: 0x0043EAB8
		private static IEnumerable<T> GetResolversForContext<T>(Uri context, bool allZones) where T : SPPrincipalResolver
		{
			Dictionary<string, T> result = new Dictionary<string, T>();
			SPWebApplication webApplication = null;
			SPUrlZone zone = SPUrlZone.Default;
			SPIisSettings iisSettings = SPClaimProviderManager.GetSettingsForContext(context, false, out webApplication, out zone);
			if (allZones)
			{
				SPFormsClaimProvider.AddAllZonesResolvers<T>(webApplication, result);
			}
			else
			{
				SPFormsClaimProvider.AddZoneResolver<T>(iisSettings, result);
			}
			SPFormsClaimProvider.AddAllFarmResolvers<T>(webApplication, result);
			foreach (T resolver in result.Values)
			{
				yield return resolver;
			}
			yield break;
		}

		// Token: 0x0600A80D RID: 43021 RVA: 0x004408DC File Offset: 0x0043EADC
		public static IEnumerable<string> GetMembershipResolversNamesForContext(Uri context)
		{
			List<string> list = new List<string>();
			IEnumerable<SPMembershipProviderPrincipalResolver> resolversForContext = SPFormsClaimProvider.GetResolversForContext<SPMembershipProviderPrincipalResolver>(context, false);
			if (resolversForContext != null)
			{
				foreach (SPMembershipProviderPrincipalResolver spmembershipProviderPrincipalResolver in resolversForContext)
				{
					list.Add(spmembershipProviderPrincipalResolver.ProviderName);
				}
			}
			return list;
		}

		// Token: 0x0600A80E RID: 43022 RVA: 0x0044093C File Offset: 0x0043EB3C
		internal static bool IsClaimResolvable(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			bool flag = false;
			if (SPClaimTypes.Equals(SPFormsClaimProvider.FormsUserClaimType, claim.ClaimType) && SPClaimValueTypes.Equals(SPFormsClaimProvider.FormsUserClaimValueType, claim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Forms, claim.OriginalIssuer))
			{
				flag = true;
			}
			if (!flag && SPClaimTypes.Equals(SPFormsClaimProvider.FormsRoleClaimType, claim.ClaimType) && SPClaimValueTypes.Equals(SPFormsClaimProvider.FormsRoleClaimValueType, claim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Forms, claim.OriginalIssuer))
			{
				flag = true;
			}
			if (!flag && SPClaimTypes.Equals(global::System.IdentityModel.Claims.ClaimTypes.Email, claim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, claim.ValueType) && (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Forms, claim.OriginalIssuer) || SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claim.OriginalIssuer)))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600A80F RID: 43023 RVA: 0x00440A10 File Offset: 0x0043EC10
		private void Search(SPPrincipalResolver resolver, SPPrincipalSource pricipalSource, SPPrincipalType pricipalType, string searchPattern, int maxCount, List<PickerEntity> resolved)
		{
			bool flag = false;
			List<SPPrincipalInfo> list = resolver.SearchPrincipals(searchPattern, pricipalType, pricipalSource, null, maxCount, out flag);
			foreach (SPPrincipalInfo spprincipalInfo in list)
			{
				PickerEntity pickerEntity;
				if ((pickerEntity = this.CreatePickerEntity(spprincipalInfo)) != null)
				{
					resolved.Add(pickerEntity);
				}
			}
		}

		// Token: 0x0600A810 RID: 43024 RVA: 0x00440A80 File Offset: 0x0043EC80
		private void Resolve(SPPrincipalResolver resolver, bool inputIsEmailOnly, SPPrincipalSource pricipalSource, SPPrincipalType pricipalType, string resolveInput, List<PickerEntity> resolved)
		{
			SPPrincipalInfo spprincipalInfo = resolver.ResolvePrincipal(resolveInput, inputIsEmailOnly, pricipalType, pricipalSource, null);
			PickerEntity pickerEntity;
			if (spprincipalInfo == null)
			{
				bool flag = false;
				List<SPPrincipalInfo> list = resolver.SearchPrincipals(resolveInput, pricipalType, pricipalSource, null, 10, out flag);
				using (List<SPPrincipalInfo>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPPrincipalInfo spprincipalInfo2 = enumerator.Current;
						if ((pickerEntity = this.CreatePickerEntity(spprincipalInfo2)) != null)
						{
							resolved.Add(pickerEntity);
						}
					}
					return;
				}
			}
			if ((pickerEntity = this.CreatePickerEntity(spprincipalInfo)) != null)
			{
				resolved.Add(pickerEntity);
			}
		}

		// Token: 0x17003300 RID: 13056
		// (get) Token: 0x0600A811 RID: 43025 RVA: 0x00440B18 File Offset: 0x0043ED18
		internal static string FormsUserClaimType
		{
			get
			{
				return SPClaimTypes.UserLogonName;
			}
		}

		// Token: 0x17003301 RID: 13057
		// (get) Token: 0x0600A812 RID: 43026 RVA: 0x00440B1F File Offset: 0x0043ED1F
		internal static string FormsUserClaimValueType
		{
			get
			{
				return SPClaimValueTypes.String;
			}
		}

		// Token: 0x17003302 RID: 13058
		// (get) Token: 0x0600A813 RID: 43027 RVA: 0x00440B26 File Offset: 0x0043ED26
		private static string FormsUserEntityType
		{
			get
			{
				return SPClaimEntityTypes.User;
			}
		}

		// Token: 0x17003303 RID: 13059
		// (get) Token: 0x0600A814 RID: 43028 RVA: 0x00440B2D File Offset: 0x0043ED2D
		internal static string FormsRoleClaimType
		{
			get
			{
				return SPClaimTypes.Role;
			}
		}

		// Token: 0x17003304 RID: 13060
		// (get) Token: 0x0600A815 RID: 43029 RVA: 0x00440B34 File Offset: 0x0043ED34
		internal static string FormsRoleClaimValueType
		{
			get
			{
				return SPClaimValueTypes.String;
			}
		}

		// Token: 0x17003305 RID: 13061
		// (get) Token: 0x0600A816 RID: 43030 RVA: 0x00440B3B File Offset: 0x0043ED3B
		private static string FormsRoleEntityType
		{
			get
			{
				return SPClaimEntityTypes.FormsRole;
			}
		}

		// Token: 0x0600A817 RID: 43031 RVA: 0x00440B42 File Offset: 0x0043ED42
		protected override void FillDefaultLocalizedDisplayName(CultureInfo culture, out string localizedName)
		{
			if (culture == null)
			{
				throw new ArgumentNullException("culture");
			}
			localizedName = SPResource.GetString(culture, "ClaimProvider_FormsAuth_DisplayName", new object[0]);
		}

		// Token: 0x0600A818 RID: 43032 RVA: 0x00440B65 File Offset: 0x0043ED65
		protected override void FillSchema(SPProviderSchema schema)
		{
		}

		// Token: 0x0600A819 RID: 43033 RVA: 0x00440B67 File Offset: 0x0043ED67
		protected override void FillClaimTypes(List<string> claimTypes)
		{
			claimTypes.Add(SPFormsClaimProvider.FormsUserClaimType);
			claimTypes.Add(SPFormsClaimProvider.FormsRoleClaimType);
		}

		// Token: 0x0600A81A RID: 43034 RVA: 0x00440B7F File Offset: 0x0043ED7F
		protected override void FillClaimValueTypes(List<string> claimValueTypes)
		{
			claimValueTypes.Add(SPFormsClaimProvider.FormsUserClaimValueType);
			claimValueTypes.Add(SPFormsClaimProvider.FormsRoleClaimValueType);
		}

		// Token: 0x0600A81B RID: 43035 RVA: 0x00440B97 File Offset: 0x0043ED97
		protected override void FillEntityTypes(List<string> entityTypes)
		{
			entityTypes.Add(SPFormsClaimProvider.FormsUserEntityType);
			entityTypes.Add(SPFormsClaimProvider.FormsRoleEntityType);
		}

		// Token: 0x0600A81C RID: 43036 RVA: 0x00440BAF File Offset: 0x0043EDAF
		protected override void FillClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> claims)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600A81D RID: 43037 RVA: 0x00440BB6 File Offset: 0x0043EDB6
		protected override void FillHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels, SPProviderHierarchyTree hierarchy)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600A81E RID: 43038 RVA: 0x00440BBD File Offset: 0x0043EDBD
		protected override void FillResolve(Uri context, string[] entityTypes, string resolveInput, List<PickerEntity> resolved)
		{
			this.FillResolve(context, false, entityTypes, resolveInput, resolved);
		}

		// Token: 0x0600A81F RID: 43039 RVA: 0x00440BCB File Offset: 0x0043EDCB
		protected override void FillResolve(Uri context, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved)
		{
			this.FillResolve(context, false, entityTypes, resolveInput, resolved);
		}

		// Token: 0x0600A820 RID: 43040 RVA: 0x00440BD9 File Offset: 0x0043EDD9
		protected override void FillSearch(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount, SPProviderHierarchyTree searchTree)
		{
			this.FillSearch(context, false, entityTypes, searchPattern, maxCount, searchTree);
		}

		// Token: 0x0600A821 RID: 43041 RVA: 0x00440BEC File Offset: 0x0043EDEC
		internal PickerEntity[] ResolveMultiZone(Uri context, string[] entityTypes, SPClaim resolveInput)
		{
			if (!this.SupportsResolve)
			{
				throw new NotImplementedException();
			}
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			if (resolveInput == null)
			{
				throw new ArgumentNullException("resolveInput");
			}
			List<PickerEntity> list = new List<PickerEntity>();
			using (new SPMonitoredScope("SPClaimProvider.FillResolveClaim()"))
			{
				try
				{
					this.FillResolve(context, true, entityTypes, resolveInput, list);
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillResolveClaim()", ex.Message);
					throw;
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600A822 RID: 43042 RVA: 0x00440C94 File Offset: 0x0043EE94
		internal PickerEntity[] ResolveMultiZone(Uri context, string[] entityTypes, string resolveInput)
		{
			if (!this.SupportsResolve)
			{
				throw new NotImplementedException();
			}
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			if (resolveInput == null)
			{
				throw new ArgumentNullException("resolveInput");
			}
			List<PickerEntity> list = new List<PickerEntity>();
			using (new SPMonitoredScope("SPClaimProvider.FillResolve()"))
			{
				try
				{
					this.FillResolve(context, true, entityTypes, resolveInput, list);
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillResolve()", ex.Message);
					throw;
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600A823 RID: 43043 RVA: 0x00440D3C File Offset: 0x0043EF3C
		internal SPProviderHierarchyTree SearchMultiZone(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount)
		{
			if (!this.SupportsSearch)
			{
				throw new NotImplementedException();
			}
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (maxCount < 0)
			{
				throw new ArgumentOutOfRangeException("maxCount");
			}
			SPProviderHierarchyTree spproviderHierarchyTree = base.CreateSPProviderHierarchyTree(hierarchyNodeID);
			using (new SPMonitoredScope("SPClaimProvider.FillSearch()"))
			{
				if (maxCount != 0)
				{
					try
					{
						this.FillSearch(context, true, entityTypes, searchPattern, maxCount, spproviderHierarchyTree);
					}
					catch (Exception ex)
					{
						ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillSearch()", ex.Message);
						throw;
					}
				}
			}
			base.TestSPProviderHierarchyTreeValidity(spproviderHierarchyTree, hierarchyNodeID);
			return spproviderHierarchyTree;
		}

		// Token: 0x17003306 RID: 13062
		// (get) Token: 0x0600A824 RID: 43044 RVA: 0x00440E00 File Offset: 0x0043F000
		public override string Name
		{
			get
			{
				return SPClaimProviderNames.Forms;
			}
		}

		// Token: 0x17003307 RID: 13063
		// (get) Token: 0x0600A825 RID: 43045 RVA: 0x00440E07 File Offset: 0x0043F007
		public override bool SupportsEntityInformation
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003308 RID: 13064
		// (get) Token: 0x0600A826 RID: 43046 RVA: 0x00440E0A File Offset: 0x0043F00A
		public override bool SupportsHierarchy
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003309 RID: 13065
		// (get) Token: 0x0600A827 RID: 43047 RVA: 0x00440E0D File Offset: 0x0043F00D
		public override bool SupportsResolve
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700330A RID: 13066
		// (get) Token: 0x0600A828 RID: 43048 RVA: 0x00440E10 File Offset: 0x0043F010
		public override bool SupportsSearch
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600A829 RID: 43049 RVA: 0x00440E14 File Offset: 0x0043F014
		public static bool IsMembershipClaim(SPClaim claim, string membershipProviderName)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			if (string.IsNullOrEmpty(membershipProviderName))
			{
				throw new ArgumentNullException("membershipProviderName");
			}
			bool flag = false;
			if (SPClaimTypes.Equals(SPFormsClaimProvider.FormsUserClaimType, claim.ClaimType) && SPClaimTypes.Equals(SPFormsClaimProvider.FormsUserClaimValueType, claim.ValueType) && SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, membershipProviderName), claim.OriginalIssuer))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600A82A RID: 43050 RVA: 0x00440E80 File Offset: 0x0043F080
		public static SPClaim CreateMembershipClaim(string membership)
		{
			if (membership == null)
			{
				throw new ArgumentNullException("membership");
			}
			string providerName = SPUtility.GetProviderName(membership);
			string accountName = SPUtility.GetAccountName(membership);
			if (string.IsNullOrEmpty(providerName))
			{
				throw new ArgumentException(null, "membership");
			}
			if (string.IsNullOrEmpty(accountName))
			{
				throw new ArgumentException(null, "membership");
			}
			return new SPClaim(SPFormsClaimProvider.FormsUserClaimType, accountName, SPFormsClaimProvider.FormsUserClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, providerName));
		}

		// Token: 0x0600A82B RID: 43051 RVA: 0x00440EEC File Offset: 0x0043F0EC
		public static bool IsRoleClaim(SPClaim claim, string roleProviderName)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			if (string.IsNullOrEmpty(roleProviderName))
			{
				throw new ArgumentNullException("roleProviderName");
			}
			bool flag = false;
			if (SPClaimTypes.Equals(SPFormsClaimProvider.FormsRoleClaimType, claim.ClaimType) && SPClaimTypes.Equals(SPFormsClaimProvider.FormsRoleClaimValueType, claim.ValueType) && SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, roleProviderName), claim.OriginalIssuer))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600A82C RID: 43052 RVA: 0x00440F58 File Offset: 0x0043F158
		public static SPClaim CreateRoleClaim(string role)
		{
			if (role == null)
			{
				throw new ArgumentNullException("role");
			}
			string providerName = SPUtility.GetProviderName(role);
			string accountName = SPUtility.GetAccountName(role);
			if (string.IsNullOrEmpty(providerName))
			{
				throw new ArgumentException(null, "role");
			}
			if (string.IsNullOrEmpty(accountName))
			{
				throw new ArgumentException(null, "role");
			}
			return new SPClaim(SPFormsClaimProvider.FormsRoleClaimType, accountName, SPFormsClaimProvider.FormsRoleClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, providerName));
		}
	}
}
