using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001036 RID: 4150
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class SPSystemClaimProvider : SPClaimProvider
	{
		// Token: 0x0600A82D RID: 43053 RVA: 0x00440FC1 File Offset: 0x0043F1C1
		public SPSystemClaimProvider(string displayName)
			: base(displayName)
		{
		}

		// Token: 0x0600A82E RID: 43054 RVA: 0x00440FCC File Offset: 0x0043F1CC
		private PickerEntity CreatePickerEntity(PickerEntity entity, string claimType, string claimValueType)
		{
			PickerEntity pickerEntity = base.CreatePickerEntity();
			string absolutePath = new Uri(claimType).AbsolutePath;
			pickerEntity.Claim = base.CreateClaim(claimType, entity.Claim.Value, claimValueType);
			pickerEntity.EntityType = SPSystemClaimProvider.SystemEntityType;
			pickerEntity.EntityGroupName = SPResource.GetString("ClaimProvider_EntityGroupDisplayName_System", new object[0]);
			pickerEntity.DisplayText = ((!string.IsNullOrEmpty(entity.DisplayText)) ? entity.DisplayText : entity.Claim.Value);
			pickerEntity.DisplayText = pickerEntity.DisplayText + " (" + absolutePath + ")";
			pickerEntity.IsResolved = true;
			return pickerEntity;
		}

		// Token: 0x0600A82F RID: 43055 RVA: 0x00441070 File Offset: 0x0043F270
		private PickerEntity CreatePickerEntity(string claimType, string claimValue, string claimValueType, string claimDisplayValue)
		{
			PickerEntity pickerEntity = base.CreatePickerEntity();
			string absolutePath = new Uri(claimType).AbsolutePath;
			pickerEntity.Claim = base.CreateClaim(claimType, claimValue, claimValueType);
			pickerEntity.EntityType = SPSystemClaimProvider.SystemEntityType;
			pickerEntity.DisplayText = ((!string.IsNullOrEmpty(claimDisplayValue)) ? claimDisplayValue : claimValue);
			pickerEntity.DisplayText = pickerEntity.DisplayText + " (" + absolutePath + ")";
			pickerEntity.IsResolved = true;
			return pickerEntity;
		}

		// Token: 0x0600A830 RID: 43056 RVA: 0x004410E4 File Offset: 0x0043F2E4
		private string GetHierarchyNodeNameForNodeID(string hierarchyNodeID)
		{
			string text = null;
			if (string.Equals(hierarchyNodeID, SPSystemClaimProvider.FarmIdClaimType, StringComparison.Ordinal))
			{
				text = SPResource.GetString("ClaimProvider_System_FarmIdClaimType", new object[0]);
			}
			return text;
		}

		// Token: 0x0600A831 RID: 43057 RVA: 0x00441114 File Offset: 0x0043F314
		private SPProviderHierarchyNode CreateHierarchyNodeForNodeID(string hierarchyNodeID)
		{
			SPProviderHierarchyNode spproviderHierarchyNode = null;
			if (string.Equals(hierarchyNodeID, SPSystemClaimProvider.FarmIdClaimType, StringComparison.Ordinal))
			{
				spproviderHierarchyNode = new SPProviderHierarchyNode(this.Name, this.GetHierarchyNodeNameForNodeID(hierarchyNodeID), SPSystemClaimProvider.FarmIdClaimType, true);
			}
			return spproviderHierarchyNode;
		}

		// Token: 0x0600A832 RID: 43058 RVA: 0x0044114C File Offset: 0x0043F34C
		private PickerEntity CreatePickerEntityFromGuid(string possibleGuid, string claimType, string claimValueType)
		{
			PickerEntity pickerEntity = null;
			Guid empty = Guid.Empty;
			if (SPUtility.TryParseGuid(possibleGuid, out empty))
			{
				pickerEntity = this.CreatePickerEntity(claimType, empty.ToString(), claimValueType, null);
			}
			return pickerEntity;
		}

		// Token: 0x0600A833 RID: 43059 RVA: 0x00441184 File Offset: 0x0043F384
		private void ResolveGuidValue(SPProviderHierarchyElement element, string possibleGuid, string claimType, string claimValueType)
		{
			PickerEntity pickerEntity;
			if (element != null && (pickerEntity = this.CreatePickerEntityFromGuid(possibleGuid, claimType, claimValueType)) != null)
			{
				element.AddEntity(pickerEntity);
			}
		}

		// Token: 0x0600A834 RID: 43060 RVA: 0x004411AC File Offset: 0x0043F3AC
		private void ResolveGuidValue(List<PickerEntity> list, string possibleGuid, string claimType, string claimValueType)
		{
			PickerEntity pickerEntity = this.CreatePickerEntityFromGuid(possibleGuid, claimType, claimValueType);
			if (pickerEntity != null)
			{
				list.Add(pickerEntity);
			}
		}

		// Token: 0x0600A835 RID: 43061 RVA: 0x004411CE File Offset: 0x0043F3CE
		private void ResolveGuidClaim(List<PickerEntity> list, SPClaim claimToResolve, string claimType, string claimValueType)
		{
			if (SPClaimValueTypes.Equals(claimToResolve.ValueType, claimValueType) && SPClaimTypes.Equals(claimToResolve.ClaimType, claimType))
			{
				this.ResolveGuidValue(list, claimToResolve.Value, claimType, claimValueType);
			}
		}

		// Token: 0x0600A836 RID: 43062 RVA: 0x00441200 File Offset: 0x0043F400
		private bool IsClaimResolvable(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			bool flag = false;
			if (!flag && SPClaimTypes.Equals(SPSystemClaimProvider.FarmIdClaimType, claim.ClaimType) && SPClaimValueTypes.Equals(SPSystemClaimProvider.FarmIdClaimValueType, claim.ValueType) && SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, this.Name), claim.OriginalIssuer))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600A837 RID: 43063 RVA: 0x00441264 File Offset: 0x0043F464
		private bool IsEntityTypesIssuedByUs(string[] entityTypes)
		{
			return SPClaimProvider.EntityTypesContain(entityTypes, SPSystemClaimProvider.SystemEntityType);
		}

		// Token: 0x0600A838 RID: 43064 RVA: 0x00441280 File Offset: 0x0043F480
		protected override void FillDefaultLocalizedDisplayName(CultureInfo culture, out string localizedName)
		{
			if (culture == null)
			{
				throw new ArgumentNullException("culture");
			}
			localizedName = SPResource.GetString(culture, "ClaimProvider_System_DisplayName", new object[0]);
		}

		// Token: 0x0600A839 RID: 43065 RVA: 0x004412A3 File Offset: 0x0043F4A3
		protected override void FillSchema(SPProviderSchema schema)
		{
		}

		// Token: 0x0600A83A RID: 43066 RVA: 0x004412A5 File Offset: 0x0043F4A5
		protected override void FillClaimTypes(List<string> claimTypes)
		{
			claimTypes.Add(SPSystemClaimProvider.FarmIdClaimType);
		}

		// Token: 0x0600A83B RID: 43067 RVA: 0x004412B2 File Offset: 0x0043F4B2
		protected override void FillClaimValueTypes(List<string> claimValueTypes)
		{
			claimValueTypes.Add(SPSystemClaimProvider.FarmIdClaimValueType);
		}

		// Token: 0x0600A83C RID: 43068 RVA: 0x004412BF File Offset: 0x0043F4BF
		protected override void FillEntityTypes(List<string> entityTypes)
		{
			entityTypes.Add(SPSystemClaimProvider.SystemEntityType);
		}

		// Token: 0x0600A83D RID: 43069 RVA: 0x004412CC File Offset: 0x0043F4CC
		protected override void FillClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> claims)
		{
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			claims.Add(SPSystemClaimProvider.CreateFarmClaim(SPFarm.Local.Id));
		}

		// Token: 0x0600A83E RID: 43070 RVA: 0x004412F7 File Offset: 0x0043F4F7
		protected override void FillHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels, SPProviderHierarchyTree hierarchy)
		{
			if (string.IsNullOrEmpty(hierarchyNodeID))
			{
				hierarchy.AddChild(this.CreateHierarchyNodeForNodeID(SPSystemClaimProvider.FarmIdClaimType));
				return;
			}
			if (string.Equals(hierarchyNodeID, SPSystemClaimProvider.FarmIdClaimType, StringComparison.Ordinal))
			{
				hierarchy.Name = this.GetHierarchyNodeNameForNodeID(hierarchyNodeID);
			}
		}

		// Token: 0x0600A83F RID: 43071 RVA: 0x00441330 File Offset: 0x0043F530
		protected override void FillResolve(Uri context, string[] entityTypes, string resolveInput, List<PickerEntity> resolved)
		{
			if (this.IsEntityTypesIssuedByUs(entityTypes))
			{
				this.ResolveGuidValue(resolved, resolveInput, SPSystemClaimProvider.FarmIdClaimType, SPSystemClaimProvider.FarmIdClaimValueType);
			}
		}

		// Token: 0x0600A840 RID: 43072 RVA: 0x0044134E File Offset: 0x0043F54E
		protected override void FillResolve(Uri context, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved)
		{
			if (this.IsClaimResolvable(resolveInput) && this.IsEntityTypesIssuedByUs(entityTypes))
			{
				this.ResolveGuidClaim(resolved, resolveInput, SPSystemClaimProvider.FarmIdClaimType, SPSystemClaimProvider.FarmIdClaimValueType);
			}
		}

		// Token: 0x0600A841 RID: 43073 RVA: 0x00441378 File Offset: 0x0043F578
		protected override void FillSearch(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount, SPProviderHierarchyTree searchTree)
		{
			bool flag = string.IsNullOrEmpty(hierarchyNodeID);
			SPProviderHierarchyNode spproviderHierarchyNode = null;
			if (flag || string.Equals(hierarchyNodeID, SPSystemClaimProvider.FarmIdClaimType, StringComparison.Ordinal))
			{
				spproviderHierarchyNode = this.CreateHierarchyNodeForNodeID(SPSystemClaimProvider.FarmIdClaimType);
				searchTree.AddChild(spproviderHierarchyNode);
			}
			if (this.IsEntityTypesIssuedByUs(entityTypes))
			{
				this.ResolveGuidValue(spproviderHierarchyNode, searchPattern, SPSystemClaimProvider.FarmIdClaimType, SPSystemClaimProvider.FarmIdClaimValueType);
			}
		}

		// Token: 0x1700330B RID: 13067
		// (get) Token: 0x0600A842 RID: 43074 RVA: 0x004413D0 File Offset: 0x0043F5D0
		private static string FarmIdClaimType
		{
			get
			{
				return SPClaimTypes.FarmId;
			}
		}

		// Token: 0x1700330C RID: 13068
		// (get) Token: 0x0600A843 RID: 43075 RVA: 0x004413D7 File Offset: 0x0043F5D7
		private static string FarmIdClaimValueType
		{
			get
			{
				return SPClaimValueTypes.String;
			}
		}

		// Token: 0x1700330D RID: 13069
		// (get) Token: 0x0600A844 RID: 43076 RVA: 0x004413DE File Offset: 0x0043F5DE
		private static string SystemEntityType
		{
			get
			{
				return SPClaimEntityTypes.System;
			}
		}

		// Token: 0x1700330E RID: 13070
		// (get) Token: 0x0600A845 RID: 43077 RVA: 0x004413E5 File Offset: 0x0043F5E5
		public override string Name
		{
			get
			{
				return SPClaimProviderNames.System;
			}
		}

		// Token: 0x1700330F RID: 13071
		// (get) Token: 0x0600A846 RID: 43078 RVA: 0x004413EC File Offset: 0x0043F5EC
		public override bool SupportsEntityInformation
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17003310 RID: 13072
		// (get) Token: 0x0600A847 RID: 43079 RVA: 0x004413EF File Offset: 0x0043F5EF
		public override bool SupportsHierarchy
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17003311 RID: 13073
		// (get) Token: 0x0600A848 RID: 43080 RVA: 0x004413F2 File Offset: 0x0043F5F2
		public override bool SupportsResolve
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17003312 RID: 13074
		// (get) Token: 0x0600A849 RID: 43081 RVA: 0x004413F5 File Offset: 0x0043F5F5
		public override bool SupportsSearch
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600A84A RID: 43082 RVA: 0x004413F8 File Offset: 0x0043F5F8
		public static bool IsFarmClaim(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			return SPSystemClaimProvider.IsFarmClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x0600A84B RID: 43083 RVA: 0x00441428 File Offset: 0x0043F628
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
			bool flag = false;
			if (SPClaimTypes.Equals(SPSystemClaimProvider.FarmIdClaimType, claimType) && SPClaimValueTypes.Equals(SPSystemClaimProvider.FarmIdClaimValueType, claimValueType) && SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, SPClaimProviderNames.System), claimOriginalIssuer))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600A84C RID: 43084 RVA: 0x004414A0 File Offset: 0x0043F6A0
		internal static string GetFarmClaimDisplayValue(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			if (!SPClaimTypes.Equals(SPSystemClaimProvider.FarmIdClaimType, claim.ClaimType) || !SPClaimValueTypes.Equals(SPSystemClaimProvider.FarmIdClaimValueType, claim.ValueType) || !SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, SPClaimProviderNames.System), claim.OriginalIssuer))
			{
				throw new ArgumentException(null, "claim");
			}
			Guid guid = Guid.Empty;
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				return SPResource.GetString("FarmIdClaimDisplayName", new object[] { claim.Value });
			}
			try
			{
				guid = new Guid(claim.Value);
			}
			catch
			{
				throw new ArgumentException(null, "claim");
			}
			if (guid == local.Id)
			{
				return SPResource.GetString("LocalFarmIdClaimDisplayName", new object[0]);
			}
			return SPResource.GetString("RemoteFarmIdClaimDisplayName", new object[] { claim.Value });
		}

		// Token: 0x0600A84D RID: 43085 RVA: 0x004415A4 File Offset: 0x0043F7A4
		public static SPClaim CreateFarmClaim(Guid farmID)
		{
			return new SPClaim(SPSystemClaimProvider.FarmIdClaimType, farmID.ToString(), SPSystemClaimProvider.FarmIdClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, SPClaimProviderNames.System));
		}
	}
}
