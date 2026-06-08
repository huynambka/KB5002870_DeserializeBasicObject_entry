using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSystemClaimProvider : SPClaimProvider
{
	private static string FarmIdClaimType => SPClaimTypes.FarmId;

	private static string FarmIdClaimValueType => SPClaimValueTypes.String;

	private static string SystemEntityType => SPClaimEntityTypes.System;

	public override string Name => SPClaimProviderNames.System;

	public override bool SupportsEntityInformation => true;

	public override bool SupportsHierarchy => true;

	public override bool SupportsResolve => true;

	public override bool SupportsSearch => true;

	public SPSystemClaimProvider(string displayName)
		: base(displayName)
	{
	}

	private PickerEntity CreatePickerEntity(PickerEntity entity, string claimType, string claimValueType)
	{
		PickerEntity pickerEntity = CreatePickerEntity();
		string absolutePath = new Uri(claimType).AbsolutePath;
		pickerEntity.Claim = CreateClaim(claimType, entity.Claim.Value, claimValueType);
		pickerEntity.EntityType = SystemEntityType;
		pickerEntity.EntityGroupName = SPResource.GetString("ClaimProvider_EntityGroupDisplayName_System");
		pickerEntity.DisplayText = ((!string.IsNullOrEmpty(entity.DisplayText)) ? entity.DisplayText : entity.Claim.Value);
		pickerEntity.DisplayText = pickerEntity.DisplayText + " (" + absolutePath + ")";
		pickerEntity.IsResolved = true;
		return pickerEntity;
	}

	private PickerEntity CreatePickerEntity(string claimType, string claimValue, string claimValueType, string claimDisplayValue)
	{
		PickerEntity pickerEntity = CreatePickerEntity();
		string absolutePath = new Uri(claimType).AbsolutePath;
		pickerEntity.Claim = CreateClaim(claimType, claimValue, claimValueType);
		pickerEntity.EntityType = SystemEntityType;
		pickerEntity.DisplayText = ((!string.IsNullOrEmpty(claimDisplayValue)) ? claimDisplayValue : claimValue);
		pickerEntity.DisplayText = pickerEntity.DisplayText + " (" + absolutePath + ")";
		pickerEntity.IsResolved = true;
		return pickerEntity;
	}

	private string GetHierarchyNodeNameForNodeID(string hierarchyNodeID)
	{
		string result = null;
		if (string.Equals(hierarchyNodeID, FarmIdClaimType, StringComparison.Ordinal))
		{
			result = SPResource.GetString("ClaimProvider_System_FarmIdClaimType");
		}
		return result;
	}

	private SPProviderHierarchyNode CreateHierarchyNodeForNodeID(string hierarchyNodeID)
	{
		SPProviderHierarchyNode result = null;
		if (string.Equals(hierarchyNodeID, FarmIdClaimType, StringComparison.Ordinal))
		{
			result = new SPProviderHierarchyNode(Name, GetHierarchyNodeNameForNodeID(hierarchyNodeID), FarmIdClaimType, isLeaf: true);
		}
		return result;
	}

	private PickerEntity CreatePickerEntityFromGuid(string possibleGuid, string claimType, string claimValueType)
	{
		PickerEntity result = null;
		Guid guid = Guid.Empty;
		if (SPUtility.TryParseGuid(possibleGuid, out guid))
		{
			result = CreatePickerEntity(claimType, guid.ToString(), claimValueType, null);
		}
		return result;
	}

	private void ResolveGuidValue(SPProviderHierarchyElement element, string possibleGuid, string claimType, string claimValueType)
	{
		PickerEntity pickerEntity = null;
		if (element != null && (pickerEntity = CreatePickerEntityFromGuid(possibleGuid, claimType, claimValueType)) != null)
		{
			element.AddEntity(pickerEntity);
		}
	}

	private void ResolveGuidValue(List<PickerEntity> list, string possibleGuid, string claimType, string claimValueType)
	{
		PickerEntity pickerEntity = CreatePickerEntityFromGuid(possibleGuid, claimType, claimValueType);
		if (pickerEntity != null)
		{
			list.Add(pickerEntity);
		}
	}

	private void ResolveGuidClaim(List<PickerEntity> list, SPClaim claimToResolve, string claimType, string claimValueType)
	{
		if (SPClaimValueTypes.Equals(claimToResolve.ValueType, claimValueType) && SPClaimTypes.Equals(claimToResolve.ClaimType, claimType))
		{
			ResolveGuidValue(list, claimToResolve.Value, claimType, claimValueType);
		}
	}

	private bool IsClaimResolvable(SPClaim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		bool flag = false;
		if (!flag && SPClaimTypes.Equals(FarmIdClaimType, claim.ClaimType) && SPClaimValueTypes.Equals(FarmIdClaimValueType, claim.ValueType) && SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, Name), claim.OriginalIssuer))
		{
			flag = true;
		}
		return flag;
	}

	private bool IsEntityTypesIssuedByUs(string[] entityTypes)
	{
		bool flag = false;
		return SPClaimProvider.EntityTypesContain(entityTypes, SystemEntityType);
	}

	protected override void FillDefaultLocalizedDisplayName(CultureInfo culture, out string localizedName)
	{
		if (culture == null)
		{
			throw new ArgumentNullException("culture");
		}
		localizedName = SPResource.GetString(culture, "ClaimProvider_System_DisplayName");
	}

	protected override void FillSchema(SPProviderSchema schema)
	{
	}

	protected override void FillClaimTypes(List<string> claimTypes)
	{
		claimTypes.Add(FarmIdClaimType);
	}

	protected override void FillClaimValueTypes(List<string> claimValueTypes)
	{
		claimValueTypes.Add(FarmIdClaimValueType);
	}

	protected override void FillEntityTypes(List<string> entityTypes)
	{
		entityTypes.Add(SystemEntityType);
	}

	protected override void FillClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> claims)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		claims.Add(CreateFarmClaim(SPFarm.Local.Id));
	}

	protected override void FillHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels, SPProviderHierarchyTree hierarchy)
	{
		if (string.IsNullOrEmpty(hierarchyNodeID))
		{
			hierarchy.AddChild(CreateHierarchyNodeForNodeID(FarmIdClaimType));
		}
		else if (string.Equals(hierarchyNodeID, FarmIdClaimType, StringComparison.Ordinal))
		{
			hierarchy.Name = GetHierarchyNodeNameForNodeID(hierarchyNodeID);
		}
	}

	protected override void FillResolve(Uri context, string[] entityTypes, string resolveInput, List<PickerEntity> resolved)
	{
		if (IsEntityTypesIssuedByUs(entityTypes))
		{
			ResolveGuidValue(resolved, resolveInput, FarmIdClaimType, FarmIdClaimValueType);
		}
	}

	protected override void FillResolve(Uri context, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved)
	{
		if (IsClaimResolvable(resolveInput) && IsEntityTypesIssuedByUs(entityTypes))
		{
			ResolveGuidClaim(resolved, resolveInput, FarmIdClaimType, FarmIdClaimValueType);
		}
	}

	protected override void FillSearch(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount, SPProviderHierarchyTree searchTree)
	{
		bool flag = string.IsNullOrEmpty(hierarchyNodeID);
		SPProviderHierarchyNode sPProviderHierarchyNode = null;
		if (flag || string.Equals(hierarchyNodeID, FarmIdClaimType, StringComparison.Ordinal))
		{
			sPProviderHierarchyNode = CreateHierarchyNodeForNodeID(FarmIdClaimType);
			searchTree.AddChild(sPProviderHierarchyNode);
		}
		if (IsEntityTypesIssuedByUs(entityTypes))
		{
			ResolveGuidValue(sPProviderHierarchyNode, searchPattern, FarmIdClaimType, FarmIdClaimValueType);
		}
	}

	public static bool IsFarmClaim(SPClaim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		return IsFarmClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
	}

	public static bool IsFarmClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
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
		bool result = false;
		if (SPClaimTypes.Equals(FarmIdClaimType, claimType) && SPClaimValueTypes.Equals(FarmIdClaimValueType, claimValueType) && SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, SPClaimProviderNames.System), claimOriginalIssuer))
		{
			result = true;
		}
		return result;
	}

	internal static string GetFarmClaimDisplayValue(SPClaim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		if (SPClaimTypes.Equals(FarmIdClaimType, claim.ClaimType) && SPClaimValueTypes.Equals(FarmIdClaimValueType, claim.ValueType) && SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, SPClaimProviderNames.System), claim.OriginalIssuer))
		{
			Guid empty = Guid.Empty;
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				return SPResource.GetString("FarmIdClaimDisplayName", claim.Value);
			}
			try
			{
				empty = new Guid(claim.Value);
			}
			catch
			{
				throw new ArgumentException(null, "claim");
			}
			if (empty == local.Id)
			{
				return SPResource.GetString("LocalFarmIdClaimDisplayName");
			}
			return SPResource.GetString("RemoteFarmIdClaimDisplayName", claim.Value);
		}
		throw new ArgumentException(null, "claim");
	}

	public static SPClaim CreateFarmClaim(Guid farmID)
	{
		return new SPClaim(FarmIdClaimType, farmID.ToString(), FarmIdClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, SPClaimProviderNames.System));
	}
}
