using System;
using System.Collections.Generic;
using System.IdentityModel.Claims;
using System.Net.Mail;
using System.Security.Permissions;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B8B RID: 7051
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTrustedClaimProvider : SPClaimProvider
	{
		// Token: 0x060118CD RID: 71885 RVA: 0x006CF5AE File Offset: 0x006CD7AE
		internal SPTrustedClaimProvider(string loginProviderName, SPTrustedClaimInformation claimInformation)
			: base(loginProviderName)
		{
			if (loginProviderName == null)
			{
				throw new ArgumentNullException("loginProviderName");
			}
			if (claimInformation == null)
			{
				throw new ArgumentNullException("claimInformation");
			}
			this.m_Name = loginProviderName;
			this.m_ClaimData = claimInformation;
		}

		// Token: 0x060118CE RID: 71886 RVA: 0x006CF5E4 File Offset: 0x006CD7E4
		private static bool IsEmailResolveEnabled()
		{
			bool flag = false;
			if (SPTrustedClaimProvider.s_EnableEmailResolveSet)
			{
				flag = SPTrustedClaimProvider.s_EnableEmailResolve;
			}
			else
			{
				lock (SPTrustedClaimProvider.s_EnableEmailResolveLockOject)
				{
					if (SPTrustedClaimProvider.s_EnableEmailResolveSet)
					{
						flag = SPTrustedClaimProvider.s_EnableEmailResolve;
					}
					else if (SPTrustedClaimProvider.s_EnableEmailResolveSet = SPClaimProvider.TryGetBooleanConfigurationSwitch(SPFarm.Local, "enable-trusted-resolve", out SPTrustedClaimProvider.s_EnableEmailResolve))
					{
						flag = SPTrustedClaimProvider.s_EnableEmailResolve;
					}
					else
					{
						ULS.SendTraceTag(9244892U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "The {0} property is not set at the farm level.", new object[] { "enable-trusted-resolve" });
					}
				}
			}
			return flag;
		}

		// Token: 0x060118CF RID: 71887 RVA: 0x006CF688 File Offset: 0x006CD888
		internal static bool IsEmailResolveEnabled(SPWebApplication webApplication)
		{
			bool flag = SPTrustedClaimProvider.IsEmailResolveEnabled();
			bool flag2 = false;
			if (null == webApplication)
			{
				ULS.SendTraceTag(9244893U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "IsEmailResolveEnabled: Did not recieve web application, deciding based on farm setting only.");
				return flag;
			}
			SPTrustedClaimProvider.s_WebAppEnableEmailResolveSet = SPClaimProvider.TryGetBooleanConfigurationSwitch(webApplication, "enable-trusted-resolve", out flag2);
			bool flag3;
			if (SPTrustedClaimProvider.s_WebAppEnableEmailResolveSet && flag2)
			{
				ULS.SendTraceTag(9244894U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Enabling email resolve for trusted login provider based on SPWebapplication configuration. SPWebApplication: '{0}'", new object[] { webApplication.Id });
				flag3 = true;
			}
			else if (SPTrustedClaimProvider.s_WebAppEnableEmailResolveSet && !flag2)
			{
				ULS.SendTraceTag(9244895U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Disabling email resolve for trusted login provider based on SPWebapplication configuration. SPWebApplication: '{0}'", new object[] { webApplication.Id });
				flag3 = false;
			}
			else if (SPTrustedClaimProvider.s_EnableEmailResolveSet && flag)
			{
				ULS.SendTraceTag(9244896U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Enabling email resolve for trusted login provider based on SPFarm configuration.");
				flag3 = true;
			}
			else if (SPTrustedClaimProvider.s_EnableEmailResolveSet && !flag)
			{
				ULS.SendTraceTag(9244897U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Disabling email resolve for trusted login provider based on SPFarm configuration.");
				flag3 = false;
			}
			else
			{
				ULS.SendTraceTag(9244898U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Defaulting to disabling email resolve for trusted login provider due to lack of configuration on SPFarm and SPWebapplication. SPWebApplication: '{0}'", new object[] { webApplication.Id });
				flag3 = false;
			}
			return flag3;
		}

		// Token: 0x060118D0 RID: 71888 RVA: 0x006CF7C8 File Offset: 0x006CD9C8
		private bool IsEmail(string value, out string email)
		{
			bool flag = false;
			email = string.Empty;
			if (string.IsNullOrEmpty(value))
			{
				flag = false;
			}
			else
			{
				try
				{
					MailAddress mailAddress = new MailAddress(value);
					flag = true;
					email = mailAddress.Address;
				}
				catch (FormatException)
				{
					flag = false;
					ULS.SendTraceTag(898137U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Input '{0}' was not an email.", new object[] { value });
				}
			}
			return flag;
		}

		// Token: 0x060118D1 RID: 71889 RVA: 0x006CF838 File Offset: 0x006CDA38
		private void FillPickerEntityMetadata(SPClaim resolveInput, PickerEntity entity)
		{
			if (resolveInput == null)
			{
				throw new ArgumentNullException("resolveInput");
			}
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			if (string.IsNullOrEmpty(entity.EntityData[PeopleEditorEntityDataKeys.Email] as string))
			{
				string email = global::System.IdentityModel.Claims.ClaimTypes.Email;
				SPTrustedClaimTypeInformation sptrustedClaimTypeInformation = this.m_ClaimData.IdentityClaimTypeInformation;
				string text = null;
				if (!string.IsNullOrEmpty(resolveInput.Value) && (SPClaimTypes.Equals(sptrustedClaimTypeInformation.InputClaimType, email) || SPClaimTypes.Equals(sptrustedClaimTypeInformation.MappedClaimType, email)))
				{
					if (this.IsEmail(resolveInput.Value, out text))
					{
						entity.EntityData[PeopleEditorEntityDataKeys.Email] = text;
						return;
					}
				}
				else if (SPClaimProviderManager.IsClaimsUserAndMatchesIdentityClaim(resolveInput))
				{
					IClaimsIdentity claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity;
					Microsoft.IdentityModel.Claims.Claim claim;
					if ((sptrustedClaimTypeInformation = this.m_ClaimData.GetClaimTypeInformationFromMappedClaimType(email)) != null && sptrustedClaimTypeInformation.ClaimValueModificationAction == SPMappingAction.None && (claim = claimsIdentity.Claims.GetSingleClaim(sptrustedClaimTypeInformation.MappedClaimType)) != null && this.IsEmail(claim.Value, out text))
					{
						entity.EntityData[PeopleEditorEntityDataKeys.Email] = text;
						return;
					}
					if ((sptrustedClaimTypeInformation = this.m_ClaimData.GetClaimTypeInformationFromInputClaimType(email)) != null && sptrustedClaimTypeInformation.ClaimValueModificationAction == SPMappingAction.None && (claim = claimsIdentity.Claims.GetSingleClaim(sptrustedClaimTypeInformation.MappedClaimType)) != null && this.IsEmail(claim.Value, out text))
					{
						entity.EntityData[PeopleEditorEntityDataKeys.Email] = text;
					}
				}
			}
		}

		// Token: 0x060118D2 RID: 71890 RVA: 0x006CF9A4 File Offset: 0x006CDBA4
		private void ClaimValueResolve(SPTrustedClaimTypeInformation claimType, string resolveText, bool exactMatch, List<PickerEntity> resolved)
		{
			foreach (string text in this.ClaimValueSearch(claimType, resolveText, exactMatch))
			{
				resolved.Add(this.CreateEntity(claimType, false, text));
			}
		}

		// Token: 0x060118D3 RID: 71891 RVA: 0x006CF9E0 File Offset: 0x006CDBE0
		private string[] ClaimValueSearch(SPTrustedClaimTypeInformation claimType, string searchText, bool exactMatch)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (searchText == null)
			{
				throw new ArgumentNullException("searchText");
			}
			List<string> list = new List<string>();
			bool flag = false;
			foreach (string text in claimType.KnownClaimValues)
			{
				string text2 = claimType.ApplyClaimValueModificationAction(text);
				if (exactMatch && text2.Equals(searchText))
				{
					flag = true;
					list.Add(text2);
				}
				else if (!exactMatch && text2.StartsWith(searchText, StringComparison.OrdinalIgnoreCase))
				{
					list.Add(text2);
				}
			}
			if (!claimType.AcceptOnlyKnownClaimValues && !flag)
			{
				list.Add(searchText);
			}
			return list.ToArray();
		}

		// Token: 0x060118D4 RID: 71892 RVA: 0x006CFA9C File Offset: 0x006CDC9C
		private SPClaim CreateClaim(SPTrustedClaimTypeInformation claimType, bool originalClaimValue, string claimValue)
		{
			SPClaim spclaim;
			if (originalClaimValue)
			{
				spclaim = new SPClaim(claimType.MappedClaimType, claimType.ApplyClaimValueModificationAction(claimValue), SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, this.Name));
			}
			else
			{
				spclaim = new SPClaim(claimType.MappedClaimType, claimValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, this.Name));
			}
			return spclaim;
		}

		// Token: 0x060118D5 RID: 71893 RVA: 0x006CFAF8 File Offset: 0x006CDCF8
		private PickerEntity CreateEntity(SPTrustedClaimTypeInformation claimType, bool originalClaimValue, string claimValue)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (claimValue == null)
			{
				throw new ArgumentNullException("claimValue");
			}
			PickerEntity pickerEntity = base.CreatePickerEntity();
			pickerEntity.Claim = this.CreateClaim(claimType, originalClaimValue, claimValue);
			if (claimType.IsIdentityClaim)
			{
				pickerEntity.EntityType = SPClaimEntityTypes.User;
			}
			else
			{
				pickerEntity.EntityType = SPTrustedClaimProvider.TrustedEntityType;
			}
			pickerEntity.EntityGroupName = SPResource.GetString("ClaimProvider_EntityGroupDisplayName_Trusted", new object[0]);
			pickerEntity.DisplayText = claimValue;
			pickerEntity.Description = claimType.DisplayName;
			pickerEntity.IsResolved = true;
			return pickerEntity;
		}

		// Token: 0x060118D6 RID: 71894 RVA: 0x006CFB88 File Offset: 0x006CDD88
		private SPProviderHierarchyNode CreateNode(SPTrustedClaimTypeInformation claimType)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			return new SPProviderHierarchyNode(this.Name, claimType.DisplayName, claimType.MappedClaimType, true);
		}

		// Token: 0x060118D7 RID: 71895 RVA: 0x006CFBB0 File Offset: 0x006CDDB0
		private bool IsClaimResolvable(SPWebApplication webApplication, SPClaim claim, SPTrustedClaimTypeInformation claimType)
		{
			bool flag = false;
			if (claimType != null && SPClaimTypes.Equals(claimType.MappedClaimType, claim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, claim.ValueType))
			{
				bool flag2 = SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, this.Name), claim.OriginalIssuer);
				if (!SPClaimTypes.Equals(global::System.IdentityModel.Claims.ClaimTypes.Email, claim.ClaimType))
				{
					flag = flag2;
				}
				else if (!SPGlobal.GetIsSPO(true) && SPTrustedClaimProvider.IsEmailResolveEnabled(webApplication))
				{
					flag = flag2 || SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claim.OriginalIssuer);
				}
				else
				{
					flag = flag2;
				}
			}
			return flag;
		}

		// Token: 0x060118D8 RID: 71896 RVA: 0x006CFC40 File Offset: 0x006CDE40
		private void SetTreeProperties(SPTrustedClaimTypeInformation claimType, SPProviderHierarchyTree tree)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (tree == null)
			{
				throw new ArgumentNullException("tree");
			}
			tree.ProviderName = this.Name;
			tree.Name = claimType.DisplayName;
			tree.HierarchyNodeID = claimType.MappedClaimType;
			tree.IsLeaf = true;
		}

		// Token: 0x060118D9 RID: 71897 RVA: 0x006CFC94 File Offset: 0x006CDE94
		private void AddKnownClaimValuesToTreeElement(SPTrustedClaimTypeInformation claimType, SPProviderHierarchyElement element)
		{
			foreach (string text in claimType.KnownClaimValues)
			{
				PickerEntity pickerEntity = this.CreateEntity(claimType, false, text);
				element.AddEntity(pickerEntity);
			}
		}

		// Token: 0x170055E3 RID: 21987
		// (get) Token: 0x060118DA RID: 71898 RVA: 0x006CFCF0 File Offset: 0x006CDEF0
		public override string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x170055E4 RID: 21988
		// (get) Token: 0x060118DB RID: 71899 RVA: 0x006CFCF8 File Offset: 0x006CDEF8
		public override bool SupportsEntityInformation
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170055E5 RID: 21989
		// (get) Token: 0x060118DC RID: 71900 RVA: 0x006CFCFB File Offset: 0x006CDEFB
		public override bool SupportsHierarchy
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170055E6 RID: 21990
		// (get) Token: 0x060118DD RID: 71901 RVA: 0x006CFCFE File Offset: 0x006CDEFE
		public override bool SupportsResolve
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170055E7 RID: 21991
		// (get) Token: 0x060118DE RID: 71902 RVA: 0x006CFD01 File Offset: 0x006CDF01
		public override bool SupportsSearch
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060118DF RID: 71903 RVA: 0x006CFD04 File Offset: 0x006CDF04
		protected override void FillSchema(SPProviderSchema schema)
		{
		}

		// Token: 0x060118E0 RID: 71904 RVA: 0x006CFD08 File Offset: 0x006CDF08
		protected override void FillClaimTypes(List<string> claimTypes)
		{
			foreach (SPTrustedClaimTypeInformation sptrustedClaimTypeInformation in this.m_ClaimData.ClaimTypeInformation)
			{
				claimTypes.Add(sptrustedClaimTypeInformation.MappedClaimType);
			}
		}

		// Token: 0x060118E1 RID: 71905 RVA: 0x006CFD60 File Offset: 0x006CDF60
		protected override void FillClaimValueTypes(List<string> claimValueTypes)
		{
			claimValueTypes.Add(SPClaimValueTypes.String);
		}

		// Token: 0x060118E2 RID: 71906 RVA: 0x006CFD6D File Offset: 0x006CDF6D
		protected override void FillEntityTypes(List<string> entityTypes)
		{
			entityTypes.Add(SPClaimEntityTypes.User);
			entityTypes.Add(SPTrustedClaimProvider.TrustedEntityType);
		}

		// Token: 0x060118E3 RID: 71907 RVA: 0x006CFD85 File Offset: 0x006CDF85
		protected override void FillClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> claims)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060118E4 RID: 71908 RVA: 0x006CFD8C File Offset: 0x006CDF8C
		protected override void FillHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels, SPProviderHierarchyTree hierarchy)
		{
			bool flag = SPClaimProvider.EntityTypesContain(entityTypes, SPTrustedClaimProvider.TrustedEntityType);
			bool flag2 = SPClaimProvider.EntityTypesContain(entityTypes, SPClaimEntityTypes.User);
			if (!string.IsNullOrEmpty(hierarchyNodeID))
			{
				SPTrustedClaimTypeInformation claimTypeInformationFromMappedClaimType = this.m_ClaimData.GetClaimTypeInformationFromMappedClaimType(hierarchyNodeID);
				if (claimTypeInformationFromMappedClaimType != null)
				{
					this.SetTreeProperties(claimTypeInformationFromMappedClaimType, hierarchy);
					if ((flag2 && claimTypeInformationFromMappedClaimType.IsIdentityClaim) || (flag && !claimTypeInformationFromMappedClaimType.IsIdentityClaim))
					{
						this.AddKnownClaimValuesToTreeElement(claimTypeInformationFromMappedClaimType, hierarchy);
						return;
					}
				}
			}
			else
			{
				foreach (SPTrustedClaimTypeInformation sptrustedClaimTypeInformation in this.m_ClaimData.ClaimTypeInformation)
				{
					if (hierarchyNodeID == null || string.Equals(sptrustedClaimTypeInformation.MappedClaimType, hierarchyNodeID))
					{
						SPProviderHierarchyNode spproviderHierarchyNode = this.CreateNode(sptrustedClaimTypeInformation);
						if ((flag2 && sptrustedClaimTypeInformation.IsIdentityClaim) || (flag && !sptrustedClaimTypeInformation.IsIdentityClaim))
						{
							this.AddKnownClaimValuesToTreeElement(sptrustedClaimTypeInformation, spproviderHierarchyNode);
						}
						hierarchy.AddChild(spproviderHierarchyNode);
					}
				}
			}
		}

		// Token: 0x060118E5 RID: 71909 RVA: 0x006CFE88 File Offset: 0x006CE088
		protected override void FillResolve(Uri context, string[] entityTypes, string resolveInput, List<PickerEntity> resolved)
		{
			bool flag = SPClaimProvider.EntityTypesContain(entityTypes, SPTrustedClaimProvider.TrustedEntityType);
			bool flag2 = SPClaimProvider.EntityTypesContain(entityTypes, SPClaimEntityTypes.User);
			if (flag || flag2)
			{
				foreach (SPTrustedClaimTypeInformation sptrustedClaimTypeInformation in this.m_ClaimData.ClaimTypeInformation)
				{
					if ((flag2 && sptrustedClaimTypeInformation.IsIdentityClaim) || (flag && !sptrustedClaimTypeInformation.IsIdentityClaim))
					{
						this.ClaimValueResolve(sptrustedClaimTypeInformation, resolveInput, true, resolved);
					}
				}
				if (resolved.Count == 0)
				{
					foreach (SPTrustedClaimTypeInformation sptrustedClaimTypeInformation2 in this.m_ClaimData.ClaimTypeInformation)
					{
						if ((flag2 && sptrustedClaimTypeInformation2.IsIdentityClaim) || (flag && !sptrustedClaimTypeInformation2.IsIdentityClaim))
						{
							this.ClaimValueResolve(sptrustedClaimTypeInformation2, resolveInput, false, resolved);
						}
					}
				}
			}
		}

		// Token: 0x060118E6 RID: 71910 RVA: 0x006CFF84 File Offset: 0x006CE184
		protected override void FillResolve(Uri context, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved)
		{
			SPTrustedClaimTypeInformation claimTypeInformationFromMappedClaimType = this.m_ClaimData.GetClaimTypeInformationFromMappedClaimType(resolveInput.ClaimType);
			SPWebApplication spwebApplication = null;
			if (!SPGlobal.GetIsSPO(true))
			{
				spwebApplication = SPWebApplication.Lookup(context);
			}
			if (this.IsClaimResolvable(spwebApplication, resolveInput, claimTypeInformationFromMappedClaimType))
			{
				bool flag = SPClaimProvider.EntityTypesContain(entityTypes, SPTrustedClaimProvider.TrustedEntityType);
				bool flag2 = SPClaimProvider.EntityTypesContain(entityTypes, SPClaimEntityTypes.User);
				if ((flag2 && claimTypeInformationFromMappedClaimType.IsIdentityClaim) || (flag && !claimTypeInformationFromMappedClaimType.IsIdentityClaim))
				{
					this.ClaimValueResolve(claimTypeInformationFromMappedClaimType, resolveInput.Value, true, resolved);
					if (resolved.Count == 0)
					{
						this.ClaimValueResolve(claimTypeInformationFromMappedClaimType, resolveInput.Value, false, resolved);
					}
				}
				if (flag2 && claimTypeInformationFromMappedClaimType.IsIdentityClaim)
				{
					foreach (PickerEntity pickerEntity in resolved)
					{
						this.FillPickerEntityMetadata(resolveInput, pickerEntity);
					}
				}
			}
		}

		// Token: 0x060118E7 RID: 71911 RVA: 0x006D006C File Offset: 0x006CE26C
		protected override void FillSearch(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount, SPProviderHierarchyTree searchTree)
		{
			bool flag = SPClaimProvider.EntityTypesContain(entityTypes, SPTrustedClaimProvider.TrustedEntityType);
			bool flag2 = SPClaimProvider.EntityTypesContain(entityTypes, SPClaimEntityTypes.User);
			if (flag || flag2)
			{
				foreach (SPTrustedClaimTypeInformation sptrustedClaimTypeInformation in this.m_ClaimData.ClaimTypeInformation)
				{
					if (((flag2 && sptrustedClaimTypeInformation.IsIdentityClaim) || (flag && !sptrustedClaimTypeInformation.IsIdentityClaim)) && (string.IsNullOrEmpty(hierarchyNodeID) || string.Equals(sptrustedClaimTypeInformation.MappedClaimType, hierarchyNodeID)))
					{
						SPProviderHierarchyNode spproviderHierarchyNode = this.CreateNode(sptrustedClaimTypeInformation);
						foreach (string text in this.ClaimValueSearch(sptrustedClaimTypeInformation, searchPattern, false))
						{
							spproviderHierarchyNode.AddEntity(this.CreateEntity(sptrustedClaimTypeInformation, false, text));
						}
						if (spproviderHierarchyNode.DataResults.Count != 0)
						{
							searchTree.AddChild(spproviderHierarchyNode);
						}
					}
				}
			}
		}

		// Token: 0x170055E8 RID: 21992
		// (get) Token: 0x060118E8 RID: 71912 RVA: 0x006D0168 File Offset: 0x006CE368
		public static string TrustedEntityType
		{
			get
			{
				return SPClaimEntityTypes.Trusted;
			}
		}

		// Token: 0x0400B8BB RID: 47291
		private string m_Name;

		// Token: 0x0400B8BC RID: 47292
		private SPTrustedClaimInformation m_ClaimData;

		// Token: 0x0400B8BD RID: 47293
		private static object s_EnableEmailResolveLockOject = new object();

		// Token: 0x0400B8BE RID: 47294
		private static bool s_EnableEmailResolveSet = false;

		// Token: 0x0400B8BF RID: 47295
		private static bool s_WebAppEnableEmailResolveSet = false;

		// Token: 0x0400B8C0 RID: 47296
		private static bool s_EnableEmailResolve = false;
	}
}
