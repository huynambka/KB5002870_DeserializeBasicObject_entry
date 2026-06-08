using System;
using System.Collections.Generic;
using System.IdentityModel.Claims;
using System.Net.Mail;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTrustedClaimProvider : SPClaimProvider
{
	private string m_Name;

	private SPTrustedClaimInformation m_ClaimData;

	private static object s_EnableEmailResolveLockOject = new object();

	private static bool s_EnableEmailResolveSet = false;

	private static bool s_WebAppEnableEmailResolveSet = false;

	private static bool s_EnableEmailResolve = false;

	public override string Name => m_Name;

	public override bool SupportsEntityInformation => false;

	public override bool SupportsHierarchy => true;

	public override bool SupportsResolve => true;

	public override bool SupportsSearch => true;

	public static string TrustedEntityType => SPClaimEntityTypes.Trusted;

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
		m_Name = loginProviderName;
		m_ClaimData = claimInformation;
	}

	private static bool IsEmailResolveEnabled()
	{
		bool result = false;
		if (!s_EnableEmailResolveSet)
		{
			lock (s_EnableEmailResolveLockOject)
			{
				if (s_EnableEmailResolveSet)
				{
					result = s_EnableEmailResolve;
				}
				else if (s_EnableEmailResolveSet = SPClaimProvider.TryGetBooleanConfigurationSwitch(SPFarm.Local, "enable-trusted-resolve", out s_EnableEmailResolve))
				{
					result = s_EnableEmailResolve;
				}
				else
				{
					ULS.SendTraceTag(9244892u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "The {0} property is not set at the farm level.", "enable-trusted-resolve");
				}
			}
		}
		else
		{
			result = s_EnableEmailResolve;
		}
		return result;
	}

	internal static bool IsEmailResolveEnabled(SPWebApplication webApplication)
	{
		bool flag = false;
		bool flag2 = IsEmailResolveEnabled();
		bool value = false;
		if (null == webApplication)
		{
			ULS.SendTraceTag(9244893u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "IsEmailResolveEnabled: Did not recieve web application, deciding based on farm setting only.");
			return flag2;
		}
		s_WebAppEnableEmailResolveSet = SPClaimProvider.TryGetBooleanConfigurationSwitch(webApplication, "enable-trusted-resolve", out value);
		if (s_WebAppEnableEmailResolveSet && value)
		{
			ULS.SendTraceTag(9244894u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Enabling email resolve for trusted login provider based on SPWebapplication configuration. SPWebApplication: '{0}'", webApplication.Id);
			return true;
		}
		if (s_WebAppEnableEmailResolveSet && !value)
		{
			ULS.SendTraceTag(9244895u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Disabling email resolve for trusted login provider based on SPWebapplication configuration. SPWebApplication: '{0}'", webApplication.Id);
			return false;
		}
		if (s_EnableEmailResolveSet && flag2)
		{
			ULS.SendTraceTag(9244896u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Enabling email resolve for trusted login provider based on SPFarm configuration.");
			return true;
		}
		if (s_EnableEmailResolveSet && !flag2)
		{
			ULS.SendTraceTag(9244897u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Disabling email resolve for trusted login provider based on SPFarm configuration.");
			return false;
		}
		ULS.SendTraceTag(9244898u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Defaulting to disabling email resolve for trusted login provider due to lack of configuration on SPFarm and SPWebapplication. SPWebApplication: '{0}'", webApplication.Id);
		return false;
	}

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
			MailAddress mailAddress = null;
			try
			{
				mailAddress = new MailAddress(value);
				flag = true;
				email = mailAddress.Address;
			}
			catch (FormatException)
			{
				flag = false;
				ULS.SendTraceTag(898137u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Input '{0}' was not an email.", value);
			}
		}
		return flag;
	}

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
		if (!string.IsNullOrEmpty(entity.EntityData[PeopleEditorEntityDataKeys.Email] as string))
		{
			return;
		}
		string email = System.IdentityModel.Claims.ClaimTypes.Email;
		SPTrustedClaimTypeInformation identityClaimTypeInformation = m_ClaimData.IdentityClaimTypeInformation;
		string email2 = null;
		if (!string.IsNullOrEmpty(resolveInput.Value) && (SPClaimTypes.Equals(identityClaimTypeInformation.InputClaimType, email) || SPClaimTypes.Equals(identityClaimTypeInformation.MappedClaimType, email)))
		{
			if (IsEmail(resolveInput.Value, out email2))
			{
				entity.EntityData[PeopleEditorEntityDataKeys.Email] = email2;
			}
		}
		else if (SPClaimProviderManager.IsClaimsUserAndMatchesIdentityClaim(resolveInput))
		{
			IIdentity identity = Thread.CurrentPrincipal.Identity;
			IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
			identityClaimTypeInformation = null;
			Claim val2 = null;
			if ((identityClaimTypeInformation = m_ClaimData.GetClaimTypeInformationFromMappedClaimType(email)) != null && identityClaimTypeInformation.ClaimValueModificationAction == SPMappingAction.None && (val2 = val.Claims.GetSingleClaim(identityClaimTypeInformation.MappedClaimType)) != null && IsEmail(val2.Value, out email2))
			{
				entity.EntityData[PeopleEditorEntityDataKeys.Email] = email2;
			}
			else if ((identityClaimTypeInformation = m_ClaimData.GetClaimTypeInformationFromInputClaimType(email)) != null && identityClaimTypeInformation.ClaimValueModificationAction == SPMappingAction.None && (val2 = val.Claims.GetSingleClaim(identityClaimTypeInformation.MappedClaimType)) != null && IsEmail(val2.Value, out email2))
			{
				entity.EntityData[PeopleEditorEntityDataKeys.Email] = email2;
			}
		}
	}

	private void ClaimValueResolve(SPTrustedClaimTypeInformation claimType, string resolveText, bool exactMatch, List<PickerEntity> resolved)
	{
		string[] array = ClaimValueSearch(claimType, resolveText, exactMatch);
		foreach (string claimValue in array)
		{
			resolved.Add(CreateEntity(claimType, originalClaimValue: false, claimValue));
		}
	}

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
		string text = null;
		bool flag = false;
		foreach (string knownClaimValue in claimType.KnownClaimValues)
		{
			text = claimType.ApplyClaimValueModificationAction(knownClaimValue);
			if (exactMatch && text.Equals(searchText))
			{
				flag = true;
				list.Add(text);
			}
			else if (!exactMatch && text.StartsWith(searchText, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(text);
			}
		}
		if (!claimType.AcceptOnlyKnownClaimValues && !flag)
		{
			list.Add(searchText);
		}
		return list.ToArray();
	}

	private SPClaim CreateClaim(SPTrustedClaimTypeInformation claimType, bool originalClaimValue, string claimValue)
	{
		SPClaim sPClaim = null;
		if (originalClaimValue)
		{
			return new SPClaim(claimType.MappedClaimType, claimType.ApplyClaimValueModificationAction(claimValue), SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, Name));
		}
		return new SPClaim(claimType.MappedClaimType, claimValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, Name));
	}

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
		PickerEntity pickerEntity = CreatePickerEntity();
		pickerEntity.Claim = CreateClaim(claimType, originalClaimValue, claimValue);
		if (claimType.IsIdentityClaim)
		{
			pickerEntity.EntityType = SPClaimEntityTypes.User;
		}
		else
		{
			pickerEntity.EntityType = TrustedEntityType;
		}
		pickerEntity.EntityGroupName = SPResource.GetString("ClaimProvider_EntityGroupDisplayName_Trusted");
		pickerEntity.DisplayText = claimValue;
		pickerEntity.Description = claimType.DisplayName;
		pickerEntity.IsResolved = true;
		return pickerEntity;
	}

	private SPProviderHierarchyNode CreateNode(SPTrustedClaimTypeInformation claimType)
	{
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		return new SPProviderHierarchyNode(Name, claimType.DisplayName, claimType.MappedClaimType, isLeaf: true);
	}

	private bool IsClaimResolvable(SPWebApplication webApplication, SPClaim claim, SPTrustedClaimTypeInformation claimType)
	{
		bool result = false;
		if (claimType != null && SPClaimTypes.Equals(claimType.MappedClaimType, claim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, claim.ValueType))
		{
			bool flag = SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, Name), claim.OriginalIssuer);
			result = ((!SPClaimTypes.Equals(System.IdentityModel.Claims.ClaimTypes.Email, claim.ClaimType)) ? flag : ((SPGlobal.GetIsSPO(defaultValue: true) || !IsEmailResolveEnabled(webApplication)) ? flag : (flag || SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claim.OriginalIssuer))));
		}
		return result;
	}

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
		tree.ProviderName = Name;
		tree.Name = claimType.DisplayName;
		tree.HierarchyNodeID = claimType.MappedClaimType;
		tree.IsLeaf = true;
	}

	private void AddKnownClaimValuesToTreeElement(SPTrustedClaimTypeInformation claimType, SPProviderHierarchyElement element)
	{
		PickerEntity pickerEntity = null;
		foreach (string knownClaimValue in claimType.KnownClaimValues)
		{
			pickerEntity = CreateEntity(claimType, originalClaimValue: false, knownClaimValue);
			element.AddEntity(pickerEntity);
		}
	}

	protected override void FillSchema(SPProviderSchema schema)
	{
	}

	protected override void FillClaimTypes(List<string> claimTypes)
	{
		foreach (SPTrustedClaimTypeInformation item in m_ClaimData.ClaimTypeInformation)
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
		entityTypes.Add(TrustedEntityType);
	}

	protected override void FillClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> claims)
	{
		throw new NotImplementedException();
	}

	protected override void FillHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels, SPProviderHierarchyTree hierarchy)
	{
		bool flag = SPClaimProvider.EntityTypesContain(entityTypes, TrustedEntityType);
		bool flag2 = SPClaimProvider.EntityTypesContain(entityTypes, SPClaimEntityTypes.User);
		if (!string.IsNullOrEmpty(hierarchyNodeID))
		{
			SPTrustedClaimTypeInformation claimTypeInformationFromMappedClaimType = m_ClaimData.GetClaimTypeInformationFromMappedClaimType(hierarchyNodeID);
			if (claimTypeInformationFromMappedClaimType != null)
			{
				SetTreeProperties(claimTypeInformationFromMappedClaimType, hierarchy);
				if ((flag2 && claimTypeInformationFromMappedClaimType.IsIdentityClaim) || (flag && !claimTypeInformationFromMappedClaimType.IsIdentityClaim))
				{
					AddKnownClaimValuesToTreeElement(claimTypeInformationFromMappedClaimType, hierarchy);
				}
			}
			return;
		}
		SPProviderHierarchyNode sPProviderHierarchyNode = null;
		foreach (SPTrustedClaimTypeInformation item in m_ClaimData.ClaimTypeInformation)
		{
			if (hierarchyNodeID == null || string.Equals(item.MappedClaimType, hierarchyNodeID))
			{
				sPProviderHierarchyNode = CreateNode(item);
				if ((flag2 && item.IsIdentityClaim) || (flag && !item.IsIdentityClaim))
				{
					AddKnownClaimValuesToTreeElement(item, sPProviderHierarchyNode);
				}
				hierarchy.AddChild(sPProviderHierarchyNode);
			}
		}
	}

	protected override void FillResolve(Uri context, string[] entityTypes, string resolveInput, List<PickerEntity> resolved)
	{
		bool flag = SPClaimProvider.EntityTypesContain(entityTypes, TrustedEntityType);
		bool flag2 = SPClaimProvider.EntityTypesContain(entityTypes, SPClaimEntityTypes.User);
		if (!flag && !flag2)
		{
			return;
		}
		foreach (SPTrustedClaimTypeInformation item in m_ClaimData.ClaimTypeInformation)
		{
			if ((flag2 && item.IsIdentityClaim) || (flag && !item.IsIdentityClaim))
			{
				ClaimValueResolve(item, resolveInput, exactMatch: true, resolved);
			}
		}
		if (resolved.Count != 0)
		{
			return;
		}
		foreach (SPTrustedClaimTypeInformation item2 in m_ClaimData.ClaimTypeInformation)
		{
			if ((flag2 && item2.IsIdentityClaim) || (flag && !item2.IsIdentityClaim))
			{
				ClaimValueResolve(item2, resolveInput, exactMatch: false, resolved);
			}
		}
	}

	protected override void FillResolve(Uri context, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved)
	{
		SPTrustedClaimTypeInformation claimTypeInformationFromMappedClaimType = m_ClaimData.GetClaimTypeInformationFromMappedClaimType(resolveInput.ClaimType);
		SPWebApplication webApplication = null;
		if (!SPGlobal.GetIsSPO(defaultValue: true))
		{
			webApplication = SPWebApplication.Lookup(context);
		}
		if (!IsClaimResolvable(webApplication, resolveInput, claimTypeInformationFromMappedClaimType))
		{
			return;
		}
		bool flag = SPClaimProvider.EntityTypesContain(entityTypes, TrustedEntityType);
		bool flag2 = SPClaimProvider.EntityTypesContain(entityTypes, SPClaimEntityTypes.User);
		if ((flag2 && claimTypeInformationFromMappedClaimType.IsIdentityClaim) || (flag && !claimTypeInformationFromMappedClaimType.IsIdentityClaim))
		{
			ClaimValueResolve(claimTypeInformationFromMappedClaimType, resolveInput.Value, exactMatch: true, resolved);
			if (resolved.Count == 0)
			{
				ClaimValueResolve(claimTypeInformationFromMappedClaimType, resolveInput.Value, exactMatch: false, resolved);
			}
		}
		if (!flag2 || !claimTypeInformationFromMappedClaimType.IsIdentityClaim)
		{
			return;
		}
		foreach (PickerEntity item in resolved)
		{
			FillPickerEntityMetadata(resolveInput, item);
		}
	}

	protected override void FillSearch(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount, SPProviderHierarchyTree searchTree)
	{
		bool flag = SPClaimProvider.EntityTypesContain(entityTypes, TrustedEntityType);
		bool flag2 = SPClaimProvider.EntityTypesContain(entityTypes, SPClaimEntityTypes.User);
		if (!flag && !flag2)
		{
			return;
		}
		SPProviderHierarchyNode sPProviderHierarchyNode = null;
		foreach (SPTrustedClaimTypeInformation item in m_ClaimData.ClaimTypeInformation)
		{
			if (((flag2 && item.IsIdentityClaim) || (flag && !item.IsIdentityClaim)) && (string.IsNullOrEmpty(hierarchyNodeID) || string.Equals(item.MappedClaimType, hierarchyNodeID)))
			{
				sPProviderHierarchyNode = CreateNode(item);
				string[] array = ClaimValueSearch(item, searchPattern, exactMatch: false);
				foreach (string claimValue in array)
				{
					sPProviderHierarchyNode.AddEntity(CreateEntity(item, originalClaimValue: false, claimValue));
				}
				if (sPProviderHierarchyNode.DataResults.Count != 0)
				{
					searchTree.AddChild(sPProviderHierarchyNode);
				}
			}
		}
	}
}
