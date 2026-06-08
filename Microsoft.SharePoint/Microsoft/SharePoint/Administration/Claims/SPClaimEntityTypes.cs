using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B4B RID: 6987
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPClaimEntityTypes
	{
		// Token: 0x170054F1 RID: 21745
		// (get) Token: 0x06011639 RID: 71225 RVA: 0x006C5198 File Offset: 0x006C3398
		public static string User
		{
			get
			{
				return Enum.GetName(typeof(PeopleEditor.AccountType), PeopleEditor.AccountType.User);
			}
		}

		// Token: 0x170054F2 RID: 21746
		// (get) Token: 0x0601163A RID: 71226 RVA: 0x006C51AF File Offset: 0x006C33AF
		public static string DistributionList
		{
			get
			{
				return Enum.GetName(typeof(PeopleEditor.AccountType), PeopleEditor.AccountType.DL);
			}
		}

		// Token: 0x170054F3 RID: 21747
		// (get) Token: 0x0601163B RID: 71227 RVA: 0x006C51C6 File Offset: 0x006C33C6
		public static string SecurityGroup
		{
			get
			{
				return Enum.GetName(typeof(PeopleEditor.AccountType), PeopleEditor.AccountType.SecGroup);
			}
		}

		// Token: 0x170054F4 RID: 21748
		// (get) Token: 0x0601163C RID: 71228 RVA: 0x006C51DD File Offset: 0x006C33DD
		public static string System
		{
			get
			{
				return "System";
			}
		}

		// Token: 0x170054F5 RID: 21749
		// (get) Token: 0x0601163D RID: 71229 RVA: 0x006C51E4 File Offset: 0x006C33E4
		public static string FormsRole
		{
			get
			{
				return "FormsRole";
			}
		}

		// Token: 0x170054F6 RID: 21750
		// (get) Token: 0x0601163E RID: 71230 RVA: 0x006C51EB File Offset: 0x006C33EB
		public static string Trusted
		{
			get
			{
				return "Trusted";
			}
		}

		// Token: 0x0601163F RID: 71231 RVA: 0x006C51F4 File Offset: 0x006C33F4
		public static bool Equals(string entityTypeOne, string entityTypeTwo)
		{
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

		// Token: 0x06011640 RID: 71232 RVA: 0x006C522C File Offset: 0x006C342C
		public static bool ArePrincipalTypeAndEntityTypeConsistent(SPPrincipalType principalType, string[] entityTypes)
		{
			bool flag = true;
			SPPrincipalType spprincipalType = SPClaimEntityTypes.ConvertToPrincipalType(entityTypes, false);
			if ((principalType & SPPrincipalType.SharePointGroup) == SPPrincipalType.SharePointGroup)
			{
				principalType ^= SPPrincipalType.SharePointGroup;
			}
			if (spprincipalType != principalType)
			{
				ULS.SendTraceTag(6165279U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "The principalType and entityTypes don't match. PrincipalType: '{0}', EntityTypesAsPrincipalType.", new object[] { principalType, spprincipalType });
				flag = false;
			}
			return flag;
		}

		// Token: 0x06011641 RID: 71233 RVA: 0x006C5288 File Offset: 0x006C3488
		internal static string[] ConvertFromPrincipalType(SPWeb web, SPPrincipalType principalType)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			Uri claimsOperationUri;
			if (null == (claimsOperationUri = SPUtility.GetClaimsOperationUri(web, null, null)))
			{
				ULS.SendTraceTag(6165280U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not load URI for SPWeb. SPWeb: '{0}'.", new object[] { web.ID });
				throw new InvalidOperationException();
			}
			return SPClaimEntityTypes.ConvertFromPrincipalType(claimsOperationUri, principalType);
		}

		// Token: 0x06011642 RID: 71234 RVA: 0x006C52FC File Offset: 0x006C34FC
		public static string[] ConvertFromPrincipalType(Uri contextUri, SPPrincipalType principalType)
		{
			List<string> list = new List<string>();
			if ((principalType & SPPrincipalType.User) != SPPrincipalType.None)
			{
				list.Add(SPClaimEntityTypes.User);
			}
			if ((principalType & SPPrincipalType.DistributionList) != SPPrincipalType.None)
			{
				list.Add(SPClaimEntityTypes.DistributionList);
			}
			if ((principalType & SPPrincipalType.SecurityGroup) != SPPrincipalType.None)
			{
				list.Add(SPClaimEntityTypes.SecurityGroup);
				list.AddRange(SPClaimEntityTypes.GetEntityTypesForSecurityGroupPrincipalType(contextUri));
			}
			return list.ToArray();
		}

		// Token: 0x06011643 RID: 71235 RVA: 0x006C5354 File Offset: 0x006C3554
		internal static string[] GetEntityTypesForSecurityGroupPrincipalType(Uri contextUri)
		{
			if (contextUri == null)
			{
				ULS.SendTraceTag(7939146U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "contextUri is null");
				throw new ArgumentNullException("contextUri");
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenCentralAdminPeoplePickerResolveRoleClaims))
			{
				SPClaimProviderOperationOptions spclaimProviderOperationOptions = SPClaimProviderOperationOptions.OverrideDefaultFlag | SPClaimProviderOperationOptions.AllZones | SPClaimProviderOperationOptions.OverrideVisibleConfiguration;
				ULS.SendTraceTag(7939147U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "AuthZenCentralAdminPeoplePickerResolveRoleClaims flight is enabled.  Mode: '{0}'", new object[] { spclaimProviderOperationOptions });
				return SPClaimEntityTypes.GetEntityTypesForSecurityGroupPrincipalType(contextUri, spclaimProviderOperationOptions);
			}
			List<string> list = new List<string>();
			string[] array = SPClaimProviderOperations.EntityTypes(contextUri, SPClaimProviderOperationOptions.OverrideDefaultFlag | SPClaimProviderOperationOptions.AllZones, null);
			foreach (string text in array)
			{
				if (!SPClaimEntityTypes.Equals(SPClaimEntityTypes.User, text) && !SPClaimEntityTypes.Equals(SPClaimEntityTypes.DistributionList, text))
				{
					list.Add(text);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06011644 RID: 71236 RVA: 0x006C5420 File Offset: 0x006C3620
		internal static string[] GetEntityTypesForSecurityGroupPrincipalType(Uri contextUri, SPClaimProviderOperationOptions mode)
		{
			if (contextUri == null)
			{
				ULS.SendTraceTag(7939148U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "contextUri is null");
				throw new ArgumentNullException("contextUri");
			}
			List<string> list = new List<string>();
			if (SPClaimProviderOperationOptions.OverrideContextRules != (mode & SPClaimProviderOperationOptions.OverrideContextRules))
			{
				SPWebApplication spwebApplication = null;
				SPUrlZone? spurlZone = null;
				SPClaimProviderManager.GetWebApplicationAndZoneForContext(contextUri, out spwebApplication, out spurlZone);
				if (null != spwebApplication && spwebApplication is SPAdministrationWebApplication)
				{
					ULS.SendTraceTag(7939149U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Web application is Central Admin.  Adding 'SPClaimProviderOperationOptions.OverrideContextRules' to mode.");
					mode |= SPClaimProviderOperationOptions.OverrideContextRules;
				}
			}
			string[] array = SPClaimProviderOperations.EntityTypes(contextUri, mode, null);
			foreach (string text in array)
			{
				if (!SPClaimEntityTypes.Equals(SPClaimEntityTypes.User, text) && !SPClaimEntityTypes.Equals(SPClaimEntityTypes.DistributionList, text))
				{
					list.Add(text);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06011645 RID: 71237 RVA: 0x006C54F4 File Offset: 0x006C36F4
		public static SPPrincipalType ConvertToPrincipalType(string entityType)
		{
			if (entityType == null)
			{
				throw new ArgumentNullException("entityType");
			}
			SPPrincipalType spprincipalType;
			if (SPClaimEntityTypes.Equals(SPClaimEntityTypes.User, entityType))
			{
				spprincipalType = SPPrincipalType.User;
			}
			else if (SPClaimEntityTypes.Equals(SPClaimEntityTypes.DistributionList, entityType))
			{
				spprincipalType = SPPrincipalType.DistributionList;
			}
			else if (SPClaimEntityTypes.Equals(SPClaimEntityTypes.SecurityGroup, entityType))
			{
				spprincipalType = SPPrincipalType.SecurityGroup;
			}
			else if (SPClaimEntityTypes.Equals("SPGroup", entityType))
			{
				spprincipalType = SPPrincipalType.SharePointGroup;
			}
			else
			{
				spprincipalType = SPPrincipalType.SecurityGroup;
			}
			return spprincipalType;
		}

		// Token: 0x06011646 RID: 71238 RVA: 0x006C5558 File Offset: 0x006C3758
		internal static SPPrincipalType ConvertToPrincipalType(string[] entityTypes, bool includeSharePointGroup)
		{
			SPPrincipalType spprincipalType = SPPrincipalType.None;
			if (entityTypes != null)
			{
				foreach (string text in entityTypes)
				{
					if (!string.IsNullOrEmpty(text) && (includeSharePointGroup || !SPClaimEntityTypes.Equals("SPGroup", text)))
					{
						spprincipalType |= SPClaimEntityTypes.ConvertToPrincipalType(text);
					}
				}
			}
			else if (includeSharePointGroup)
			{
				spprincipalType = SPPrincipalType.All;
			}
			else
			{
				spprincipalType = SPPrincipalType.User | SPPrincipalType.DistributionList | SPPrincipalType.SecurityGroup;
			}
			return spprincipalType;
		}
	}
}
